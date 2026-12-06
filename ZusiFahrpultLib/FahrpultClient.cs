// FahrpultClient.cs - Version: 8.0.4 (2026-12-06) - Wait-Handles nur freigeben, wenn Run() beendet ist (sonst ObjectDisposedException in WaitOne, im Debugger sichtbar)
// FahrpultClient.cs - Version: 8.0.3 (2026-12-06) - Beenden waehrend der Warteschleife zwischen zwei Verbindungsversuchen: kein ObjectDisposedException mehr (kein Reset, Abbruch vor dem Warten pruefen, entsorgte Events abfangen)
using log4net;
using Sovoma;
using Sovoma.Network;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib
{
    [Flags]
    public enum ParsingMode
    {
        Internal = 1,
        External = 2,
        All = Internal | External
    }

    public class FahrpultClient : Disposable
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(FahrpultClient));

        public const int ZusiDefaultPort = 1436;

        private BeaconReceiver _beacon = new();
        private readonly ParsingMode _parsingMode;
        private readonly string _clientName;
        private readonly string _clientVersion;
        private readonly List<ZFtdID> _neededFtds = new();
        private readonly List<ZProgID> _neededProgs = new();
        private bool _needOperating;
        private bool _autodetect = false;
        private IPEndPoint _remoteEp;
        private IPEndPoint _zusiEp;
        private bool _cancellationRequested;
        private readonly object _lockTransmit = new();
        private ManualResetEvent _mreTaskFinished = new(false);
        private ManualResetEvent _mreWaitLoop = new(false);
        private Socket _socket;
        private volatile bool _disposed; // 8.0.3: Events sind entsorgt
        private volatile bool _running; // 8.0.4: Run() laeuft

        #region public properties

        //---------------------------------------------------------------------
        public bool IsReady { get; set; }

        //---------------------------------------------------------------------
        public bool LogSocketExceptions { get; set; }
        public int WaitLoopTime { get; set; }

    public bool Autodetect
    {
      get
      {
        return _autodetect;
      }
      set
      {
        _autodetect = value;
      }
    }

    #endregion

    #region events

    public event ClientConnectedEventHandler ClientConnected;
        public event DataReceivedEventHandler DataReceived;
        public event EventHandler Disconnected;
        public event DumpEventHandler Dump;
        public event FtdDataReceivedEventHandler FtdDataReceived;
        public event OperationReceivedEventHandler OperationReceived;
        public event ProgDataReceivedEventHandler ProgDataReceived;

        #endregion

        #region ctor

        //---------------------------------------------------------------------
        [Obsolete("Please use the ctor providing parsing mode, instead.")]
        public FahrpultClient(string clientName, string clientVersion)
            : this(ParsingMode.Internal, clientName, clientVersion)
        { }

        //---------------------------------------------------------------------
        public FahrpultClient(ParsingMode parsingMode, string clientName, string clientVersion)
        {
            if (string.IsNullOrEmpty(clientName))
            {
                throw new ArgumentNullException(nameof(clientName));
            }
            if (string.IsNullOrEmpty(clientVersion))
            {
                throw new ArgumentNullException(nameof(clientVersion));
            }

            _parsingMode = parsingMode;
            _clientName = clientName;
            _clientVersion = clientVersion;

            _beacon.BeaconSignalReceived += Beacon_BeaconSignalReceived;
        }

        #endregion

        //---------------------------------------------------------------------
        public void Close()
        {
            Dispose();
        }

        //---------------------------------------------------------------------
        public void Open()
        {
            Connect(null, ZusiDefaultPort);
            Run();
        }

        //---------------------------------------------------------------------
        public void Open(string hostname)
        {
            Connect(hostname, ZusiDefaultPort);
            Run();
        }

        //---------------------------------------------------------------------
        public void Open(string hostname, int port)
        {
            Connect(hostname, port);
            Run();
        }

        //---------------------------------------------------------------------
        public async void OpenAsync()
        {
            //_autodetect = false; can be set via public interface Autodetect

            try
            {
                Connect(null, ZusiDefaultPort);
                await Task.Run(() => Run());
            }
            catch (TaskCanceledException ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message);
                _mreTaskFinished.Set();
            }

        }

        //---------------------------------------------------------------------
        public async void OpenAsync(string hostname)
        {
            Connect(hostname, ZusiDefaultPort);
            await Task.Run(() => Run());
        }

        //---------------------------------------------------------------------
        public async void OpenAsync(string hostname, int port)
        {
            Connect(hostname, port);
            await Task.Run(() => Run());
        }

        //---------------------------------------------------------------------
        public void SendCombiSwitchCommand(CombiSwitchCommand cmd)
        {
            TransmitCommand(_socket, ZCommands.Input, cmd);
        }

        //---------------------------------------------------------------------
        public void SendControlCommand(ControlCommand cmd, params object[] attributes)
        {
            //Log.DebugFormat("SendControlCommand: {0} [{1}]", cmd, value);

            List<IZusiRemoteControlItem> attr = new();

            switch (cmd)
            {
                case ControlCommand.Pause:
                case ControlCommand.TimeJump:
                case ControlCommand.TimeLapse:
                    attr.Add(new ZusiRemoteControlAttribute<short>(1, (short)(ControlCommandValue)attributes[0]));
                    break;

                case ControlCommand.Restart:
                case ControlCommand.SelectTrain:
                    attr.Add(new ZusiRemoteControlAttributeString(1, (string)attributes[0]));
                    break;

                case ControlCommand.Quit:
                case ControlCommand.RestartTimeTable:
                case ControlCommand.ResetCabView:
                    break;

                case ControlCommand.StartTrain:
                    attr.Add(new ZusiRemoteControlAttributeString(1, (string)attributes[0]));
                    attr.Add(new ZusiRemoteControlAttributeString(2, (string)attributes[1]));
                    break;

                default:
                    string msg = string.Format("FahrpultClient.SendControlCommand: unknown command {0}", cmd);
                    _log.Error(msg);
                    throw new ArgumentException(msg, nameof(cmd));
            }

            ZusiRemoteControlNode n = new((int)cmd);
            attr.ForEach((a) => n.AddChild(a));
            TransmitCommand(_socket, ZCommands.Control, n);
        }

        //---------------------------------------------------------------------
        public void SendInputFileContent(string filename, int attributeId)
        {
            if (!File.Exists(filename))
            {
                _log.Warn($"Cannot send file '{filename}', due to it does not exists");
            }

            try
            {
                using FileStream fs = new(filename, FileMode.Open, FileAccess.Read, FileShare.Read);
                byte[] buffer = new byte[fs.Length];
                fs.Read(buffer, 0, buffer.Length);

                ZusiRemoteControlNode cmdNode = new((int)ZCommands.Input);
                cmdNode.AddChild(new ZusiRemoteControlAttributeBlob(attributeId, buffer));
                Transmit(_socket, cmdNode);

                _log.Debug($"Content of file '{filename}' successfully transmitted");
            }
            catch (Exception ex)
            {
#if DEBUG
                _log.Error(ex.ToString());
#else
                _log.Error(ex.Message);
#endif
            }
        }

        //---------------------------------------------------------------------
        public void SendKeyboardCommand(KeyboardCommand cmd)
        {
            TransmitCommand(_socket, ZCommands.Input, cmd);
        }

        //---------------------------------------------------------------------
        public void SendSifa(int attr, int param)
        {
            ZusiRemoteControlNode n = new(3);
            n.AddChild(new ZusiRemoteControlAttribute<byte>(attr, (byte)param));
            TransmitCommand(_socket, ZCommands.Input, n);
        }

        //---------------------------------------------------------------------
        public void SendTrainControl(int attr, int param)
        {
            ZusiRemoteControlNode n1 = new(2);
            n1.AddChild(new ZusiRemoteControlAttribute<byte>(attr, (byte)param));

            ZusiRemoteControlNode n2 = new(2);
            n2.AddChild(n1);

            TransmitCommand(_socket, ZCommands.Input, n2);
        }

        //---------------------------------------------------------------------
        public void SendTrainRadioStatus(TrainRadioStatus status)
        {
            ZusiRemoteControlNode n = new(3);
            n.AddChild(new ZusiRemoteControlAttribute<byte>(1, (byte)status));
            TransmitCommand(_socket, ZCommands.Input, n);
        }

        //---------------------------------------------------------------------
        public void SetNeededData(IEnumerable<ZFtdID> ids)
        {
            _neededFtds.Clear();
            if (ids != null && ids.Any())
            {
                _neededFtds.AddRange(ids);
            }
        }

        //---------------------------------------------------------------------
        public void SetNeededData(bool needed)
        {
            _needOperating = needed;
        }

        //---------------------------------------------------------------------
        public void SetNeededData(IEnumerable<ZProgID> ids)
        {
            _neededProgs.Clear();
            if (ids != null && ids.Any())
            {
                _neededProgs.AddRange(ids);
            }
        }

        //---------------------------------------------------------------------
        public void SetNeededData(IEnumerable<ZFtdID> ftdIds, IEnumerable<ZProgID> progIds, bool operatingNeeded)
        {
            SetNeededData(ftdIds);
            SetNeededData(progIds);
            SetNeededData(operatingNeeded);
        }

        //---------------------------------------------------------------------
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    _cancellationRequested = true;

                    Dispose(ref _beacon);

                    _mreWaitLoop?.Set();

                    //bool shouldWait = _socket != null; // 8.0.4
                    bool shouldWait = _running; // 8.0.4: auch in der Warteschleife ohne Socket warten
                    if ( (_socket) != null )  // **HLI
                    {
                        CloseSocketSafe(ref _socket);
                    }
                    
                    bool fertig = true; // 8.0.4
                    if (shouldWait)
                    {
                        //_mreTaskFinished.WaitOne(1100); // 8.0.4
                        fertig = _mreTaskFinished.WaitOne(1100); // 8.0.4
                    }

                    // 8.0.4: laeuft Run() noch (z.B. haengt in einem Verbindungsversuch), die Events nicht freigeben -
                    // Run() benutzt sie noch einmal und endet dann wegen _cancellationRequested; der GC raeumt sie spaeter ab.
                    if (fertig) // 8.0.4
                    { // 8.0.4
                    _disposed = true; // 8.0.3
                    //Dispose(ref _mreTaskFinished); **HLI
                    _mreTaskFinished?.Dispose();
                    //Dispose(ref _mreWaitLoop); **HLI
                    _mreWaitLoop?.Dispose(); 
                    } // 8.0.4
                }
                catch (Exception ex)
                {
                    _log.Error(ex.ToString());
                }
            }
        }

        //---------------------------------------------------------------------
        private void Beacon_BeaconSignalReceived(object sender, BeaconSignalReceivedEventArgs e)
        {
            string[] ss = e.SignalData.Split('/');
            if (ss.Length == 2 && ss[0] == "ZusiSim" && int.TryParse(ss[1], out int port))
            {
                _log.Debug("beacon signal detected");
                e.RemoteEndPoint = new IPEndPoint(e.Source, port);
                e.IsValid = true;
            }
        }

        //---------------------------------------------------------------------
        private async void OnClientConnected(AckHello ackHello, AckNeededData ackNeededData)
        {
            // ClientConnected?.BeginInvoke(this, new ClientConnectedEventArgs(ackHello, ackNeededData), ClientConnected.EndInvoke, null);
            await Task.Run(() =>
            {
                ClientConnected?.Invoke(this, new(ackHello, ackNeededData));
            });
        }

        //---------------------------------------------------------------------
        private async void OnDataReceived(byte[] data)
        {
            // DataReceived?.BeginInvoke(this, new DataReceivedEventArgs(data), DataReceived.EndInvoke, null);
            await Task.Run(() =>
            {
                DataReceived?.Invoke(this, new(data));
            });
        }

        //---------------------------------------------------------------------
        private async void OnDisconnected()
        {
            // Disconnected?.BeginInvoke(this, EventArgs.Empty, Disconnected.EndInvoke, null);
            await Task.Run(() =>
            {
                Disconnected?.Invoke(this, EventArgs.Empty);
            });
        }

        //---------------------------------------------------------------------
        private void OnDump(byte[] data, int length)
        {
            Dump?.Invoke(this, new DumpEventArgs(data, length));
        }

        //---------------------------------------------------------------------
        private void OnFtdDataReceived(FtdData data)
        {
            FtdDataReceived?.Invoke(this, new FtdDataReceivedEventArgs(data));
        }

        //---------------------------------------------------------------------
        private void OnOperationReceived(Operation data)
        {
            OperationReceived?.Invoke(this, new OperationReceivedEventArgs(data));
        }

        //---------------------------------------------------------------------
        private void OnProgDataReceived(ProgData data)
        {
            ProgDataReceived?.Invoke(this, new ProgDataReceivedEventArgs(data));
        }

        #region i/o

        //---------------------------------------------------------------------
        private static void CloseSocketSafe(ref Socket sock)
        {
            try
            {
                sock?.Close();
            }
            catch { }
            finally
            {
                sock = null;
            }
        }

        //---------------------------------------------------------------------
        private Socket GetSocket()
        {
            CloseSocketSafe(ref _socket);
            _socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            return _socket;
        }

        //---------------------------------------------------------------------
        private void Connect(string host, int port)
        {
            IPHostEntry entry = Dns.GetHostEntry(string.IsNullOrEmpty(host) ? "localhost" : host);
            IEnumerable<IPAddress> ipv4s = entry.AddressList.Where(a => a.AddressFamily == AddressFamily.InterNetwork);
            if (ipv4s.Any())
            {
                _zusiEp = new(ipv4s.ElementAt(0), port);
            }
            else
            {
                throw new ArgumentException($"Could not resolve host name: {host}");
            }
        }

        //---------------------------------------------------------------------
        private async void TryDetectBeaconAsync()
        {
            if (_beacon != null)
            {
                if (!_beacon.IsListening)
                {
                    _log.Debug("detecting beacon");
                    bool ok = await _beacon.ReceiveAsync();
                    if (ok)
                    {
                        _remoteEp = _beacon.RemoteEndPoint;
                        _log.Debug($"remote endpoint: {_remoteEp}");
                    }
                }
            }
        }

        //---------------------------------------------------------------------
        private void Run()
        {
            _running = true; // 8.0.4
            byte[] readBuffer = new byte[1500];
            AckHello? ackHello = null;

            while (!_cancellationRequested)
            {
                bool handshakeCompleted = false;

                if (_autodetect && _remoteEp == null)
                {
                    TryDetectBeaconAsync();
                }

                try
                {
                    IPEndPoint ep = _remoteEp ?? _zusiEp;
                    if (ep != null)
                    {
                        using Socket socket = GetSocket();
                        socket.Connect(ep);

                        Transmit(socket, new ZusiRemoteHello(_clientName, _clientVersion));

                        using ZusiRemoteParser parser = new();
                        while (!_cancellationRequested)
                        {
                            try
                            {
                                int readed = socket.Receive(readBuffer, 0, readBuffer.Length, SocketFlags.None);
                                if (_cancellationRequested)
                                {
                                    break;
                                }
                                if (readed > 0)
                                {
                                    OnDump(readBuffer, readed);

                                    parser.Append(readBuffer, 0, readed);
                                    parser.BeginParse();

                                    bool dataProcessed = false;
                                    int dataLength;
                                    while ((dataLength = parser.TryParse()) > 0)
                                    {
                                        if (_cancellationRequested)
                                        {
                                            dataProcessed = false;
                                            break;
                                        }

                                        if (handshakeCompleted && _parsingMode.HasFlag(ParsingMode.External))
                                        {
                                            OnDataReceived(parser.GetRawData(dataLength));
                                        }

                                        if (!handshakeCompleted || _parsingMode.HasFlag(ParsingMode.Internal))
                                        {
                                            ZusiRemoteControlNode node = parser.Parse();
                                            if (node[0]?.UniqueID is ZusiRemoteID uid)
                                            {
                                                if (uid == ZusiRemoteID.AckHello)
                                                {
                                                    ackHello = new AckHello(node);
                                                    if (ackHello.Accepted)
                                                    {
                                                        ZusiRemoteControlNode neededDataNode = new((int)ZCommands.NeededData);
                                                        ZusiRemoteControlNode n;
                                                        if (_neededFtds.Count > 0)
                                                        {
                                                            n = new ZusiRemoteControlNode(10);
                                                            foreach (ZFtdID id in _neededFtds)
                                                            {
                                                                n.AddChild(new ZusiRemoteControlAttribute<ushort>(1, (ushort)id));
                                                            }
                                                            neededDataNode.AddChild(n);
                                                        }
                                                        if (_needOperating)
                                                        {
                                                            neededDataNode.AddChild(new ZusiRemoteControlNode(11));
                                                        }
                                                        if (_neededProgs.Count > 0)
                                                        {
                                                            n = new ZusiRemoteControlNode(12);
                                                            foreach (ZProgID id in _neededProgs)
                                                            {
                                                                n.AddChild(new ZusiRemoteControlAttribute<ushort>(1, (ushort)id));
                                                            }
                                                            neededDataNode.AddChild(n);
                                                        }
                                                        Transmit(socket, neededDataNode);
                                                    }
                                                    else
                                                    {
                                                        OnClientConnected(ackHello, null);
                                                        _cancellationRequested = true;
                                                    }
                                                }
                                                else if (uid == ZusiRemoteID.AckNeededData)
                                                {
                                                    handshakeCompleted = true;
                                                    OnClientConnected(ackHello, new AckNeededData(node));
                                                }
                                                else if (uid == ZusiRemoteID.FtdData)
                                                {
                                                    if (node[0].HasChildren)
                                                    {
                                                        OnFtdDataReceived(new FtdData(node));
                                                    }
#if false
                                                else
                                                {
                                                    _log.Warn($"empty node {{{uid}}}");
                                                }
#endif
                                                }
                                                else if (uid == ZusiRemoteID.Operation)
                                                {
                                                    OnOperationReceived(new Operation(node));
                                                }
                                                else if (uid == ZusiRemoteID.ProgData)
                                                {
                                                    OnProgDataReceived(new ProgData(node));
                                                }
                                            }
                                        }
                                        else
                                        {
                                            parser.Skip(dataLength);
                                        }

                                        dataProcessed = true;
                                    }

                                    parser.EndParse(dataProcessed);
                                }
                                else
                                {
                                    // connection closed by peer
                                    OnDisconnected();
                                    break;
                                }
                            }
                            catch (SocketException ex)
                            {
                                if (LogSocketExceptions)
                                {
                                    _log.Warn(ex.ToString());
                                }
                                OnDisconnected();
                                _cancellationRequested = true;
                            }
                            catch (Exception ex)
                            {
                                _log.Error(ex.ToString());
                                OnDisconnected();
                                _cancellationRequested = true;
                            }
                        }
                    }
                    else
                    {
                        _log.Debug("no remote endpoint available");
                    }
                }
                catch (SocketException ex)
                {
                    if (LogSocketExceptions)
                    {
                        _log.Error(ex.ToString());
                    }
                    _cancellationRequested = WaitLoopTime == 0;
                }
                catch (Exception ex)
                {
                    _log.Error(ex.ToString());
                    _cancellationRequested = true;
                }

                if (_cancellationRequested || WaitLoopTime == 0)
                {
                  OnDisconnected();
                }
                else
                {
                  try
                  {

                    //_mreWaitLoop.Reset(); // 8.0.3: nur Dispose() setzt das Event - ein Reset koennte dieses Signal verschlucken
                    //_mreWaitLoop.WaitOne(WaitLoopTime); // 8.0.3
                    if (!_cancellationRequested) // 8.0.3: Dispose() kann waehrend des Verbindungsversuchs gekommen sein
                      _mreWaitLoop.WaitOne(WaitLoopTime); // 8.0.3
                  }
                  catch (ObjectDisposedException) // 8.0.3: Client wurde inzwischen entsorgt
                  { // 8.0.3
                    _cancellationRequested = true; // 8.0.3
                  } // 8.0.3
                  catch (Exception ex)
                  {
                    _log.Error(ex.ToString());
                    _cancellationRequested = true;
                  }
                }
            }
            try
            {

              _running = false; // 8.0.4
              //_mreTaskFinished.Set(); // 8.0.3
              if (!_disposed) // 8.0.3
                _mreTaskFinished.Set(); // 8.0.3
            }
            catch (ObjectDisposedException) // 8.0.3: Dispose() hat nicht laenger gewartet
            { // 8.0.3
            } // 8.0.3
            catch (Exception ex)
            {
              _log.Error(ex.ToString());
            }
          }

        //---------------------------------------------------------------------
        private void Transmit(Socket socket, ZusiRemoteControlNode data)
        {
            lock (_lockTransmit)
            {
                ZusiRemoteControlNode root = new(data.ID == (int)ZCommands.Hello ? 1 : (int)ZusiRemoteClientType.Fahrpult);
                root.AddChild(data);

                using MemoryStream ms = new();
                using BinaryWriter bw = new(ms);
                root.Write(bw);
                try
                {
                    socket?.Send(ms.GetBuffer(), (int)ms.Position, SocketFlags.None);
                }
                catch (Exception ex)
                {
                    _log.Error(ex.ToString());
                }
            }
        }

        //---------------------------------------------------------------------
        private void TransmitCommand(Socket socket, ZCommands cmd, params ZusiRemoteControlNode[] args)
        {
            ZusiRemoteControlNode cmdNode = new((int)cmd);
            foreach (ZusiRemoteControlNode n in args)
            {
                if (n != null)
                {
                    cmdNode.AddChild(n);
                }
            }
            Transmit(socket, cmdNode);
        }

        #endregion
    }
}

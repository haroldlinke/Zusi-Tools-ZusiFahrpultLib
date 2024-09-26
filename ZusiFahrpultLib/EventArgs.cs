using ZusiFahrpultLib.ZusiRemote;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ZusiFahrpultLib
{
    #region EventArg derived classes

    public class ClientConnectedEventArgs : EventArgs
    {
        public bool ClientAccepted { get; private set; }
        public bool NeededDataAccepted { get; private set; }
        public DateTime? TimeTableDate { get; private set; }
        public string ZusiVersion { get; private set; }
        public string ZusiConnectionInfo { get; private set; }

        internal ClientConnectedEventArgs(AckHello ackHello, AckNeededData ackNeededData)
            : this(ackHello.Accepted, ackHello.ZusiVersion, ackHello.ConnectionInfo, ackHello.TimeTableDate, ackNeededData?.Accepted)
        { }

        internal ClientConnectedEventArgs(bool clientAccepted, string zusiVersion, string zusiConnectionInfo, DateTime? timetableDate, bool? neededDataAccepted)
        {
            ClientAccepted = clientAccepted;
            NeededDataAccepted = neededDataAccepted == true;
            TimeTableDate = timetableDate;
            ZusiVersion = zusiVersion;
            ZusiConnectionInfo = zusiConnectionInfo;
        }
    }

    public delegate void ClientConnectedEventHandler(object sender, ClientConnectedEventArgs e);

    public class DataReceivedEventArgs : EventArgs
    {
        public byte[] Data { get; private set; }

        public DataReceivedEventArgs(byte[] data)
        {
            Data = data;
        }
    }

    public delegate void DataReceivedEventHandler(object sender, DataReceivedEventArgs e);

    public class FtdDataReceivedEventArgs : EventArgs
    {
        private readonly FtdIdValuePair[] _values;

        public IEnumerable<FtdIdValuePair> Values => _values;

        public FtdIdValuePair this[int index] => _values != null && index >= 0 && index < _values.Length ? _values[index] : null;

        internal FtdDataReceivedEventArgs(FtdData data)
        {
            _values = data.Values.ToArray();
        }
    }

    public delegate void FtdDataReceivedEventHandler(object sender, FtdDataReceivedEventArgs e);

    public class OperationReceivedEventArgs : EventArgs
    {
        public Operation Operation { get; private set; }

        internal OperationReceivedEventArgs(Operation operation)
        {
            Operation = operation;
        }
    }

    public delegate void OperationReceivedEventHandler(object sender, OperationReceivedEventArgs e);

    public class ProgDataReceivedEventArgs : EventArgs
    {
        private readonly ProgIdValuePair[] _values;

        public IEnumerable<ProgIdValuePair> Values => _values;

        public ProgIdValuePair this[int index] => _values != null && index >= 0 && index < _values.Length ? _values[index] : null;

        internal ProgDataReceivedEventArgs(ProgData data)
        {
            _values = data.Values.ToArray();
        }
    }

    public delegate void ProgDataReceivedEventHandler(object sender, ProgDataReceivedEventArgs e);

    public class DumpEventArgs : EventArgs
    {
        private readonly byte[] _data;

        public byte[] Data => _data;

        public DumpEventArgs(byte[] data, int length)
        {
            _data = new byte[length];
            Array.Copy(data, _data, length);
        }
    }

    public delegate void DumpEventHandler(object sender, DumpEventArgs e);

    #endregion
}
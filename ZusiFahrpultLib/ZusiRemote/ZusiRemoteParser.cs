using log4net;
using Sovoma;
using System;
using System.IO;
using System.Text;
using ZusiFahrpultLib.Miscellaneous;

namespace ZusiFahrpultLib.ZusiRemote
{
    public sealed class ZusiRemoteParser : Disposable
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(ZusiRemoteParser));

        private readonly MemoryStream _dataStream = new();
        private long _dataSizeTotal;

        //---------------------------------------------------------------------
        public static ZusiRemoteParser Load(string filename)
        {
            if (File.Exists(filename))
            {
                return new ZusiRemoteParser(filename);
            }

            throw new FileNotFoundException($"File {filename} does not exists.");
        }

        //---------------------------------------------------------------------
        public ZusiRemoteParser()
        { }

        //---------------------------------------------------------------------
        public void Append(byte[] source, int start, int count)
        {
            _dataStream.Write(source, start, count);
            _dataSizeTotal = _dataStream.Position;
        }

        //---------------------------------------------------------------------
        public void BeginParse()
        {
            _dataStream.Rewind();
        }

        //---------------------------------------------------------------------
        public void EndParse(bool dataProcessed)
        {
            if (dataProcessed)
            {
                int n = (int)(_dataSizeTotal - _dataStream.Position);
                if (n > 0)
                {
                    // there are some unprocessed data at the end of the stream
                    // move them to the beginning of the data stream
                    byte[] tmp = new byte[n];
                    _dataStream.Read(tmp, 0, n);
                    _dataStream.Reset();
                    _dataStream.Write(tmp, 0, n);
                }
                else
                {
                    // all data processed, clear the data stream
                    _dataStream.Reset();
                }
            }
            else
            {
                // in case data can never be parsed (e.g. erroneous code)
                if (_dataStream.Capacity >= 1024 * 1024)
                {
                    _log.WarnFormat("input stream capacity has reached the paint threshold of 1 MB");
                    _dataStream.Reset();
                }
                else
                {
                    // prepare data stream for reading new data
                    _dataStream.Seek(_dataSizeTotal, SeekOrigin.Begin);
                }
            }
        }

        //---------------------------------------------------------------------
        public byte[] GetRawData(int length)
        {
            byte[] result = new byte[length];
            Array.Copy(_dataStream.GetBuffer(), _dataStream.Position, result, 0, length);
            return result;
        }

        //---------------------------------------------------------------------
        public ZusiRemoteControlNode Parse()
        {
            using BinaryReader br = new(_dataStream, Utils.Encoding1252, true);
            return new ZusiRemoteControlNode(br);
        }

        //---------------------------------------------------------------------
        public void Skip(int length)
        {
            _dataStream.Seek(length, SeekOrigin.Current);
        }

        //---------------------------------------------------------------------
        public int TryParse()
        {
            // current position may NOT BE CHANGED
            long pos = _dataStream.Position;
            try
            {
                using BinaryReader br = new(_dataStream, Encoding.UTF8, true);
                if (TryParse(br, 0))
                {
                    return (int)(_dataStream.Position - pos);
                }
            }
            finally
            {
                _dataStream.Position = pos;
            }

            return 0;
        }

        //---------------------------------------------------------------------
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _dataStream.Dispose();
            }
        }

        //---------------------------------------------------------------------
        public bool TryParse(BinaryReader br, uint level)
        {
            bool startsWithNode = false;

            if (!br.TryReadInt32(out int len))
            {
                return false;
            }

            while (len >= 0)
            {
                if (len == 0) // node
                {
                    if (level == 0 && !startsWithNode)
                    {
                        startsWithNode = true;
                    }
                    // id
                    if (!br.TryReadInt16(out short id) || id < 0)
                    {
                        return false;
                    }
                    // parse sub node
                    if (!TryParse(br, level + 1))
                    {
                        return false;
                    }
                }
                else // attribute
                {
                    if (level == 0 && !startsWithNode)
                    {
                        return false;
                    }

                    if (br.BaseStream.Remain() < len)
                    {
                        return false;
                    }
                    br.BaseStream.Seek(len, SeekOrigin.Current);
                }

                if (level == 0)
                {
                    break;
                }

                if (!br.TryReadInt32(out len))
                {
                    return false;
                }
            }

            return true;
        }

        //---------------------------------------------------------------------
        private ZusiRemoteParser(string filename)
        {
            using FileStream fs = new(filename, FileMode.Open, FileAccess.Read, FileShare.Read);
            fs.CopyTo(_dataStream);
            _dataSizeTotal = _dataStream.Position;
            _dataStream.Rewind();
        }
    }
}

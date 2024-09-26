using log4net;
using System;
using System.IO;
using System.Text;
using ZusiFahrpultLib.Miscellaneous;

namespace ZusiFahrpultLib.ZusiRemote
{
    [Serializable]
    public sealed class ZusiRemoteControlCommonAttribute : ZusiRemoteControlAttribute<byte[]>
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(ZusiRemoteControlCommonAttribute));

        private readonly int _size;

        public int DataSize => _size;

        //---------------------------------------------------------------------
        public ZusiRemoteControlCommonAttribute(int id, BinaryReader br, int len)
            : base(id)
        {
            _size = len;
            Value = new byte[len];
            br.Read(Value, 0, len);
        }

        //---------------------------------------------------------------------
        public string GetUtf8String()
        {
            if (Value == null || Value.Length == 0)
            {
                return string.Empty;
            }

            int index = 0;
            int count = Value.Length;
            // EF BB BF
            if (Value.Length >= 3 && Value[0] == 239 && Value[1] == 187 && Value[2] == 191)
            {
                index += 3;
                count -= 3;
            }
            return Encoding.UTF8.GetString(Value, index, count);
        }

        //---------------------------------------------------------------------
        public T GetValue<T>()
        {
            try
            {
                if (typeof(T) == typeof(bool))
                {
                    return _size > 0 ? (T)(object)(Value[0] == 1) : default;
                }
                if (typeof(T) == typeof(bool?))
                {
                    return Value[0] switch
                    {
                        1 => (T)(object)false,
                        2 => (T)(object)true,
                        _ => default,
                    };
                }
                if (typeof(T) == typeof(sbyte))
                {
                    return _size > 0 ? (T)(object)Value[0] : default;
                }
                if (typeof(T) == typeof(byte))
                {
                    return _size > 0 ? (T)(object)Value[0] : default;
                }
                if (typeof(T) == typeof(short))
                {
                    return (T)(object)BitConverter.ToInt16(Value, 0);
                }
                if (typeof(T) == typeof(ushort))
                {
                    return (T)(object)BitConverter.ToUInt16(Value, 0);
                }
                if (typeof(T) == typeof(int))
                {
                    return (T)(object)BitConverter.ToUInt32(Value, 0);
                }
                if (typeof(T) == typeof(uint))
                {
                    return (T)(object)BitConverter.ToUInt32(Value, 0);
                }
                if (typeof(T) == typeof(long))
                {
                    return (T)(object)BitConverter.ToInt64(Value, 0);
                }
                if (typeof(T) == typeof(float))
                {
                    return (T)(object)BitConverter.ToSingle(Value, 0);
                }
                if (typeof(T) == typeof(double))
                {
                    return (T)(object)BitConverter.ToDouble(Value, 0);
                }
                if (typeof(T) == typeof(string))
                {
                    return (T)(object)(Value == null || Value.Length == 0 ? string.Empty : Utils.Encoding1252.GetString(Value));
                }
            }
            catch (Exception ex)
            {
                _log.ErrorFormat("error while reading a value of type {0}", typeof(T));
                _log.Error(ex.ToString());
            }

            return default;
        }

        //---------------------------------------------------------------------
        protected override int GetValueSize() => _size;

        //---------------------------------------------------------------------
        protected override void WriteValue(BinaryWriter bw)
        {
            bw.Write(Value);
        }
    }
}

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

        private static readonly System.Collections.Generic.HashSet<string> _wrongSizeLogged = new();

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
                    return (T)(object)(short)ReadInteger(typeof(T));
                }
                if (typeof(T) == typeof(ushort))
                {
                    return (T)(object)(ushort)ReadInteger(typeof(T));
                }
                if (typeof(T) == typeof(int))
                {
                    return (T)(object)(int)ReadInteger(typeof(T));
                }
                if (typeof(T) == typeof(uint))
                {
                    return (T)(object)(uint)ReadInteger(typeof(T));
                }
                if (typeof(T) == typeof(long))
                {
                    return (T)(object)ReadInteger(typeof(T));
                }
                if (typeof(T) == typeof(float))
                {
                    return _size >= 4 ? (T)(object)BitConverter.ToSingle(Value, 0) : WrongSize<T>(4);
                }
                if (typeof(T) == typeof(double))
                {
                    return _size >= 8 ? (T)(object)BitConverter.ToDouble(Value, 0) : WrongSize<T>(8);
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
        // Ganzzahl gemaess der tatsaechlich empfangenen Laenge lesen
        // (Byte, Word/SmallInt, Cardinal/Integer, Int64). Zusi schickt manche Werte
        // mit anderer Laenge als in der Doku angegeben; frueher fuehrte das zu einer
        // ArgumentException in BitConverter.
        private long ReadInteger(Type requested)
        {
            int expected = requested == typeof(short) || requested == typeof(ushort) ? 2
                         : requested == typeof(long) ? 8 : 4;
            if (_size != expected)
            {
                LogWrongSize(requested, expected);
            }
            bool signed = requested == typeof(short) || requested == typeof(int) || requested == typeof(long);
            return _size switch
            {
                0 => 0,
                1 => signed ? (sbyte)Value[0] : Value[0],
                2 or 3 => signed ? BitConverter.ToInt16(Value, 0) : BitConverter.ToUInt16(Value, 0),
                >= 4 and < 8 => signed ? BitConverter.ToInt32(Value, 0) : BitConverter.ToUInt32(Value, 0),
                _ => BitConverter.ToInt64(Value, 0),
            };
        }

        //---------------------------------------------------------------------
        private T WrongSize<T>(int expected)
        {
            LogWrongSize(typeof(T), expected);
            return default;
        }

        //---------------------------------------------------------------------
        private void LogWrongSize(Type requested, int expected)
        {
            string key = $"{UniqueID}|{requested.Name}|{_size}";
            lock (_wrongSizeLogged)
            {
                if (!_wrongSizeLogged.Add(key))
                {
                    return; // nur einmal pro Attribut loggen
                }
            }
            _log.WarnFormat("attribute {0}: expected {1} byte(s) for {2}, received {3}",
                UniqueID, expected, requested.Name, _size);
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

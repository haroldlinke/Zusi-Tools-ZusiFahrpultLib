using Sovoma;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ZusiFahrpultLib.ZusiRemote
{
    public class ZusiRemoteID : IEquatable<ZusiRemoteID>
    {
        public static readonly ZusiRemoteID AckHello = new(1, 2);
        public static readonly ZusiRemoteID AckNeededData = new(2, 4);
        public static readonly ZusiRemoteID FtdData = new(2, 10);
        public static readonly ZusiRemoteID Operation = new(2, 11);
        public static readonly ZusiRemoteID ProgData = new(2, 12);

        private readonly int[] _idPath = new int[16];
        private int _position;
        private int? _hash;

        //---------------------------------------------------------------------
        public static ZusiRemoteID FromString(string uid)
        {
            List<int> ids = new();
            string[] ss = uid.Split('.');
            if (ss != null && ss.Length > 0)
            {
                foreach (string s in ss)
                {
                    if (!int.TryParse(s, out int i))
                    {
                        throw new ArgumentException($"invalid value '{uid}'");
                    }
                    ids.Add(i);
                }
            }
            return new(ids.ToArray());
        }

        //---------------------------------------------------------------------
        public ZusiRemoteID(params int[] ids)
        {
            if (ids != null && ids.Length > 0)
            {
                int p = Math.Min(_idPath.Length, ids.Length);
                Array.Reverse(ids);
                Array.Copy(ids, 0, _idPath, 0, p);
                _position = p;
            }
        }

        //---------------------------------------------------------------------
        public void Append(int id)
        {
            if (_position == _idPath.Length)
            {
                throw new OverflowException("id path too long");
            }
            _idPath[_position++] = id;
            _hash = null;
        }

        //---------------------------------------------------------------------
        public void Append(IZusiRemoteControlItem i)
        {
            Append(i.ID);
        }

        //---------------------------------------------------------------------
        public bool Equals(ZusiRemoteID other)
        {
            return !(other is null) && (ReferenceEquals(this, other) || GetHashCode() == other.GetHashCode());
        }

        //---------------------------------------------------------------------
        public override bool Equals(object obj)
        {
            return !(obj is null) && (ReferenceEquals(this, obj) || GetHashCode() == obj.GetHashCode());
        }

        //---------------------------------------------------------------------
        public override int GetHashCode()
        {
            if (_hash == null)
            {
                byte[] a = new byte[_position * sizeof(int)];
                Buffer.BlockCopy(_idPath.ToArray(), 0, a, 0, a.Length);
                _hash = CRC.Crc32(a);
            }
            return _hash.Value;
        }

        //---------------------------------------------------------------------
        public override string ToString()
        {
            StringBuilder sb = new();
            bool needsDot = false;
            for (int i = _position - 1; i >= 0; i--)
            {
                if (needsDot)
                {
                    sb.Append('.');
                }
                sb.AppendFormat("{0:X}", _idPath[i]);
                needsDot = true;
            }
            return sb.ToString();
        }

        //---------------------------------------------------------------------
        public static bool operator ==(ZusiRemoteID obj1, ZusiRemoteID obj2)
        {
            return obj1 is null ? obj2 is null : obj1.Equals(obj2);
        }

        //---------------------------------------------------------------------
        public static bool operator !=(ZusiRemoteID obj1, ZusiRemoteID obj2)
        {
            return !(obj1 == obj2);
        }
    }
}

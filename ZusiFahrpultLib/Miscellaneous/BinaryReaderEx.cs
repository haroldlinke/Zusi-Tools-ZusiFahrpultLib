using Sovoma;
using System.IO;
using System.Text;

namespace ZusiFahrpultLib.Miscellaneous
{
    public static class BinaryReaderEx
    {
        //---------------------------------------------------------------------
        public static bool Dump(this BinaryReader br, StreamWriter writer, int indent, int level)
        {
            short id;

            if (!br.TryReadInt32(out int len))
            {
                return false;
            }
            len.Dump(writer, indent);

            while (len >= 0)
            {
                // nodes
                if (len == 0)
                {
                    // id
                    if (!br.TryReadInt16(out id))
                        return false;
                    id.Dump(writer, indent);

                    // node
                    if (!br.Dump(writer, indent + 1, level + 1))
                        return false;
                }
                // attributes
                else
                {
                    // id
                    if (!br.TryReadInt16(out id))
                    {
                        return false;
                    }
                    id.Dump(writer, indent);

                    // value
                    byte[]? bb = new byte[len - 2];
                    if (br.BaseStream.Remain() < (len - 2))
                        return false;
                    br.Read(bb, 0, len - 2);
                    bb.Dump(writer, indent);
                }

                // next length
                if (level > 0)
                {
                    if (!br.TryReadInt32(out len))
                    {
                        return false;
                    }
                    if (len < 0)
                    {
                        indent--;
                    }
                    len.Dump(writer, indent);
                }
                else
                    break;
            }

            return true;
        }

        //---------------------------------------------------------------------
        public static string ReadString(this BinaryReader r, int len) => ReadString(r, len, Encoding.UTF8);

        //---------------------------------------------------------------------
        public static string ReadString(this BinaryReader r, int len, Encoding encoding)
        {
            string? s = null;
            if (len > 0)
            {
                byte[]? bb = r.ReadBytes(len);
                s = bb.Length > 3 && bb[0] == 0xef && bb[1] == 0xbb && bb[2] == 0xbf
                    ? encoding.GetString(bb, 3, bb.Length - 3)
                    : encoding.GetString(bb);
            }
            return s;
        }

        //---------------------------------------------------------------------
        public static void Skip(this BinaryReader r, int len)
        {
            r.BaseStream.Seek(len, SeekOrigin.Current);
        }

        //---------------------------------------------------------------------
        public static bool TryReadBuffer(this BinaryReader r, byte[] buffer, int index, int count)
        {
            if (r.BaseStream.Remain() >= count)
            {
                if (buffer == null)
                {
                    buffer = new byte[count];
                }
                r.Read(buffer, index, count);
                return true;
            }

            return false;
        }

        //---------------------------------------------------------------------
        public static bool TryReadInt16(this BinaryReader r, out short value)
        {
            if (r.BaseStream.Remain() >= sizeof(short))
            {
                value = r.ReadInt16();
                return true;
            }

            value = 0;
            return false;
        }

        //---------------------------------------------------------------------
        public static bool TryReadInt32(this BinaryReader r, out int value)
        {
            if (r.BaseStream.Remain() >= sizeof(int))
            {
                value = r.ReadInt32();
                return true;
            }

            value = 0;
            return false;
        }
    }
}

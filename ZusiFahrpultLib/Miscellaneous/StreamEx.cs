using System.IO;
using System.Text;

namespace ZusiFahrpultLib.Miscellaneous
{
    public static class StreamEx
    {
        //---------------------------------------------------------------------
        public static void WriteTo(this Stream s, Stream destination)
        {
            if (s is MemoryStream ms)
            {
                ms.WriteTo(destination);
            }
            else if (s.Length > 0)
            {
                s.CopyTo(destination);
            }
        }

        //---------------------------------------------------------------------
        public static void Dump(this Stream s, StreamWriter writer, string caption)
        {
            StringBuilder sb = new();
            if (!string.IsNullOrEmpty(caption))
            {
                sb.Append('-', 4);
                sb.Append(' ');
                sb.Append(caption);
                if ((43 - sb.Length) > 0)
                {
                    sb.Append(' ');
                    sb.Append('-', 40 - sb.Length - 1);
                }
            }
            else
            {
                sb.Append('-', 40);
            }
            writer.WriteLine(sb.ToString());

            //long p = s.Rewind();
            while (s.Position < s.Length)
            {
                using BinaryReader br = new(s, Encoding.UTF8, true);
                if (!br.Dump(writer, 0, 0))
                {
                    writer.WriteLine("cancelled due to protocol error");
                    break;
                }
            }
            //s.Seek(p, SeekOrigin.Begin);
        }
    }
}

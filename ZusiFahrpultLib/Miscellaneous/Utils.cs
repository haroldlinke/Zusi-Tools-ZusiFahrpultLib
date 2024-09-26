using System;
using System.IO;
using System.Text;

namespace ZusiFahrpultLib.Miscellaneous
{
    public static class Utils
    {
        private static readonly Encoding _encoding1252;
        public static Encoding Encoding1252 => _encoding1252;

        static Utils()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            _encoding1252 = Encoding.GetEncoding(1252);
        }

        //---------------------------------------------------------------------
        public static void Dump(this byte[] b, StreamWriter writer, int indent)
        {
            StringBuilder sb = new();
            if (indent > 0)
            {
                sb.Append(' ', indent * 3);
            }
            int i = 0;
            foreach (byte bb in b)
            {
                if (i > 0)
                    sb.Append(' ');
                sb.AppendFormat("{0:X2}", bb);
                i++;
            }
            sb.AppendLine();
            writer.Write(sb.ToString());
        }

        //---------------------------------------------------------------------
        public static void Dump(this short s, StreamWriter writer, int indent)
        {
            Dump(BitConverter.GetBytes(s), writer, indent);
        }

        //---------------------------------------------------------------------
        public static void Dump(this int i, StreamWriter writer, int indent)
        {
            Dump(BitConverter.GetBytes(i), writer, indent);
        }
    }
}

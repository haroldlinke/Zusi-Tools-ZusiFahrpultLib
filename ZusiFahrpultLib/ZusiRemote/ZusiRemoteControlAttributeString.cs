using System;
using System.IO;
using System.Text;
using ZusiFahrpultLib.Miscellaneous;

namespace ZusiFahrpultLib.ZusiRemote
{
    [Serializable]
    public sealed class ZusiRemoteControlAttributeString : ZusiRemoteControlAttribute<string>
    {
        private bool _isCP1252;

        //---------------------------------------------------------------------
        public bool IsCP1252
        {
            get => _isCP1252;
            set => _isCP1252 = value;
        }

        //---------------------------------------------------------------------
        public ZusiRemoteControlAttributeString(int id)
            : base(id)
        { }

        //---------------------------------------------------------------------
        public ZusiRemoteControlAttributeString(int id, string value)
            : base(id, value)
        { }

        //---------------------------------------------------------------------
        protected override int GetValueSize() => string.IsNullOrEmpty(Value) ? 0 : Value.Length;

        //---------------------------------------------------------------------
        protected override void WriteValue(BinaryWriter bw)
        {
            if (_isCP1252)
            {
                bw.Write(Utils.Encoding1252.GetBytes(Value));
            }
            else
            {
                bw.Write(Encoding.Convert(Encoding.UTF8, Utils.Encoding1252, Encoding.UTF8.GetBytes(Value)));
            }
        }
    }
}

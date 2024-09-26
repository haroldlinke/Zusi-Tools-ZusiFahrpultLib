using System;
using System.IO;

namespace ZusiFahrpultLib.ZusiRemote
{
    [Serializable]
    public sealed class ZusiRemoteControlAttributeBlob : ZusiRemoteControlAttribute<byte[]>
    {
        //---------------------------------------------------------------------
        public ZusiRemoteControlAttributeBlob(int id)
            : base(id)
        { }

        //---------------------------------------------------------------------
        public ZusiRemoteControlAttributeBlob(int id, byte[] value)
            : base(id, value)
        { }

        //---------------------------------------------------------------------
        protected override int GetValueSize() => Value != null ? Value.Length : 0;

        //---------------------------------------------------------------------
        protected override void WriteValue(BinaryWriter bw)
        {
            if (Value != null)
            {
                bw.Write(Value);
            }
        }
    }
}

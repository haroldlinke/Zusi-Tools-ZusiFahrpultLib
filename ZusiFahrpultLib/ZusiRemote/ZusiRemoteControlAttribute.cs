using System;
using System.Collections.Generic;
using System.IO;

namespace ZusiFahrpultLib.ZusiRemote
{
    public interface IZusiRemoteControlAttribute
    { }

    [Serializable]
    public class ZusiRemoteControlAttribute<T> : ZusiRemoteControlItem, IZusiRemoteControlAttribute
    {
        public T Value { get; set; }

        //---------------------------------------------------------------------
        public ZusiRemoteControlAttribute(int id)
            : base(id)
        { }

        //---------------------------------------------------------------------
        public ZusiRemoteControlAttribute(int id, T value)
            : base(id)
        {
            Value = value;
        }

        //---------------------------------------------------------------------
        public override void Write(BinaryWriter bw)
        {
            bw.Write(GetValueSize() + 2);
            bw.Write((short)_id);
            WriteValue(bw);
        }

        private static readonly Dictionary<Type, Func<int>> _typeSizes = new()
        {
            { typeof(sbyte), () => sizeof(sbyte) },
            { typeof(byte), () => sizeof(byte) },
            { typeof(short), () => sizeof(short) },
            { typeof(ushort), () => sizeof(ushort) },
            { typeof(int), () => sizeof(int) },
            { typeof(uint), () => sizeof(uint) },
            { typeof(long), () => sizeof(long) },
            { typeof(float), () => sizeof(float) },
            { typeof(double), () => sizeof(double) }
            //{ typeof(string), () => sizeof(byte) }
        };

        //---------------------------------------------------------------------
        protected virtual int GetValueSize()
        {
            return _typeSizes.TryGetValue(typeof(T), out Func<int> f) ? f() : 0;
        }

        //---------------------------------------------------------------------
        protected virtual void WriteValue(BinaryWriter bw)
        {
            if (typeof(T) == typeof(sbyte))
            {
                bw.Write((sbyte)(object)Value);
            }
            else if (typeof(T) == typeof(byte))
            {
                bw.Write((byte)(object)Value);
            }
            else if (typeof(T) == typeof(short))
            {
                bw.Write((short)(object)Value);
            }
            else if (typeof(T) == typeof(ushort))
            {
                bw.Write((ushort)(object)Value);
            }
            else if (typeof(T) == typeof(int))
            {
                bw.Write((int)(object)Value);
            }
            else if (typeof(T) == typeof(uint))
            {
                bw.Write((uint)(object)Value);
            }
            else if (typeof(T) == typeof(long))
            {
                bw.Write((long)(object)Value);
            }
            else if (typeof(T) == typeof(float))
            {
                bw.Write((float)(object)Value);
            }
            else if (typeof(T) == typeof(double))
            {
                bw.Write((double)(object)Value);
            }
        }
    }
}

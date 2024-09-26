using System;

namespace ZusiFahrpultLib
{
    public class IdValuePair<T> where T : Enum
    {
        protected T _id;

        public Type? ValueType { get; private set; }
        public object? Value { get; private set; }

        //---------------------------------------------------------------------
        public IdValuePair(T id, object value)
        {
            _id = id;
            ValueType = value?.GetType();
            Value = value;
        }

        //---------------------------------------------------------------------
        public V? GetValue<V>()
        {
            if (ValueType == typeof(V))
            {
                return (V?)Value;
            }
            else
            {
                if (typeof(V) == typeof(bool))
                {
                    return (V)(object)(Value is bool b ? b : (Value is float f && f != 0f));
                }
                else
                {
                    return (V?)Convert.ChangeType(Value, typeof(V));
                }
            }
        }
    }

    public class FtdIdValuePair : IdValuePair<ZFtdID>
    {
        public ZFtdID ID => _id;

        //---------------------------------------------------------------------
        public FtdIdValuePair(ZFtdID id, object value)
            : base(id, value)
        { }
    }

    public class ProgIdValuePair : IdValuePair<ZProgID>
    {
        public ZProgID ID => _id;

        //---------------------------------------------------------------------
        public ProgIdValuePair(ZProgID id, object value)
            : base(id, value)
        { }
    }
}

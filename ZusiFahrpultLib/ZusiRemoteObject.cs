using Sovoma;
using System;
using System.Collections.Generic;
using System.Reflection;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib
{
    [Serializable]
    public abstract class ZusiRemoteObject : ObservableObject, IUpdateable
    {
        protected readonly List<IZusiRemoteControlItem> _receivedData = new();

        //---------------------------------------------------------------------
        internal ZusiRemoteObject()
        { }

        //---------------------------------------------------------------------
        internal ZusiRemoteObject(IEnumerable<IZusiRemoteControlItem> items)
        {
            foreach (IZusiRemoteControlItem item in items)
            {
                _receivedData.AddRange(item.Children);
            }
        }

        //---------------------------------------------------------------------
        public abstract void Update(IUpdateable source);

        //---------------------------------------------------------------------
        protected static T? CreateFromSource<T>(ZusiRemoteControlNode n) where T : IUpdateable
        {
            T? t1 = (T?)Activator.CreateInstance(typeof(T));
            T? t2 = (T?)Activator.CreateInstance(typeof(T), BindingFlags.NonPublic | BindingFlags.Instance, null, new object[] { n }, null);
            t1.Update(t2);
            return t1;
        }
    }
}

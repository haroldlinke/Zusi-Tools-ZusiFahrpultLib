using System;
using System.Collections.Generic;
using System.IO;

namespace ZusiFahrpultLib.ZusiRemote
{
    /*
     * Knoten
     * Länge       | Id    |
     * 00 00 00 00 | 00 00 |
     * ...
     * FF FF FF FF
     * 
     * Attribut
     * Länge       | Id    | Daten
     * 00 00 00 01 | 00 01 | 00 01 02 03 ...
     */
    [Serializable]
    public class ZusiRemoteControlNode : ZusiRemoteControlItem
    {
        private const int BEGIN_NODE = 0;
        private const int END_NODE = -1;

        private readonly List<IZusiRemoteControlItem> _children = new();

        //---------------------------------------------------------------------
        public override IEnumerable<IZusiRemoteControlItem> Children => _children;

        public override bool HasChildren => _children.Count > 0;

        internal IZusiRemoteControlItem this[ZusiRemoteID id] => GetChild(id);

        internal IZusiRemoteControlItem this[int index] => _children.Count > 0 ? _children[index] : null;

        //---------------------------------------------------------------------
        public ZusiRemoteControlNode(int id)
            : base(id)
        { }

        //---------------------------------------------------------------------
        public ZusiRemoteControlNode(BinaryReader br)
            : base(GetID(br))
        {
            Read(this, br);
        }

        //---------------------------------------------------------------------
        public void AddChild(IZusiRemoteControlItem child)
        {
            if (child != null)
            {
                child.Parent = this;
                _children.Add(child);
            }
        }

        //---------------------------------------------------------------------
        internal IZusiRemoteControlItem GetChild(ZusiRemoteID uid)
        {
            foreach (IZusiRemoteControlItem i in _children)
            {
                if (i.UniqueID == uid)
                {
                    return i;
                }

                if (i is ZusiRemoteControlNode n)
                {
                    IZusiRemoteControlItem ii = n[uid];
                    if (!(ii is null))
                    {
                        return ii;
                    }
                }
            }

            return null;
        }

        //---------------------------------------------------------------------
        public override void Write(BinaryWriter bw)
        {
            bw.Write(BEGIN_NODE);
            bw.Write((short)_id);
            _children.ForEach(c => c.Write(bw));
            bw.Write(END_NODE);
        }

        //---------------------------------------------------------------------
        public T GetValue<T>(int index)
        {
            IZusiRemoteControlItem? i = index >= 0 && index < _children.Count ? _children[index] : null;
            return i is ZusiRemoteControlAttribute<T> a ? a.Value : default;
        }

        //---------------------------------------------------------------------
        public byte GetSimpleValue()
        {
            return _children.Count > 0 && _children[0] is ZusiRemoteControlCommonAttribute a ? a.GetValue<byte>() : (byte)0;
        }

        //---------------------------------------------------------------------
        public void SetValue<T>(int index, T value)
        {
            IZusiRemoteControlItem? i = index >= 0 && index < _children.Count ? _children[index] : null;
            if (i is ZusiRemoteControlAttribute<T> a)
            {
                a.Value = value;
            }
        }

        //---------------------------------------------------------------------
        private static int GetID(BinaryReader br)
        {
            int len = br.ReadInt32();
            System.Diagnostics.Debug.Assert(len == 0, "node expected (len == 0)");
            return br.ReadInt16();
        }

        //---------------------------------------------------------------------
        private void Read(ZusiRemoteControlNode parent, BinaryReader br)
        {
            int len = br.ReadInt32();
            while (len >= 0)
            {
                int id = br.ReadInt16();

                if (len == 0)
                {
                    ZusiRemoteControlNode node = new(id);
                    node.Read(this, br);
                    AddChild(node);
                }
                else
                {
                    AddChild(new ZusiRemoteControlCommonAttribute(id, br, len - 2));
                }

                if (parent == null)
                {
                    break;
                }

                len = br.ReadInt32();
            }
        }
    }
}

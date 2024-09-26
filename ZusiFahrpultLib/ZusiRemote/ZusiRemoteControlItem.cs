using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ZusiFahrpultLib.ZusiRemote
{
    /** -----------------------------------------------------------------------
     * Basisklasse
     */
    [Serializable]
    public abstract class ZusiRemoteControlItem : IZusiRemoteControlItem
    {
        private IZusiRemoteControlItem _parent;

        protected int _id;

        #region public properties

        public virtual IEnumerable<IZusiRemoteControlItem> Children => null;

        public virtual bool HasChildren => false;

        public int ID => _id;

        public ZusiRemoteID UniqueID => GetUniqueID();

        public IZusiRemoteControlItem Parent
        {
            get => _parent;
            set => _parent = value;
        }

        #endregion

        //---------------------------------------------------------------------
        public ZusiRemoteControlItem(int id)
        {
            _id = id;
        }

        //---------------------------------------------------------------------
        public void GetUniqueID(ZusiRemoteID uniqueID)
        {
            uniqueID.Append(this);
            _parent?.GetUniqueID(uniqueID);
        }

        //---------------------------------------------------------------------
        public abstract void Write(BinaryWriter bw);

        //---------------------------------------------------------------------
        private ZusiRemoteID GetUniqueID()
        {
            ZusiRemoteID result = new();
            GetUniqueID(result);
            return result;
        }
    }
}

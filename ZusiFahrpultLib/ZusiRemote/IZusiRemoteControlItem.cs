using System.Collections.Generic;
using System.IO;

namespace ZusiFahrpultLib.ZusiRemote
{
    public interface IZusiRemoteControlItem
    {
        IEnumerable<IZusiRemoteControlItem> Children { get; }
        bool HasChildren { get; }
        int ID { get; }
        IZusiRemoteControlItem Parent { get; set; }
        ZusiRemoteID UniqueID { get; }

        void GetUniqueID(ZusiRemoteID uniqueID);
        void Write(BinaryWriter bw);
    }
}

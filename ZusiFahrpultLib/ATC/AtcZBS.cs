using System.Collections.Generic;
using System.Linq;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public class AtcZBS : AtcObject
    {
        private static readonly ZusiRemoteID _uidZBSSettings = new(2, 10, 0x65, 8);
        private static readonly ZusiRemoteID _uidZBSRunningData = new(2, 10, 0x65, 9);

        public AtcZBS(string bauart, IEnumerable<ZusiRemoteControlNode> nodes)
            : base(bauart)
        {
            _settings = new AtcZBSSettings(from n in nodes
                                           where n[_uidZBSSettings] != null
                                           select n[_uidZBSSettings]);
            _runningData = new AtcZBSRunningData(from n in nodes
                                                 where n[_uidZBSRunningData] != null
                                                 select n[_uidZBSRunningData]);
            // nicht genutzt bei ZBS, aber nie null lassen (AtcObject.Update greift darauf zu)
            _zubSettings = new AtcZUBSettings();
            _zubRunningData = new AtcZUBRunningData();
        }
    }
}

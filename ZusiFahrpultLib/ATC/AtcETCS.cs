using System.Collections.Generic;
using System.Linq;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public class AtcETCS : AtcObject
    {
        private static readonly ZusiRemoteID _uidETCSSettings = new(2, 10, 0x65, 4);
        private static readonly ZusiRemoteID _uidETCSRunningData = new(2, 10, 0x65, 5);

        public AtcETCS(string bauart, IEnumerable<ZusiRemoteControlNode> nodes)
            : base(bauart)
        {
            _settings = new AtcETCSSettings(from n in nodes
                                            where n[_uidETCSSettings] != null
                                            select n[_uidETCSSettings]);
            _runningData = new AtcETCSRunningData(from n in nodes
                                                  where n[_uidETCSRunningData] != null
                                                  select n[_uidETCSRunningData]);
            // nicht genutzt bei ETCS, aber nie null lassen (AtcObject.Update greift darauf zu)
            _zubSettings = new AtcZUBSettings();
            _zubRunningData = new AtcZUBRunningData();
        }
    }
}

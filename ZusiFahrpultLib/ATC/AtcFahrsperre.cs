using System.Collections.Generic;
using System.Linq;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public class AtcFahrsperre : AtcObject
    {
        private static readonly ZusiRemoteID _uidFahrsperreSettings = new(2, 10, 0x65, 10);
        private static readonly ZusiRemoteID _uidFahrsperreRunningData = new(2, 10, 0x65, 11);

        public AtcFahrsperre()
            : base(new AtcFahrsperreSettings(), new AtcFahrsperreRunningData())
        { }

        internal AtcFahrsperre(string bauart, IEnumerable<ZusiRemoteControlNode> nodes)
            : base(bauart)
        {
            _settings = new AtcFahrsperreSettings(from n in nodes
                                                  where n[_uidFahrsperreSettings] != null
                                                  select n[_uidFahrsperreSettings]);
            _runningData = new AtcFahrsperreRunningData(from n in nodes
                                                        where n[_uidFahrsperreRunningData] != null
                                                        select n[_uidFahrsperreRunningData]);
        }
    }
}

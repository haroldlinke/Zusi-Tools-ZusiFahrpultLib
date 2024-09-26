using System.Collections.Generic;
using System.Linq;
using ZusiFahrpultLib.ATC;

namespace ZusiFahrpultLib.ZusiRemote
{
    public sealed class FtdData
    {
        private static readonly ZusiRemoteID _uidATC = new(2, 10, 0x65);
        private static readonly ZusiRemoteID _uidDoors = new(2, 10, 0x66);

        private readonly List<FtdIdValuePair> _values = new();

        //---------------------------------------------------------------------
        public IEnumerable<FtdIdValuePair> Values => _values;

        //---------------------------------------------------------------------
        public FtdData(ZusiRemoteControlNode node)
        {
            if (node[0] is ZusiRemoteControlNode sn)
            {
                // special nodes
                // ATC
                IEnumerable<ZusiRemoteControlNode> atcs = sn.Children
                    .Where((i) => i.UniqueID == _uidATC)
                    .Select((i) => i as ZusiRemoteControlNode);
                if (atcs != null && atcs.Any())
                {
                    _values.Add(new FtdIdValuePair(ZFtdID.StatusZugbeeinflussung, AtcObject.Factory(atcs)));
                }
                // doors
                IEnumerable<ZusiRemoteControlNode> doors = sn.Children
                    .Where((i) => i.UniqueID == _uidDoors)
                    .Select((i) => i as ZusiRemoteControlNode);
                if (doors != null && doors.Any())
                {
                    _values.Add(new FtdIdValuePair(ZFtdID.StatusTueren, new Tueren(doors)));
                }

                foreach (IZusiRemoteControlItem child in sn.Children)
                {
                    if (child is ZusiRemoteControlNode n)
                    {
                        switch ((ZFtdID)n.ID)
                        {
                            // nodes
                            case ZFtdID.StatusNotbremssystem:
                                _values.Add(new FtdIdValuePair((ZFtdID)child.ID, new Notbremssystem(n)));
                                break;
                            case ZFtdID.StatusSifa:
                                _values.Add(new FtdIdValuePair((ZFtdID)child.ID, new Sifa(n)));
                                break;
                            case ZFtdID.StatusZugbeeinflussung:
                            case ZFtdID.StatusTueren:
                                // special nodes, see above
                                break;
                            case ZFtdID.StatusFahrzeug:
                                _values.Add(new FtdIdValuePair((ZFtdID)child.ID, new Fahrzeug(n)));
                                break;
                            case ZFtdID.StatusZugverband:
                                _values.Add(new FtdIdValuePair((ZFtdID)child.ID, new Zugverband(n)));
                                break;
                            case ZFtdID.StatusWeichen:
                                _values.Add(new FtdIdValuePair((ZFtdID)child.ID, new Weichen(n)));
                                break;
                            case ZFtdID.StatusZugFahrdaten:
                                _values.Add(new FtdIdValuePair((ZFtdID)child.ID, new ZugFahrdaten(n)));
                                break;
                        }
                    }
                    else if (child is ZusiRemoteControlCommonAttribute a)
                    {
                        switch ((ZFtdID)a.ID)
                        {
                            // attributes
                            case ZFtdID.Stromabnehmer:
                            case ZFtdID.SteuerwagenStromabnehmer:
                                _values.Add(new FtdIdValuePair((ZFtdID)child.ID, new Stromabnehmer(a)));
                                break;
                            default:
                                _values.Add(new FtdIdValuePair((ZFtdID)child.ID, a.GetValue<float>()));
                                break;
                        }
                    }
                }
            }
        }
    }
}

using log4net;
using System;
using System.Collections.Generic;
using ZusiKlassenLib.Buchfahrplan;

namespace ZusiFahrpultLib.ZusiRemote
{
    public sealed class ProgData
    {
        private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly List<ProgIdValuePair> _values = new();

        //---------------------------------------------------------------------
        public IEnumerable<ProgIdValuePair> Values => _values;

        //---------------------------------------------------------------------
        public ProgData(ZusiRemoteControlNode node)
        {
            if (node[0] is ZusiRemoteControlNode sn)
            {
                foreach (IZusiRemoteControlItem child in sn.Children)
                {
                    if (child is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Zugdatei
                            case 2: // Zugnummer
                                _values.Add(new ProgIdValuePair((ZProgID)a.ID, a.GetValue<string>()));
                                break;
                            case 3: // Ladepause
                            case 4: // Buchfahrplan
                                ProcessBuchfahrplan(a);
                                break;
                            case 5: // Zug neu übernommen
                                _values.Add(new ProgIdValuePair((ZProgID)a.ID, a.GetValue<byte>() == 0));
                                break;
                        }
                    }
                }
            }
        }

        //---------------------------------------------------------------------
        private void ProcessBuchfahrplan(ZusiRemoteControlCommonAttribute attr)
        {
            try
            {
                BuchfahrplanDatei bfpd = new(null);
                string s = attr.GetUtf8String();
                bfpd.ParseXml(s);
                _values.Add(new ProgIdValuePair(ZProgID.Buchfahrplan, bfpd.Root));
            }
            catch (Exception ex)
            {
                Log.DebugFormat("ParseBuchfahrplan: {0}", ex.Message);
            }
        }
    }
}


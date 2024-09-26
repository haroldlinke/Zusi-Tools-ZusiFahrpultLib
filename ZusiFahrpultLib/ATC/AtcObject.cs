using log4net;
using Sovoma;
using System.Collections.Generic;
using System.Linq;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public class AtcObject : ObservableObject, IAtc, IUpdateable
    {
        private static readonly ZusiRemoteID _uidBauart = new(2, 10, 0x65, 1);
        private static readonly List<string> _atcNames = new()
        {
            // analogue ---------------------------------------------
            /*  0 */ "Indusi I54",
            /*  1 */ "Indusi I60",
            /*  2 */ "Indusi I60DR",
            /*  3 */ "Indusi I60M",
            /*  4 */ "Indusi I60R",
            /*  5 */ "Indusi I60R + ZUB122",
            /*  6 */ "Indusi I60R + ZUB262",
            // EDP --------------------------------------------------
            /*  7 */ "PZB90/I60R - V1.5",
            /*  8 */ "PZB90/I60R - V2.0",
            /*  9 */ "PZB90 I60/ER24 - V2.0",
            /* 10 */ "PZB90/I60R - V2.0 + ZUB112",
            /* 11 */ "PZB90/I60R - V2.0 + ZUB262",
            /* 12 */ "PZB90/I60R - V2.0 S-Bahn",
            /* 13 */ "PZB90/I60R - V2.0 CAN-Bus",
            /* 14 */ "EBICAB 500",
            /* 15 */ "PZ80",
            /* 16 */ "PZ80R",
            /* 17 */ "PZB60",
            // LZB --------------------------------------------------
            /* 18 */ "LZB80/I80",
            /* 19 */ "LZB80 CIR-ELKE PZB90 V2.0",
            /* 20 */ "LZB80 CIR-ELKE PZB90 V2.0 + ZUB262",
            /* 21 */ "LZB80 CIR-ELKE S-Bahn PZB90 V2.0",
            /* 22 */ "EBICAB 2000",
            /* 23 */ "LZB80E",
            // Fahrsperre -------------------------------------------
            /* 24 */ "Fahrsperre",
            // ZBS --------------------------------------------------
            /* 25 */ "ZBS",
            // ETCS -------------------------------------------------
            /* 26 */ "ETCS",
        };
        private static readonly ILog _log = LogManager.GetLogger(typeof(AtcObject));
        private static int _lastSeenBauartIndex = -1;

        protected static readonly ZusiRemoteID _uidSettings = new(2, 10, 0x65, 2);
        protected static readonly ZusiRemoteID _uidRunningData = new(2, 10, 0x65, 3);
        protected static readonly ZusiRemoteID _uidZUBSettings = new(2, 10, 0x65, 6);
        protected static readonly ZusiRemoteID _uidZUBRunningData = new(2, 10, 0x65, 7);

        private string _bauart;

        protected IUpdateable _settings;
        protected IUpdateable _runningData;
        protected IUpdateable _zubSettings;
        protected IUpdateable _zubRunningData;

        //---------------------------------------------------------------------
        public string Bauart
        {
            get => _bauart;
            private set
            {
                if (_bauart != value)
                {
                    _bauart = value;
                    RaisePropertyChanged(nameof(Bauart));
                }
            }
        }

        //---------------------------------------------------------------------
        public IUpdateable Settings => _settings;
        public IUpdateable RunningData => _runningData;
        public IUpdateable ZUBSettings => _zubSettings;
        public IUpdateable ZUBRunningData => _zubRunningData;

        //---------------------------------------------------------------------
        internal static AtcObject Factory(IEnumerable<ZusiRemoteControlNode> nodes)
        {
            AtcObject? result = null;
            int ix;

            string? bauart = null;

            foreach (ZusiRemoteControlNode n in nodes)
            {
                if (n[_uidBauart] is ZusiRemoteControlCommonAttribute a)
                {
                    bauart = a.GetValue<string>();
                    break;
                }
            }
            ix = string.IsNullOrEmpty(bauart) ? _lastSeenBauartIndex : _atcNames.IndexOf(bauart);
            if (ix >= 0)
            {
                _lastSeenBauartIndex = ix;

                result = ix switch
                {
                    24 => new AtcFahrsperre(bauart, nodes),
                    25 => new AtcZBS(bauart, nodes),
                    26 => new AtcETCS(bauart, nodes),
                    _ => new AtcObject(bauart, nodes),
                };
            }
            else
            {
                if (string.IsNullOrEmpty(bauart))
                {
                    _log.Warn("Unable to determine kind of atc, due to missing 'bauart'.");
                }
                else
                {
                    _log.WarnFormat("Unknown atc system: {0}", bauart);
                }
            }

            return result;
        }

        //---------------------------------------------------------------------
        public AtcObject()
            : this(new AtcSettings(), new AtcRunningData())
        { }

        //---------------------------------------------------------------------
        public AtcObject(IUpdateable settings, IUpdateable runningData)
        {
            _settings = settings;
            _runningData = runningData;
            _zubSettings = new AtcZUBSettings();
            _zubRunningData = new AtcZUBRunningData();
        }

        //---------------------------------------------------------------------
        protected AtcObject(string bauart)
        {
            _bauart = bauart;
        }

        //---------------------------------------------------------------------
        protected AtcObject(string bauart, IEnumerable<ZusiRemoteControlNode> nodes)
            : this(bauart)
        {
            var q = from n in nodes
                    where n[_uidSettings] != null
                    select n[_uidSettings];
            if (q != null && q.Any())
            {
                _settings = new AtcSettings(q);
            }

            q = from n in nodes
                where n[_uidRunningData] != null
                select n[_uidRunningData];
            if (q != null && q.Any())
            {
                _runningData = new AtcRunningData(q);
            }

            q = from n in nodes
                where n[_uidZUBSettings] != null
                select n[_uidZUBSettings];
            if (q != null && q.Any())
            {
                _zubSettings = new AtcZUBSettings(q);
            }

            q = from n in nodes
                where n[_uidZUBRunningData] != null
                select n[_uidZUBRunningData];
            if (q != null && q.Any())
            {
                _zubRunningData = new AtcZUBRunningData(q);
            }
        }

        //---------------------------------------------------------------------
        public virtual void Update(IUpdateable source)
        {
            if (source is AtcObject b)
            {
                if (!string.IsNullOrEmpty(b._bauart))
                {
                    Bauart = b._bauart;
                }
                _settings.Update(b.Settings);
                _runningData.Update(b.RunningData);
                _zubSettings.Update(b.ZUBSettings);
                _zubRunningData.Update(b.ZUBRunningData);
            }
        }
    }
}

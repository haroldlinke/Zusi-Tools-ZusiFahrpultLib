using System.Collections.Generic;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public class AtcFahrsperreSettings : ZusiRemoteObject
    {
        private bool? _stoerschalter;
        private bool? _hauptschalter;

        //---------------------------------------------------------------------
        public bool? Stoerschalter
        {
            get => _stoerschalter;
            private set
            {
                if (_stoerschalter != value)
                {
                    _stoerschalter = value;
                    RaisePropertyChanged(nameof(Stoerschalter));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool? Hauptschalter
        {
            get => _hauptschalter;
            private set
            {
                if (_hauptschalter != value)
                {
                    _hauptschalter = value;
                    RaisePropertyChanged(nameof(Hauptschalter));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcFahrsperreSettings()
        { }

        //---------------------------------------------------------------------
        internal AtcFahrsperreSettings(IEnumerable<IZusiRemoteControlItem> items)
            : base(items)
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcFahrsperreSettings z)
            {
                foreach (IZusiRemoteControlItem item in z._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Störschalter
                                Stoerschalter = a.GetValue<bool?>();
                                break;
                            case 2: // Hauptschalter
                                Hauptschalter = a.GetValue<bool?>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib
{
    public enum StatusSifaHupe
    {
        Aus,
        Warnung,
        Zwangsbremsung
    }

    public class Sifa : ZusiRemoteObject
    {
        private string _bauart;
        private bool _lmSifa;
        private StatusSifaHupe _hupe;
        private bool? _hauptschalter;
        private bool? _stoerschalter;
        private bool? _luftabsperrhahn;
        private float _weglaenge;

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
        public bool LMSifa
        {
            get => _lmSifa;
            private set
            {
                if (_lmSifa != value)
                {
                    _lmSifa = value;
                    RaisePropertyChanged(nameof(LMSifa));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusSifaHupe Hupe
        {
            get => _hupe;
            private set
            {
                if (_hupe != value)
                {
                    _hupe = value;
                    RaisePropertyChanged(nameof(Hupe));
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
        public bool? Luftabsperrhahn
        {
            get => _luftabsperrhahn;
            private set
            {
                if (_luftabsperrhahn != value)
                {
                    _luftabsperrhahn = value;
                    RaisePropertyChanged(nameof(Luftabsperrhahn));
                }
            }
        }

        //---------------------------------------------------------------------
        public float Weglaenge
        {
            get => _weglaenge;
            private set
            {
                if (_weglaenge != value)
                {
                    _weglaenge = value;
                    RaisePropertyChanged(nameof(Weglaenge));
                }
            }
        }

        //---------------------------------------------------------------------
        public Sifa()
        { }

        //---------------------------------------------------------------------
        internal Sifa(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is Sifa s)
            {
                foreach (IZusiRemoteControlItem item in s._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Bauart
                                Bauart = a.GetValue<string>();
                                break;
                            case 2: // Leuchtmelder 'Sifa'
                                LMSifa = a.GetValue<bool>();
                                break;
                            case 3: // Hupe
                                Hupe = (StatusSifaHupe)a.GetValue<byte>();
                                break;
                            case 4: // Hauptschalter
                                Hauptschalter = a.GetValue<bool?>();
                                break;
                            case 5: // Störschalter
                                Stoerschalter = a.GetValue<bool?>();
                                break;
                            case 6: // Luftabsperrhahn
                                Luftabsperrhahn = a.GetValue<bool?>();
                                break;
                            case 7: // Weglängenmesser
                                Weglaenge = a.GetValue<float>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib
{
    public enum GrundNullstellungszwang
    {
        Nichts,
        HLLniedrig,
        DynamischeBremse,
        Traktionssperre
    }

    public enum GrundTraktionssperre
    {
        Nichts,
        Federspeicherbremse,
        Tuersystem,
        Bremsprobe
    }

    public class Fahrzeug : ZusiRemoteObject
    {
        private GrundNullstellungszwang _nullstellungsZwang;
        private GrundTraktionssperre _traktionssperre;
        private bool? _fahrschalter;
        private bool? _dynamischeBremse;
        private bool? _sander;
        private ushort _bremsprobe;
        private ushort _richtungsSchalter;

        //---------------------------------------------------------------------
        public GrundNullstellungszwang NullstellungsZwang
        {
            get => _nullstellungsZwang;
            private set
            {
                if (_nullstellungsZwang != value)
                {
                    _nullstellungsZwang = value;
                    RaisePropertyChanged(nameof(NullstellungsZwang));
                }
            }
        }

        //---------------------------------------------------------------------
        public GrundTraktionssperre Traktionssperre
        {
            get => _traktionssperre;
            private set
            {
                if (_traktionssperre != value)
                {
                    _traktionssperre = value;
                    RaisePropertyChanged(nameof(Traktionssperre));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool? Fahrschalter
        {
            get => _fahrschalter;
            private set
            {
                if (_fahrschalter != value)
                {
                    _fahrschalter = value;
                    RaisePropertyChanged(nameof(Fahrschalter));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool? DynamischeBremse
        {
            get => _dynamischeBremse;
            private set
            {
                if (_dynamischeBremse != value)
                {
                    _dynamischeBremse = value;
                    RaisePropertyChanged(nameof(DynamischeBremse));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool? Sander
        {
            get => _sander;
            private set
            {
                if (_sander != value)
                {
                    _sander = value;
                    RaisePropertyChanged(nameof(Sander));
                }
            }
        }

        //---------------------------------------------------------------------
        public ushort Bremsprobe
        {
            get => _bremsprobe;
            private set
            {
                if (_bremsprobe != value)
                {
                    _bremsprobe = value;
                    RaisePropertyChanged(nameof(Bremsprobe));
                }
            }
        }

        //---------------------------------------------------------------------
        public ushort Richtungsschalter
        {
            get => _richtungsSchalter;
            private set
            {
                if (_richtungsSchalter != value)
                {
                    _richtungsSchalter = value;
                    RaisePropertyChanged(nameof(Richtungsschalter));
                }
            }
        }

        //---------------------------------------------------------------------
        public Fahrzeug()
        { }

        //---------------------------------------------------------------------
        internal Fahrzeug(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is Fahrzeug f)
            {
                foreach (IZusiRemoteControlItem item in f._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Grund Nullstellungszwang
                                NullstellungsZwang = (GrundNullstellungszwang)a.GetValue<ushort>();
                                break;
                            case 2: // Grund Traktionssperre
                                Traktionssperre = (GrundTraktionssperre)a.GetValue<ushort>();
                                break;
                            case 3: // Status Fahrschalter
                                Fahrschalter = a.GetValue<bool?>();
                                break;
                            case 4: // Status dynamische Bremse
                                DynamischeBremse = a.GetValue<bool?>();
                                break;
                            case 6: // Sanderzustand
                                Sander = a.GetValue<bool?>();
                                break;
                            case 7: // Bremsprobezustand
                                Bremsprobe = a.GetValue<ushort>();
                                break;
                            case 8: // Stellung Richtungsschalter
                                Richtungsschalter = a.GetValue<ushort>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

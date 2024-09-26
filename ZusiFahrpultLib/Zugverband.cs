using System;
using System.Collections.ObjectModel;
using System.Linq;
using ZusiFahrpultLib.ZusiRemote;
using ZusiKlassenLib.Fahrplan;
using ZusiKlassenLib.Vehicle;

namespace ZusiFahrpultLib
{
    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum BatteryMainSwitch
    {
        RotarySwitch,
        None,
        Switch,
        Button
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum BrakeSetting
    {
        Unknown,
        G,
        P,
        P_Mg,
        R,
        R_Mg,
        BrakeOff,
        H,
        E,
        E160,
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum CabMode
    {
        OneCabBothDirections,
        NoCab,
        OneCabForwardOnly,
        TwoCabs,
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum LocoState
    {
        Unknown,
        Locomotive,
        NoLocomotive
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum PantographSelectionSwitch
    {
        None,
        RotarySwitch,
        AirLockValves
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum TractionMode
    {
        Tf,
        Multiple,
        Cold
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    [Serializable]
    public sealed class AvailableBrakeSetting : ZusiRemoteObject
    {
        private BrakeSetting _brakeSetting;
        private float _brakeWeight;
        private bool _effective;

        //---------------------------------------------------------------------
        public BrakeSetting BrakeSetting
        {
            get => _brakeSetting;
            private set
            {
                if (_brakeSetting != value)
                {
                    _brakeSetting = value;
                    RaisePropertyChanged(nameof(BrakeSetting));
                }
            }
        }

        //---------------------------------------------------------------------
        public float BrakeWeight
        {
            get => _brakeWeight;
            private set
            {
                if (_brakeWeight != value)
                {
                    _brakeWeight = value;
                    RaisePropertyChanged(nameof(BrakeWeight));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool Effective
        {
            get => _effective;
            private set
            {
                if (_effective != value)
                {
                    _effective = value;
                    RaisePropertyChanged(nameof(Effective));
                }
            }
        }

        //---------------------------------------------------------------------
        public AvailableBrakeSetting()
        { }

        //---------------------------------------------------------------------
        internal AvailableBrakeSetting(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //---------------------------------------------------------------------
        public override string ToString()
        {
            return $"Bremsstellung: {BrakeSetting}, Bremsmasse: {BrakeWeight}, wirksam: {Effective}";
        }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AvailableBrakeSetting abs)
            {
                foreach (IZusiRemoteControlItem item in abs._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Bremsstellung
                                BrakeSetting = (BrakeSetting)a.GetValue<byte>();
                                break;
                            case 2: // Bremsmasse
                                BrakeWeight = a.GetValue<float>();
                                break;
                            case 3: // wirksam
                                Effective = a.GetValue<bool>();
                                break;
                        }
                    }
                }
            }
        }
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    [Serializable]
    public sealed class FahrzeugDaten : ZusiRemoteObject
    {
        //private static readonly ILog _log = LogManager.GetLogger(typeof(FahrzeugDaten));
        private static readonly ZusiRemoteID _uidATCSystem = new(2, 10, 0x8e, 1, 4, 1);

        private readonly ObservableCollection<AvailableBrakeSetting> _availableBrakeSettings = new();
        private readonly ObservableCollection<string> _trainControlSystems = new();
        private string _vehicleFile;
        private string _description;
        private BrakeSetting _brakePresetting;
        private BrakeSetting _highestBrakeSetting;
        private float _maxSpeed;
        private string _class;
        private string _color;
        private TractionMode _traction;
        private byte _pantographs;
        //
        private float _maxBrakeCylinderPressure;
        private string _nvrNumber;
        private int _nSeats1;
        private int _nSeats2;
        private bool _reversed;
        private string _gattung;
        private CabMode _cabMode;
        private float _length;
        private float _massTotal;
        private float _payload;
        private Bremsbauart _brakeModel;
        private bool _handbrake;
        private float _brakeWeight;
        private float _brakeWeightTotal;
        private int _nAxels;
        //
        private BatteryMainSwitch _batteryMainSwitch;
        private PantographSelectionSwitch _pantographSelectionSwitch;
        private string _brakeModelLabel;
        private bool _hll;
        private bool _independent;
        private LocoState _locoState;
        private string _internalNumber;

        //---------------------------------------------------------------------
        public BatteryMainSwitch BatteryMainSwitch
        {
            get => _batteryMainSwitch;
            private set
            {
                if (_batteryMainSwitch != value)
                {
                    _batteryMainSwitch = value;
                    RaisePropertyChanged(nameof(BatteryMainSwitch));
                }
            }
        }

        //---------------------------------------------------------------------
        public Bremsbauart BrakeModel
        {
            get => _brakeModel;
            private set
            {
                if (_brakeModel != value)
                {
                    _brakeModel = value;
                    RaisePropertyChanged(nameof(BrakeModel));
                }
            }
        }

        //---------------------------------------------------------------------
        public string BrakeModelLabel
        {
            get => _brakeModelLabel;
            private set
            {
                if (string.Compare(_brakeModelLabel, value) != 0)
                {
                    _brakeModelLabel = value;
                    RaisePropertyChanged(nameof(BrakeModelLabel));
                }
            }
        }

        //---------------------------------------------------------------------
        public BrakeSetting BrakePresetting
        {
            get => _brakePresetting;
            private set
            {
                if (_brakePresetting != value)
                {
                    _brakePresetting = value;
                    RaisePropertyChanged(nameof(BrakePresetting));
                }
            }
        }

        //---------------------------------------------------------------------
        public float BrakeWeight
        {
            get => _brakeWeight;
            private set
            {
                if (_brakeWeight != value)
                {
                    _brakeWeight = value;
                    RaisePropertyChanged(nameof(BrakeWeight));
                }
            }
        }

        //---------------------------------------------------------------------
        public float BrakeWeightTotal
        {
            get => _brakeWeightTotal;
            private set
            {
                if (_brakeWeightTotal != value)
                {
                    _brakeWeightTotal = value;
                    RaisePropertyChanged(nameof(BrakeWeightTotal));
                }
            }
        }

        //---------------------------------------------------------------------
        public CabMode CabMode
        {
            get => _cabMode;
            private set
            {
                if (_cabMode != value)
                {
                    _cabMode = value;
                    RaisePropertyChanged(nameof(CabMode));
                }
            }
        }

        //---------------------------------------------------------------------
        public string Class
        {
            get => _class;
            set
            {
                if (string.Compare(_class, value, true) != 0)
                {
                    _class = value;
                    RaisePropertyChanged(nameof(Class));
                }
            }
        }

        //---------------------------------------------------------------------
        public string Color
        {
            get => _color;
            set
            {
                if (string.Compare(_color, value, true) != 0)
                {
                    _color = value;
                    RaisePropertyChanged(nameof(Color));
                }
            }
        }

        //---------------------------------------------------------------------
        public int CountAxels
        {
            get => _nAxels;
            private set
            {
                if (_nAxels != value)
                {
                    _nAxels = value;
                    RaisePropertyChanged(nameof(CountAxels));
                }
            }
        }

        //---------------------------------------------------------------------
        public int CountSeats1
        {
            get => _nSeats1;
            private set
            {
                if (_nSeats1 != value)
                {
                    _nSeats1 = value;
                    RaisePropertyChanged(nameof(CountSeats1));
                }
            }
        }

        //---------------------------------------------------------------------
        public int CountSeats2
        {
            get => _nSeats2;
            private set
            {
                if (_nSeats2 != value)
                {
                    _nSeats2 = value;
                    RaisePropertyChanged(nameof(CountSeats2));
                }
            }
        }

        //---------------------------------------------------------------------
        public string Description
        {
            get => _description;
            private set
            {
                if (string.Compare(_description, value, true) != 0)
                {
                    _description = value;
                    RaisePropertyChanged(nameof(Description));
                }
            }
        }

        //---------------------------------------------------------------------
        public string Gattung
        {
            get => _gattung;
            private set
            {
                if (string.Compare(_gattung, value) != 0)
                {
                    _gattung = value;
                    RaisePropertyChanged(nameof(Gattung));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool Handbrake
        {
            get => _handbrake;
            private set
            {
                if (_handbrake != value)
                {
                    _handbrake = value;
                    RaisePropertyChanged(nameof(Handbrake));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool HasHll
        {
            get => _hll;
            private set
            {
                if (_hll != value)
                {
                    _hll = value;
                    RaisePropertyChanged("Hll");
                }
            }
        }

        //---------------------------------------------------------------------
        public BrakeSetting HighestBrakeSetting
        {
            get => _highestBrakeSetting;
            private set
            {
                if (_highestBrakeSetting != value)
                {
                    _highestBrakeSetting = value;
                    RaisePropertyChanged(nameof(HighestBrakeSetting));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool Independent
        {
            get => _independent;
            private set
            {
                if (_independent != value)
                {
                    _independent = value;
                    RaisePropertyChanged(nameof(Independent));
                }
            }
        }

        //---------------------------------------------------------------------
        public string InternalNumber
        {
            get => _internalNumber;
            private set
            {
                if (string.Compare(_internalNumber, value) != 0)
                {
                    _internalNumber = value;
                    RaisePropertyChanged(nameof(InternalNumber));
                }
            }
        }

        //---------------------------------------------------------------------
        public float Length
        {
            get => _length;
            private set
            {
                if (_length != value)
                {
                    _length = value;
                    RaisePropertyChanged(nameof(Length));
                }
            }
        }

        //---------------------------------------------------------------------
        public LocoState LocoState
        {
            get => _locoState;
            private set
            {
                if (_locoState != value)
                {
                    _locoState = value;
                    RaisePropertyChanged(nameof(LocoState));
                }
            }
        }

        //---------------------------------------------------------------------
        public float MassTotal
        {
            get => _massTotal;
            private set
            {
                if (_massTotal != value)
                {
                    _massTotal = value;
                    RaisePropertyChanged(nameof(MassTotal));
                }
            }
        }

        //---------------------------------------------------------------------
        public float MaxSpeed
        {
            get => _maxSpeed;
            set
            {
                if (_maxSpeed != value)
                {
                    _maxSpeed = value;
                    RaisePropertyChanged(nameof(MaxSpeed));
                }
            }
        }

        //---------------------------------------------------------------------
        public float MaxBrakeCylinderPressure
        {
            get => _maxBrakeCylinderPressure;
            private set
            {
                if (_maxBrakeCylinderPressure != value)
                {
                    _maxBrakeCylinderPressure = value;
                    RaisePropertyChanged(nameof(MaxBrakeCylinderPressure));
                }
            }
        }

        //---------------------------------------------------------------------
        public string NVRNummer
        {
            get => _nvrNumber;
            private set
            {
                if (string.Compare(_nvrNumber, value) != 0)
                {
                    _nvrNumber = value;
                    RaisePropertyChanged(nameof(NVRNummer));
                }
            }
        }

        //---------------------------------------------------------------------
        public byte Pantographs
        {
            get => _pantographs;
            private set
            {
                if (_pantographs != value)
                {
                    _pantographs = value;
                    RaisePropertyChanged(nameof(Pantographs));
                }
            }
        }

        //---------------------------------------------------------------------
        public PantographSelectionSwitch PantographSelectionSwitch
        {
            get => _pantographSelectionSwitch;
            private set
            {
                if (_pantographSelectionSwitch != value)
                {
                    _pantographSelectionSwitch = value;
                    RaisePropertyChanged(nameof(PantographSelectionSwitch));
                }
            }
        }

        //---------------------------------------------------------------------
        public float Payload
        {
            get => _payload;
            private set
            {
                if (_payload != value)
                {
                    _payload = value;
                    RaisePropertyChanged(nameof(Payload));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool Reversed
        {
            get => _reversed;
            private set
            {
                if (_reversed != value)
                {
                    _reversed = value;
                    RaisePropertyChanged(nameof(Reversed));
                }
            }
        }

        //---------------------------------------------------------------------
        public TractionMode Traction
        {
            get => _traction;
            private set
            {
                if (_traction != value)
                {
                    _traction = value;
                    RaisePropertyChanged(nameof(Traction));
                }
            }
        }

        //---------------------------------------------------------------------
        public string VehicleFile
        {
            get => _vehicleFile;
            private set
            {
                if (string.Compare(_vehicleFile, value, true) != 0)
                {
                    _vehicleFile = value;
                    RaisePropertyChanged(nameof(VehicleFile));
                }
            }
        }

        //---------------------------------------------------------------------
        public ObservableCollection<AvailableBrakeSetting> AvailableBrakeSettings => _availableBrakeSettings;
        public ObservableCollection<string> TrainControlSystems => _trainControlSystems;

        //---------------------------------------------------------------------
        public FahrzeugDaten()
        { }

        //---------------------------------------------------------------------
        internal FahrzeugDaten(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //-------------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is FahrzeugDaten f)
            {
                _availableBrakeSettings.Clear();
                _trainControlSystems.Clear();

                foreach (IZusiRemoteControlItem item in f._receivedData)
                {
                    if (item is ZusiRemoteControlNode n)
                    {
                        switch (n.ID)
                        {
                            case 4:
                                string? s = (n[_uidATCSystem] as ZusiRemoteControlCommonAttribute)?.GetValue<string>();
                                if (!string.IsNullOrEmpty(s))
                                {
                                    _trainControlSystems.Add(s);
                                }
                                break;
                            case 27:
                                _availableBrakeSettings.Add(CreateFromSource<AvailableBrakeSetting>(n));
                                break;
                        }
                    }
                    else if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Fahrzeugdatei
                                VehicleFile = a.GetValue<string>();
                                break;
                            case 2: // Beschreibung
                                Description = a.GetValue<string>();
                                break;
                            case 3: // Vorgabe Bremsstellung
                                BrakePresetting = (BrakeSetting)a.GetValue<ushort>();
                                break;
                            case 5: // Fahrzeug-Höchstgeschwindigkeit
                                MaxSpeed = a.GetValue<float>();
                                break;
                            case 6: // Baureihenangabe aus Fahrzeugdatei
                                Class = a.GetValue<string>();
                                break;
                            case 7: // Farbgebungsangabe aus Fahrzeugdatei
                                Color = a.GetValue<string>();
                                break;
                            case 8: // Traktionsmodus
                                Traction = (TractionMode)a.GetValue<byte>();
                                break;
                            case 9: // Stromabnehmer
                                Pantographs = a.GetValue<byte>();
                                break;
                            case 10: // max. Bremszylinderdruck
                                MaxBrakeCylinderPressure = a.GetValue<float>();
                                break;
                            case 11: // NVR-Nummer
                                NVRNummer = a.GetValue<string>();
                                break;
                            case 12: // Anzahl Sitze 1. Klasse
                                CountSeats1 = a.GetValue<ushort>();
                                break;
                            case 13: // Anzahl Sitze 2. Klasse
                                CountSeats2 = a.GetValue<ushort>();
                                break;
                            case 14: // Fahrzeug gedreht eingereiht
                                Reversed = a.GetValue<bool>();
                                break;
                            case 15: // Gattung
                                Gattung = a.GetValue<string>();
                                break;
                            case 16: // Führerstandsmodus
                                CabMode = (CabMode)a.GetValue<byte>();
                                break;
                            case 17: // Länge des Fahrzeugs
                                Length = a.GetValue<float>();
                                break;
                            case 18: // Masse inkl. Ladung
                                MassTotal = a.GetValue<float>();
                                break;
                            case 19: // Masse der Ladung
                                Payload = a.GetValue<float>();
                                break;
                            case 20: // Bremsbauart
                                BrakeModel = (Bremsbauart)a.GetValue<byte>();
                                break;
                            case 21: // Fahrzeug hat Handbremse
                                Handbrake = a.GetValue<bool>();
                                break;
                            case 22: // aktive Bremsmasse
                                BrakeWeight = a.GetValue<float>();
                                break;
                            case 23: // aktive Bremsmasse inkl. dyn. Bremsen
                                BrakeWeightTotal = a.GetValue<float>();
                                break;
                            case 24: // Anzahl der Achsen
                                CountAxels = a.GetValue<ushort>();
                                break;
                            case 25: // Bauart Batteriehauptschalter
                                BatteryMainSwitch = (BatteryMainSwitch)a.GetValue<byte>();
                                break;
                            case 26: // Bauart Stromabnehmerwahlschalter
                                PantographSelectionSwitch = (PantographSelectionSwitch)a.GetValue<byte>();
                                break;
                            case 28: // Bezeichnung der Bremsbauart
                                BrakeModelLabel = a.GetValue<string>();
                                break;
                            case 29: // Seitenansicht des Fahrzeugs als png-Datei (nach Anforderung 2.10B.E)
                                // skipped
                                break;
                            case 30: // HLL vorhanden
                                _hll = a.GetValue<bool>();
                                break;
                            case 31: // Fahrzeug-Verbund
                                _independent = !a.GetValue<bool>();
                                break;
                            case 32: // Lokstatus
                                _locoState = (LocoState)a.GetValue<byte>();
                                break;
                            case 33: // interne Fahrzeugnummer
                                _internalNumber = a.GetValue<string>();
                                break;
                        }
                    }
                }

                // höchstmögliche Bremsstellung
#if false
                _highestBrakeSetting = (from abs in _availableBrakeSettings
                                        where abs.Effective && abs.BrakeSetting >= BrakeSetting.G && abs.BrakeSetting <= BrakeSetting.R_Mg
                                        select abs.BrakeSetting).Max();
#else
                var brakes = from abs in _availableBrakeSettings
                             where abs.Effective && abs.BrakeSetting >= BrakeSetting.G && abs.BrakeSetting <= BrakeSetting.R_Mg
                             select abs.BrakeSetting;
                _highestBrakeSetting = brakes.Any() ? brakes.Max() : BrakeSetting.BrakeOff;
#endif
            }
        }
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    [Serializable]
    public sealed class Zugverband : ZusiRemoteObject
    {
        //private static readonly ILog _log = LogManager.GetLogger(typeof(Zugverband));
        private readonly ObservableCollection<FahrzeugDaten> _fahrzeuge = new();
        private TrainType _trainType;

        //-------------------------------------------------------------------------
        public BrakeSetting EffectiveBrakeSetting => GetEffectiveBrakeSetting();

        //-------------------------------------------------------------------------
        public TrainType TrainType
        {
            get => _trainType;
            private set
            {
                if (_trainType != value)
                {
                    _trainType = value;
                    RaisePropertyChanged(nameof(TrainType));
                }
            }
        }

        //-------------------------------------------------------------------------
        public ObservableCollection<FahrzeugDaten> Fahrzeuge => _fahrzeuge;

        //-------------------------------------------------------------------------
        public Zugverband()
        { }

        //-------------------------------------------------------------------------
        internal Zugverband(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //-------------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is Zugverband zv)
            {
                _fahrzeuge.Clear();

                foreach (IZusiRemoteControlItem item in zv._receivedData)
                {
                    if (item is ZusiRemoteControlNode n)
                    {
                        switch (n.ID)
                        {
                            case 1: // Fahrzeugdaten
                                _fahrzeuge.Add(CreateFromSource<FahrzeugDaten>(n));
                                break;
                        }
                    }
                    else if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 2:
                                TrainType = (TrainType)a.GetValue<byte>();
                                break;
                        }
                    }
                }
            }
        }

        //-------------------------------------------------------------------------
        private BrakeSetting GetEffectiveBrakeSetting()
        {
            BrakeSetting bs;
            try
            {
                if (_fahrzeuge.Count > 0)  // **HLI catch crash, wenn count = 0
                {

                    if (TrainType == TrainType.Freight)
                    {
                        bs = (from f in _fahrzeuge
                              select f.HighestBrakeSetting).Max();
                    }
                    else
                    {
                        // höchstmögliche Stellung ermitteln
                        BrakeSetting hbs = (from f in _fahrzeuge
                                            select f.HighestBrakeSetting).Max();
                        int n = (from f in _fahrzeuge
                                 where f.HighestBrakeSetting == hbs
                                 select f).Count();
                        if (n < (_fahrzeuge.Count / 3))
                        {
                            hbs--;
                        }
                        bs = hbs;
                    }
                }
                else
                {
                    bs = 0; // **HLI catch crash, wenn count = 0
                }
            }

            catch (Exception e) // **HLI catch crash, wenn count = 0
            {
                bs = 0; 
            }

            return bs;
        }
    }
}

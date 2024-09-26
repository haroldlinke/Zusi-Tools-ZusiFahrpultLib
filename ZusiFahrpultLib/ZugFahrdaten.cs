using System.Collections.ObjectModel;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib
{
    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public sealed class FahrzeugFahrdaten : ZusiRemoteObject
    {
        private float _brakeCylinderPressure;
        private float _mainAirPipePressure;
        private float _traction;
        private float _rotationSpeed;
        private float _maxTractionForSpeed;
        private float _maxDynBrakeForceForSpeed;

        //-------------------------------------------------------------------------
        public float BrakeCylinderPressure
        {
            get => _brakeCylinderPressure;
            private set
            {
                if (_brakeCylinderPressure != value)
                {
                    _brakeCylinderPressure = value;
                    RaisePropertyChanged(nameof(BrakeCylinderPressure));
                }
            }
        }

        //-------------------------------------------------------------------------
        public float MainAirPipePressure
        {
            get => _mainAirPipePressure;
            private set
            {
                if (_mainAirPipePressure != value)
                {
                    _mainAirPipePressure = value;
                    RaisePropertyChanged(nameof(MainAirPipePressure));
                }
            }
        }

        //-------------------------------------------------------------------------
        public float Traction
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

        //-------------------------------------------------------------------------
        public float RotationSpeed
        {
            get => _rotationSpeed;
            private set
            {
                if (_rotationSpeed != value)
                {
                    _rotationSpeed = value;
                    RaisePropertyChanged(nameof(RotationSpeed));
                }
            }
        }

        //-------------------------------------------------------------------------
        public float MaxTractionForSpeed
        {
            get => _maxTractionForSpeed;
            private set
            {
                if (_maxTractionForSpeed != value)
                {
                    _maxTractionForSpeed = value;
                    RaisePropertyChanged(nameof(MaxTractionForSpeed));
                }
            }
        }

        //-------------------------------------------------------------------------
        public float MaxDynBrakeForceForSpeed
        {
            get => _maxDynBrakeForceForSpeed;
            private set
            {
                if (_maxDynBrakeForceForSpeed != value)
                {
                    _maxDynBrakeForceForSpeed = value;
                    RaisePropertyChanged(nameof(MaxDynBrakeForceForSpeed));
                }
            }
        }

        //-------------------------------------------------------------------------
        public FahrzeugFahrdaten()
        { }

        //-------------------------------------------------------------------------
        internal FahrzeugFahrdaten(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //-------------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is FahrzeugFahrdaten f)
            {
                foreach (IZusiRemoteControlItem item in f._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Bremszylinderdruck in bar
                                BrakeCylinderPressure = a.GetValue<float>();
                                break;
                            case 2: // Hauptluftleitungsdruck in bar
                                MainAirPipePressure = a.GetValue<float>();
                                break;
                            case 3: // Zugkraft in N
                                Traction = a.GetValue<float>();
                                break;
                            case 4: // Motordrehzahl in U/min
                                RotationSpeed = a.GetValue<float>();
                                break;
                            case 5: // max. mögliche Zugkraft bei aktueller Geschwindigkeit
                                MaxTractionForSpeed = a.GetValue<float>();
                                break;
                            case 6: // max. mögliche dyn. Bremskraft bei aktueller Geschwindigkeit
                                MaxDynBrakeForceForSpeed = a.GetValue<float>();
                                break;
                        }
                    }
                }
            }
        }
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public sealed class ZugFahrdaten : ZusiRemoteObject
    {
        private readonly ObservableCollection<FahrzeugFahrdaten> _fahrzeuge = new();

        public ObservableCollection<FahrzeugFahrdaten> Fahrzeuge => _fahrzeuge;

        //-------------------------------------------------------------------------
        public ZugFahrdaten()
        { }

        //-------------------------------------------------------------------------
        internal ZugFahrdaten(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //-------------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is ZugFahrdaten z)
            {
                _fahrzeuge.Clear();

                foreach (IZusiRemoteControlItem item in z._receivedData)
                {
                    if (item is ZusiRemoteControlNode n)
                    {
                        switch (n.ID)
                        {
                            case 1: // FahrzeugFahrdaten
                                _fahrzeuge.Add(CreateFromSource<FahrzeugFahrdaten>(n));
                                break;
                        }
                    }
                }
            }
        }
    }
}

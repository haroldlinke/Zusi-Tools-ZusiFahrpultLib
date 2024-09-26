using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public enum ETCSPreviewPointKind
    {
        Undefined = 0,
        Route = 1,
        MainSignal = 3,
        ShuntingSignal = 9,
        ETCS = 14,
        Info = 17
    }

    public enum ETCSPreviewPointParameter
    {
        LowerPantograph = 2,
        RaisePantograph = 4,
        MainSwitchOff = 6,
        MainSwitchOn = 8
    }

    public class AtcETCSPreviewPoint : ZusiRemoteObject
    {
        //private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private ETCSPreviewPointKind _kind;
        private float _speed;
        private float _distance;
        private float _height;
        private ETCSPreviewPointParameter _parameter;

        //---------------------------------------------------------------------
        public ETCSPreviewPointKind Kind
        {
            get => _kind;
            private set
            {
                if (_kind != value)
                {
                    _kind = value;
                    RaisePropertyChanged("BRH");
                }
            }
        }

        //---------------------------------------------------------------------
        public float Speed
        {
            get => _speed;
            private set
            {
                if (_speed != value)
                {
                    _speed = value;
                    RaisePropertyChanged(nameof(Speed));
                }
            }
        }

        //---------------------------------------------------------------------
        public float Distance
        {
            get => _distance;
            private set
            {
                if (_distance != value)
                {
                    _distance = value;
                    RaisePropertyChanged(nameof(Distance));
                }
            }
        }

        //---------------------------------------------------------------------
        public float Height
        {
            get => _height;
            private set
            {
                if (_height != value)
                {
                    _height = value;
                    RaisePropertyChanged(nameof(Height));
                }
            }
        }

        //---------------------------------------------------------------------
        public ETCSPreviewPointParameter Parameter
        {
            get => _parameter;
            private set
            {
                if (_parameter != value)
                {
                    _parameter = value;
                    RaisePropertyChanged(nameof(Parameter));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcETCSPreviewPoint()
        { }

        //---------------------------------------------------------------------
        internal AtcETCSPreviewPoint(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcETCSPreviewPoint p)
            {
                foreach (IZusiRemoteControlItem item in p._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Herkunft
                                Kind = (ETCSPreviewPointKind)a.GetValue<ushort>();
                                break;
                            case 2: // Geschwindigkeit in m/s (-1 = ETCS-Ende)
                                Speed = a.GetValue<float>();
                                break;
                            case 3: // Abstand in m
                                Distance = a.GetValue<float>();
                                break;
                            case 4: // Höhenwert in m
                                _height = a.GetValue<float>();
                                break;
                            case 5: // Parameter
                                Parameter = (ETCSPreviewPointParameter)a.GetValue<ushort>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

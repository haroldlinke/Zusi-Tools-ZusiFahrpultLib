using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public enum AtcLZBTransmissionFailureStatus
    {
        Undefined,
        Started,
        UeFlashing,
        FirstAcklowledged,
        SecondAcklowledgePossible,
        SecondAcklowledged,
        AfterHiddenStart,
        AfterHiddenStart_CommandFlashing,
    }

    public class AtcLZBTransmissionFailure : ZusiRemoteObject
    {
        //private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private float _endSpeed;
        private AtcLZBTransmissionFailureStatus _status;
        private float _distance;

        //---------------------------------------------------------------------
        public float EndSpeed
        {
            get => _endSpeed;
            private set
            {
                if (_endSpeed != value)
                {
                    _endSpeed = value;
                    RaisePropertyChanged(nameof(EndSpeed));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcLZBTransmissionFailureStatus Status
        {
            get => _status;
            private set
            {
                if (_status != value)
                {
                    _status = value;
                    RaisePropertyChanged(nameof(Status));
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
        public AtcLZBTransmissionFailure()
        { }

        //---------------------------------------------------------------------
        internal AtcLZBTransmissionFailure(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcLZBTransmissionFailure s)
            {
                foreach (IZusiRemoteControlItem item in s._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1:
                                EndSpeed = a.GetValue<float>();
                                break;
                            case 2:
                                Status = (AtcLZBTransmissionFailureStatus)a.GetValue<ushort>();
                                break;
                            case 3:
                                Distance = a.GetValue<float>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

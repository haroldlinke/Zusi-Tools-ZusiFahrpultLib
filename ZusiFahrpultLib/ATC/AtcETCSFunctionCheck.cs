using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public enum ETCSFunctionCheckStatus
    {
        None,
        BrakeInfluenceETCS,
        BrakeInfluenceOther,
        ExpectAcknowledge,
        Successful,
        Failed
    }

    public class AtcETCSFunctionCheck : ZusiRemoteObject
    {
        //private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private ETCSFunctionCheckStatus _status;

        //---------------------------------------------------------------------
        public ETCSFunctionCheckStatus Status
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
        public AtcETCSFunctionCheck()
        { }

        //---------------------------------------------------------------------
        internal AtcETCSFunctionCheck(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcETCSFunctionCheck s)
            {
                foreach (IZusiRemoteControlItem item in s._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Status
                                Status = (ETCSFunctionCheckStatus)a.GetValue<byte>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

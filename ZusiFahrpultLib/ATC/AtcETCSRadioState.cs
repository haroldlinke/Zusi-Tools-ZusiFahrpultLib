using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public enum ETCSRadioState
    {
        NotConnected,
        Connecting,
        Connected,
        Reconnecting,
        NoConnection,
        Failure
    }

    public class AtcETCSRadio : ZusiRemoteObject
    {
        //private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private ETCSRadioState _state;

        //---------------------------------------------------------------------
        public ETCSRadioState State
        {
            get => _state;
            private set
            {
                if (_state != value)
                {
                    _state = value;
                    RaisePropertyChanged(nameof(State));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcETCSRadio()
        { }

        //---------------------------------------------------------------------
        public AtcETCSRadio(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcETCSRadio r)
            {
                foreach (IZusiRemoteControlItem item in r._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Level
                                State = (ETCSRadioState)a.GetValue<byte>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public enum ETCSAcknowledgeState
    {
        NotRequired,
        NotNeccessary,
        NeccessaryMissingCondition,
        Neccessary,
        Acknowledged,
        Effective
    }

    public class AtcETCSLevelAnnouncement : ZusiRemoteObject
    {
        //private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private ETCSLevel _level;
        private ETCSAcknowledgeState _ack;

        //---------------------------------------------------------------------
        public ETCSLevel Level
        {
            get => _level;
            private set
            {
                if (_level != value)
                {
                    _level = value;
                    RaisePropertyChanged(nameof(Level));
                }
            }
        }

        //---------------------------------------------------------------------
        public ETCSAcknowledgeState Acknowledge
        {
            get => _ack;
            private set
            {
                if (_ack != value)
                {
                    _ack = value;
                    RaisePropertyChanged(nameof(Acknowledge));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcETCSLevelAnnouncement()
        { }

        //---------------------------------------------------------------------
        internal AtcETCSLevelAnnouncement(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcETCSLevelAnnouncement s)
            {
                foreach (IZusiRemoteControlItem item in s._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Level
                                Level = (ETCSLevel)a.GetValue<ushort>();
                                break;
                            case 2: // Quittierung
                                Acknowledge = (ETCSAcknowledgeState)a.GetValue<byte>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

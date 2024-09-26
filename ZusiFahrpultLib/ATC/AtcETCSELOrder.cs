using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public enum ETCSELOrder
    {
        AdvertisingMainSwitchOff = 1,
        MainSwitchOff = 2,
        MainSwitchOn = 3,
        AdvertisingLowerPantograph = 8,
        LowerPantograph = 9,
        RaisePantograph = 10
    }

    public class AtcETCSELOrder : ZusiRemoteObject
    {
        //private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private ETCSELOrder _order;

        //---------------------------------------------------------------------
        public ETCSELOrder Order
        {
            get => _order;
            private set
            {
                if (_order != value)
                {
                    _order = value;
                    RaisePropertyChanged(nameof(Order));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcETCSELOrder()
        { }

        //---------------------------------------------------------------------
        internal AtcETCSELOrder(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcETCSELOrder s)
            {
                foreach (IZusiRemoteControlItem item in s._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Auftrag
                                Order = (ETCSELOrder)a.GetValue<byte>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public class AtcSystemIndex : ZusiRemoteObject
    {
        private ushort _index;
        private string _name;

        //---------------------------------------------------------------------
        public ushort Index
        {
            get => _index;
            private set
            {
                if (_index != value)
                {
                    _index = value;
                    RaisePropertyChanged(nameof(Index));
                }
            }
        }

        //---------------------------------------------------------------------
        public string Name
        {
            get => _name;
            private set
            {
                if (_name != value)
                {
                    _name = value;
                    RaisePropertyChanged(nameof(Name));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcSystemIndex()
        { }

        //---------------------------------------------------------------------
        internal AtcSystemIndex(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcSystemIndex s)
            {
                foreach (IZusiRemoteControlItem item in s._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Index
                                _index = a.GetValue<ushort>();
                                break;
                            case 5: // Name
                                _name = a.GetValue<string>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

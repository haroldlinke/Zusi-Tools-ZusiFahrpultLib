using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public class AtcLZBFunctionCheck : ZusiRemoteObject
    {
        //private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private bool _allFlashing;
        private bool _displaySomething;
        private bool _bOnUoff;
        private bool _forcedBraking;
        private bool _ackExpected;

        //---------------------------------------------------------------------
        public bool AllFlashing
        {
            get => _allFlashing;
            private set
            {
                if (_allFlashing != value)
                {
                    _allFlashing = value;
                    RaisePropertyChanged(nameof(AllFlashing));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool DisplaySomething
        {
            get => _displaySomething;
            private set
            {
                if (_displaySomething != value)
                {
                    _displaySomething = value;
                    RaisePropertyChanged(nameof(DisplaySomething));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool BOnUOff
        {
            get => _bOnUoff;
            private set
            {
                if (_bOnUoff != value)
                {
                    _bOnUoff = value;
                    RaisePropertyChanged(nameof(BOnUOff));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool ForcedBraking
        {
            get => _forcedBraking;
            private set
            {
                if (_forcedBraking != value)
                {
                    _forcedBraking = value;
                    RaisePropertyChanged(nameof(ForcedBraking));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool AckExpected
        {
            get => _ackExpected;
            private set
            {
                if (_ackExpected != value)
                {
                    _ackExpected = value;
                    RaisePropertyChanged(nameof(AckExpected));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcLZBFunctionCheck()
        { }

        //---------------------------------------------------------------------
        internal AtcLZBFunctionCheck(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcLZBFunctionCheck s)
            {
                foreach (IZusiRemoteControlItem item in s._receivedData)
                {
                    if (item is ZusiRemoteControlNode n)
                    {
                        switch (n.ID)
                        {
                            case 1:
                                AllFlashing = true;
                                break;
                            case 2:
                                DisplaySomething = true;
                                break;
                            case 3:
                                BOnUOff = true;
                                break;
                            case 4:
                                ForcedBraking = true;
                                break;
                            case 5:
                                AckExpected = true;
                                break;
                        }
                    }
                }
            }
        }
    }
}

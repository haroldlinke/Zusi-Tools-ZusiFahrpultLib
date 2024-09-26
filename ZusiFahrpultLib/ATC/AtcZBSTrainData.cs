using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public class AtcZBSTrainData : ZusiRemoteObject
    {
        private ushort _bremshundertstel;
        private ushort _trainLength;
        private ushort _vmz;
        private string _trainNumber;
        private string _tfNumber;

        //---------------------------------------------------------------------
        public ushort Bremshundertstel
        {
            get => _bremshundertstel;
            private set
            {
                if (_bremshundertstel != value)
                {
                    _bremshundertstel = value;
                    RaisePropertyChanged(nameof(Bremshundertstel));
                }
            }
        }

        //---------------------------------------------------------------------
        public ushort TrainLength
        {
            get => _trainLength;
            private set
            {
                if (_trainLength != value)
                {
                    _trainLength = value;
                    RaisePropertyChanged(nameof(TrainLength));
                }
            }
        }

        //---------------------------------------------------------------------
        public ushort VMZ
        {
            get => _vmz;
            private set
            {
                if (_vmz != value)
                {
                    _vmz = value;
                    RaisePropertyChanged(nameof(VMZ));
                }
            }
        }

        //---------------------------------------------------------------------
        public string TrainNumber
        {
            get => _trainNumber;
            private set
            {
                if (_trainNumber != value)
                {
                    _trainNumber = value;
                    RaisePropertyChanged(nameof(TrainNumber));
                }
            }
        }

        //---------------------------------------------------------------------
        public string TfNumber
        {
            get => _tfNumber;
            private set
            {
                if (_tfNumber != value)
                {
                    _tfNumber = value;
                    RaisePropertyChanged(nameof(TfNumber));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcZBSTrainData()
        { }

        //---------------------------------------------------------------------
        internal AtcZBSTrainData(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        {
        }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcZBSTrainData t)
            {
                foreach (IZusiRemoteControlItem item in t._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Bremshundertstel in %
                                Bremshundertstel = a.GetValue<ushort>();
                                break;
                            case 2: // Zuglänge in m
                                TrainLength = a.GetValue<ushort>();
                                break;
                            case 3: // Höchstgesachwindigkeit in km/h
                                VMZ = a.GetValue<ushort>();
                                break;
                            case 4: // Zugnummer
                                TrainNumber = a.GetValue<string>();
                                break;
                            case 5: // Tf-Nummer
                                TfNumber = a.GetValue<string>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

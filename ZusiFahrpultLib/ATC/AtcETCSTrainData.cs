using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public class AtcETCSTrainData : ZusiRemoteObject
    {
        private ushort _bremshundertstel;
        private ushort _trainCategory;
        private ushort _trainLength;
        private ushort _topSpeed;
        private ushort _axleWeight;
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
        public ushort TrainCategory
        {
            get => _trainCategory;
            private set
            {
                if (_trainCategory != value)
                {
                    _trainCategory = value;
                    RaisePropertyChanged(nameof(TrainCategory));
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
        public ushort TopSpeed
        {
            get => _topSpeed;
            private set
            {
                if (_topSpeed != value)
                {
                    _topSpeed = value;
                    RaisePropertyChanged(nameof(TopSpeed));
                }
            }
        }

        //---------------------------------------------------------------------
        public ushort AxleWeight
        {
            get => _axleWeight;
            private set
            {
                if (_axleWeight != value)
                {
                    _axleWeight = value;
                    RaisePropertyChanged(nameof(AxleWeight));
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
        public AtcETCSTrainData()
        { }

        //---------------------------------------------------------------------
        internal AtcETCSTrainData(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcETCSTrainData t)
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
                            case 2: // Zugkategorie
                                TrainCategory = a.GetValue<ushort>();
                                break;
                            case 3: // Zuglänge in m
                                TrainLength = a.GetValue<ushort>();
                                break;
                            case 4: // Höchstgesachwindigkeit in km/h
                                TopSpeed = a.GetValue<ushort>();
                                break;
                            case 5: // Achslast in kg
                                AxleWeight = a.GetValue<ushort>();
                                break;
                            case 6: // Zugnummer
                                TrainNumber = a.GetValue<string>();
                                break;
                            case 7: // Tf-Nummer
                                TfNumber = a.GetValue<string>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

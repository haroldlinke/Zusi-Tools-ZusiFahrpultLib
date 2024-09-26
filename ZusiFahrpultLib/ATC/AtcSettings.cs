using System.Collections.Generic;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum Zugart
    {
        None,
        Unknown,
        U,
        M,
        O,
        S_Bahn
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum AtcLZBClearTextMessage
    {
        NotPossible,
        PossibleButInactive,
        Active,
        ClearTextOnly
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public class AtcSettings : ZusiRemoteObject
    {
        private Zugart _zugart;
        private bool? _hauptschalter;
        private bool? _stoerschalter;
        private bool? _luftabsperrhahn;
        private readonly AtcTrainData _reservedData = new();
        private readonly AtcTrainData _activeData = new();
        private string _tfNumber;
        private string _trainNumber;
        private readonly AtcTrainData _basicData = new();
        private bool? _lzbStoerschalter;
        private AtcLZBClearTextMessage _clearTextMessage;

        //---------------------------------------------------------------------
        public Zugart Zugart
        {
            get => _zugart;
            private set
            {
                if (_zugart != value)
                {
                    _zugart = value;
                    RaisePropertyChanged(nameof(Zugart));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool? Hauptschalter
        {
            get => _hauptschalter;
            private set
            {
                if (_hauptschalter != value)
                {
                    _hauptschalter = value;
                    RaisePropertyChanged(nameof(Hauptschalter));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool? Stoerschalter
        {
            get => _stoerschalter;
            private set
            {
                if (_stoerschalter != value)
                {
                    _stoerschalter = value;
                    RaisePropertyChanged(nameof(Stoerschalter));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool? Luftabsperrhahn
        {
            get => _luftabsperrhahn;
            private set
            {
                if (_luftabsperrhahn != value)
                {
                    _luftabsperrhahn = value;
                    RaisePropertyChanged(nameof(Luftabsperrhahn));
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
        public AtcTrainData ActiveTrainData => _activeData;

        //---------------------------------------------------------------------
        public AtcTrainData ReservedTrainData => _reservedData;

        //---------------------------------------------------------------------
        public AtcTrainData BasicTrainData => _basicData;

        //---------------------------------------------------------------------
        public bool? LZBStoerschalter
        {
            get => _lzbStoerschalter;
            private set
            {
                if (_lzbStoerschalter != value)
                {
                    _lzbStoerschalter = value;
                    RaisePropertyChanged(nameof(LZBStoerschalter));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcLZBClearTextMessage ClearTextMessage
        {
            get => _clearTextMessage;
            private set
            {
                if (_clearTextMessage != value)
                {
                    _clearTextMessage = value;
                    RaisePropertyChanged(nameof(ClearTextMessage));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcSettings()
        { }

        //---------------------------------------------------------------------
        internal AtcSettings(IEnumerable<IZusiRemoteControlItem> items)
            : base(items)
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcSettings s)
            {
                foreach (IZusiRemoteControlItem item in s._receivedData)
                {
                    if (item is ZusiRemoteControlNode nn)
                    {
                        switch (nn.ID)
                        {
                            case 4: // Grunddaten
                                _basicData.Update(new AtcTrainData(nn));
                                break;
                            case 5: // Ersatzzugdaten
                                _reservedData.Update(new AtcTrainData(nn));
                                break;
                            case 6: // aktive Zugdaten
                                _activeData.Update(new AtcTrainData(nn));
                                break;
                        }
                    }
                    else if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Zugart
                                Zugart = (Zugart)a.GetValue<byte>();
                                break;
                            case 2: // Tf-Nummer
                                TfNumber = a.GetValue<string>();
                                break;
                            case 3: // Zugnummer
                                TrainNumber = a.GetValue<string>();
                                break;
                            case 7: // Hauptschalter
                                Hauptschalter = a.GetValue<bool?>();
                                break;
                            case 8: // Störschalter
                                Stoerschalter = a.GetValue<bool?>();
                                break;
                            case 9: // LZB-Störschalter
                                LZBStoerschalter = a.GetValue<bool?>();
                                break;
                            case 10: // Luftabsperrhahn
                                Luftabsperrhahn = a.GetValue<bool?>();
                                break;
                            case 11: // Zusatzinfo Melderbild
                                ClearTextMessage = (AtcLZBClearTextMessage)a.GetValue<byte>();
                                break;
                                // 12: nur Client-->Zusi, Funktionsprüfung starten
                        }
                    }
                }
            }
        }
    }
}

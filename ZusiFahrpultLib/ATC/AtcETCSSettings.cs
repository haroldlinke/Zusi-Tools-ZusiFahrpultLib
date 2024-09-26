using System.Collections.Generic;
using System.Collections.ObjectModel;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public enum ETCSStatus
    {
        TrainDataUndefined,
        TrainDataNeeded,
        TrainDataAvailable,
        StartOfMissionCompleted
    }

    public enum ETCSLevel
    {
        Undefined,
        STM,
        Level0,
        Level1,
        Level2,
        Level3
    }

    public enum ETCSMode
    {
        Undefined,
        FS,
        OS,
        SR,
        SH,
        UN,
        SL,
        SB,
        TR,
        PT,
        SF,
        IS,
        NP,
        NL,
        SE,
        SN,
        RV,
        LS,
        PS
    }

    public enum TAFMode
    {
        Undefined,
        Acknowledged,
        HomePosition,
        Denied
    }

    public class AtcETCSSettings : ZusiRemoteObject
    {
        private readonly ObservableCollection<AtcSystemIndex> _stmSystems = new();
        private readonly AtcETCSTrainData _trainData = new();
        private bool? _frictionReduced;
        private ETCSStatus _status;
        private bool? _stoerschalter;
        private bool? _hauptschalter;
        private bool? _luftabsperrhahn;
        private bool? _quittierschalter;
        private bool? _overrideRequest;
        private bool? _start;
        private ETCSLevel _level;
        private ushort _stmIndex;
        private ETCSMode _mode;
        private TAFMode _tafMode;
        private bool _restart;
        private bool _infoSound;

        //---------------------------------------------------------------------
        public AtcETCSTrainData TrainData => _trainData;

        //---------------------------------------------------------------------
        public bool? FrictionReduced
        {
            get => _frictionReduced;
            private set
            {
                if (_frictionReduced != value)
                {
                    _frictionReduced = value;
                    RaisePropertyChanged(nameof(FrictionReduced));
                }
            }
        }

        //---------------------------------------------------------------------
        public ETCSStatus Status
        {
            get => _status;
            private set
            {
                if (_status != value)
                {
                    _status = value;
                    RaisePropertyChanged("");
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
        public bool? Quittierschalter
        {
            get => _quittierschalter;
            private set
            {
                if (_quittierschalter != value)
                {
                    _quittierschalter = value;
                    RaisePropertyChanged(nameof(Quittierschalter));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool? OverrideRequest
        {
            get => _overrideRequest;
            private set
            {
                if (_overrideRequest != value)
                {
                    _overrideRequest = value;
                    RaisePropertyChanged(nameof(OverrideRequest));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool? Start
        {
            get => _start;
            private set
            {
                if (_start != value)
                {
                    _start = value;
                    RaisePropertyChanged(nameof(Start));
                }
            }
        }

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
        public ushort STMIndex
        {
            get => _stmIndex;
            private set
            {
                if (_stmIndex != value)
                {
                    _stmIndex = value;
                    RaisePropertyChanged(nameof(STMIndex));
                }
            }
        }

        //---------------------------------------------------------------------
        public ETCSMode Mode
        {
            get => _mode;
            private set
            {
                if (_mode != value)
                {
                    _mode = value;
                    RaisePropertyChanged(nameof(Mode));
                }
            }
        }

        //---------------------------------------------------------------------
        public TAFMode TAFMode
        {
            get => _tafMode;
            private set
            {
                if (_tafMode != value)
                {
                    _tafMode = value;
                    RaisePropertyChanged(nameof(TAFMode));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool Restart
        {
            get => _restart;
            private set
            {
                if (_restart != value)
                {
                    _restart = value;
                    RaisePropertyChanged(nameof(Restart));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool InfoSound
        {
            get => _infoSound;
            private set
            {
                if (_infoSound != value)
                {
                    _infoSound = value;
                    RaisePropertyChanged(nameof(InfoSound));
                }
            }
        }

        //---------------------------------------------------------------------
        public ObservableCollection<AtcSystemIndex> STMSystems => _stmSystems;

        //---------------------------------------------------------------------
        public AtcETCSSettings()
        { }

        //---------------------------------------------------------------------
        internal AtcETCSSettings(IEnumerable<IZusiRemoteControlItem> items)
            : base(items)
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcETCSSettings s)
            {
                _stmSystems.Clear();

                foreach (IZusiRemoteControlItem item in s._receivedData)
                {
                    if (item is ZusiRemoteControlNode nn)
                    {
                        if (nn != null)
                        {
                            switch (nn.ID)
                            {
                                case 2: // STM-Systeme
                                    _stmSystems.Add(CreateFromSource<AtcSystemIndex>(nn));
                                    break;
                                case 3: // Zugdaten
                                    _trainData.Update(new AtcETCSTrainData(nn));
                                    break;
                                case 4: // Reibwert
                                    if (nn.HasChildren)
                                    {
                                        switch ((nn[0] as ZusiRemoteControlCommonAttribute).GetValue<byte>())
                                        {
                                            case 1:
                                                FrictionReduced = false;
                                                break;
                                            case 2:
                                                FrictionReduced = true;
                                                break;
                                        }
                                    }
                                    break;
                            }
                        }
                    }
                    else if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Status
                                Status = (ETCSStatus)a.GetValue<byte>();
                                break;
                            case 5: // ETCS-Störschalter
                                Stoerschalter = a.GetValue<bool?>();
                                break;
                            case 6: // ETCS-Hauptschalter
                                Hauptschalter = a.GetValue<bool?>();
                                break;
                            case 7: // Luftabsperrhahn
                                Luftabsperrhahn = a.GetValue<bool?>();
                                break;
                            case 8: // ETCS-Quittierschalter
                                Quittierschalter = a.GetValue<bool?>();
                                break;
                            case 9: // Override-Anforderung, Auslösung
                                OverrideRequest = a.GetValue<bool?>();
                                break;
                            case 10: // Start
                                Start = a.GetValue<bool?>();
                                break;
                            case 11: // Level einstellen
                                Level = (ETCSLevel)a.GetValue<ushort>();
                                break;
                            case 12: // STM-Index
                                STMIndex = a.GetValue<ushort>();
                                break;
                            case 13: // Modus einstellen/anfordern
                                Mode = (ETCSMode)a.GetValue<ushort>();
                                break;
                            case 14: // TAF-Modus
                                TAFMode = (TAFMode)a.GetValue<byte>();
                                break;
                            case 15: // Zugneustart
                                Restart = a.GetValue<bool>();
                                break;
                            case 16: // Info-Ton
                                InfoSound = a.GetValue<bool>();
                                break;
                                // 17: nur Client --> Zusi
                        }
                    }
                }
            }
        }
    }
}

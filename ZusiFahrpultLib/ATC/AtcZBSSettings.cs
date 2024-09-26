using System.Collections.Generic;
using System.Collections.ObjectModel;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public enum ZBSState
    {
        Undefined,
        ColdOff,
        WarmOff,
        Startup,
        TestRequest,
        TestRunning,
        B,
        X,
        Z,
        R,
        Malfunction
    }

    public class AtcZBSSettings : ZusiRemoteObject
    {
        private readonly ObservableCollection<AtcSystemIndex> _oldSystems = new();
        private readonly AtcZBSTrainData _trainData = new();
        private bool? _stoerschalter;
        private bool? _hauptschalter;
        private bool? _luftabsperrhahn;
        private ZBSState _state;
        private ushort _indexOldSystem;
        private bool _taken;

        //---------------------------------------------------------------------
        public AtcZBSTrainData TrainData => _trainData;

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
        public ZBSState State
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
        public ushort IndexOldSystem
        {
            get => _indexOldSystem;
            private set
            {
                if (_indexOldSystem != value)
                {
                    _indexOldSystem = value;
                    RaisePropertyChanged(nameof(IndexOldSystem));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool Taken
        {
            get => _taken;
            private set
            {
                if (_taken != value)
                {
                    _taken = value;
                    RaisePropertyChanged(nameof(Taken));
                }
            }
        }

        //---------------------------------------------------------------------
        public ObservableCollection<AtcSystemIndex> OldSystems => _oldSystems;

        //---------------------------------------------------------------------
        public AtcZBSSettings()
        { }

        //---------------------------------------------------------------------
        internal AtcZBSSettings(IEnumerable<IZusiRemoteControlItem> items)
            : base(items)
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcZBSSettings z)
            {
                _oldSystems.Clear();

                foreach (IZusiRemoteControlItem item in z._receivedData)
                {
                    if (item is ZusiRemoteControlNode nn)
                    {
                        switch (nn.ID)
                        {
                            case 1:
                                _oldSystems.Add(CreateFromSource<AtcSystemIndex>(nn));
                                break;
                            case 2:
                                _trainData.Update(new AtcZBSTrainData(nn));
                                break;
                        }
                    }
                    else if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 3: // ZBS-Störschalter
                                Stoerschalter = a.GetValue<bool?>();
                                break;
                            case 4: // ZBS-Hauptschalter
                                Hauptschalter = a.GetValue<bool?>();
                                break;
                            case 5: // Luftabsperrhahn
                                Luftabsperrhahn = a.GetValue<bool?>();
                                break;
                            case 6: // Betriebszustand
                                State = (ZBSState)a.GetValue<ushort>();
                                break;
                            case 7: // Index Altsystem
                                IndexOldSystem = a.GetValue<ushort>();
                                break;
                            case 8: // Zugneustart
                                Taken = a.GetValue<bool>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

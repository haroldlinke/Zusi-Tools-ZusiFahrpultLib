using System.Collections.Generic;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public class AtcFahrsperreRunningData : ZusiRemoteObject
    {
        private bool _lm;
        private bool _lmForcedBraking;
        private uint _counterIntentionalPassing;
        private uint _counterUnintentionalPassing;

        //---------------------------------------------------------------------
        public bool LM
        {
            get => _lm;
            private set
            {
                if (_lm != value)
                {
                    _lm = value;
                    RaisePropertyChanged(nameof(LM));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMForcedBraking
        {
            get => _lmForcedBraking;
            private set
            {
                if (_lmForcedBraking != value)
                {
                    _lmForcedBraking = value;
                    RaisePropertyChanged(nameof(LMForcedBraking));
                }
            }
        }

        //---------------------------------------------------------------------
        public uint CounterIntentionalPassing
        {
            get => _counterIntentionalPassing;
            private set
            {
                if (_counterIntentionalPassing != value)
                {
                    _counterIntentionalPassing = value;
                    RaisePropertyChanged(nameof(CounterIntentionalPassing));
                }
            }
        }

        //---------------------------------------------------------------------
        public uint CounterUnintentionalPassing
        {
            get => _counterUnintentionalPassing;
            private set
            {
                if (_counterUnintentionalPassing != value)
                {
                    _counterUnintentionalPassing = value;
                    RaisePropertyChanged(nameof(CounterUnintentionalPassing));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcFahrsperreRunningData()
        { }

        //---------------------------------------------------------------------
        internal AtcFahrsperreRunningData(IEnumerable<IZusiRemoteControlItem> items)
            : base(items)
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcFahrsperreRunningData f)
            {
                foreach (IZusiRemoteControlItem item in f._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Melder an
                                LM = a.GetValue<bool>();
                                break;
                            case 2: // Zwangsbremsung
                                LMForcedBraking = a.GetValue<bool>();
                                break;
                            case 3: // Zählerstand gewollte Vorbeifahrt
                                CounterIntentionalPassing = a.GetValue<uint>();
                                break;
                            case 4: // Zählerstand ungweollte Vorbeifahrt
                                CounterUnintentionalPassing = a.GetValue<uint>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

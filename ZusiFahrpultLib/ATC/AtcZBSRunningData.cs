using System.Collections.Generic;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public enum ZBSReasonForcedBraking
    {
        None = 0,
        TopSpeedSupervision = 6,
        FunctionCheck = 7,
        EDPFailure = 10,
        StopOverriden = 21,
        BaliseMalfunction = 22,
        RollingSupervision = 23
    }

    public class AtcZBSRunningData : ZusiRemoteObject
    {
        //private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private ZBSState _state;
        private ZBSReasonForcedBraking _reasonForcedBraking;
        private AtcSystemIndex _oldSystemInfo;
        private ZBSReasonForcedBraking _internalReasonForcedBraking;
        private bool _lmU;
        private StatusMelder _melderG;
        private bool _lmS;
        private StatusMelder _melderA;
        private float _targetSpeed;
        private float _clearedSpeed;
        private bool _driveOnCommand;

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
        public ZBSReasonForcedBraking ReasonForcedBraking
        {
            get => _reasonForcedBraking;
            private set
            {
                if (_reasonForcedBraking != value)
                {
                    _reasonForcedBraking = value;
                    RaisePropertyChanged(nameof(ReasonForcedBraking));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcSystemIndex OldSystemInfo
        {
            get => _oldSystemInfo;
            private set
            {
                if (_oldSystemInfo != value)
                {
                    _oldSystemInfo = value;
                    RaisePropertyChanged(nameof(OldSystemInfo));
                }
            }
        }

        //---------------------------------------------------------------------
        public ZBSReasonForcedBraking InternalReasonForcedBraking
        {
            get => _internalReasonForcedBraking;
            private set
            {
                if (_internalReasonForcedBraking != value)
                {
                    _internalReasonForcedBraking = value;
                    RaisePropertyChanged(nameof(InternalReasonForcedBraking));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMU
        {
            get => _lmU;
            private set
            {
                if (_lmU != value)
                {
                    _lmU = value;
                    RaisePropertyChanged(nameof(LMU));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder MelderG
        {
            get => _melderG;
            private set
            {
                if (_melderG != value)
                {
                    _melderG = value;
                    RaisePropertyChanged(nameof(MelderG));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMS
        {
            get => _lmS;
            private set
            {
                if (_lmS != value)
                {
                    _lmS = value;
                    RaisePropertyChanged(nameof(LMS));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder MelderA
        {
            get => _melderA;
            private set
            {
                if (_melderA != value)
                {
                    _melderA = value;
                    RaisePropertyChanged(nameof(MelderA));
                }
            }
        }

        //---------------------------------------------------------------------
        public float TargetSpeed
        {
            get => _targetSpeed;
            private set
            {
                if (_targetSpeed != value)
                {
                    _targetSpeed = value;
                    RaisePropertyChanged(nameof(TargetSpeed));
                }
            }
        }

        //---------------------------------------------------------------------
        public float ClearedSpeed
        {
            get => _clearedSpeed;
            private set
            {
                if (_clearedSpeed != value)
                {
                    _clearedSpeed = value;
                    RaisePropertyChanged(nameof(ClearedSpeed));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool DriveOnCommand
        {
            get => _driveOnCommand;
            private set
            {
                if (_driveOnCommand != value)
                {
                    _driveOnCommand = value;
                    RaisePropertyChanged(nameof(DriveOnCommand));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcZBSRunningData()
        { }

        //---------------------------------------------------------------------
        internal AtcZBSRunningData(IEnumerable<IZusiRemoteControlItem> items)
            : base(items)
        { }

        //---------------------------------------------------------------------
        private static StatusMelder ToStatusMelder(byte value) => value switch
        {
            0 => StatusMelder.Off,
            1 => StatusMelder.On,
            2 => StatusMelder.Flashing,
            _ => StatusMelder.Unknown
        };

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcZBSRunningData z)
            {
                foreach (IZusiRemoteControlItem item in z._receivedData)
                {
                    if (item is ZusiRemoteControlNode nn)
                    {
                        switch (nn.ID)
                        {
                            case 3:
                                _oldSystemInfo = new AtcSystemIndex(nn);
                                break;
                        }
                    }
                    else if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // aktiver Betriebszustand
                                State = (ZBSState)a.GetValue<ushort>();
                                break;
                            case 2: // Grund der Zwangsbremsung
                                ReasonForcedBraking = (ZBSReasonForcedBraking)a.GetValue<ushort>();
                                break;
                            case 4: // Betriebszwangsbremsung
                                InternalReasonForcedBraking = (ZBSReasonForcedBraking)a.GetValue<ushort>();
                                break;
                            case 5: // Melder U
                                LMU = a.GetValue<bool>();
                                break;
                            case 6: // Melder G
                                MelderG = ToStatusMelder(a.GetValue<byte>()); // 0 aus, 1 an, 2 blinkt
                                break;
                            case 7: // Melder S
                                LMS = a.GetValue<bool>();
                                break;
                            case 8: // Melder A
                                MelderA = ToStatusMelder(a.GetValue<byte>()); // 0 aus, 1 an, 2 blinkt
                                break;
                            case 9: // Zielgeschwindigkeit in m/s
                                TargetSpeed = a.GetValue<float>();
                                break;
                            case 10: // Freigabegeschwindigkeit in m/s
                                ClearedSpeed = a.GetValue<float>();
                                break;
                            case 11: // Befehlsfahrt aktiv
                                DriveOnCommand = a.GetValue<bool>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

using System.Collections.Generic;
using System.Collections.ObjectModel;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public enum ETCSReasonForcedBraking
    {
        None = 0,
        VMaxMonitoring = 6,
        FunctionCheck = 7,
        ComputerFailure = 10,
        EmergencyStopOverride = 11,
        StopOverride = 15,
        RollBackMonitoring = 16,
        MissingAck = 17,
        RadioFailure = 18,
        BaliseMalfunction = 19,
        ManualLevelChange = 20
    }

    public enum TAFState
    {
        Inactive,
        Necessary,
        Requested,
        Acknowledged,
        Denied
    }

    public enum ETCSEmergencyCall
    {
        None,
        Bedingt,
        Unbedingt
    }

    public class AtcETCSRunningData : ZusiRemoteObject
    {
        private readonly ObservableCollection<AtcETCSPreviewPoint> _previewPoints = new();
        private ETCSLevel _level;
        private ETCSMode _mode;
        private ETCSReasonForcedBraking _reasonForcedBraking;
        private string _reasonForcedBrakingString;
        private AtcSystemIndex _stmInfo = new();
        private AtcETCSLevelAnnouncement _levelAnnouncement = new();
        private AtcETCSModeAnnouncement _modeAnnouncement = new();
        private AtcETCSRadio _radioState = new();
        private float _targetSpeed;
        private float _targetDistance;
        private float _distanceBreakpoint;
        private float _offSpeed;
        private float _desiredSpeed;
        private float _warningSpeed;
        private float _brakingSpeed;
        private float _forcedBrakingSpeed;
        private bool _brakingSpeedSupervision;
        private TAFState _tafState;
        private bool _override;
        private ETCSEmergencyCall _emergencyCall;
        private ETCSReasonForcedBraking _internalForcedBraking;
        private AtcETCSELOrder _elOrder = new();
        private AtcETCSFunctionCheck _functionCheck = new();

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
        public ETCSReasonForcedBraking ReasonForcedBraking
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
        public string ReasonForcedBrakingString
        {
            get => _reasonForcedBrakingString;
            private set
            {
                if (_reasonForcedBrakingString != value)
                {
                    _reasonForcedBrakingString = value;
                    RaisePropertyChanged(nameof(ReasonForcedBrakingString));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcSystemIndex STMInfo
        {
            get => _stmInfo;
            private set
            {
                if (_stmInfo != value)
                {
                    _stmInfo = value;
                    RaisePropertyChanged(nameof(STMInfo));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcETCSLevelAnnouncement LevelAnnouncement
        {
            get => _levelAnnouncement;
            private set
            {
                if (_levelAnnouncement != value)
                {
                    _levelAnnouncement = value;
                    RaisePropertyChanged(nameof(LevelAnnouncement));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcETCSModeAnnouncement ModeAnnouncement
        {
            get => _modeAnnouncement;
            private set
            {
                if (_modeAnnouncement != value)
                {
                    _modeAnnouncement = value;
                    RaisePropertyChanged(nameof(ModeAnnouncement));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcETCSRadio RadioState
        {
            get => _radioState;
            private set
            {
                if (_radioState != value)
                {
                    _radioState = value;
                    RaisePropertyChanged(nameof(RadioState));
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
        public float TargetDistance
        {
            get => _targetDistance;
            private set
            {
                if (_targetDistance != value)
                {
                    _targetDistance = value;
                    RaisePropertyChanged(nameof(TargetDistance));
                }
            }
        }

        //---------------------------------------------------------------------
        public float DistanceBreakpoint
        {
            get => _distanceBreakpoint;
            private set
            {
                if (_distanceBreakpoint != value)
                {
                    _distanceBreakpoint = value;
                    RaisePropertyChanged(nameof(DistanceBreakpoint));
                }
            }
        }

        //---------------------------------------------------------------------
        public float OffSpeed
        {
            get => _offSpeed;
            private set
            {
                if (_offSpeed != value)
                {
                    _offSpeed = value;
                    RaisePropertyChanged(nameof(OffSpeed));
                }
            }
        }

        //---------------------------------------------------------------------
        public float DesiredSpeed
        {
            get => _desiredSpeed;
            private set
            {
                if (_desiredSpeed != value)
                {
                    _desiredSpeed = value;
                    RaisePropertyChanged(nameof(DesiredSpeed));
                }
            }
        }

        //---------------------------------------------------------------------
        public float WarningSpeed
        {
            get => _warningSpeed;
            private set
            {
                if (_warningSpeed != value)
                {
                    _warningSpeed = value;
                    RaisePropertyChanged(nameof(WarningSpeed));
                }
            }
        }

        //---------------------------------------------------------------------
        public float BrakingSpeed
        {
            get => _brakingSpeed;
            private set
            {
                if (_brakingSpeed != value)
                {
                    _brakingSpeed = value;
                    RaisePropertyChanged(nameof(BrakingSpeed));
                }
            }
        }

        //---------------------------------------------------------------------
        public float ForcedBrakingSpeed
        {
            get => _forcedBrakingSpeed;
            private set
            {
                if (_forcedBrakingSpeed != value)
                {
                    _forcedBrakingSpeed = value;
                    RaisePropertyChanged(nameof(ForcedBrakingSpeed));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool BrakingSpeedSupervision
        {
            get => _brakingSpeedSupervision;
            private set
            {
                if (_brakingSpeedSupervision != value)
                {
                    _brakingSpeedSupervision = value;
                    RaisePropertyChanged(nameof(BrakingSpeedSupervision));
                }
            }
        }

        //---------------------------------------------------------------------
        public TAFState TAFState
        {
            get => _tafState;
            private set
            {
                if (_tafState != value)
                {
                    _tafState = value;
                    RaisePropertyChanged(nameof(TAFState));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool Override
        {
            get => _override;
            private set
            {
                if (_override != value)
                {
                    _override = value;
                    RaisePropertyChanged(nameof(Override));
                }
            }
        }

        //---------------------------------------------------------------------
        public ETCSEmergencyCall EmergencyCall
        {
            get => _emergencyCall;
            private set
            {
                if (_emergencyCall != value)
                {
                    _emergencyCall = value;
                    RaisePropertyChanged(nameof(EmergencyCall));
                }
            }
        }

        //---------------------------------------------------------------------
        public ETCSReasonForcedBraking InternalForcedBraking
        {
            get => _internalForcedBraking;
            private set
            {
                if (_internalForcedBraking != value)
                {
                    _internalForcedBraking = value;
                    RaisePropertyChanged(nameof(InternalForcedBraking));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcETCSELOrder ELOrder
        {
            get => _elOrder;
            private set
            {
                if (_elOrder != value)
                {
                    _elOrder = value;
                    RaisePropertyChanged(nameof(ELOrder));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcETCSFunctionCheck FunctionCheck
        {
            get => _functionCheck;
            private set
            {
                if (_functionCheck != value)
                {
                    _functionCheck = value;
                    RaisePropertyChanged(nameof(FunctionCheck));
                }
            }
        }

        //---------------------------------------------------------------------
        public ObservableCollection<AtcETCSPreviewPoint> PreviewPoints => _previewPoints;

        //---------------------------------------------------------------------
        public AtcETCSRunningData()
        { }

        //---------------------------------------------------------------------
        internal AtcETCSRunningData(IEnumerable<IZusiRemoteControlItem> items)
            : base(items)
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcETCSRunningData r)
            {
                _previewPoints.Clear();

                foreach (IZusiRemoteControlItem item in r._receivedData)
                {
                    if (item is ZusiRemoteControlNode nn)
                    {
                        switch (nn.ID)
                        {
                            case 5: // STM-Systeme
                                _stmInfo.Update(new AtcSystemIndex(nn));
                                break;
                            case 6: // Zugdaten
                                _levelAnnouncement.Update(new AtcETCSLevelAnnouncement(nn));
                                break;
                            case 7: // special
                                _modeAnnouncement.Update(new AtcETCSModeAnnouncement(nn));
                                break;
                            case 8: // special
                                _radioState.Update(new AtcETCSRadio(nn));
                                break;
                            case 18: // special
                                _previewPoints.Add(CreateFromSource<AtcETCSPreviewPoint>(nn));
                                break;
                            case 23: // ETCS-EL-Auftrag
                                _elOrder.Update(new AtcETCSELOrder(nn));
                                break;
                            case 24: // ETCS-Funktionsprüfung
                                _functionCheck.Update(new AtcETCSFunctionCheck(nn));
                                break;
                        }
                    }
                    else if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // ETCS-Level
                                Level = (ETCSLevel)a.GetValue<ushort>();
                                break;
                            case 2: // ETCS-Mode
                                Mode = (ETCSMode)a.GetValue<ushort>();
                                break;
                            case 3: // Grund der Zwangsbremsung
                                ReasonForcedBraking = (ETCSReasonForcedBraking)a.GetValue<ushort>();
                                break;
                            case 4: // Grund der Zwangsbremsung (Text)
                                ReasonForcedBrakingString = a.GetValue<string>();
                                break;
                            case 9: // Zielgeschwindigkeit in m/s
                                TargetSpeed = a.GetValue<float>();
                                break;
                            case 10: // Zielweg in m
                                TargetDistance = a.GetValue<float>();
                                break;
                            case 11: // Abstand Bremseinsatzpunkt in m
                                DistanceBreakpoint = a.GetValue<float>();
                                break;
                            case 12: // Entlassungsgeschwindigkeit in m/s
                                OffSpeed = a.GetValue<float>();
                                break;
                            case 13: // Sollgeschwindigkeit in m/s
                                DesiredSpeed = a.GetValue<float>();
                                break;
                            case 14: // Warngeschwindigkeit in m/s
                                WarningSpeed = a.GetValue<float>();
                                break;
                            case 15: // Bremsgeschwindigkeit in m/s
                                BrakingSpeed = a.GetValue<float>();
                                break;
                            case 16: // Zwangsbremsgeschwindigkeit in m/s
                                ForcedBrakingSpeed = a.GetValue<float>();
                                break;
                            case 17: // Bremskurve läuft ab
                                BrakingSpeedSupervision = a.GetValue<bool>();
                                break;
                            case 19: // TAF-Status
                                TAFState = (TAFState)a.GetValue<byte>();
                                break;
                            case 20: // Override aktive
                                Override = a.GetValue<bool>();
                                break;
                            case 21: // Nothalt-Status
                                EmergencyCall = (ETCSEmergencyCall)a.GetValue<byte>();
                                break;
                            case 22: // Betriebszwangsbremsung
                                InternalForcedBraking = (ETCSReasonForcedBraking)a.GetValue<ushort>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

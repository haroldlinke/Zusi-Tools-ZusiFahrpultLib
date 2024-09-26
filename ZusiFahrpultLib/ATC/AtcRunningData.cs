using log4net;
using System;
using System.Collections.Generic;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum StatusTrainControl
    {
        Off,
        Disturbed,
        PressureUnderflow,
        RequestData,
        Regular,
        Test,
        TestExpectAck
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum ReasonForcedBraking
    {
        None = 0,
        Wachsam = 1,
        Check1000Hz = 2,
        Check500Hz = 3,
        Check2000Hz = 4,
        NoStopAfterFree = 5,
        VMaxOverflow = 6,
        Test = 7,
        Free500Hz = 8,
        PassedLZBStop = 9,
        LZBComputerFailed = 10,
        PassedLZBEmergencyStop = 11,
        TransmitFailed = 12,
        SpeedingAfterFail = 13,
        DirectionSwitch = 14,
        LZBRollBackMonitor = 25,
        LZB200AfterCommand40 = 26
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum StatusIndusiHupe
    {
        Aus,
        Ein,
        Zwangsbremsung
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum ATCMelderbild
    {
        Normal,
        _1000HzAfter700m,
        Restrictive,
        Restrictive_1000Hz,
        Restrictive_500Hz,
        CompletedAfterLZBTransmitFail
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum ATCLZBStatus
    {
        Off,
        Normal,
        EmergencyStop,
        StopOverrun,
        EDPFailure,
        FollowOrder,
        FunctionCheck
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum ATCLZBOrderStatus
    {
        Started,
        Acknowledged,
        DriveByView
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum ATCLZBEmergencyStopStatus
    {
        Received,
        Overrun,
        Cancelled
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum ATCLZBMalfunctionStatus
    {
        Cold,
        CommandFlashing,
        CommandOn
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum ATCLZBELOrderStatus
    {
        Undefined,
        MainSwitchOff,
        PantographsDown
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    // 2.A.65.1.3
    public sealed class AtcRunningData : ZusiRemoteObject
    {
        private static readonly ILog _log = LogManager.GetLogger(typeof(AtcRunningData));

        private StatusTrainControl _status;
        private ReasonForcedBraking _reasonForcedBraking;
        private string _reasonForcedBrakingString;
        private bool _lm1000Hz;
        private bool _lmU;
        private bool _lmM;
        private bool _lmO;
        private StatusIndusiHupe _hupe;
        private bool _lm500Hz;
        private bool _lmBefehl;
        private StatusMelder _lmStatus500Hz;
        private StatusMelder _lmStatus1000Hz;
        private StatusMelder _lmStatusO;
        private StatusMelder _lmStatusM;
        private StatusMelder _lmStatusU;
        private StatusMelder _lmStatusBefehl;
        // PZB90
        private ATCMelderbild _info;
        // S-Bahn
        private bool _lmZugartLinks;
        private bool _lmZugart65;
        private bool _lmZugartRechts;
        private StatusMelder _lmStatusZugartLinks;
        private StatusMelder _lmStatusZugart65;
        private StatusMelder _lmStatusZugartRechts;
        // LZB
        private ATCLZBOrderStatus _endProcess;
        private bool _reservedOrder;
        private ATCLZBOrderStatus _wrongSideOrder;
        private ATCLZBOrderStatus _cautionOrder;
        private bool _overrideStopOnCommand;
        private readonly AtcLZBTransmissionFailure _transmissionFailure = new();
        private ATCLZBEmergencyStopStatus _emergencyStop;
        private ATCLZBMalfunctionStatus _malfunction;
        private ATCLZBELOrderStatus _elOrder;
        private readonly AtcLZBFunctionCheck _functionCheck = new();
        private ATCLZBStatus _lzbStatus;
        private bool _lmH;
        private bool _lmE40;
        private bool _lmEnde;
        private bool _lmB;
        private bool _lmUe;
        private bool _lmG;
        private bool _lmEL;
        private bool _lmV40;
        private bool _lmS;
        private bool _lmStoer;
        private StatusMelder _lmStatusH;
        private StatusMelder _lmStatusE40;
        private StatusMelder _lmStatusEnde;
        private StatusMelder _lmStatusB;
        private StatusMelder _lmStatusUe;
        private StatusMelder _lmStatusEL;
        private StatusMelder _lmStatusV40;
        private StatusMelder _lmStatusS;
        private float _targetSpeed;
        private float _desiredSpeed;
        private float _distance;
        private StatusMelder _melderG;
        private StatusMelder _melderStoer;
        private bool _cirElke;
        private bool _mfa;
        private bool _hz1000Applied;
        private bool _hz500Applied;
        private bool _hz2000Applied;

        //---------------------------------------------------------------------
        public StatusTrainControl Status
        {
            get => _status;
            private set
            {
                if (_status != value)
                {
                    _status = value;
                    RaisePropertyChanged(nameof(Status));
                }
            }
        }

        //---------------------------------------------------------------------
        public ReasonForcedBraking ReasonForcedBraking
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
        public bool LM1000Hz
        {
            get => _lm1000Hz;
            private set
            {
                if (_lm1000Hz != value)
                {
                    _lm1000Hz = value;
                    RaisePropertyChanged(nameof(LM1000Hz));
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
        public bool LMM
        {
            get => _lmM;
            private set
            {
                if (_lmM != value)
                {
                    _lmM = value;
                    RaisePropertyChanged(nameof(LMM));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMO
        {
            get => _lmO;
            private set
            {
                if (_lmO != value)
                {
                    _lmO = value;
                    RaisePropertyChanged(nameof(LMO));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusIndusiHupe Hupe
        {
            get => _hupe;
            private set
            {
                if (_hupe != value)
                {
                    _hupe = value;
                    RaisePropertyChanged(nameof(Hupe));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LM500Hz
        {
            get => _lm500Hz;
            private set
            {
                if (_lm500Hz != value)
                {
                    _lm500Hz = value;

                    RaisePropertyChanged(nameof(LM500Hz));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMBefehl
        {
            get => _lmBefehl;
            private set
            {
                if (_lmBefehl != value)
                {
                    _lmBefehl = value;
                    RaisePropertyChanged(nameof(LMBefehl));
                }
            }
        }

        //---------------------------------------------------------------------
        public ATCMelderbild Info
        {
            get => _info;
            private set
            {
                if (_info != value)
                {
                    _info = value;
                    RaisePropertyChanged(nameof(Info));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMZugart65
        {
            get => _lmZugart65;
            private set
            {
                if (_lmZugart65 != value)
                {
                    _lmZugart65 = value;
                    RaisePropertyChanged(nameof(LMZugart65));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMZugartLinks
        {
            get => _lmZugartLinks;
            private set
            {
                if (_lmZugartLinks != value)
                {
                    _lmZugartLinks = value;
                    RaisePropertyChanged(nameof(LMZugartLinks));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMZugartRechts
        {
            get => _lmZugartRechts;
            private set
            {
                if (_lmZugartRechts != value)
                {
                    _lmZugartRechts = value;
                    RaisePropertyChanged(nameof(LMZugartRechts));
                }
            }
        }

        //---------------------------------------------------------------------
        public ATCLZBOrderStatus EndProcess
        {
            get => _endProcess;
            set
            {
                if (_endProcess != value)
                {
                    _endProcess = value;
                    RaisePropertyChanged(nameof(EndProcess));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool ReservedOrder
        {
            get => _reservedOrder;
            private set
            {
                if (_reservedOrder != value)
                {
                    _reservedOrder = value;
                    RaisePropertyChanged(nameof(ReservedOrder));
                }
            }
        }

        //---------------------------------------------------------------------
        public ATCLZBOrderStatus WrongSideOrder
        {
            get => _wrongSideOrder;
            set
            {
                if (_wrongSideOrder != value)
                {
                    _wrongSideOrder = value;
                    RaisePropertyChanged(nameof(WrongSideOrder));
                }
            }
        }

        //---------------------------------------------------------------------
        public ATCLZBOrderStatus CautionOrder
        {
            get => _cautionOrder;
            set
            {
                if (_cautionOrder != value)
                {
                    _cautionOrder = value;
                    RaisePropertyChanged(nameof(CautionOrder));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool OverrideStopOnCommand
        {
            get => _overrideStopOnCommand;
            private set
            {
                if (_overrideStopOnCommand != value)
                {
                    _overrideStopOnCommand = value;
                    RaisePropertyChanged(nameof(OverrideStopOnCommand));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcLZBTransmissionFailure TransmissionFailure => _transmissionFailure;

        //---------------------------------------------------------------------
        public ATCLZBEmergencyStopStatus EmergencyStop
        {
            get => _emergencyStop;
            set
            {
                if (_emergencyStop != value)
                {
                    _emergencyStop = value;
                    RaisePropertyChanged(nameof(EmergencyStop));
                }
            }
        }

        //---------------------------------------------------------------------
        public ATCLZBMalfunctionStatus Malfunction
        {
            get => _malfunction;
            set
            {
                if (_malfunction != value)
                {
                    _malfunction = value;
                    RaisePropertyChanged(nameof(Malfunction));
                }
            }
        }

        //---------------------------------------------------------------------
        public ATCLZBELOrderStatus ELOrder
        {
            get => _elOrder;
            set
            {
                if (_elOrder != value)
                {
                    _elOrder = value;
                    RaisePropertyChanged(nameof(ELOrder));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcLZBFunctionCheck FunctionCheck => _functionCheck;

        //---------------------------------------------------------------------
        public ATCLZBStatus LZBStatus
        {
            get => _lzbStatus;
            private set
            {
                if (_lzbStatus != value)
                {
                    _lzbStatus = value;
                    RaisePropertyChanged(nameof(LZBStatus));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMH
        {
            get => _lmH;
            private set
            {
                if (_lmH != value)
                {
                    _lmH = value;
                    RaisePropertyChanged(nameof(LMH));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LME40
        {
            get => _lmE40;
            private set
            {
                if (_lmE40 != value)
                {
                    _lmE40 = value;
                    RaisePropertyChanged(nameof(LME40));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMEnde
        {
            get => _lmEnde;
            private set
            {
                if (_lmEnde != value)
                {
                    _lmEnde = value;
                    RaisePropertyChanged(nameof(LMEnde));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMB
        {
            get => _lmB;
            private set
            {
                if (_lmB != value)
                {
                    _lmB = value;
                    RaisePropertyChanged(nameof(LMB));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMUe
        {
            get => _lmUe;
            private set
            {
                if (_lmUe != value)
                {
                    _lmUe = value;
                    RaisePropertyChanged(nameof(LMUe));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMG
        {
            get => _lmG;
            private set
            {
                if (_lmG != value)
                {
                    _lmG = value;
                    RaisePropertyChanged(nameof(LMG));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMEL
        {
            get => _lmEL;
            private set
            {
                if (_lmEL != value)
                {
                    _lmEL = value;
                    RaisePropertyChanged(nameof(LMEL));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMV40
        {
            get => _lmV40;
            private set
            {
                if (_lmV40 != value)
                {
                    _lmV40 = value;
                    RaisePropertyChanged(nameof(LMV40));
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
        public bool LMStoer
        {
            get => _lmStoer;
            private set
            {
                if (_lmStoer != value)
                {
                    _lmStoer = value;
                    RaisePropertyChanged(nameof(LMStoer));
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
        public float Distance
        {
            get => _distance;
            private set
            {
                if (_distance != value)
                {
                    _distance = value;
                    RaisePropertyChanged(nameof(Distance));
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
                    RaisePropertyChanged(nameof(LMG));
                    RaisePropertyChanged(nameof(MelderG));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder MelderStoer
        {
            get => _melderStoer;
            private set
            {
                if (_melderStoer != value)
                {
                    _melderStoer = value;
                    RaisePropertyChanged(nameof(LMStoer));
                    RaisePropertyChanged(nameof(MelderStoer));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool CirElke
        {
            get => _cirElke;
            private set
            {
                if (_cirElke != value)
                {
                    _cirElke = value;
                    RaisePropertyChanged(nameof(CirElke));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool MFA
        {
            get => _mfa;
            private set
            {
                if (_mfa != value)
                {
                    _mfa = value;
                    RaisePropertyChanged(nameof(MFA));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool Hz1000Applied
        {
            get => _hz1000Applied;
            private set
            {
                if (_hz1000Applied != value)
                {
                    _hz1000Applied = value;
                    RaisePropertyChanged(nameof(Hz1000Applied));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool Hz500Applied
        {
            get => _hz500Applied;
            private set
            {
                if (_hz500Applied != value)
                {
                    _hz500Applied = value;
                    RaisePropertyChanged(nameof(Hz500Applied));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool Hz2000Applied
        {
            get => _hz2000Applied;
            private set
            {
                if (_hz2000Applied != value)
                {
                    _hz2000Applied = value;
                    RaisePropertyChanged(nameof(Hz2000Applied));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatus500Hz
        {
            get => _lmStatus500Hz;
            private set
            {
                if (_lmStatus500Hz != value)
                {
                    _lmStatus500Hz = value;
                    RaisePropertyChanged(nameof(LmStatus500Hz));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatus1000Hz
        {
            get => _lmStatus1000Hz;
            private set
            {
                if (_lmStatus1000Hz != value)
                {
                    _lmStatus1000Hz = value;
                    RaisePropertyChanged(nameof(LmStatus1000Hz));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatusO
        {
            get => _lmStatusO;
            private set
            {
                if (_lmStatusO != value)
                {
                    _lmStatusO = value;
                    RaisePropertyChanged(nameof(LmStatusO));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatusM
        {
            get => _lmStatusM;
            private set
            {
                if (_lmStatusM != value)
                {
                    _lmStatusM = value;
                    RaisePropertyChanged(nameof(LmStatusM));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatusU
        {
            get => _lmStatusU;
            private set
            {
                if (_lmStatusU != value)
                {
                    _lmStatusU = value;
                    RaisePropertyChanged(nameof(LmStatusU));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatusBefehl
        {
            get => _lmStatusBefehl;
            private set
            {
                if (_lmStatusBefehl != value)
                {
                    _lmStatusBefehl = value;
                    RaisePropertyChanged(nameof(LmStatusBefehl));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatusZugartLinks
        {
            get => _lmStatusZugartLinks;
            private set
            {
                if (_lmStatusZugartLinks != value)
                {
                    _lmStatusZugartLinks = value;
                    RaisePropertyChanged(nameof(LmStatusZugartLinks));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatusZugart65
        {
            get => _lmStatusZugart65;
            private set
            {
                if (_lmStatusZugart65 != value)
                {
                    _lmStatusZugart65 = value;
                    RaisePropertyChanged(nameof(LmStatusZugart65));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatusZugartRechts
        {
            get => _lmStatusZugartRechts;
            private set
            {
                if (_lmStatusZugartRechts != value)
                {
                    _lmStatusZugartRechts = value;
                    RaisePropertyChanged(nameof(LmStatusZugartRechts));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatusH
        {
            get => _lmStatusH;
            private set
            {
                if (_lmStatusH != value)
                {
                    _lmStatusH = value;
                    RaisePropertyChanged(nameof(LmStatusH));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatusE40
        {
            get => _lmStatusE40;
            private set
            {
                if (_lmStatusE40 != value)
                {
                    _lmStatusE40 = value;
                    RaisePropertyChanged(nameof(LmStatusE40));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatusEnde
        {
            get => _lmStatusEnde;
            private set
            {
                if (_lmStatusEnde != value)
                {
                    _lmStatusEnde = value;
                    RaisePropertyChanged(nameof(LmStatusEnde));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatusB
        {
            get => _lmStatusB;
            private set
            {
                if (_lmStatusB != value)
                {
                    _lmStatusB = value;
                    RaisePropertyChanged(nameof(LmStatusB));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatusUe
        {
            get => _lmStatusUe;
            private set
            {
                if (_lmStatusUe != value)
                {
                    _lmStatusUe = value;
                    RaisePropertyChanged(nameof(LmStatusUe));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatusEL
        {
            get => _lmStatusEL;
            private set
            {
                if (_lmStatusEL != value)
                {
                    _lmStatusEL = value;
                    RaisePropertyChanged(nameof(LmStatusEL));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatusV40
        {
            get => _lmStatusV40;
            private set
            {
                if (_lmStatusV40 != value)
                {
                    _lmStatusV40 = value;
                    RaisePropertyChanged(nameof(LmStatusV40));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LmStatusS
        {
            get => _lmStatusS;
            private set
            {
                if (_lmStatusS != value)
                {
                    _lmStatusS = value;
                    RaisePropertyChanged(nameof(LmStatusS));
                }
            }
        }

        //---------------------------------------------------------------------
        internal AtcRunningData()
        { }

        //---------------------------------------------------------------------
        internal AtcRunningData(IEnumerable<IZusiRemoteControlItem> items)
            : base(items)
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcRunningData runningData)
            {
                foreach (IZusiRemoteControlItem item in runningData._receivedData)
                {
                    if (item is ZusiRemoteControlNode n)
                    {
                        switch (n.ID)
                        {
                            case 14:    // Ende-Verfahren läuft
                                EndProcess = (ATCLZBOrderStatus)n.GetSimpleValue();
                                break;
                            case 15:    // Ersatzauftrag aktiv
                                ReservedOrder = true;
                                break;
                            case 16:    // Falschfahrauftrag aktiv
                                WrongSideOrder = (ATCLZBOrderStatus)n.GetSimpleValue();
                                break;
                            case 17:    // Vorsichtauftrag aktiv
                                CautionOrder = (ATCLZBOrderStatus)n.GetSimpleValue();
                                break;
                            case 18:    // Fahrt über LZB-Halt per Befehl
                                OverrideStopOnCommand = true;
                                break;
                            case 19:
                                _transmissionFailure.Update(new AtcLZBTransmissionFailure(n));
                                break;
                            case 20:
                                EmergencyStop = (ATCLZBEmergencyStopStatus)n.GetSimpleValue();
                                break;
                            case 21:
                                Malfunction = (ATCLZBMalfunctionStatus)n.GetSimpleValue();
                                break;
                            case 22:
                                ELOrder = (ATCLZBELOrderStatus)n.GetSimpleValue();
                                break;
                            case 40:
                                _functionCheck.Update(new AtcLZBFunctionCheck(n));
                                break;
                        }
                    }
                    else if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        try
                        {
                            switch (a.ID)
                            {
                                case 2: // Status
                                    Status = (StatusTrainControl)a.GetValue<ushort>();
                                    break;
                                case 3: // Grund Zwangsbremsung
                                    ReasonForcedBraking = (ReasonForcedBraking)a.GetValue<ushort>();
                                    break;
                                case 4: // Grund Zwangsbremsung
                                    ReasonForcedBrakingString = a.GetValue<string>();
                                    break;
                                case 5: // Melder 1000Hz
                                    LM1000Hz = a.GetValue<bool>();
                                    break;
                                case 6: // Zugart-Melder U
                                    LMU = a.GetValue<bool>();
                                    break;
                                case 7: // Zugart-Melder M
                                    LMM = a.GetValue<bool>();
                                    break;
                                case 8: // Zugart-Melder O
                                    LMO = a.GetValue<bool>();
                                    break;
                                case 9: // Indusi-Hupe
                                    Hupe = (StatusIndusiHupe)a.GetValue<byte>();
                                    break;
                                //
                                case 10: // (0A) Melder 500Hz
                                    LM500Hz = a.GetValue<bool>();
                                    break;
                                case 11: // (0B) Melder Befehl
                                    LMBefehl = a.GetValue<bool>();
                                    break;
                                case 12: // (0C) Zusatzinfo Melderbild
                                    Info = (ATCMelderbild)a.GetValue<byte>();
                                    break;
                                case 13:    // (0D) LZB-Zustand
                                    LZBStatus = (ATCLZBStatus)a.GetValue<ushort>();
                                    break;
                                case 23:    // (17) Melder H an
                                    LMH = a.GetValue<bool>();
                                    break;
                                case 24: // (18) Melder E40 an
                                    LME40 = a.GetValue<bool>();
                                    break;
                                case 25: // (19) Melder Ende an
                                    LMEnde = a.GetValue<bool>();
                                    break;
                                case 26: // (1A) Melder B an
                                    LMB = a.GetValue<bool>();
                                    break;
                                case 27: // (1B) Melder Ü an
                                    LMUe = a.GetValue<bool>();
                                    break;
                                case 28: // (1C) Melder G an
                                    LMG = a.GetValue<bool>();
                                    break;
                                case 29: // (1D) Melder EL an
                                    LMEL = a.GetValue<bool>();
                                    break;
                                case 30: // (1E) Melder V40 an
                                    LMV40 = a.GetValue<bool>();
                                    break;
                                case 31: // (1F) Melder S an
                                    LMS = a.GetValue<bool>();
                                    break;
                                case 32: // (20) Melder Prüf/Stör an
                                    LMStoer = a.GetValue<bool>();
                                    break;
                                case 33: // (21) Sollgeschwindigkeit
                                    DesiredSpeed = a.GetValue<float>();
                                    break;
                                case 34: // (22) Zielgeschwindigkeit
                                    TargetSpeed = a.GetValue<float>();
                                    break;
                                case 35: // (23) Zielweg in m
                                    Distance = a.GetValue<float>();
                                    break;
                                case 36: // (24) Status Melder G
                                    MelderG = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 37: // (25) Status Melder Prüf/Stör
                                    MelderStoer = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 38: // (26) CIR-ELKE
                                    CirElke = a.GetValue<bool>();
                                    break;
                                case 39: // (27) Anzeigemodus
                                    MFA = a.GetValue<bool>();
                                    break;
                                // (28) 40 fehlt
                                case 41: // (29) Melder Zugart links
                                    LMZugartLinks = a.GetValue<bool>();
                                    break;
                                case 42: // (2A) Melder Zugart 65
                                    LMZugart65 = a.GetValue<bool>();
                                    break;
                                case 43: // (2B) Melder Zugart rechts
                                    LMZugartRechts = a.GetValue<bool>();
                                    break;
                                case 44: // (2C) 1000 Hz-Beeinflussung erfolgt
                                    Hz1000Applied = a.GetValue<bool>();
                                    break;
                                case 45: // (2D) 500 Hz-Beeinflussung erfolgt
                                    Hz500Applied = a.GetValue<bool>();
                                    break;
                                case 46: // (2E) 2000 Hz-Beeinflussung erfolgt
                                    Hz2000Applied = a.GetValue<bool>();
                                    break;
                                case 47: // (2F) Status Melder 1000 Hz
                                    LmStatus1000Hz = (StatusMelder)a.GetValue<byte>();
                                    break;
                                //
                                case 48: // (30) Status Melder "Zugart O"
                                    LmStatusO = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 49: // (31) Status Melder "Zugart M"
                                    LmStatusM = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 50: // (32) Status Melder "Zugart U"
                                    LmStatusU = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 51: // (33) Status Melder "500 Hz"
                                    LmStatus500Hz = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 52: // (34) Status Melder "Befehl"
                                    LmStatusBefehl = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 53: // (35) Status Melder "Zugart rechts"
                                    LmStatusZugartRechts = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 54: // (36) Status Melder "Zugart 65"
                                    LmStatusZugart65 = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 55: // (37) Status Melder "Zugart links"
                                    LmStatusZugartLinks = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 56: // (38) Status Melder "H"
                                    LmStatusH = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 57: // (39) Status Melder "E40"
                                    LmStatusE40 = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 58: // (3A) Status Melder "Ende"
                                    LmStatusEnde = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 59: // (3B) Status Melder "B"
                                    LmStatusB = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 60: // (3C) Status Melder "Ü"
                                    LmStatusUe = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 61: // (3D) Status Melder "EL"
                                    LmStatusEL = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 62: // (3E) Status Melder "V40"
                                    LmStatusV40 = (StatusMelder)a.GetValue<byte>();
                                    break;
                                case 63: // (3F) Status Melder "S"
                                    LmStatusS = (StatusMelder)a.GetValue<byte>();
                                    break;
                            }
                        }
                        catch (Exception ex)
                        {
                            _log.ErrorFormat("reading attr {0}:", a.UniqueID);
                            _log.Error(ex.ToString());
                        }
                    }
                }
            }
        }
    }
}

using System.Collections.Generic;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    public class AtcZUBRunningData : ZusiRemoteObject
    {
        //private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private bool _lmGNT;
        private bool _lmGNT_U;
        private bool _lmGNT_G;
        private bool _lmGNT_S;
        private bool _lmGNT_Gst;
        private bool _lmGNT_GstStoer;
        private bool? _melderGNT_U;
        private bool? _melderGNT_G;
        private bool? _melderGNT_S;
        private ReasonForcedBraking _reasonForcedBraking;
        private bool _internalForcedBraking;

        //---------------------------------------------------------------------
        public bool LMGNT
        {
            get => _lmGNT;
            private set
            {
                if (_lmGNT != value)
                {
                    _lmGNT = value;
                    RaisePropertyChanged(nameof(LMGNT));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMGNT_U
        {
            get => _lmGNT_U;
            private set
            {
                if (_lmGNT_U != value)
                {
                    _lmGNT_U = value;
                    RaisePropertyChanged(nameof(LMGNT_U));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMGNT_G
        {
            get => _lmGNT_G;
            private set
            {
                if (_lmGNT_G != value)
                {
                    _lmGNT_G = value;
                    RaisePropertyChanged(nameof(LMGNT_G));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMGNT_S
        {
            get => _lmGNT_S;
            private set
            {
                if (_lmGNT_S != value)
                {
                    _lmGNT_S = value;
                    RaisePropertyChanged(nameof(LMGNT_S));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMGNT_Gst
        {
            get => _lmGNT_Gst;
            private set
            {
                if (_lmGNT_Gst != value)
                {
                    _lmGNT_Gst = value;
                    RaisePropertyChanged(nameof(LMGNT_Gst));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMGNT_GstStoer
        {
            get => _lmGNT_GstStoer;
            private set
            {
                if (_lmGNT_GstStoer != value)
                {
                    _lmGNT_GstStoer = value;
                    RaisePropertyChanged(nameof(LMGNT_GstStoer));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool? MelderGNT_U
        {
            get => _melderGNT_U;
            private set
            {
                if (_melderGNT_U != value)
                {
                    _melderGNT_U = value;
                    RaisePropertyChanged(nameof(MelderGNT_U));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool? MelderGNT_G
        {
            get => _melderGNT_G;
            private set
            {
                if (_melderGNT_G != value)
                {
                    _melderGNT_G = value;
                    RaisePropertyChanged(nameof(MelderGNT_G));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool? MelderGNT_S
        {
            get => _melderGNT_S;
            private set
            {
                if (_melderGNT_S != value)
                {
                    _melderGNT_S = value;
                    RaisePropertyChanged(nameof(MelderGNT_S));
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
        public bool InternalForcedBraking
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
        public AtcZUBRunningData()
        { }

        //---------------------------------------------------------------------
        internal AtcZUBRunningData(IEnumerable<IZusiRemoteControlItem> items)
            : base(items)
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcZUBRunningData z)
            {
                foreach (IZusiRemoteControlItem item in z._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Melder GNT
                                LMGNT = a.GetValue<bool>();
                                break;
                            case 2: // Melder GNT U
                                LMGNT_U = a.GetValue<bool>();
                                break;
                            case 3: // Melder GNT G
                                LMGNT_G = a.GetValue<bool>();
                                break;
                            case 4: // Melder GNT S
                                LMGNT_S = a.GetValue<bool>();
                                break;
                            case 5: // Melder GNT Gst
                                LMGNT_Gst = a.GetValue<bool>();
                                break;
                            case 6: // Melder GNT Gst Stör
                                LMGNT_GstStoer = a.GetValue<bool>();
                                break;
                            case 7: // Status Melder GNT U
                                MelderGNT_U = a.GetValue<bool?>();
                                break;
                            case 8: // Status Melder GNT G
                                MelderGNT_G = a.GetValue<bool?>();
                                break;
                            case 9: // Status Melder GNT S
                                MelderGNT_S = a.GetValue<bool?>();
                                break;
                            case 10: // Grund Zwangsbremsung
                                ReasonForcedBraking = (ReasonForcedBraking)a.GetValue<ushort>();
                                break;
                            case 11: // Betriebszwangsbremsung aktiv
                                InternalForcedBraking = a.GetValue<bool>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

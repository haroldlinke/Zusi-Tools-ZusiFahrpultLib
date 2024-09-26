#define LOGGING

using log4net;
using Sovoma;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;
using ZusiFahrpultLib.ZusiRemote;
using ZusiKlassenLib.Vehicle;

namespace ZusiFahrpultLib
{
    public enum StatusTuer
    {
        Unknown = -1,
        Closed,
        Opening,
        Offen,
        PassExchCompleted,
        Closing,
        Malfunction,
        Blocked
    }

    public enum StatusSeitenwahlschalter
    {
        Closed,
        Left,
        Right,
        Both
    }

    public class Tueren : ZusiRemoteObject
    {
        private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private string _bauart;
        private DoorSystem _doorSystem;
        private StatusTuer _statusLinks = StatusTuer.Unknown;
        private StatusTuer _statusRechts = StatusTuer.Unknown;
        private bool _traktionsSperre;
        private StatusSeitenwahlschalter _seitenwahlschalter;
        private bool _lmLinks;
        private bool _lmRechts;
        private StatusMelder _melderLinks;
        private StatusMelder _melderRechts;
        private bool _lmSchliessen;
        private StatusMelder _melderSchliessen;
        private bool _lmLinksRechts;
        private StatusMelder _melderLinksRechts;
        private bool _commonOpenLeft;
        private bool _commonOpenRight;
        private StatusMelder _melderCommonOpenLeft;
        private StatusMelder _melderCommonOpenRight;
        private bool _lmGreenLoop;
        private bool _doorsUnsafe;

        //---------------------------------------------------------------------
        public string Bauart
        {
            get => _bauart;
            private set
            {
                if (_bauart != value)
                {
                    _bauart = value;
                    SetDoorSystem();
                    RaisePropertyChanged(nameof(Bauart));
                }
            }
        }

        //---------------------------------------------------------------------
        public DoorSystem DoorSystem
        {
            get => _doorSystem;
            private set
            {
                if (_doorSystem != value)
                {
                    _doorSystem = value;
                    RaisePropertyChanged(nameof(DoorSystem));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusTuer StatusLinks
        {
            get => _statusLinks;
            private set
            {
                if (_statusLinks != value)
                {
                    _statusLinks = value;
                    RaisePropertyChanged(nameof(StatusLinks));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusTuer StatusRechts
        {
            get => _statusRechts;
            private set
            {
                if (_statusRechts != value)
                {
                    _statusRechts = value;
                    RaisePropertyChanged(nameof(StatusRechts));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool TraktionsSperre
        {
            get => _traktionsSperre;
            private set
            {
                if (_traktionsSperre != value)
                {
                    _traktionsSperre = value;
                    RaisePropertyChanged(nameof(TraktionsSperre));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusSeitenwahlschalter Seitenwahlschalter
        {
            get => _seitenwahlschalter;
            private set
            {
                if (_seitenwahlschalter != value)
                {
                    _seitenwahlschalter = value;
                    RaisePropertyChanged(nameof(Seitenwahlschalter));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMLinks
        {
            get => _lmLinks;
            private set
            {
                if (_lmLinks != value)
                {
                    _lmLinks = value;
                    RaisePropertyChanged(nameof(LMLinks));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMRechts
        {
            get => _lmRechts;
            private set
            {
                if (_lmRechts != value)
                {
                    _lmRechts = value;
                    RaisePropertyChanged(nameof(LMRechts));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder MelderLinks
        {
            get => _melderLinks;
            private set
            {
                if (_melderLinks != value)
                {
                    _melderLinks = value;
                    RaisePropertyChanged(nameof(MelderLinks));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder MelderRechts
        {
            get => _melderRechts;
            private set
            {
                if (_melderRechts != value)
                {
                    _melderRechts = value;
                    RaisePropertyChanged(nameof(MelderRechts));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMSchliessen
        {
            get => _lmSchliessen;
            private set
            {
                if (_lmSchliessen != value)
                {
                    _lmSchliessen = value;
                    RaisePropertyChanged(nameof(LMSchliessen));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder MelderSchliessen
        {
            get => _melderSchliessen;
            private set
            {
                if (_melderSchliessen != value)
                {
                    _melderSchliessen = value;
                    RaisePropertyChanged(nameof(MelderSchliessen));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMLinksRechts
        {
            get => _lmLinksRechts;
            private set
            {
                if (_lmLinksRechts != value)
                {
                    _lmLinksRechts = value;
                    RaisePropertyChanged(nameof(LMLinksRechts));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder MelderLinksRechts
        {
            get => _melderLinksRechts;
            private set
            {
                if (_melderLinksRechts != value)
                {
                    _melderLinksRechts = value;
                    RaisePropertyChanged(nameof(MelderLinksRechts));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool CommonOpenLeft
        {
            get => _commonOpenLeft;
            private set
            {
                if (_commonOpenLeft != value)
                {
                    _commonOpenLeft = value;
                    RaisePropertyChanged(nameof(CommonOpenLeft));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool CommonOpenRight
        {
            get => _commonOpenRight;
            private set
            {
                if (_commonOpenRight != value)
                {
                    _commonOpenRight = value;
                    RaisePropertyChanged(nameof(CommonOpenRight));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder MelderCommonOpenLeft
        {
            get => _melderCommonOpenLeft;
            private set
            {
                if (_melderCommonOpenLeft != value)
                {
                    _melderCommonOpenLeft = value;
                    RaisePropertyChanged(nameof(MelderCommonOpenLeft));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder MelderCommonOpenRight
        {
            get => _melderCommonOpenRight;
            private set
            {
                if (_melderCommonOpenRight != value)
                {
                    _melderCommonOpenRight = value;
                    RaisePropertyChanged(nameof(MelderCommonOpenRight));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMGreenLoop
        {
            get => _lmGreenLoop;
            private set
            {
                if (_lmGreenLoop != value)
                {
                    _lmGreenLoop = value;
                    RaisePropertyChanged(nameof(LMGreenLoop));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool DoorsUnsafe
        {
            get => _doorsUnsafe;
            private set
            {
                if (_doorsUnsafe != value)
                {
                    _doorsUnsafe = value;
                    RaisePropertyChanged(nameof(DoorsUnsafe));
                }
            }
        }

        //---------------------------------------------------------------------
        public static string StatusTuer2String(StatusTuer st)
        {
            return st switch
            {
                StatusTuer.Blocked => "blockiert",
                StatusTuer.Closed => "zu",
                StatusTuer.Closing => "schließt",
                StatusTuer.Malfunction => "gestört",
                StatusTuer.Offen => "offen",
                StatusTuer.Opening => "öffnet",
                StatusTuer.PassExchCompleted => "Fahrgastwechsel abgeschlossen",
                _ => "--",
            };
        }

        //---------------------------------------------------------------------
        public Tueren()
        { }

        //---------------------------------------------------------------------
        internal Tueren(IEnumerable<ZusiRemoteControlNode> nodes)
            : base(nodes)
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is Tueren t)
            {
                foreach (IZusiRemoteControlItem item in t._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Bauart
                                Bauart = a.GetValue<string>();
                                break;
                            case 2: // Status links
                                StatusLinks = (StatusTuer)a.GetValue<byte>();
                                break;
                            case 3: // Status rechts
                                StatusRechts = (StatusTuer)a.GetValue<byte>();
                                break;
                            case 4: // TraktionsSperre
                                TraktionsSperre = a.GetValue<bool>();
                                break;
                            case 5: // Freigabestatus Seitenwahlschalter
                                Seitenwahlschalter = (StatusSeitenwahlschalter)a.GetValue<byte>();
                                break;
                            case 6: // Melder links
                                LMLinks = a.GetValue<bool>();
                                break;
                            case 7: // Melder rechts
                                LMRechts = a.GetValue<bool>();
                                break;
                            case 8: // Status Melder links
                                MelderLinks = (StatusMelder)a.GetValue<byte>();
                                break;
                            case 9: // Status Melder rechts
                                MelderRechts = (StatusMelder)a.GetValue<byte>();
                                break;
                            case 10: // Melder Schließen
                                LMSchliessen = a.GetValue<bool>();
                                break;
                            case 11: // Status Melder Schließen
                                MelderSchliessen = (StatusMelder)a.GetValue<byte>();
                                break;
                            case 12: // Melder links+rechts
                                LMLinksRechts = a.GetValue<bool>();
                                break;
                            case 13: // Status Melder links+rechts
                                MelderLinksRechts = (StatusMelder)a.GetValue<byte>();
                                break;
                            case 14:
                                CommonOpenLeft = a.GetValue<bool>();
                                break;
                            case 15:
                                CommonOpenRight = a.GetValue<bool>();
                                break;
                            case 16:
                                MelderCommonOpenLeft = (StatusMelder)a.GetValue<byte>();
                                break;
                            case 17:
                                MelderCommonOpenRight = (StatusMelder)a.GetValue<byte>();
                                break;
                            case 18:
                                LMGreenLoop = a.GetValue<bool>();
                                break;
                            case 20:
                                DoorsUnsafe = a.GetValue<bool>();
                                break;
                        }
                    }
                }
            }
        }

        //---------------------------------------------------------------------
        private void SetDoorSystem()
        {
            DoorSystem ds = DoorSystem.None;

            if (!string.IsNullOrEmpty(_bauart))
            {
                string s = _bauart.StripPrefix("Türsystem").Trim();

                ds = s switch
                {
                    "SAT" => DoorSystem.SAT,
                    "TB0" => DoorSystem.TB0,
                    "TB5" => DoorSystem.TB5,
                    "SST" => DoorSystem.SST,
                    "TAV" => DoorSystem.TAV,
                    "UIC WTB" => DoorSystem.UIC_WTB,
                    "S-Bahn" => DoorSystem.SBahn,
                    _ => DoorSystem.None
                };

                if (ds == DoorSystem.None)
                {
                    Log.WarnFormat("unkown door system: {0}", _bauart);
                }
            }

            DoorSystem = ds;
        }
    }

    [ValueConversion(typeof(StatusTuer), typeof(string))]
    public class StatusTuer2String : IValueConverter
    {
        //---------------------------------------------------------------------
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Tueren.StatusTuer2String((StatusTuer)value);
        }

        //---------------------------------------------------------------------
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib
{
    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum StatusNotbremssystem
    {
        NBUEaus,
        NBUEbereit,
        NotbremseGezogen,
        NotbremseWirkt_NBUEbereit,
        NBUEaktiviert,
        NotbremseWirkt_NBUEaus,
        NBUEdaueraktiviert
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public class Notbremssystem : ZusiRemoteObject
    {
        private string _bauart;
        private StatusNotbremssystem _status;
        private bool _lmSystemBereit;
        private bool _lmNotbremsung;
        private bool _testMode;
        private StatusMelder _lmStatusSystemBereit;
        private StatusMelder _lmStatusNotbremsung;

        //---------------------------------------------------------------------
        public string Bauart
        {
            get => _bauart;
            private set
            {
                if (_bauart != value)
                {
                    _bauart = value;
                    RaisePropertyChanged(nameof(Bauart));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusNotbremssystem Status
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
        public bool LMSystemBereit
        {
            get => _lmSystemBereit;
            private set
            {
                if (_lmSystemBereit != value)
                {
                    _lmSystemBereit = value;
                    RaisePropertyChanged(nameof(LMSystemBereit));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool LMNotbremsung
        {
            get => _lmNotbremsung;
            private set
            {
                if (_lmNotbremsung != value)
                {
                    _lmNotbremsung = value;
                    RaisePropertyChanged(nameof(LMNotbremsung));
                }
            }
        }

        //---------------------------------------------------------------------
        public bool TestMode
        {
            get => _testMode;
            private set
            {
                if (_testMode != value)
                {
                    _testMode = value;
                    RaisePropertyChanged(nameof(TestMode));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LMStatusSystemBereit
        {
            get => _lmStatusSystemBereit;
            private set
            {
                if (_lmStatusSystemBereit != value)
                {
                    _lmStatusSystemBereit = value;
                    RaisePropertyChanged(nameof(LMStatusSystemBereit));
                }
            }
        }

        //---------------------------------------------------------------------
        public StatusMelder LMStatusNotbremsung
        {
            get => _lmStatusNotbremsung;
            private set
            {
                if (_lmStatusNotbremsung != value)
                {
                    _lmStatusNotbremsung = value;
                    RaisePropertyChanged(nameof(LMStatusNotbremsung));
                }
            }
        }

        //---------------------------------------------------------------------
        public static string Status2String(StatusNotbremssystem snbs)
        {
            return snbs switch
            {
                StatusNotbremssystem.NBUEaus => "NBÜ aus",
                StatusNotbremssystem.NBUEbereit => "NBÜ bereit",
                StatusNotbremssystem.NotbremseGezogen => "Notbremse gezogen",
                StatusNotbremssystem.NotbremseWirkt_NBUEbereit => "Notbremse wirkt (NBÜ bereit)",
                StatusNotbremssystem.NBUEaktiviert => "NBÜ aktiviert",
                StatusNotbremssystem.NotbremseWirkt_NBUEaus => "Notbremse wirkt (NBÜ aus)",
                StatusNotbremssystem.NBUEdaueraktiviert => "NBÜ daueraktiviert",
                _ => null,
            };
        }

        //---------------------------------------------------------------------
        public Notbremssystem()
        { }

        //---------------------------------------------------------------------
        internal Notbremssystem(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is Notbremssystem n)
            {
                foreach (IZusiRemoteControlItem item in n._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Bauart
                                _bauart = a.GetValue<string>();
                                break;
                            case 2: // Status
                                _status = (StatusNotbremssystem)a.GetValue<byte>();
                                break;
                            case 3: // Melder 'System bereit'
                                _lmSystemBereit = a.GetValue<bool>();
                                break;
                            case 4: // Melder 'Notbremsung'
                                _lmNotbremsung = a.GetValue<bool>();
                                break;
                            case 5: // Modus
                                _testMode = a.GetValue<bool>();
                                break;
                            case 6: // Status Melder System bereit
                                _lmStatusSystemBereit = (StatusMelder)a.GetValue<byte>();
                                break;
                            case 7: // Status Melder 'Notbremsung'
                                _lmStatusNotbremsung = (StatusMelder)a.GetValue<byte>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

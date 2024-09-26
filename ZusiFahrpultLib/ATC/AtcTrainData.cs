using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum ATCZugart
    {
        None,
        Unknown,
        U,
        M,
        O,
        S_Bahn
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum ATCIndusiModus
    {
        Undefined = 0,
        Grunddaten = 4,
        Ersatzzugdaten = 5,
        Normalbetrieb = 6
    }

    public class AtcTrainData : ZusiRemoteObject
    {
        //private static readonly ILog Log = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private uint _brh;
        private uint _bra;
        private ATCZugart _zugart;
        private ATCIndusiModus _modus;
        // LZB specific
        private uint _zugLaenge;
        private uint _vmz;

        //---------------------------------------------------------------------
        public uint BRH
        {
            get => _brh;
            private set
            {
                if (_brh != value)
                {
                    _brh = value;
                    RaisePropertyChanged(nameof(BRH));
                }
            }
        }

        //---------------------------------------------------------------------
        public uint BRA
        {
            get => _bra;
            private set
            {
                if (_bra != value)
                {
                    _bra = value;
                    RaisePropertyChanged(nameof(BRA));
                }
            }
        }

        //---------------------------------------------------------------------
        public ATCZugart Zugart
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
        public ATCIndusiModus Modus
        {
            get => _modus;
            private set
            {
                if (_modus != value)
                {
                    _modus = value;
                    RaisePropertyChanged(nameof(Modus));
                }
            }
        }

        #region LZB specific

        //---------------------------------------------------------------------
        public uint ZugLaenge
        {
            get { return _zugLaenge; }
            private set
            {
                if (_zugLaenge != value)
                {
                    _zugLaenge = value;
                    RaisePropertyChanged(nameof(ZugLaenge));
                }
            }
        }

        //---------------------------------------------------------------------
        public uint VMZ
        {
            get { return _vmz; }
            private set
            {
                if (_vmz != value)
                {
                    _vmz = value;
                    RaisePropertyChanged(nameof(VMZ));
                }
            }
        }

        #endregion

        //---------------------------------------------------------------------
        public AtcTrainData()
        { }

        //---------------------------------------------------------------------
        internal AtcTrainData(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcTrainData td)
            {
                foreach (IZusiRemoteControlItem item in td._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // BRH
                                BRH = a.GetValue<ushort>();
                                break;
                            case 2: // BRA
                                BRA = a.GetValue<ushort>();
                                break;
                            #region LZB specific
                            case 3: // Zuglänge
                                ZugLaenge = a.GetValue<ushort>();
                                break;
                            case 4: // VMZ (Höchstgeschwindigkeit)
                                VMZ = a.GetValue<ushort>();
                                break;
                            #endregion
                            case 5: // Zugart
                                Zugart = (ATCZugart)a.GetValue<byte>();
                                break;
                            case 6: // Modus
                                Modus = (ATCIndusiModus)a.GetValue<byte>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

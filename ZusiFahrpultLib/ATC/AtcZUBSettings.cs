using System.Collections.Generic;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
    // 02/0A/65/06
    public class AtcZUBSettings : ZusiRemoteObject
    {
        private ushort _bremshundertstel;
        private ushort _trainLength;
        private ushort _vmz;

        //---------------------------------------------------------------------
        public ushort Bremshundertstel
        {
            get => _bremshundertstel;
            private set
            {
                if (_bremshundertstel != value)
                {
                    _bremshundertstel = value;
                    RaisePropertyChanged(nameof(Bremshundertstel));
                }
            }
        }

        //---------------------------------------------------------------------
        public ushort TrainLength
        {
            get => _trainLength;
            private set
            {
                if (_trainLength != value)
                {
                    _trainLength = value;
                    RaisePropertyChanged(nameof(TrainLength));
                }
            }
        }

        //---------------------------------------------------------------------
        public ushort VMZ
        {
            get => _vmz;
            private set
            {
                if (_vmz != value)
                {
                    _vmz = value;
                    RaisePropertyChanged(nameof(VMZ));
                }
            }
        }

        //---------------------------------------------------------------------
        public AtcZUBSettings()
        { }

        //---------------------------------------------------------------------
        internal AtcZUBSettings(IEnumerable<IZusiRemoteControlItem> items)
            : base(items)
        { }

        //---------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is AtcZUBSettings z)
            {
                foreach (IZusiRemoteControlItem item in z._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1: // Bremshundertstel in %
                                Bremshundertstel = a.GetValue<ushort>();
                                break;
                            case 3: // Zuglänge in m
                                TrainLength = a.GetValue<ushort>();
                                break;
                            case 4: // Höchstgesachwindigkeit in km/h
                                VMZ = a.GetValue<ushort>();
                                break;
                        }
                    }
                }
            }
        }
    }
}

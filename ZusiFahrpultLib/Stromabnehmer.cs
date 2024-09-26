using Sovoma;
using System;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib
{
    public enum StatusStromabnehmer
    {
        Unten,
        Hebt,
        Oben
    }

    public class Stromabnehmer : ObservableObject, IUpdateable
    {
        private static readonly string[] _allProperties = new string[]
        {
            "SA1", "SA1_Hebt", "SA2", "SA2_Hebt", "SA3", "SA3_Hebt", "SA4", "SA4_Hebt"
        };
        private uint _value;

        //---------------------------------------------------------------------
        public bool SA1 => GetStatus(1) == StatusStromabnehmer.Oben;

        //---------------------------------------------------------------------
        public bool SA1_Hebt => GetStatus(1) == StatusStromabnehmer.Hebt;

        //---------------------------------------------------------------------
        public bool SA2 => GetStatus(2) == StatusStromabnehmer.Oben;

        //---------------------------------------------------------------------
        public bool SA2_Hebt => GetStatus(2) == StatusStromabnehmer.Hebt;

        //---------------------------------------------------------------------
        public bool SA3 => GetStatus(3) == StatusStromabnehmer.Oben;

        //---------------------------------------------------------------------
        public bool SA3_Hebt => GetStatus(3) == StatusStromabnehmer.Hebt;

        //---------------------------------------------------------------------
        public bool SA4 => GetStatus(4) == StatusStromabnehmer.Oben;

        //---------------------------------------------------------------------
        public bool SA4_Hebt => GetStatus(4) == StatusStromabnehmer.Hebt;

        //---------------------------------------------------------------------
        public Stromabnehmer()
        { }

        //---------------------------------------------------------------------
        internal Stromabnehmer(ZusiRemoteControlCommonAttribute attr)
        {
            _value = (uint)attr.GetValue<float>();
        }

        //---------------------------------------------------------------------
        public StatusStromabnehmer GetStatus(int stromabnehmer)
        {
            if (stromabnehmer < 1 || stromabnehmer > 4)
            {
                throw new ArgumentOutOfRangeException(nameof(stromabnehmer));
            }

            uint m = 1u << --stromabnehmer;
            if ((_value & m) != 0)
            {
                return StatusStromabnehmer.Oben;
            }

            m <<= 4;
            return (_value & m) != 0 ? StatusStromabnehmer.Hebt : StatusStromabnehmer.Unten;
        }

        //---------------------------------------------------------------------
        public void Update(IUpdateable source)
        {
            if (source is Stromabnehmer s)
            {
                _value = s._value;
                RaisePropertyChanged(_allProperties);
            }
        }
    }
}

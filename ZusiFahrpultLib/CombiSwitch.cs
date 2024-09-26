using Sovoma;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib
{
    public enum CombiSwitchFunctionType
    {
        Nichts,
        Fahrstufe, // Stufe (0...1)
        FahrstufeSchnellaus,
        FahrstufeAufschalten, // Beschleuniger-Faktor
        FahrstufeKonstant,
        FahrstufeAbschalten, // Beschleuniger-Faktor
        DynBremseStufe, // Stufe (0...1)
        DynBremse0,
        DynBremseAufschalten, // Beschleuniger-Faktor
        DynBremseKonstant,
        DynBremseAbschalten, // Beschleuniger-Faktor
        AFBSollgeschwindigkeit,
        AFB0,
        AFBAuf,
        AFBAb,
        AFBEin_Aus, // 0/1
        ZugkraftAbsolut, // Zugkraft (0...1)
        ZugkraftSchnellaus,
        ZugkraftAbsAufschalten, // Beschleuniger-Faktor
        ZugkraftAbsKonstant,
        ZugkraftAbsAbschalten, // Beschleuniger-Faktor
        HllFuellen,
        HllfesteStufe, // Druckstufe,
        HllAbschluss,
        HllMittel,
        HllSchnellbremsung,
        Angleicher, // 0/1
        ZbvLoesen,
        ZbvMittel,
        ZbvBremsen,
        Gangwahl, // Gang-Nummer
        Gangwahl0,
        GangwahlAuf, // Beschleuniger-Faktor
        GangwahlFahren,
        GangwahlAb, // Beschleuniger-Faktor
        RischaV,
        RischaM,
        Rischa0,
        RischaR,
        StufenschalterLG,
        Stufenschalter0,
        StufenschalterSG,
        GruppenschalterStop,
        GruppenschalterAus,
        GruppenschalterEin,
        GruppenschalterStart,
        StromabnehmerAb, // 1:Auch in Rischa = 0
        StromabnehmerNull,
        StromabnehmerAuf, // 1:Auch in Rischa = 0
        HauptschalterAus, // 1:Auch in Rischa = 0
        HauptschalterNull,
        HauptschalterEin, // 1:Auch in Rischa = 0
        MgBremse, // 0/1
        Sanden, // 0/1
        OhneFunktion1,
        OhneFunktion2,
        LokbremseEntlueften, // 0/1
        Luefter, // 0/1
        Fahrpultintern01, // Stufe
        Fahrpultintern02, // Stufe
        Fahrpultintern03, // Stufe
        Fahrpultintern04, // Stufe
        Fahrpultintern05, // Stufe
        Fahrpultintern06, // Stufe
        Fahrpultintern07, // Stufe
        Fahrpultintern08, // Stufe
        Fahrpultintern09, // Stufe
        Fahrpultintern10, // Stufe
        Fahrpultintern11, // Stufe
        Fahrpultintern12, // Stufe
        Fahrpultintern13, // Stufe
        Fahrpultintern14, // Stufe
        Fahrpultintern15, // Stufe
        Fahrpultintern16, // Stufe
        Fahrpultintern17, // Stufe
        Fahrpultintern18, // Stufe
        Fahrpultintern19, // Stufe
        Fahrpultintern20, // Stufe
        Wandlerfuellung, // 0...1
        LuftpresserAus, // 0/1
        Notaus,
        Fahrpultintern21, // Stufe
        Fahrpultintern22, // Stufe
        Fahrpultintern23, // Stufe
        Fahrpultintern24, // Stufe
        Fahrpultintern25, // Stufe
        Fahrpultintern26, // Stufe
        Fahrpultintern27, // Stufe
        Fahrpultintern28, // Stufe
        Fahrpultintern29, // Stufe
        Fahrpultintern30, // Stufe
        Fahrpultintern31, // Stufe
        Fahrpultintern32, // Stufe
        Fahrpultintern33, // Stufe
        Fahrpultintern34, // Stufe
        Fahrpultintern35, // Stufe
        Fahrpultintern36, // Stufe
        Fahrpultintern37, // Stufe
        Fahrpultintern38, // Stufe
        Fahrpultintern39, // Stufe
        Fahrpultintern40, // Stufe
        FederspeicherAnlegen,
        FederspeicherNull,
        FederspeicherLoesen,
        FederspeicherUmschalten,
        BatterieHauptschalterAus,
        BatterieHauptschalterNull,
        BatterieHauptschalterEin,
        FahrschalterDeaktivieren,
        DynamischeBremseDeaktivieren,
        ComputerbremseBremskraft, // Bremskraft
        ComputerbremseAufschalten, // Beschleuniger-Faktor
        ComputerbremseKonstant,
        ComputerbremseAbschalten, // Beschleuniger-Faktor
        Fahrzeugintern01, // Stufe
        Fahrzeugintern02, // Stufe
        Fahrzeugintern03, // Stufe
        Fahrzeugintern04, // Stufe
        Fahrzeugintern05, // Stufe
        Fahrzeugintern06, // Stufe
        Fahrzeugintern07, // Stufe
        Fahrzeugintern08, // Stufe
        Fahrzeugintern09, // Stufe
        Fahrzeugintern10, // Stufe
        Fahrzeugintern11, // Stufe
        Fahrzeugintern12, // Stufe
        Fahrzeugintern13, // Stufe
        Fahrzeugintern14, // Stufe
        Fahrzeugintern15, // Stufe
        Fahrzeugintern16, // Stufe
        Fahrzeugintern17, // Stufe
        Fahrzeugintern18, // Stufe
        Fahrzeugintern19, // Stufe
        Fahrzeugintern20, // Stufe
        FuehrertischDeaktiviert
    }

    public class CombiSwitchFunction
    {
        private readonly CombiSwitchFunctionType _function;
        private readonly float _parameter;

        public CombiSwitchFunctionType Function => _function;
        public float Parameter => _parameter;

        //---------------------------------------------------------------------
        public CombiSwitchFunction(CombiSwitchFunctionType function)
            : this(function, 0f)
        { }

        //---------------------------------------------------------------------
        public CombiSwitchFunction(CombiSwitchFunctionType function, float parameter)
        {
            _function = function;
            _parameter = parameter;
        }

        //---------------------------------------------------------------------
        public CombiSwitchFunction(ZusiRemoteControlNode node)
        {
            foreach (IZusiRemoteControlItem i in node.Children)
            {
                if (i is ZusiRemoteControlCommonAttribute a)
                {
                    switch (a.ID)
                    {
                        case 1: // function
                            _function = (CombiSwitchFunctionType)a.GetValue<ushort>();
                            break;
                        case 2: // parameter
                            _parameter = a.GetValue<float>();
                            break;
                    }
                }
            }
        }

        //---------------------------------------------------------------------
        public override string ToString()
        {
            return string.Format("{0} ({1})", _function, _parameter);
        }
    }

    /** class CombiSwitch representiert den Knoten
     **/
    public class CombiSwitch : ObservableObject, IOperation
    {
        private readonly ObservableCollection<CombiSwitchFunction> _functions = new();
        private readonly string _name;
        private int _currentNotch;
        private readonly int _centerPos;
        private readonly int _maxNotch;

        public string Name => _name;
        public ObservableCollection<CombiSwitchFunction> Functions => _functions;
        public int CurrentNotch
        {
            get => _currentNotch;
            set
            {
                if (_currentNotch != value)
                {
                    _currentNotch = value;
                    RaisePropertyChanged(nameof(CurrentNotch));
                }
            }
        }
        public int CenterPos => _centerPos;
        public int MaxNotch => _maxNotch;

        //---------------------------------------------------------------------
        public CombiSwitch(string name, int centerPos, int maxNotch)
        {
            _name = name;
            _centerPos = centerPos;
            _maxNotch = maxNotch;
        }

        //---------------------------------------------------------------------
        /** Liest die Daten eines Kombischalter aus dem BinaryReader
         **/
        public CombiSwitch(ZusiRemoteControlNode node)
        {
            foreach (IZusiRemoteControlItem i in node.Children)
            {
                if (i is ZusiRemoteControlNode n)
                {
                    switch (n.ID)
                    {
                        case 2:
                            _functions.Add(new CombiSwitchFunction(n));
                            break;
                    }
                }
                else if (i is ZusiRemoteControlCommonAttribute a)
                {
                    switch (a.ID)
                    {
                        case 1: // Name
                            _name = a.GetValue<string>();
                            break;
                        case 3: // current Notch
                            _currentNotch = a.GetValue<short>();
                            break;
                        case 4: // center pos
                            _centerPos = a.GetValue<short>();
                            break;
                        case 5: // max. notch
                            _maxNotch = a.GetValue<short>();
                            break;
                    }
                }
            }
        }

        //---------------------------------------------------------------------
        /** Gibt den Namen des Kombischalters zurück (für Debuggingzwecke)
         **/
        public override string ToString()
        {
            return _name;
        }
    }

    public sealed class CombiSwitchCommand : ZusiRemoteControlNode, IOperation
    {
        private readonly CombiSwitch _combiSwitch;

        public CombiSwitch CombiSwitch => _combiSwitch;

        //---------------------------------------------------------------------
        public CombiSwitchCommand(CombiSwitch combiSwitch)
            : base(2)
        {
            _combiSwitch = combiSwitch;
            _combiSwitch.PropertyChanged += CombiSwitch_PropertyChanged;
            _combiSwitch.Functions.CollectionChanged += Functions_CollectionChanged;
        }

        //---------------------------------------------------------------------
        private void Assemble()
        {
            AddChild(new ZusiRemoteControlAttributeString(1, _combiSwitch.Name));
            foreach (CombiSwitchFunction func in _combiSwitch.Functions)
            {
                ZusiRemoteControlNode n = new(2);
                n.AddChild(new ZusiRemoteControlAttribute<ushort>(1, (ushort)func.Function));
                n.AddChild(new ZusiRemoteControlAttribute<float>(2, func.Parameter));
                AddChild(n);
            }
            AddChild(new ZusiRemoteControlAttribute<short>(3, (short)_combiSwitch.CurrentNotch));
            AddChild(new ZusiRemoteControlAttribute<short>(4, (short)_combiSwitch.CenterPos));
            AddChild(new ZusiRemoteControlAttribute<short>(5, (short)_combiSwitch.MaxNotch));
        }

        //---------------------------------------------------------------------
        private void Functions_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            Assemble();
        }

        //---------------------------------------------------------------------
        private void CombiSwitch_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            Assemble();
        }
    }
}

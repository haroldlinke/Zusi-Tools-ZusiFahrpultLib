using System;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib
{
    #region Tastaturzuordnung

    public enum KbdAssignment : ushort
    {
        KeineTastaturbedienung,
        Fahrschalter,
        DynamischeBremse,
        AFB_Tempomat,
        Fuehrerbremsventil,
        Zusatzbremsventil,
        Gang,
        Richtungsschalter,
        Stufenschalter,
        Sander,
        Türen,
        Licht,
        Pfeife,
        Glocke,
        Luefter,
        Zugbeeinflussung,
        Sifa,
        Hauptschalter,
        Gruppenschalter,
        Schleuderschutz,
        MgBremse,
        LokbremseEntlueften,
        FahrpultIntern01,
        FahrpultIntern02,
        FahrpultIntern03,
        FahrpultIntern04,
        FahrpultIntern05,
        FahrpultIntern06,
        FahrpultIntern07,
        FahrpultIntern08,
        FahrpultIntern09,
        FahrpultIntern10,
        FahrpultIntern11,
        FahrpultIntern12,
        FahrpultIntern13,
        FahrpultIntern14,
        FahrpultIntern15,
        FahrpultIntern16,
        FahrpultIntern17,
        FahrpultIntern18,
        FahrpultIntern19,
        FahrpultIntern20,
        Programmsteuerung,
        Stromabnehmer,
        Fuehrerstandssicht,
        LuftpresserAus,
        Zugfunk,
        LZB,
        FahrpultIntern21,
        FahrpultIntern22,
        FahrpultIntern23,
        FahrpultIntern24,
        FahrpultIntern25,
        FahrpultIntern26,
        FahrpultIntern27,
        FahrpultIntern28,
        FahrpultIntern29,
        FahrpultIntern30,
        FahrpultIntern31,
        FahrpultIntern32,
        FahrpultIntern33,
        FahrpultIntern34,
        FahrpultIntern35,
        FahrpultIntern36,
        FahrpultIntern37,
        FahrpultIntern38,
        FahrpultIntern39,
        FahrpultIntern40,
        Notaus,
        Federspeicherbremse,
        BatterieHauptschalterAus,
        NBUe,
        Bremsprobefunktion,
        LeistungAus,
        FahrzeugIntern01,
        FahrzeugIntern02,
        FahrzeugIntern03,
        FahrzeugIntern04,
        FahrzeugIntern05,
        FahrzeugIntern06,
        FahrzeugIntern07,
        FahrzeugIntern08,
        FahrzeugIntern09,
        FahrzeugIntern10,
        FahrzeugIntern11,
        FahrzeugIntern12,
        FahrzeugIntern13,
        FahrzeugIntern14,
        FahrzeugIntern15,
        FahrzeugIntern16,
        FahrzeugIntern17,
        FahrzeugIntern18,
        FahrzeugIntern19,
        FahrzeugIntern20,
        FuehrertischDeaktivieren
    }

    #endregion

    #region keyboard command

    public enum KbdCommand
    {
        Unbestimmt,
        FahrschalterAufDown,
        FahrschalterAufUp,
        FahrschalterAbDown,
        FahrschalterAbUp,
        FahrschalterGrundstellung,
        FahrschalterEinAusDown,
        FahrschalterEinAusUp,
        DynBremseAufDown,
        DynBremseAufUp,
        DynBremseAbDown,
        DynBremseAbUp,
        DynBremseGrundstellung,
        DynBremseEinAusDown,
        DynBremseEinAusUp,
        AFBAufDown,
        AFBAufUp,
        AFBAbDown,
        AFBAbUp,
        AFBGrundstellung,
        AFBEinAusDown,
        AFBEinAusUp,
        GangAufDown,
        GangAufUp,
        GangAbDown,
        GangAbUp,
        GangGrundstellung,
        FbvAufDown,
        FbvAufUp,
        FbvAbDown,
        FbvAbUp,
        AngleicherDown,
        AngleicherUp,
        ZbvAufDown,
        ZbvAufUp,
        ZbvAbDown,
        ZbvAbUp,
        MgDown,
        MgUp,
        RischaAufDown,
        RischaAufUp,
        RischaAbDown,
        RischaAbUp,
        StufenschalterAufDown,
        StufenschalterAufup,
        StufenschalterAbDown,
        StufenschalterAbUp,
        SandDown,
        SandUp,
        SchleuderschutzDown,
        SchleuderschutzUp,
        PZBWachsamDown,
        PZBWachsamUp,
        PZBFreiDown,
        PZBFreiUp,
        PZBBefehlDown,
        PZBBefehlUp,
        SifaDown,
        SifaUp,
        TuerenTasterDown,
        TuerenTasterUp,
        TuerenLiDown,
        TuerenLiUp,
        TuerenReDown,
        TuerenReUp,
        TuerenZuDown,
        TuerenZuUp,
        LichtDown,
        LichtUp,
        PfeifeDown,
        PfeifeUp,
        GlockeDown,
        GlockeUp,
        LuefterDown,
        LuefterUp,
        MotorAufDown,
        MotorAufUp,
        MotorAbDown,
        MotorAbUp,
        HauptschalterEinDown,
        HauptschalterEinUp,
        HauptschalterAusDown,
        HauptschalterAusUp,
        SAAufDown,
        SAAufUp,
        SAAbDown,
        SAAbUp,
        Fst1Down,
        Fst1Up,
        Fst2Down,
        Fst2Up,
        Fst3Down,
        Fst3Up,
        Fst4Down,
        Fst4Up,
        LuftpresserAusDown,
        LuftpresserAusUp,
        FunkGabelDown,
        FunkGabelUp,
        FunkSprechknopfDown,
        FunkSprechknopfUp,
        LZBGDown,
        LZBGUp,
        LZBStoerDown,
        LZBStoerUp,
        LZBNothaltDown,
        LZBNothaltUp,
        NothaltDown,
        NothaltUp,
        FederspeicherAufDown,
        FederspeicherAufUp,
        FederspeicherAbDown,
        FederspeicherAbUp,
        BatterieHSAusAufDown,
        BatterieHSAusAufUp,
        BatterieHSAusAbDown,
        BatterieHSAusAbUp,
        NBUeAusDown,
        NBUeAusUp,
        NBUeQuittierungDown,
        NBUeQuittierungUp,
        NBUeTestDown,
        NBUeTestUp,
        BremsprobeDown,
        BremsprobeUp,
        LeistungAusDown,
        LeistungAusUp,
        ETCSQuittierenDown,
        ETCSQuittierenUp,
        TischAufDown,
        TischAufUp,
        TischAusDown,
        TischAusUp,
        SifaPruefmodusDown,
        SifaPruefmodusUp,
        SifaFusspedalDown,
        SifaFusspedalUp
    }

    #endregion

    #region keyboard action

    public enum KbdAction : short
    {
        Default,
        Down,
        Up,
        Incr_Down,
        Incr_Up,
        Decr_Down,
        Decr_Up,
        Absolute,
        Absolute1000
    }

    #endregion

    public class KeyboardCommandGeneric<T> : ZusiRemoteControlNode, IOperation
    {
        //---------------------------------------------------------------------
        public KbdAssignment Assignment
        {
            get => (KbdAssignment)GetValue<ushort>(0);
            protected set => SetValue<ushort>(0, (ushort)value);
        }
        //---------------------------------------------------------------------
        public KbdCommand Command
        {
            get => (KbdCommand)GetValue<ushort>(1);
            protected set => SetValue<ushort>(1, (ushort)value);
        }
        //---------------------------------------------------------------------
        public KbdAction Action
        {
            get => (KbdAction)GetValue<ushort>(2);
            protected set => SetValue(2, (ushort)value);
        }
        //---------------------------------------------------------------------
        public short Position
        {
            get => GetValue<short>(3);
            set => SetValue(3, value);
        }
        //---------------------------------------------------------------------
        public T Parameter
        {
            get => GetParameter();
            protected set => SetParameter(value);
        }

        //---------------------------------------------------------------------
        // KbdAssignment | KbdCommand | KbdAction | (Position) | (Parameter)
        protected KeyboardCommandGeneric()
            : base(1)
        {
            AddChild(new ZusiRemoteControlAttribute<ushort>(1, 0));
            AddChild(new ZusiRemoteControlAttribute<ushort>(2, 0));
            AddChild(new ZusiRemoteControlAttribute<ushort>(3, 0));
            AddChild(new ZusiRemoteControlAttribute<short>(4, 0));
            AddChild(new ZusiRemoteControlAttribute<float>(5, 0));
        }

        //---------------------------------------------------------------------
        protected KeyboardCommandGeneric(KbdAssignment assignment, KbdAction action)
            : this()
        {
            Assignment = assignment;
            Action = action;
        }

        //---------------------------------------------------------------------
        protected KeyboardCommandGeneric(KbdAssignment assignment, KbdAction action, short pos, T parameter)
            : this()
        {
            Assignment = assignment;
            Action = action;
            Position = pos;
            SetParameter(parameter);
        }

        //---------------------------------------------------------------------
        public override string ToString()
        {
            return string.Format("{0}, {1}, {2}, {3}, {3}, {4}", Assignment, Command, Action, Position, Parameter);
        }

        //---------------------------------------------------------------------
        private T GetParameter()
        {
            Type? t = GetType();
            while (t != null && !t.IsGenericType)
            {
                t = t.BaseType;
            }
            if (t == null)
            {
                return default;
            }

            float p = GetValue<float>(4);
            t = t.GetGenericArguments()[0];
            if (t == typeof(float))
            {
                return (T)(object)p;
            }
            else if (t == typeof(bool))
            {
                return (T)(object)(p != 0);
            }
            else
            {
                try
                {
                    return (T)Convert.ChangeType(p, t);
                }
                catch
                {
                    throw new ArgumentException("Parameter value has illegal type");
                }
            }
        }

        //---------------------------------------------------------------------
        private void SetParameter(object value)
        {
            if (value is float f)
            {
                SetValue(4, f);
            }
            else
            {
                try
                {
                    SetValue(4, Convert.ToSingle(value));
                }
                catch
                {
                    throw new ArgumentException("Parameter value has illegal type");
                }
            }
        }
    }

    public class KeyboardCommand : KeyboardCommandGeneric<float>
    {
        public const KbdCommand AutoCommand = (KbdCommand)0xffff;

        //---------------------------------------------------------------------
        public KeyboardCommand(KbdAssignment assignment, KbdAction action, short pos, float value, KbdCommand command)
            : base(assignment, action, pos, value)
        {
            if (command == AutoCommand)
            {
                KbdCommand c = GetCommand(assignment, action);
                if (c == 0)
                {
                    throw new ArgumentException(string.Format("Für die Zuordnung {0} kann bei Tastaturaktion {1} kein automatisches Tastaturkommando festgelegt werden.", assignment, (int)action));
                }
                Command = c;
            }
            else
            {
                Command = command;
            }
        }

        //---------------------------------------------------------------------
        public KeyboardCommand(KbdAssignment assignment, KbdAction action, KbdCommand command)
            : this(assignment, action, 0, 0, command)
        { }

        //---------------------------------------------------------------------
        public KeyboardCommand(ZusiRemoteControlNode node)
            : base()
        {
            foreach (IZusiRemoteControlItem i in node.Children)
            {
                if (i is ZusiRemoteControlCommonAttribute a)
                {
                    switch (a.ID)
                    {
                        case 1: // Tastaturzuordnung
                            Assignment = (KbdAssignment)a.GetValue<ushort>();
                            break;
                        case 2: // Tastaturkommando
                            Command = (KbdCommand)a.GetValue<ushort>();
                            break;
                        case 3: // Tastaturaktion
                            Action = (KbdAction)a.GetValue<ushort>();
                            break;
                        case 4: // Schalterposition
                            Position = a.GetValue<short>();
                            break;
                        case 5: // Parameter
                            Parameter = a.GetValue<float>();
                            break;
                    }
                }
            }
        }

        //---------------------------------------------------------------------
        private static KbdCommand GetCommand(KbdAssignment assignment, KbdAction action)
        {
            switch (assignment)
            {
                default:
                case 0: // keine Tastaturbedienung
                    return 0;
                case KbdAssignment.Fahrschalter: // Fahrschalter
                    return SelectCommand(action, 0, 0, 1, 2, 3, 4);
                case KbdAssignment.DynamischeBremse: // dynamische Bremse
                    return SelectCommand(action, 0, 0, 8, 9, 10, 11);
                case KbdAssignment.AFB_Tempomat: // AFB
                    return SelectCommand(action, 20, 21, 15, 16, 17, 18);
                case KbdAssignment.Fuehrerbremsventil: // Führerbremsventil
                    return SelectCommand(action, 0, 0, 27, 28, 29, 30);
                case KbdAssignment.Zusatzbremsventil: // Zusatzbremsventil
                    return SelectCommand(action, 0, 0, 33, 34, 35, 36);
                case KbdAssignment.Gang: // Gang
                    return SelectCommand(action, 0, 0, 22, 23, 24, 25);
                case KbdAssignment.Richtungsschalter: // Richtungsschalter
                    return SelectCommand(action, 0, 0, 39, 40, 41, 42);
                case KbdAssignment.Stufenschalter: // Stufenschalter
                    return SelectCommand(action, 0, 0, 43, 44, 45, 46);
                case KbdAssignment.Sander: // Sander
                    return SelectCommand(action, 47, 48, 0, 0, 0, 0);
                case KbdAssignment.Türen:    // Türen
                    return SelectCommand(action, 59, 60, 0, 0, 0, 0);
                case KbdAssignment.Licht:    // Licht
                    return SelectCommand(action, 67, 68, 0, 0, 0, 0);
                case KbdAssignment.Pfeife:    // Pfeife
                    return SelectCommand(action, 69, 70, 0, 0, 0, 0);
                case KbdAssignment.Glocke:    // Glocke
                    return SelectCommand(action, 71, 72, 0, 0, 0, 0);
                case KbdAssignment.Luefter:    // Lüfter
                    return SelectCommand(action, 73, 74, 0, 0, 0, 0);
                //case 15:    // Zugsicherung
                //return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.Sifa:    // Sifa
                    return SelectCommand(action, 57, 58, 0, 0, 0, 0);
                case KbdAssignment.Hauptschalter:    // Hauptschalter
                    return SelectCommand(action, 79, 80, 0, 0, 0, 0);
                //case 18:    // Gruppenschalter
                //return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.Schleuderschutz:    // Schleuderschutz
                    return SelectCommand(action, 49, 50, 0, 0, 0, 0);
                case KbdAssignment.MgBremse:    // Mg-Bremse
                    return SelectCommand(action, 37, 38, 0, 0, 0, 0);
                //case 21:    // Lokbremse entlüften
                //return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                #region Individuell 01 - 20
                case KbdAssignment.FahrpultIntern01:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern02:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern03:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern04:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern05:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern06:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern07:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern08:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern09:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern10:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern11:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern12:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern13:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern14:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern15:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern16:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern17:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern18:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern19:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern20:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                #endregion
                //case 42:    // Programmsteuerung
                //return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.Stromabnehmer:    // Stromabnehmer
                    return SelectCommand(action, 0, 0, 83, 84, 85, 86);
                //case 44:    // Führerstandssicht
                //return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.LuftpresserAus:    // Luftpresser aus
                    return SelectCommand(action, 95, 96, 0, 0, 0, 0);
                //case 46:    // Zugfunk
                //return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                //case 47:
                //return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                #region Individuell 21 - 40
                case KbdAssignment.FahrpultIntern21:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern22:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern23:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern24:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern25:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern26:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern27:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern28:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern29:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern30:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern31:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern32:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern33:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern34:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern35:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern36:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern37:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern38:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern39:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.FahrpultIntern40:
                    return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                #endregion
                //case 68:    // Notaus
                //return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.Federspeicherbremse:    // Federspeicherbremse
                    return SelectCommand(action, 0, 0, 109, 110, 111, 112);
                case KbdAssignment.BatterieHauptschalterAus:    // Batteriehauptschalter aus
                    return SelectCommand(action, 0, 0, 113, 114, 115, 116);
                //case 71:    // NBÜ
                //return SelectCommand(action, 0, 0, 0, 0, 0, 0);
                case KbdAssignment.Bremsprobefunktion:    // Bremsprobefunktion
                    return SelectCommand(action, 123, 124, 0, 0, 0, 0);
                case KbdAssignment.LeistungAus:    // Leistung aus
                    return SelectCommand(action, 125, 126, 0, 0, 0, 0);
            }
        }

        //---------------------------------------------------------------------
        private static KbdCommand SelectCommand(KbdAction action, params ushort[] values)
        {
            int index = (int)action - 1;
            return (KbdCommand)(index > 5 ? values[0] : values[index]);
        }
    }

    public sealed class KeyboardCommandDown : KeyboardCommand
    {
        //---------------------------------------------------------------------
        public KeyboardCommandDown(KbdAssignment assignment, KbdCommand command = AutoCommand)
            : base(assignment, KbdAction.Down, command)
        { }
    }

    public sealed class KeyboardCommandUp : KeyboardCommand
    {
        //---------------------------------------------------------------------
        public KeyboardCommandUp(KbdAssignment assignment, KbdCommand command = AutoCommand)
            : base(assignment, KbdAction.Up, command)
        { }
    }

    public sealed class KeyboardCommandIncrDown : KeyboardCommand
    {
        //---------------------------------------------------------------------
        public KeyboardCommandIncrDown(KbdAssignment assignment, KbdCommand command = AutoCommand)
            : base(assignment, KbdAction.Incr_Down, command)
        { }
    }

    public sealed class KeyboardCommandIncrUp : KeyboardCommand
    {
        //---------------------------------------------------------------------
        public KeyboardCommandIncrUp(KbdAssignment assignment, KbdCommand command = AutoCommand)
            : base(assignment, KbdAction.Incr_Up, command)
        { }
    }

    public sealed class KeyboardCommandDecrDown : KeyboardCommand
    {
        //---------------------------------------------------------------------
        public KeyboardCommandDecrDown(KbdAssignment assignment, KbdCommand command = AutoCommand)
            : base(assignment, KbdAction.Decr_Down, command)
        { }
    }

    public sealed class KeyboardCommandDecrUp : KeyboardCommand
    {
        //---------------------------------------------------------------------
        public KeyboardCommandDecrUp(KbdAssignment assignment, KbdCommand command = AutoCommand)
            : base(assignment, KbdAction.Decr_Up, command)
        { }
    }

    public sealed class KeyboardCommandAbsolute : KeyboardCommand
    {
        //---------------------------------------------------------------------
        public KeyboardCommandAbsolute(KbdAssignment assignment, short pos, KbdCommand command = AutoCommand)
            : base(assignment, KbdAction.Absolute, pos, 0, command)
        { }
    }

    public sealed class JoystickCommand : KeyboardCommand
    {
        //---------------------------------------------------------------------
        public JoystickCommand(KbdAssignment assignment, float value, KbdCommand command = AutoCommand)
            : base(assignment, KbdAction.Absolute1000, 0, value, command)
        { }
    }
}

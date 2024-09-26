namespace ZusiFahrpultLib
{
    public enum ZFtdID : short
    {
        // 0 - 9 ................................................................................
        None = 0,                                       //                                      -
        Geschwindigkeit,                                // m/s                                  X
        DruckHauptluftleitung,                          // bar                                  X
        DruckBremszylinder,                             // bar                                  X
        DruckHauptLuftBehaelter,                        // bar                                  X
        Luftpresser,                                    // aus/an
        LuftstromFbv,                                   // -1...0...1
        LuftstromZbv,                                   // -1...0...1
        Luefter,                                        // aus/an
        ZugkraftGesamt,                                 // N                                    ?
        // 10 - 19 ..............................................................................
        ZugkraftProAchse,                               // N
        ZugkraftSollGesamt,                             // N
        ZugkraftSollProAchse,                           // N
        Oberstrom,                                      // A                                    X
        Fahrleitungsspannung,                           // V                                    X
        Motordrehzahl,                                  // 1/min                                X
        UhrzeitStunde,                                  // Stunde                               X
        UhrzeitMinute,                                  // Minute                               X
        UhrzeitSekunde,                                 // Sekunde                              X
        Hauptschalter,                                  // aus/an                               X
        // 20 - 29 ..............................................................................
        Trennschuetz,                                   // aus/an                               X
        Fahrstufe,                                      // 0...                                 X
        NichtVerwenden_1,                               //_22, 3D-Fenster Nicht sinnvoll zu verwenden
        AFBSollgeschwindigkeit,                         // m/s
        DruckHilfsluftbehaelter,                        // bar
        ZurueckgelegterGesamtweg,                       // m                                    X
        LM_Getriebe,                                    // aus/an
        LM_Schleudern,                                  // aus/an                               X
        LM_Gleiten,                                     // aus/an
        LM_MgBremse,                                    // aus/an                               X
        // 30 - 39 ..............................................................................
        LM_HBremse,                                     // aus/an                               X
        LM_RBremse,                                     // aus/an                               X
        LM_Hochabbremsung,                              // aus/an
        LM_Schnellbremsung,                             // aus/an
        StatusNotbremssystem,                           //                                      X
        LM_Uhrzeit,                                     // Zeit 0...1                           X
        LM_Drehzahlverstellung,                         // aus/an
        LM_FahrtrichtungVor,                            // aus/an                               X
        LM_FahrtrichtungZurueck,                        // aus/an                               X
        LM_FahrtrichtungM,                              // aus/an                               X
        // 40 - 49 ..............................................................................
        NichtVerwenden_2,                               //_40, 3D-Fenster Nicht sinnvoll zu verwenden
        Motordrehmoment,                                // Nm
        MotorlastNormiert,                              // 0...1
        Tunnel,                                         // aus/an
        Schienenstoss,                                  // aus/an
        Stahlbruecke,                                   // aus/an
        Steinbruecke,                                   // aus/an
        xKoordinate,                                    // m
        yKoordinate,                                    // m
        zKoordinate,                                    // m
        // 50 -59
        UTM_RefX,                                       // km
        UTM_RefY,                                       // km
        UTM_Zone,                                       //
        UTM_Zone2,                                      //
        AFB,                                            // aus/an
        Fahrpultintern_01,
        Fahrpultintern_02,
        Fahrpultintern_03,
        Fahrpultintern_04,
        Fahrpultintern_05,
        // 60 - 69
        Fahrpultintern_06,
        Fahrpultintern_07,
        Fahrpultintern_08,
        Fahrpultintern_09,
        Fahrpultintern_10,
        Fahrpultintern_11,
        Fahrpultintern_12,
        Fahrpultintern_13,
        Fahrpultintern_14,
        Fahrpultintern_15,
        // 70 - 79
        Fahrpultintern_16,
        Fahrpultintern_17,
        Fahrpultintern_18,
        Fahrpultintern_19,
        Fahrpultintern_20,
        Datum,                                          // Tage, 0 = 30.12.1899
        Gleiskruemmung,                                 // 1000/m
        StreckenMaxGeschwindigkeit,                     // m/s
        ZugkraftvorschlagAutopilot,                     // N
        BeschleunigungX,                                // m/s2                                 X
        // 80 - 89
        BeschleunigungY,                                // m/s2
        BeschleunigungZ,                                // m/s2
        DrehBeschleunigungX,                            // rad/s2
        DrehBeschleunigungY,                            // rad/s2
        DrehBeschleunigungZ,                            // rad/s2
        Stromabnehmer,                                  // 2x4 bit, 1 oben | 1 hebt sich
        LM_Federspeicherbremse,                         // aus/an
        ZustandFederspeicherbremse,                     // -1, 0, 1, 2 = n.v./aus/an/blinkend   
        LM_SteuerwagenGetriebe,                         // aus/an
        LM_SteuerwagenSchleudern,                       // aus/an
        // 90 - 99
        LM_SteuerwagenGleiten,                          // aus/an
        LM_SteuerwagenHBremse,                          // aus/an
        LM_SteuerwagenRBremse,                          // aus/an
        LM_SteuerwagenDrehzahlverstellung,              // aus/an
        DruckZeitbehaelter,                             // bar                                  X
        GeschwindigkeitAbsolut,                         // m/s
        ZugEntgleist,                                   // aus/an
        KilometrierungZugSpitze,                        // km
        Motorstrom,                                     // A
        Motorspannung,                                  // V
        // 100 - 109
        StatusSifa,
        StatusZugbeeinflussung,
        StatusTueren,
        Fahrpultintern_21,
        Fahrpultintern_22,
        Fahrpultintern_23,
        Fahrpultintern_24,
        Fahrpultintern_25,
        Fahrpultintern_26,
        Fahrpultintern_27,
        // 110 - 119
        Fahrpultintern_28,
        Fahrpultintern_29,
        Fahrpultintern_30,
        Fahrpultintern_31,
        Fahrpultintern_32,
        Fahrpultintern_33,
        Fahrpultintern_34,
        Fahrpultintern_35,
        Fahrpultintern_36,
        Fahrpultintern_37,
        // 120 - 129
        Fahrpultintern_38,
        Fahrpultintern_39,
        Fahrpultintern_40,
        SteuerwagenLuefter,                             // aus/an
        SteuerwagenZugkraftGesamt,                      // N
        SteuerwagenZugkraftProAchse,                    // N
        SteuerwagenZugkraftSollGesamt,                  // N
        SteuerwagenZugkraftSollProAchse,                // N
        SteuerwagenOberstrom,                           // A
        SteuerwagenFahrleitungsspannung,                // V
        // 130 - 139
        SteuerwagenMotordrehzahl,                       // 1/min
        SteuerwagenHauptschalter,                       // aus/an
        SteuerwagenTrennschütz,                         // aus/an
        SteuerwagenFahrstufe,                           // aus/an
        SteuerwagenMotordrehmoment,                     // Nm
        SteuerwagenMotorlastNormiert,                   // 1
        SteuerwagenStromabnehmer,                       // 2x4 bit, 1 oben | 1 hebt sich    
        SteuerwagenMotorstrom,                          // A
        SteuerwagenMotorspannung,                       // V
        GeschwindigkeitAbsolut_Schleudern,              // m/s
        // 140 - 149
        Batteriehauptschalter,                          // aus/an
        StatusFahrzeug,
        StatusZugverband,
        Bremsprobefunktion,                             // 0:aus, >0: aktiv
        ZugBremskraftSollNormiert,                      // 0...1
        SteuerwagenZugBremskraftSollNormiert,           // 0...1
        StatusWeichen,
        ZugBremskraftSollAbsolutNormiert,               // 0...1
        SteuerwagenZugBremskraftSollAbsolutNormiert,    // 0...1
        Fahrzeugintern_01,
        // 150 - 159
        Fahrzeugintern_02,
        Fahrzeugintern_03,
        Fahrzeugintern_04,
        Fahrzeugintern_05,
        Fahrzeugintern_06,
        Fahrzeugintern_07,
        Fahrzeugintern_08,
        Fahrzeugintern_09,
        Fahrzeugintern_10,
        Fahrzeugintern_11,
        // 160 - 169
        Fahrzeugintern_12,
        Fahrzeugintern_13,
        Fahrzeugintern_14,
        Fahrzeugintern_15,
        Fahrzeugintern_16,
        Fahrzeugintern_17,
        Fahrzeugintern_18,
        Fahrzeugintern_19,
        Fahrzeugintern_20,
        StatusLMZusiDisplay,
        // 170 - 179
        AussenHelligkeit,
        StatusZugFahrdaten,
        Führerstand_deaktiviert,                    // Single aus/an
        Solldruck_Hauptluftleitung,                 // Single bar
        Motordrehzahl_II,                           // Single 1/min
        Motordrehmoment_II,                         // Single Nm
        Motorstrom_II,                              // Single A
        Motorspannung_II,                           // Single V
        Zwangsbremsung,                             // Single aus/an
        Druck_Bremszylinder_II,                     // Single bar
        // 180 - ...
        Status_Signale,                             // s. eigener Abschnitt
        Drehwinkel_x_Achse,                         // Single rad
        Drehwinkel_y_Achse,                         // Single rad
        Drehwinkel_z_Achse                          // Single rad

    }

    public enum ZProgID : short
    {
        None = 0,
        Zugdatei = 1,
        Zugnummer = 2,
        Ladepause = 3,
        Buchfahrplan = 4,
        ZugUebernommen = 5
    }

    public enum ZCommands
    {
        Nothing = 0,
        Hello = 1,
        AckHello = 2,
        NeededData = 3,
        AckNeededData = 4,
        DataFTD = 10,
        DataOperation = 11,    // Zusi -> Client
        DataProg = 12,         // Zusi -> Client
        Input = 0x10a,         // Client -> Zusi
        Control = 0x10b,       // Client -> Zusi
        Graphic = 0x10c,       // Client -> Zusi
    }

    public enum TrainRadioStatus
    {
        None,
        Operator911,
        Supervisor911
    }

    public enum ControlCommand
    {
        Pause = 1,
        Restart,
        StartTrain,
        Quit,
        RestartTimeTable,
        SelectTrain,
        TimeJump,
        TimeLapse,
        ResetCabView = 13
    }

    public enum ControlCommandValue
    {
        Toggle = -1,
        Off,
        On
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum StatusMelder
    {
        Unknown = -1,
        Off,
        On,
        Flashing,
        FlashingInvers
    }
}

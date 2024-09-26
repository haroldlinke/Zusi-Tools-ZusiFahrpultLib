namespace ZusiFahrpultLib
{
    // 2.3 - 17.08.2018
    // DesiredDoorSystem wieder ausgebaut

    // 2.4 - 29.08.2018
    // FahrpultClient: Event DataReceived hinzugefügt

    // 2.4.1.0
    // NULL abgefangen in FahrpultClient.Set...Request
    // host==NULL abgefangen in FahrpultClient.Start

    // 2.4.2.0 - 27.09.2018
    // Bugfix: Lesen über StreamEnde in TrainData beseitigt

    // 2.4.3.0 - 28.09.2018
    // FahrpultClient.LogSocketExceptions hinzugefügt

    // 2.4.4.1 - 28.09.2018
    // nuget will es so, Revision geht nicht bei nuget

    // 2.4.5 - 16.10.2018
    // SovomaLib, ZusiKlassenLib erneuert

    // 2.4.5.1 - 16.10.2018
    // Bibliotheken erneuert

    // 2.4.5.2 - 02.11.2018
    // Bibliotheken erneuert

    // 2.4.6 - 05.05.2019
    // Bibliotheken erneuert

    // 2.4.7 - 06.05.2019
    // neues Türsystem (S-Bahn)

    // 2.4.7.1 - 25.05.2019
    // ZusiKlassenLib erneuert

    // 2.5. - 25.08.2019
    // ZusiKlassenLib erneuert
    // SovomaLib erneuert

    // 2.6 - 01.09.2019
    // VS2019
    // .Net-Zielversion 4.7.2

    // 2.6.1 - 08.09.2019
    // dead lock in FahrpultClient.Close behoben

    // 2.7 - 03.10.2019
    // Signatur/Timestamp
    // Überarbeitung, Code-Cleaning

    // 3.0 - 06.10.2019
    // 64bit
    // Überarbeitung, Code-Cleaning

    // 3.0.1 - 07.10.2019
    // Zugverband aktualisiert

    // 3.0.2 - 08.10.2019
    // Bibliotheken erneuert

    // 3.0.3 - ab 13.10.2019 - 16.10.2019
    // neuer Unterbau (FahrpultClient, Parsing)

    // 3.0.4 - 17.10.2019
    // Fehler beseitigt: Buchfahrplan wird als UTF8 mit BOM übertragen und jetzt korrekt erkannt
    // Fehler beseitigt: Indusi PZB90 I60/ER24 - V2.0 wird jetzt erkannt

    // 3.0.5 - 18.10.2019
    // Workaround: an mehreren Stellen im Protokoll kann Länge 0 kommen, obwohl ein Byte erwartet wird (z.B. 2.A.65.3.E.1)

    // 3.0.6 - 18.10.2019
    // SendKeyboardCommand, SendSifa, SendTrainControl, SendTrainRadioStatus wieder aktiviert
    // Bugfix: bei 2 aufeinanderfolgenden Datenpaketen wurde die Länge des 2. Paketes falsch berechnet

    // 3.0.7 - 20.10.2019
    // unötige 15s-Pause in FahrpultClient.Dispose entfernt

    // 3.1 - 08.11.2019
    // Bugfix: NullReferenceException in AtcETCSSettings

    // 3.1.1 - 10.04.2020
    // TCP-Protokoll: ACK_HELLO um Attribut 05 (Protokollversion) erweitert

    // 3.1.2 - 13.04.2020
    // TCP-Protokoll: Krücke für ACK_NEEDED_DATA

    // 3.1.3 - 01.01.2021
    // Bibliotheken erneuert

    // 3.1.4 - 03.01.2021
    // Bibliotheken erneuert

    // 3.1.5 - 10.01.2021
    // Bibliotheken erneuert

    // 3.1.6 - 12.01.2021
    // Bibliotheken erneuert

    // 3.1.6.1 - 12.01.2021
    // Abhängigkeit ZusiTextureLib entfernt

    // 3.1.7 - 01.02.2021
    // Bibliotheken erneuert

    // 3.2 - 07.02.2021
    // Beacon-Erkennung hinzugefügt

    // 3.2.1 - 23.02.2021
    // Bibliotheken erneuert

    // 3.2.2 - 23.02.2021
    // Bibliotheken erneuert

    // 4.0 - 23.02.2021
    // Umbenennung in ZusiFahrpultLib

    // 4.1 - 24.02.2021
    // FahrpultClient: Asynchrone Aufrufe verbessert
    // Update der Komponenten verbessert

    // 4.2 - 28.02.2021
    // SendControlCommand: Attribute als params-Array

    // 4.2.1 - 01.03.2021
    // Bibliotheken erneuert

    // 4.2.2 - 08.03.2021
    // Bibliotheken erneuert

    // 4.3 - 08.03.2021
    // Auto-Reconnect des Fahrpults entfernt

    // 4.3.1 - 08.03.2021
    // WaitLoopTime hinzugefügt

    // 4.4.0.1 - 01.04.2021
    // Bugfix: Türsystem "UIC-WTB" --> "UIC WTB"

    // 4.4.0.4 - 01.04.2021
    // erneute Fehlersuche: Reihenfolge Datenpakete

    // 4.4.1 - 15.04.2021
    // Bibliotheken erneuert

    // 4.4.2 - 16.04.2021
    // Bibliotheken erneuert

    // 4.4.3 - 23.04.2021
    // Bibliotheken erneuert

    // 4.4.4 - 25.04.2021
    // Bibliotheken erneuert

    // 4.5 - 26.04.2021
    // CombiSwitch / KeyboardCommand von ushort auf enum umgestellt

    // 4.6 / 4.6.0.1 - 26.04.2021
    // FahrpultClient: SendCombiSwitchCommand

    // 4.7 - 29.04.2021
    // FahrpultClient: ZugFahrdaten hinzugefügt

    // 4.8 - 04.05.2021
    // FahrpultClient: leere FtdData-Knoten (z.B. 2.A) werden nicht mehr gesendet

    // 4.9 - 23.05.2021
    // Zugverband.FahrzeugDaten: Beta-Kennung wieder entfernt
    //                           Anpassung an Zusi 3.4.4.0

    // 4.10 - 23.05.2021
    // FahrpultClient.Run: wenn Beacon noch nichts gefunden hat, wird localhost versucht

    // 4.10.x - 13.06.2021
    // Fehlersuche

    // 4.11 - 13.06.2021
    // Anpassung an Zusi 3.4.4.4, ZusiKlassenLib erneuert

    // 4.12 - 02.08.2021
    // neue Attribute-Klasse: ZusiRemoteControlAttributeBlog
    // FahrpultClient: neue Funktion SendInputFileContent
    // Bibliotheken aktualisiert

    // 4.12.1 - 22.09.2021
    // Bibliotheken aktualisiert

    // 4.12.2 - 23.09.2021
    // Zugverband und FahrzeugDaten serialisierbar
    // ZusiRemoteObject serialisierbar
    // ZusiRemoteControlCommonAttribute

    // 4.13 - 16.10.2021
    // Bugfix: Wiederverbindung löst kein ClientConnected-Ereignis aus

    // 5.0.0 - 20.01.2022
    // Umstellung auf .NET 5

    // 5.0.1 - 20.02.2022
    // Encoding 1252 für .NET Core hinzugefügt

    // 5.0.2 - 20.02.2022
    // delegate.BeginInvoke wird in .NET Core nicht unterstützt

    // 5.1.0 - 10.02.2022
    // Target .NET-Framework 4.7.2 aufgenommen
}

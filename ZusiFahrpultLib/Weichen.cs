using System.Collections.ObjectModel;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib
{
    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum WeichenBauart
    {
        Undefiniert,
        HandweicheRechts,
        HandweicheLinks,
        EOWRechts,
        EOWLinks,
        HandDKWRechts,
        HandDKWLinks,
        EOWDKWRechts,
        EOWDKWLinks,
        HandGleissperre,
        EOWGleissperre,
        HET,
        UT,
        ZLB
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum WeichenTyp
    {
        Undefiniert,
        OhneGrundstellung,
        GrundstellungRechtsWeiss,
        GrundstellungLinksWeiss,
        GrundstellungRechtsGelb,
        GrundstellungLinksGelb
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum WeichenLage
    {
        GrundstellungSpitz,
        Spitz,
        GrundstellungStumpf,
        Stumpf
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum WeichenFahrtrichtung
    {
        Undefiniert,
        Spitz,
        Stumpf
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public enum WeichenUmlaufModus
    {
        Undefined,
        Automatic,
        Manual
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public class Weiche : ZusiRemoteObject
    {
        private string _bezeichnung;
        private WeichenBauart _bauart;
        private WeichenTyp _typ;
        private WeichenLage _lage;
        private WeichenFahrtrichtung _fahrtrichtung;
        private WeichenUmlaufModus _umlaufModus;

        //---------------------------------------------------------------------
        public string Bezeichnung
        {
            get { return _bezeichnung; }
            private set
            {
                if (_bezeichnung != value)
                {
                    _bezeichnung = value;
                    RaisePropertyChanged(nameof(Bezeichnung));
                }
            }
        }

        //---------------------------------------------------------------------
        public WeichenBauart Bauart
        {
            get { return _bauart; }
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
        public WeichenTyp Typ
        {
            get { return _typ; }
            private set
            {
                if (_typ != value)
                {
                    _typ = value;
                    RaisePropertyChanged(nameof(Typ));
                }
            }
        }

        //---------------------------------------------------------------------
        public WeichenLage Lage
        {
            get { return _lage; }
            private set
            {
                if (_lage != value)
                {
                    _lage = value;
                    RaisePropertyChanged(nameof(Lage));
                }
            }
        }

        //-------------------------------------------------------------------------
        public WeichenFahrtrichtung Fahrtrichtung
        {
            get => _fahrtrichtung;
            private set
            {
                if (_fahrtrichtung != value)
                {
                    _fahrtrichtung = value;
                    RaisePropertyChanged(nameof(Fahrtrichtung));
                }
            }
        }

        //-------------------------------------------------------------------------
        public WeichenUmlaufModus UmlaufModus
        {
            get => _umlaufModus;
            private set
            {
                if (_umlaufModus != value)
                {
                    _umlaufModus = value;
                    RaisePropertyChanged(nameof(UmlaufModus));
                }
            }
        }

        //-------------------------------------------------------------------------
        public Weiche()
        { }

        //-------------------------------------------------------------------------
        internal Weiche(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //-------------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is Weiche w)
            {
                foreach (IZusiRemoteControlItem item in w._receivedData)
                {
                    if (item is ZusiRemoteControlCommonAttribute a)
                    {
                        switch (a.ID)
                        {
                            case 1:
                                Bezeichnung = a.GetValue<string>();
                                break;
                            case 2: // Bauart
                                Bauart = (WeichenBauart)a.GetValue<int>();
                                break;
                            case 3: // Typ
                                Typ = (WeichenTyp)a.GetValue<int>();
                                break;
                            case 4: // Lage
                                Lage = (WeichenLage)a.GetValue<byte>();
                                break;
                            case 5: // Fahrtrichtung
                                Fahrtrichtung = (WeichenFahrtrichtung)a.GetValue<byte>();
                                break;
                            case 6: // Umlaufmodus
                                UmlaufModus = (WeichenUmlaufModus)a.GetValue<byte>();
                                break;
                        }
                    }
                }
            }
        }
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
    public class Weichen : ZusiRemoteObject
    {
        private readonly ObservableCollection<Weiche> _items = new();

        //-------------------------------------------------------------------------
        public ObservableCollection<Weiche> Items => _items;

        //-------------------------------------------------------------------------
        public Weichen()
        { }

        //-------------------------------------------------------------------------
        internal Weichen(ZusiRemoteControlNode node)
            : base(new IZusiRemoteControlItem[] { node })
        { }

        //-------------------------------------------------------------------------
        public override void Update(IUpdateable source)
        {
            if (source is Weichen ww)
            {
                _items.Clear();

                foreach (IZusiRemoteControlItem item in ww._receivedData)
                {
                    if (item is ZusiRemoteControlNode n)
                    {
                        switch (n.ID)
                        {
                            case 1:
                                _items.Add(CreateFromSource<Weiche>(n));
                                break;
                        }
                    }
                }
            }
        }
    }
}

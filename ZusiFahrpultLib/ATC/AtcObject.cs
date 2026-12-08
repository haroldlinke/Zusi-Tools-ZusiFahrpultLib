using log4net;
using Sovoma;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using ZusiFahrpultLib.ZusiRemote;

namespace ZusiFahrpultLib.ATC
{
  public class AtcObject : ObservableObject, IAtc, IUpdateable
  {
    private static readonly ZusiRemoteID _uidBauart = new(2, 10, 0x65, 1);
    private static readonly List<string> _atcNames = new()
        {
            // analogue ---------------------------------------------
            /*  0 */ "Indusi I54",
            /*  1 */ "Indusi I60",
            /*  2 */ "Indusi I60DR",
            /*  3 */ "Indusi I60M",
            /*  4 */ "Indusi I60R",
            /*  5 */ "Indusi I60R + ZUB122",
            /*  6 */ "Indusi I60R + ZUB262",
            // EDP --------------------------------------------------
            /*  7 */ "PZB90/I60R - V1.5",
            /*  8 */ "PZB90/I60R - V2.0",
            /*  9 */ "PZB90 I60/ER24 - V2.0",
            /* 10 */ "PZB90/I60R - V2.0 + ZUB112",
            /* 11 */ "PZB90/I60R - V2.0 + ZUB262",
            /* 12 */ "PZB90/I60R - V2.0 S-Bahn",
            /* 13 */ "PZB90/I60R - V2.0 CAN-Bus",
            /* 14 */ "EBICAB 500",
            /* 15 */ "PZ80",
            /* 16 */ "PZ80R",
            /* 17 */ "PZB60",
            // LZB --------------------------------------------------
            /* 18 */ "LZB80/I80",
            /* 19 */ "LZB80 CIR-ELKE PZB90 V2.0",
            /* 20 */ "LZB80 CIR-ELKE PZB90 V2.0 + ZUB262",
            /* 21 */ "LZB80 CIR-ELKE S-Bahn PZB90 V2.0",
            /* 22 */ "EBICAB 2000",
            /* 23 */ "LZB80E",
            // Fahrsperre -------------------------------------------
            /* 24 */ "Fahrsperre",
            // ZBS --------------------------------------------------
            /* 25 */ "ZBS",
            // ETCS -------------------------------------------------
            /* 26 */ "ETCS",
            /* 27 */ "Alstom Atlas",
            /* 28 */ "Siemens Trainguard 100",
            /* 29 */ "Siemens Trainguard 200",
            /* 30 */ "Bombardier EBICAB20000",
            /* 31 */ "Thales AITrac",
            /* 32 */ "Stadler Guardia",
            // PZB90 -------------------------------------------------
            /* 33 */ "Trainguard Basic Indusi",
            /* 34 */ "PZB90/I60R - V2.0 AVG",
            // SCMT -------------------------------------------------
            /* 35 */ "SCMT",
        };
    private static readonly ILog _log = LogManager.GetLogger(typeof(AtcObject));
    private static int _lastSeenBauartIndex = -1;

    protected static readonly ZusiRemoteID _uidSettings = new(2, 10, 0x65, 2);
    protected static readonly ZusiRemoteID _uidRunningData = new(2, 10, 0x65, 3);
    protected static readonly ZusiRemoteID _uidZUBSettings = new(2, 10, 0x65, 6);
    protected static readonly ZusiRemoteID _uidZUBRunningData = new(2, 10, 0x65, 7);
    //protected static readonly ZusiRemoteID _uidETCSSettings = new(2, 10, 0x65, 4);
    //protected static readonly ZusiRemoteID _uidETCSRunningData = new(2, 10, 0x65, 5);

    private string _bauart;

    protected IUpdateable _settings;
    protected IUpdateable _runningData;
    protected IUpdateable _zubSettings;
    protected IUpdateable _zubRunningData;
    //protected IUpdateable _etcsSettings;
    //protected IUpdateable _etcsRunningData;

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
    public IUpdateable Settings => _settings;
    public IUpdateable RunningData => _runningData;
    public IUpdateable ZUBSettings => _zubSettings;
    public IUpdateable ZUBRunningData => _zubRunningData;
    // zusaetzliche ETCS-Daten, wenn die Haupt-Bauart kein ETCS ist (sonst null)
    public AtcETCS ETCS { get; private set; }
    // zusaetzliche ZBS-Daten, wenn die Haupt-Bauart kein ZBS ist (sonst null)
    public AtcZBS ZBS { get; private set; }
    //public IUpdateable ETCSSettings => _etcsSettings;
    //public IUpdateable ETCSRunningData => _etcsRunningData;

    //---------------------------------------------------------------------
    internal static AtcObject Factory(IEnumerable<ZusiRemoteControlNode> nodes)
    {
      AtcObject? result = null;
      int ix;

      string? bauart = null;

      foreach (ZusiRemoteControlNode n in nodes)
      {
        if (n[_uidBauart] is ZusiRemoteControlCommonAttribute a)
        {
          bauart = a.GetValue<string>();
          break;
        }
      }

      ix = string.IsNullOrEmpty(bauart) ? _lastSeenBauartIndex : _atcNames.IndexOf(bauart);

      LogAtcNodes(nodes);

      if (ix == -1)
      {
        if (bauart != null)
        {
          if (bauart.StartsWith("ETCS"))  //**HLI test for ETCS
          {
            ix = 26;
          }
          else if (HasETCSBlock(nodes))
          {
            // unbekannter Bauartname, aber das Paket enthaelt einen ETCS-Block
            // (00 65 -> 00 04 Einstellungen bzw. 00 05 Betriebsdaten)
            _log.InfoFormat("Unknown atc name '{0}' with ETCS data, treated as ETCS", bauart);
            ix = 26;
          }
          else if (bauart.Contains("ZBS") || HasZBSBlock(nodes))
          {
            // Bauartname weicht von "ZBS" ab, aber es ist ZBS (Name oder
            // ZBS-Block 00 65 -> 00 08 bzw. 00 09 vorhanden)
            _log.InfoFormat("Unknown atc name '{0}' with ZBS data, treated as ZBS", bauart);
            ix = 25;
          }
        }
      }

      if (ix >= 0)
      {
        _lastSeenBauartIndex = ix;

        result = ix switch
        {
          24 => new AtcFahrsperre(bauart, nodes),
          25 => new AtcZBS(bauart, nodes),
          int n when (n >= 26 && n <= 32) => new AtcETCS(bauart, nodes),
          _ => new AtcObject(bauart, nodes),
        };
        if (result is not AtcETCS && HasETCSBlock(nodes))
        {
          // Fahrzeug mit mehreren Systemen (z.B. LZB/PZB plus ETCS): der erste
          // Grundblock bestimmt die Bauart, die ETCS-Daten werden zusaetzlich
          // mitgegeben, damit die ETCS-Baugruppe sie findet.
          result.ETCS = new AtcETCS(ETCSBauart(nodes) ?? "ETCS", nodes);
        }
        if (result is not AtcZBS && HasZBSBlock(nodes))
        {
          // ZBS als weiteres System (z.B. neben Fahrsperre/PZB): ZBS-Daten
          // zusaetzlich mitgeben, damit die ZBS-Baugruppe sie findet.
          result.ZBS = new AtcZBS(BlockBauart(nodes, 8, 9) ?? "ZBS", nodes);
        }
      }
      else
      {
        if (string.IsNullOrEmpty(bauart))
        {
          _log.Warn("Unable to determine kind of atc, due to missing 'bauart'.");
        }
        else
        {
          _log.WarnFormat("Unknown atc system: {0}", bauart);
        }
      }

      return result;
    }

    //---------------------------------------------------------------------
    // Diagnose: einmalig je Kombination loggen, welche Zugbeeinflussungs-Knoten
    // (00 65) Zusi schickt und welche Systemblöcke (00 02 .. 00 09) sie enthalten.
    private static string _lastNodeInfo;
    private static void LogAtcNodes(IEnumerable<ZusiRemoteControlNode> nodes)
    {
      List<string> parts = new();
      foreach (ZusiRemoteControlNode n in nodes)
      {
        string b = n[_uidBauart] is ZusiRemoteControlCommonAttribute a ? a.GetValue<string>() : "?";
        List<int> blocks = new();
        for (int id = 2; id <= 9; id++)
        {
          if (n[new ZusiRemoteID(2, 10, 0x65, id)] != null)
          {
            blocks.Add(id);
          }
        }
        parts.Add($"'{b}' [{string.Join(",", blocks)}]");
      }
      string info = $"{parts.Count} atc node(s): {string.Join("; ", parts)}";
      if (info != _lastNodeInfo)
      {
        _lastNodeInfo = info;
        _log.Info(info);
      }
    }

    //---------------------------------------------------------------------
    // Bauart des Grundblocks, der den ETCS-Block enthaelt
    private static string ETCSBauart(IEnumerable<ZusiRemoteControlNode> nodes)
    {
      ZusiRemoteID uidETCSSettings = new(2, 10, 0x65, 4);
      ZusiRemoteID uidETCSRunningData = new(2, 10, 0x65, 5);
      foreach (ZusiRemoteControlNode n in nodes)
      {
        if ((n[uidETCSSettings] != null || n[uidETCSRunningData] != null)
            && n[_uidBauart] is ZusiRemoteControlCommonAttribute a)
        {
          string b = a.GetValue<string>();
          if (!string.IsNullOrEmpty(b))
          {
            return b;
          }
        }
      }
      return null;
    }

    //---------------------------------------------------------------------
    // Bauart des Grundblocks, der einen der angegebenen Systembloecke enthaelt
    private static string BlockBauart(IEnumerable<ZusiRemoteControlNode> nodes, int id1, int id2)
    {
      ZusiRemoteID uid1 = new(2, 10, 0x65, id1);
      ZusiRemoteID uid2 = new(2, 10, 0x65, id2);
      foreach (ZusiRemoteControlNode n in nodes)
      {
        if ((n[uid1] != null || n[uid2] != null)
            && n[_uidBauart] is ZusiRemoteControlCommonAttribute a)
        {
          string b = a.GetValue<string>();
          if (!string.IsNullOrEmpty(b))
          {
            return b;
          }
        }
      }
      return null;
    }

    //---------------------------------------------------------------------
    // ZBS-Block (00 65 -> 00 08 Einstellungen bzw. 00 09 Betriebsdaten) vorhanden?
    private static bool HasZBSBlock(IEnumerable<ZusiRemoteControlNode> nodes)
    {
      ZusiRemoteID uidZBSSettings = new(2, 10, 0x65, 8);
      ZusiRemoteID uidZBSRunningData = new(2, 10, 0x65, 9);
      return nodes.Any((n) => n[uidZBSSettings] != null || n[uidZBSRunningData] != null);
    }

    //---------------------------------------------------------------------
    private static bool HasETCSBlock(IEnumerable<ZusiRemoteControlNode> nodes)
    {
      ZusiRemoteID uidETCSSettings = new(2, 10, 0x65, 4);
      ZusiRemoteID uidETCSRunningData = new(2, 10, 0x65, 5);
      return nodes.Any((n) => n[uidETCSSettings] != null || n[uidETCSRunningData] != null);
    }

    //---------------------------------------------------------------------
    public AtcObject()
        : this(new AtcSettings(), new AtcRunningData())
    { }

    //---------------------------------------------------------------------
    public AtcObject(IUpdateable settings, IUpdateable runningData)
    {
      _settings = settings;
      _runningData = runningData;
      _zubSettings = new AtcZUBSettings();
      _zubRunningData = new AtcZUBRunningData();
      //_etcsSettings = new AtcETCSSettings();
      //_etcsRunningData = new AtcETCSRunningData();
    }

    //---------------------------------------------------------------------
    protected AtcObject(string bauart)
    {
      _bauart = bauart;
    }

    //---------------------------------------------------------------------
    protected AtcObject(string bauart, IEnumerable<ZusiRemoteControlNode> nodes)
        : this(bauart)
    {
      var q = from n in nodes
              where n[_uidSettings] != null
              select n[_uidSettings];
      if (q != null && q.Any())
      {
        _settings = new AtcSettings(q);
      }

      q = from n in nodes
          where n[_uidRunningData] != null
          select n[_uidRunningData];
      if (q != null && q.Any())
      {
        _runningData = new AtcRunningData(q);
      }

      q = from n in nodes
          where n[_uidZUBSettings] != null
          select n[_uidZUBSettings];
      if (q != null && q.Any())
      {
        _zubSettings = new AtcZUBSettings(q);
      }

      q = from n in nodes
          where n[_uidZUBRunningData] != null
          select n[_uidZUBRunningData];
      if (q != null && q.Any())
      {
        _zubRunningData = new AtcZUBRunningData(q);
      }

      //q = from n in nodes
      //    where n[_uidETCSSettings] != null
      //    select n[_uidETCSSettings];
      //if (q != null && q.Any())
      //{
      //  _etcsSettings = new AtcETCSSettings(q);
      //}

      //q = from n in nodes
      //    where n[_uidETCSRunningData] != null
      //    select n[_uidETCSRunningData];
      //if (q != null && q.Any())
      //{
      //  _etcsRunningData = new AtcETCSRunningData(q);
      //}

    }

    //---------------------------------------------------------------------
    public virtual void Update(IUpdateable source)
    {
      if (source is AtcObject b)
      {
        if (!string.IsNullOrEmpty(b._bauart))
        {
          Bauart = b._bauart;
        }
        _settings.Update(b.Settings);
        _runningData.Update(b.RunningData);
        _zubSettings.Update(b.ZUBSettings);
        _zubRunningData.Update(b.ZUBRunningData);
        //_etcsSettings.Update(b.ETCSSettings);
        //_etcsRunningData.Update(b.ETCSRunningData);
      }
    }
  }
}

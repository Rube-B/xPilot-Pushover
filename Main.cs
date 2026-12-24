using System;
using System.IO;
using System.Reflection;
using Vatsim.Xpilot.PluginSdk;
using Vatsim.Xpilot.PluginSdk.Events;

namespace xPilotPushover;

public sealed class Main : IPlugin
{
    private const string Version = "1.0.0";
    private const string File = "xPilot-Pushover.ini";

    private IBroker _xPilot;
    private IniFile _ini;
    private Sender _sender;
    private Acars _acars;

    public string Name => "xPilot Pushover " + Version;

    public void Initialize(IBroker broker)
    {
        _xPilot = broker;
        var path = SettingsFile();
        if (path == null) { Log(File + " was not found. Put it in the same folder as xPilot-Pushover.dll."); return; }
        _ini = new IniFile(path);

        var driver = _ini.Read("General", "Driver").ToLowerInvariant();
        INotifier notifier = driver == "pushover" ? new Drivers.Pushover(_ini)
            : driver == "telegram" ? new Drivers.Telegram(_ini)
            : driver == "gotify" ? new Drivers.Gotify(_ini)
            : driver == "bark" ? new Drivers.Bark(_ini) : null;
        if (notifier == null) { Log("Set Driver in " + File + " to pushover, telegram, gotify or bark."); return; }
        if (!notifier.HasValidConfig()) { Log("Fill in the [" + driver + "] section of " + File + " and restart xPilot."); return; }
        _sender = new Sender(notifier, Log);

        if (_ini.Enabled("Hoppie", false))
        {
            var logon = _ini.Read("Hoppie", "LogonCode");
            if (logon.Length > 0) _acars = new Acars(_sender, Log, logon, _ini.Number("Hoppie", "Priority", 0));
            else Log("Hoppie is enabled, but LogonCode is empty.");
        }

        _xPilot.NetworkConnected += OnConnected;
        _xPilot.NetworkDisconnected += OnDisconnected;
        _xPilot.SessionEnded += OnSessionEnded;
        if (_ini.Enabled("RelayPrivate", true)) _xPilot.PrivateMessageReceived += OnPrivate;
        if (_ini.Enabled("RelayRadio", true)) _xPilot.RadioMessageReceived += OnRadio;
        if (_ini.Enabled("RelaySelcal", true)) _xPilot.SelcalAlertReceived += OnSelcal;
        if (_ini.Enabled("RelayBroadcast", true)) _xPilot.BroadcastMessageReceived += OnBroadcast;

        if (!_ini.Enabled("SilentStartup", false)) _sender.Send("Plugin loaded. Running version " + Version, "xPilot", 0);
        Log("Version " + Version + " loaded, using " + driver + ".");
    }

    private void OnConnected(object sender, NetworkConnectedEventArgs e)
    {
        if (_ini.Enabled("Connect", true)) _sender.Send("Connected as " + e.Callsign, "xPilot", _ini.Number("Connect", "Priority", 0));
        _acars?.Start(e.Callsign);
    }

    private void OnDisconnected(object sender, EventArgs e)
    {
        _acars?.Stop();
        if (_ini.Enabled("Disconnect", true)) _sender.Send("Disconnected from the network", "xPilot", _ini.Number("Disconnect", "Priority", 1));
    }

    private void OnSessionEnded(object sender, EventArgs e) => _acars?.Stop();

    private void OnPrivate(object sender, PrivateMessageReceivedEventArgs e) => _sender.Send(e.Message, e.From, _ini.Number("RelayPrivate", "Priority", 1));

    private void OnBroadcast(object sender, BroadcastMessageReceivedEventArgs e) => _sender.Send(e.Message, e.From + " (broadcast)", _ini.Number("RelayBroadcast", "Priority", 0));

    private void OnSelcal(object sender, SelcalAlertReceivedEventArgs e) => _sender.Send("SELCAL alert", e.From, _ini.Number("RelaySelcal", "Priority", 1));

    private void OnRadio(object sender, RadioMessageReceivedEventArgs e)
    {
        var callsign = _xPilot.Callsign;
        if (string.IsNullOrEmpty(callsign) || e.Message == null || !Mentions(e.Message, callsign)) return;
        _sender.Send(e.Message, e.From, _ini.Number("RelayRadio", "Priority", 1));
    }

    // True when the text contains the callsign as a whole word, so BEL12 does not match BEL123
    private static bool Mentions(string text, string callsign)
    {
        for (var i = text.IndexOf(callsign, StringComparison.OrdinalIgnoreCase); i >= 0; i = text.IndexOf(callsign, i + 1, StringComparison.OrdinalIgnoreCase))
        {
            var end = i + callsign.Length;
            if ((i == 0 || !char.IsLetterOrDigit(text[i - 1])) && (end == text.Length || !char.IsLetterOrDigit(text[end]))) return true;
        }
        return false;
    }

    private static string SettingsFile()
    {
        var here = Assembly.GetExecutingAssembly().Location;
        if (!string.IsNullOrEmpty(here))
        {
            var beside = Path.Combine(Path.GetDirectoryName(here), File);
            if (System.IO.File.Exists(beside)) return beside;
        }
        var usual = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "org.vatsim.xpilot");
        usual = Path.Combine(usual, "Plugins", Path.Combine("xPilot-Pushover", File));
        return System.IO.File.Exists(usual) ? usual : null;
    }

    private void Log(string text)
    {
        try { _xPilot.PostDebugMessage("xPilot Pushover: " + text); } catch (Exception) { }
    }
}

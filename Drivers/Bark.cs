using System.Collections.Generic;

namespace xPilotPushover.Drivers;

internal sealed class Bark : INotifier
{
    private readonly string _url, _key, _group;

    public Bark(IniFile ini)
    {
        _url = ini.Read("Bark", "Url").TrimEnd('/');
        _key = ini.Read("Bark", "Key");
        _group = ini.Read("Bark", "NotificationGroup");
    }

    public bool HasValidConfig() => _url.Length > 0 && _key.Length > 0;

    public string Url => _url + "/" + _key;

    public Dictionary<string, string> Form(string message, string title, int priority)
    {
        // See https://bark.day.app/#/en-us/tutorial?id=request-parameters
        var level = priority < 0 ? "passive" : priority == 1 ? "timeSensitive" : priority >= 2 ? "critical" : "active";
        return new Dictionary<string, string> { ["title"] = title, ["body"] = message, ["level"] = level, ["group"] = _group };
    }
}

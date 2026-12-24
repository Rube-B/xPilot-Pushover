using System;
using System.Collections.Generic;

namespace xPilotPushover.Drivers;

internal sealed class Gotify : INotifier
{
    private readonly string _url, _token;

    public Gotify(IniFile ini)
    {
        _url = ini.Read("Gotify", "Url").TrimEnd('/');
        _token = ini.Read("Gotify", "Token");
    }

    public bool HasValidConfig() => _url.Length > 0 && _token.Length > 0;

    public string Url => _url + "/message?token=" + Uri.EscapeDataString(_token);

    public Dictionary<string, string> Form(string message, string title, int priority)
    {
        return new Dictionary<string, string> { ["title"] = title, ["message"] = message, ["priority"] = priority.ToString() };
    }
}

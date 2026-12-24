using System;
using System.Collections.Generic;

namespace xPilotPushover.Drivers;

internal sealed class Pushover : INotifier
{
    private readonly string _token, _user, _device;
    private readonly int _retry, _expire;

    public Pushover(IniFile ini)
    {
        _token = ini.Read("Pushover", "ApiKey");
        _user = ini.Read("Pushover", "UserKey");
        _device = ini.Read("Pushover", "Device");
        // Pushover rejects an emergency message when these are out of range
        _retry = Math.Max(ini.Number("Pushover", "HighPriRetries", 30), 30);
        _expire = Math.Min(Math.Max(ini.Number("Pushover", "HighPriExpire", 300), 30), 10800);
    }

    public bool HasValidConfig() => _token.Length > 0 && _user.Length > 0;

    public string Url => "https://api.pushover.net/1/messages.json";

    public Dictionary<string, string> Form(string message, string title, int priority)
    {
        var form = new Dictionary<string, string>
        {
            ["token"] = _token,
            ["user"] = _user,
            ["title"] = title,
            ["message"] = message.Length > 1024 ? message.Substring(0, 1024) : message,
            ["priority"] = priority.ToString()
        };
        if (_device.Length > 0) form["device"] = _device;
        if (priority == 2)
        {
            form["retry"] = _retry.ToString();
            form["expire"] = _expire.ToString();
        }
        return form;
    }
}

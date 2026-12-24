using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace xPilotPushover;

// Reads the settings file. Works on Windows, macOS and Linux.
//
// xPilot ships a trimmed .NET, so many common functions do not exist inside it. File.ReadAllText and
// File.ReadAllLines are two of them; File.ReadAllBytes is available. See "Building" in the README.
internal sealed class IniFile
{
    private readonly Dictionary<string, string> _values = new Dictionary<string, string>();

    public IniFile(string path)
    {
        var text = Encoding.UTF8.GetString(File.ReadAllBytes(path));
        if (text.Length > 0 && text[0] == '\uFEFF') text = text.Substring(1);
        var section = "";
        foreach (var raw in text.Split('\n'))
        {
            var line = raw.Trim();
            if (line.Length == 0 || line[0] == ';' || line[0] == '#') continue;
            if (line[0] == '[' && line[line.Length - 1] == ']')
            {
                section = line.Substring(1, line.Length - 2).Trim().ToLowerInvariant();
                continue;
            }
            var i = line.IndexOf('=');
            if (i < 1) continue;
            var value = line.Substring(i + 1).Trim();
            if (value.Length >= 2 && value[0] == '"' && value[value.Length - 1] == '"')
                value = value.Substring(1, value.Length - 2);
            _values[section + "/" + line.Substring(0, i).Trim().ToLowerInvariant()] = value;
        }
    }

    public string Read(string section, string key)
    {
        return _values.TryGetValue(section.ToLowerInvariant() + "/" + key.ToLowerInvariant(), out var v) ? v : "";
    }

    public bool Enabled(string section, bool fallback)
    {
        var v = Read(section, "Enabled").ToLowerInvariant();
        return v == "true" || v != "false" && fallback;
    }

    public int Number(string section, string key, int fallback)
    {
        return int.TryParse(Read(section, key), out var n) ? n : fallback;
    }
}

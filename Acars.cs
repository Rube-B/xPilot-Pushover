using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;

namespace xPilotPushover;

// Reads Hoppie ACARS messages for your callsign. It only peeks, so your aircraft still receives them.
internal sealed class Acars
{
    private readonly Regex _message = new Regex(@"\{(\d+)\s(\w+)\s(\w+)\s\{([^\}]+)\}\}");
    private readonly Regex _dataPrefix = new Regex(@"\/data\d\/\d+\/\d*\/.+\/");
    private readonly Sender _sender;
    private readonly Action<string> _log;
    private readonly string _logon;
    private readonly int _priority;
    private CancellationTokenSource _running;

    public Acars(Sender sender, Action<string> log, string logon, int priority)
    {
        _sender = sender;
        _log = log;
        _logon = logon;
        _priority = priority;
    }

    public void Start(string callsign)
    {
        Stop();
        _running = new CancellationTokenSource();
        var stop = _running.Token;
        var url = "https://www.hoppie.nl/acars/system/connect.html?logon=" + Uri.EscapeDataString(_logon) +
                  "&from=" + Uri.EscapeDataString(callsign) + "&type=peek&to=SERVER";
        _sender.InBackground(() =>
        {
            var seen = new HashSet<string>();
            var first = true;
            while (!stop.IsCancellationRequested)
            {
                try
                {
                    var reply = Sender.Get(url);
                    if (reply.StartsWith("ok", StringComparison.Ordinal))
                    {
                        var found = _message.Matches(reply);
                        for (var i = 0; i < found.Count; i++)
                        {
                            var g = found[i].Groups;
                            var text = _dataPrefix.Replace(g[4].Value, "").Replace("@", "");
                            // The first check only remembers messages from before you connected
                            if (seen.Add(g[1].Value) && !first && text.Length > 0 && !stop.IsCancellationRequested)
                                _sender.Send(text, g[2].Value + " (" + g[3].Value.ToUpperInvariant() + ")", _priority);
                        }
                        first = false;
                    }
                    else _log("Hoppie refused the request. Check LogonCode in xPilot-Pushover.ini.");
                }
                catch (Exception ex) { _log("Hoppie is not reachable (" + ex.GetType().Name + ")."); }
                stop.WaitHandle.WaitOne(TimeSpan.FromSeconds(45));
            }
        });
    }

    public void Stop()
    {
        _running?.Cancel();
        _running = null;
    }
}

using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace xPilotPushover;

// All internet access. Runs in the background, so xPilot's window never waits for it.
internal sealed class Sender
{
    private static readonly HttpClient Client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
    private readonly INotifier _notifier;
    private readonly Action<string> _log;

    public Sender(INotifier notifier, Action<string> log)
    {
        _notifier = notifier;
        _log = log;
    }

    public static string Get(string url)
    {
        return Client.GetStringAsync(url).GetAwaiter().GetResult();
    }

    public void Send(string message, string title, int priority)
    {
        InBackground(() =>
        {
            var form = new StringBuilder();
            foreach (var pair in _notifier.Form(message, title, priority))
            {
                if (form.Length > 0) form.Append('&');
                form.Append(Uri.EscapeDataString(pair.Key)).Append('=').Append(Uri.EscapeDataString(pair.Value ?? ""));
            }
            using var body = new ByteArrayContent(Encoding.UTF8.GetBytes(form.ToString()));
            body.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded", "utf-8");
            using var response = Client.PostAsync(_notifier.Url, body, CancellationToken.None).GetAwaiter().GetResult();
            if (!response.IsSuccessStatusCode)
                _log("The message was refused (HTTP " + ((int)response.StatusCode).ToString() + "). Check the keys in xPilot-Pushover.ini.");
        });
    }

    public void InBackground(Action work)
    {
        Action safe = () =>
        {
            // Only the type of the error is logged: its text can contain the web address, and with it your keys.
            try { work(); }
            catch (Exception ex) { _log("Could not reach the internet service (" + ex.GetType().Name + ")."); }
        };
        Task.Run(safe);
    }
}

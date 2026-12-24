using System.Collections.Generic;

namespace xPilotPushover;

// One way of getting a message to your phone. It only describes the web request; Sender performs it.
internal interface INotifier
{
    bool HasValidConfig();
    string Url { get; }
    Dictionary<string, string> Form(string message, string title, int priority);
}

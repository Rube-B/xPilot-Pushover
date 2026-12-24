using System.Collections.Generic;

namespace xPilotPushover.Drivers;

internal sealed class Telegram : INotifier
{
    private readonly string _botToken, _chatId;

    public Telegram(IniFile ini)
    {
        _botToken = ini.Read("Telegram", "BotToken");
        _chatId = ini.Read("Telegram", "ChatId");
    }

    public bool HasValidConfig() => _botToken.Length > 0 && _chatId.Length > 0;

    public string Url => "https://api.telegram.org/bot" + _botToken + "/sendMessage";

    public Dictionary<string, string> Form(string message, string title, int priority)
    {
        return new Dictionary<string, string> { ["chat_id"] = _chatId, ["text"] = title.Length > 0 ? title + "\n\n" + message : message };
    }
}

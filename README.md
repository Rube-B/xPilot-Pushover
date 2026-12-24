# xPilot Pushover

Get your [xPilot](https://xpilot.app) and [Hoppie](https://www.hoppie.nl/acars/) messages on your phone through [Pushover](https://pushover.net/), [Telegram](https://telegram.org/), [Gotify](https://gotify.net/) or [Bark](https://bark.day.app/#/en-us/?id=bark).

This is an unofficial X-Plane version of [vPilot Pushover](https://github.com/blt950/vPilot-Pushover) by [@blt950](https://github.com/blt950) and its contributors. It is a separate project: please report problems [here](../../issues), not to the original author. It is not affiliated with xPilot or VATSIM.

> **Beta:** xPilot's plugin support is still in beta, so an xPilot update can break this plugin.

## What you get on your phone

- Private messages
- Text radio messages that mention your callsign
- SELCAL alerts and network broadcasts
- Hoppie ACARS messages (your aircraft still receives them too)
- A message when you connect or get disconnected

You still have to be able to respond to ATC. This plugin helps you notice a message; it does not replace being there.

## Installation

You need xPilot 4.

1. Close xPilot.
2. Download the `.zip` from the [releases page](../../releases).
3. Extract the `xPilot-Pushover` folder into xPilot's `Plugins` folder, so that you get `Plugins/xPilot-Pushover/xPilot-Pushover.dll`:
   - Windows: `%LOCALAPPDATA%\org.vatsim.xpilot\Plugins`
   - macOS: `~/Library/Application Support/org.vatsim.xpilot/Plugins`
   - Linux: `~/.local/share/org.vatsim.xpilot/Plugins`
4. Open `xPilot-Pushover.ini` in a text editor and fill in the [settings](#settings).
5. Start xPilot. Your phone gets "Plugin loaded".

Only tested on Windows so far.

## Settings

Set `Driver` under `[General]` to `pushover`, `telegram`, `gotify` or `bark`, and fill in that section. The other sections are ignored.

| Section | Keys |
|---|---|
| `[Pushover]` | `UserKey` from your [dashboard](https://pushover.net/) and an `ApiKey` that you [create yourself](https://pushover.net/apps/build). Optional: `Device`, and `HighPriRetries` and `HighPriExpire` for priority 2 |
| `[Telegram]` | `BotToken` and `ChatId`, see [this guide](telegram.md) |
| `[Gotify]` | `Url` of your server and an application `Token` |
| `[Bark]` | `Key` from the app. Change `Url` only if you host your own server |
| `[Hoppie]` | `Enabled=true` and your `LogonCode` |

These sections each have `Enabled` (`true` or `false`) and `Priority`: `[RelayPrivate]`, `[RelayRadio]`, `[RelaySelcal]`, `[RelayBroadcast]`, `[Connect]`, `[Disconnect]` and `[Hoppie]`. Priority runs from `-2` to `2` for Pushover, `0` to `10` for Gotify and `-1` to `2` for Bark. Telegram ignores it.

Set `Enabled=true` under `[SilentStartup]` to skip the startup message.

**Keep `xPilot-Pushover.ini` to yourself.** It holds your keys, so leave it out of screenshots and bug reports.

## Troubleshooting

Type `.logs` in xPilot to open the log folder, and look for lines with "xPilot Pushover".

- **No line at all:** the folder and the `.dll` must both be called `xPilot-Pushover`. Windows may also have blocked the download: right-click the `.dll`, choose Properties and tick Unblock.
- **"was not found":** the `.ini` must be in the same folder as the `.dll`.
- **"The message was refused":** check your keys.
- **A `MissingMethodException`:** your xPilot version lacks something the plugin uses. Please open an issue with your xPilot version.

## Building

You need the .NET 10 SDK.

```
git clone --recurse-submodules <address of this repository>
cd xPilot-Pushover
dotnet publish -c Release
```

xPilot ships a trimmed .NET: functions that xPilot does not use itself are often removed, and a plugin that calls one fails with a `MissingMethodException` or `FileNotFoundException`, even though it builds fine. Test every change inside xPilot.

## License

[GPL-3.0](LICENSE), like the original. Changed from vPilot Pushover in December 2026: ported to the xPilot plugin SDK and .NET 10, settings reading and sending rewritten, MQTT and the update check removed, connect and broadcast messages added.

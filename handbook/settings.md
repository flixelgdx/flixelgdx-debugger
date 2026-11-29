# Settings and Files

The app has only a handful of settings, all in one dialog, and keeps them (with your panel layout) in one small file.
This guide lists every setting, where the file lives, and how to start fresh.

## Table of contents

1. [The settings dialog](#the-settings-dialog)
2. [Every setting](#every-setting)
3. [What happens when you press Save](#what-happens-when-you-press-save)
4. [Where the settings file lives](#where-the-settings-file-lives)
5. [What is inside the file](#what-is-inside-the-file)
6. [Starting fresh](#starting-fresh)
7. [Check your understanding](#check-your-understanding)

## The settings dialog

Open it with **Debug > Settings...**. Press **Save** to apply your changes, or **Cancel** (or Escape) to throw them
away.

> **[IMAGE NEEDED: `images/settings-dialog.png`]** The whole Settings dialog with default values: Port 6510, "Listen on
> all network interfaces" unticked, "Enable MCP server for AI agents" unticked, and the note about servers restarting
> at the bottom.

## Every setting

| Setting | Default | What it does |
|---------|---------|--------------|
| **Port** | 6510 | The port games connect to. Any number from 1 to 65535. Change it only if another program uses 6510, and tell your games the new port with `flixel.debugHost`. |
| **Listen on all network interfaces** | Off | Lets games on other devices (a phone on Wi-Fi, another computer) connect. Keep it off on networks you do not trust. See [Phones, Browsers, and Other Computers](remote-debugging.md#phones-and-other-computers-over-wi-fi). |
| **Enable MCP server for AI agents** | Off | Starts the server AI agents connect to. See [Letting an AI Agent Debug Your Game](ai-agents.md). |
| **MCP port** | 6511 | The MCP server's port. Shown only while the MCP server is enabled. It must differ from the game port. |

The dialog checks the ports as you type and shows a red message under a field that is not a valid port, such as "Enter
a port number from 1 to 65535." or "The MCP port must differ from the game port."

## What happens when you press Save

- **Changing the port or the network option restarts the game server.** Connected games drop for a moment and reconnect
  by themselves (as long as they still know the right port).
- **Changing the MCP option or port restarts the MCP server.** Agents may need to reconnect.
- The settings are written to disk at once. If that fails (for example, the folder is read-only), a toast says "The
  settings could not be saved to disk. They apply until you close the app."

## Where the settings file lives

The file is named `settings.json`, in a `flixelgdx-debugger` folder inside your user's application data folder:

| System | Path |
|--------|------|
| Windows | `%APPDATA%\flixelgdx-debugger\settings.json` (usually `C:\Users\<you>\AppData\Roaming\flixelgdx-debugger\settings.json`) |
| Linux | `~/.config/flixelgdx-debugger/settings.json` |
| macOS | `~/.config/flixelgdx-debugger/settings.json` |

It lives outside the app's own folder, so updating or moving the app keeps your settings and layout.

## What is inside the file

The file is plain JSON. Besides the four settings above, it holds:

- `windowLayout`: the shape of your panel layout (the groups, their sizes, the tabs in each, and the closed tabs),
  stored as one string.
- `panelVisibility`: which panels are open, by panel id.

Both are written when you close the app.

You rarely need to edit it by hand. If you do, close the app first, because it rewrites the file on close.

## Starting fresh

- **To reset only the layout**, use **Debug > Reset layout**.
- **To reset everything**, close the app and delete `settings.json`. The next start uses the defaults.

If the file is ever damaged (for example, half written during a power cut), the app does not crash. It renames the broken
file to `settings.json.bad`, so you can look at it, and starts with the defaults.

## Check your understanding

1. You changed the port to 7000. What must you also change?
2. Where do you look for your layout after reinstalling the app?
3. The app started with default settings and your layout is gone. There is a `settings.json.bad` next to the settings
   file. What happened?

(Answers: tell your games to use port 7000 with `flixel.debugHost=127.0.0.1:7000`; nowhere new: it is in your user's
settings folder, untouched by the reinstall; the old file could not be read, so the app set it aside and started fresh.)

**Next:** [Troubleshooting](troubleshooting.md)

# Troubleshooting

Something not working? Find the symptom or the exact message below. Each entry says what it means and how to fix it.

## Table of contents

1. [The game does not connect](#the-game-does-not-connect)
2. [Port 6510 is already in use](#port-6510-is-already-in-use)
3. [The server could not start](#the-server-could-not-start)
4. [Android problems](#android-problems)
5. [Panel messages](#panel-messages)
6. [A panel is missing or looks different](#a-panel-is-missing-or-looks-different)
7. [The game froze or the camera stopped following](#the-game-froze-or-the-camera-stopped-following)
8. [MCP server problems](#mcp-server-problems)
9. [Settings problems](#settings-problems)
10. [Still stuck?](#still-stuck)

## The game does not connect

The blue "No game is connected yet" banner stays up. Work down this list:

1. **Is the game in debug mode?** On desktop, the JVM needs `-Dflixel.mode=debug`, or run `./gradlew :desktop:debug`.
   A release-mode game never connects.
2. **Is the app's server running?** The bottom right of the status bar should show `ws://127.0.0.1:6510/`. If it says
   `Server stopped`, see the next section.
3. **Do the ports match?** If you changed the app's port, the game needs `-Dflixel.debugHost=127.0.0.1:<port>`.
4. **Is the game somewhere else?** A phone, a browser on another machine, or another computer needs an extra step. See
   [Phones, Browsers, and Other Computers](remote-debugging.md).
5. **Is something blocking local connections?** Some antivirus or firewall tools block even connections inside one
   computer. Allow the app, or try another port.
6. **Read the game's own output.** Check the game's console (or the browser's developer tools, or logcat on Android)
   for messages about the debugger.

## Port 6510 is already in use

The yellow banner says "Port 6510 is already in use. Close the other debugger or change the port in Settings."

Only one program can listen on a port. Usually it is a **second copy of the debugger**, maybe hidden behind other
windows or left running in a terminal. Close it, then click **Retry** in the banner.

If it is another program, open **Debug > Settings...**, choose another port, and press **Save**. Then tell your games
the new port with `flixel.debugHost`.

> **[IMAGE NEEDED: `images/port-in-use.png`]** The yellow banner under the game row with the "Port 6510 is already in
> use" message and its Retry button.

## The server could not start

The yellow banner says "The server could not start:" followed by a reason. This is rare. Common causes are a port number
your system reserves (try one above 1024), or security software. Change the port in Settings, or click **Retry**.

## Android problems

| Symptom or message | Fix |
|--------------------|-----|
| adb was not found. | Install the Android SDK platform-tools (Android Studio includes them). Set `ANDROID_HOME`, or add the folder with `adb` to your `PATH`, then restart the app. |
| No device is connected. | Plug the phone in and turn on USB debugging. Try another cable or USB port. |
| The device has not authorized this computer. | Unlock the phone and accept the "Allow USB debugging?" prompt. |
| adb did not answer in time. | Unplug and replug, or run `adb kill-server`, then try again. |
| adb could not forward the port. | Run `adb reverse --remove-all`, then try again. |
| It worked yesterday, not today. | Forwarding is lost when you unplug or `adb` restarts. Click **Connect Android device** again. |
| The game on the phone pauses by itself. | The phone locked or dozed. Keep the screen on. |

More in [Phones, Browsers, and Other Computers](remote-debugging.md).

## Panel messages

| Message in a panel | Meaning and fix |
|--------------------|-----------------|
| No game is connected. | Connect a game. |
| Waiting for the game to send this panel... | Normally gone at once. If it stays, the game may be stuck (paused in an IDE breakpoint, for example) or very busy. |
| The game disconnected. | The game quit or crashed. Its last data stays on screen. It comes back by itself when the game reconnects. |
| The connected game has no panel with this id. | Your layout has a tab for a panel this game does not have (often a custom panel from another game). Close the tab, or ignore it. |

## A panel is missing or looks different

- **Missing tab:** it is closed or hidden behind another tab. Check the **Debug** menu, or use **Debug > Reset layout**.
- **Looks different from this handbook:** the game replaced the built-in panel with its own design, or uses a newer
  FlixelGDX.
- **Part of a panel is missing:** the game may use a widget type this version of the app does not know, which it skips
  safely. Update the app.
- **Values not updating:** a panel behind another tab is not built. Bring it to the front.

## The game froze or the camera stopped following

- **Frozen:** the game is probably paused. Look for `PAUSED` in the status bar and press **F3**.
- **Frozen, and not paused:** the game may be stopped at a breakpoint in your IDE. Resume it there.
- **The camera does not follow the player:** the free camera is on. Press **F4**, or click **Reset camera** in the
  Viewport.
- **Keys do nothing in the game:** while the free camera is on, the game ignores the keys it uses (W, A, S, D, the
  arrows, Q, E). Turn it off.

## MCP server problems

| Symptom or message | Fix |
|--------------------|-----|
| The MCP port 6511 is already in use. Change it in Settings. | Another program uses it, often a second copy of the debugger. Close it, or pick another MCP port and update your agent's configuration. |
| The status bar says `MCP: port 6511 unavailable`. | Same as above: the server could not start on that port. |
| The agent cannot reach the server. | Check that the status bar shows `MCP: 127.0.0.1:<port>`, and that the agent's address uses the same port and ends in `/mcp`. |
| The agent says no game is connected. | Start the game in debug mode. |
| Screenshot or input tools return an error. | The game's FlixelGDX version is too old for them. Update the framework; the other tools still work. |

## Settings problems

| Symptom or message | Fix |
|--------------------|-----|
| The settings could not be saved to disk. They apply until you close the app. | The settings folder is not writable. Check its permissions (see [Settings and Files](settings.md#where-the-settings-file-lives)). |
| Everything is back to defaults, and a `settings.json.bad` file appeared. | The settings file was damaged, so the app set it aside and started fresh. |
| Enter a port number from 1 to 65535. | The port field has something that is not a valid port. |
| The MCP port must differ from the game port. | Pick two different ports. |

## Still stuck?

Open an issue on the [debugger's issue tracker](https://github.com/flixelgdx/flixelgdx-debugger/issues) with:

- Your system and the app's version.
- The platform the game runs on, and its FlixelGDX version.
- What you did, what you expected, and what happened instead.
- Any messages from the app's banners or toasts, and from the game's log.

**Next:** [Bug-Hunting Recipes](recipes.md)

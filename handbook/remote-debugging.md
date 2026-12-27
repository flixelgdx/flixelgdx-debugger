# Phones, Browsers, and Other Computers

A game on the same computer as the app connects by itself. A game anywhere else needs one more step, because
`127.0.0.1`, the address a game tries by default, always means "this same device." On a phone, that is the phone, not
your computer. This guide covers phones over USB, phones and other machines over Wi-Fi, emulators, and games in a
browser.

## Table of contents

1. [Forwarding mail](#forwarding-mail)
2. [Phones over USB](#phones-over-usb)
3. [When Connect Android device fails](#when-connect-android-device-fails)
4. [Phones and other computers over Wi-Fi](#phones-and-other-computers-over-wi-fi)
5. [Emulators](#emulators)
6. [Games in a browser](#games-in-a-browser)
7. [Debugging without a keyboard](#debugging-without-a-keyboard)
8. [Common mistakes](#common-mistakes)
9. [Check your understanding](#check-your-understanding)

## Forwarding mail

Imagine the game always mails its letters to "my own house." On your computer, that is where the app lives, so the
letters arrive. On a phone, "my own house" is the phone, and the letters go nowhere. There are two fixes:

- **Forward the mail.** Tell the phone's post office that anything addressed to its own port 6510 should travel down the
  USB cable to your computer. That is `adb reverse`, and it needs no change to the game.
- **Write a real address.** Tell the game your computer's network address, so its letters go straight there over
  Wi-Fi. That is the `flixel.debugHost` setting.

## Phones over USB

This is the easiest way to debug an Android game.

1. On the phone, turn on **Developer options** and **USB debugging** (in the phone's settings; search for "build number"
   and tap it seven times to unlock developer options).
2. Plug the phone in with a USB cable. If the phone asks "Allow USB debugging?", tap **Allow**.
3. In the app, click **Connect Android device**. With one phone plugged in, it forwards the port right away. With
   several, it asks which one to use.
4. A toast confirms: "Port 6510 is forwarded. The game can connect to 127.0.0.1:6510."
5. Start a debug build of the game on the phone. It connects like a desktop game.

> **[IMAGE NEEDED: `images/device-picker.png`]** The "Choose an Android device" dialog with two devices listed (a phone
> and an emulator), one selected, and the "Use this device" button.

The button does exactly what this command does, so you can also run it yourself:

```bash
adb reverse tcp:6510 tcp:6510
```

The forwarding is lost when you unplug the cable or `adb` restarts. Click the button again after reconnecting.

The app needs `adb`, the Android Debug Bridge, from the Android SDK's platform-tools. It looks for it in the
`platform-tools` folder of `ANDROID_HOME` or `ANDROID_SDK_ROOT`, then on your `PATH`. Android Studio installs it for
you.

## When Connect Android device fails

The toast says what went wrong:

| Message | Fix |
|---------|-----|
| adb was not found. | Install the Android SDK platform-tools (or Android Studio), and set `ANDROID_HOME` or add `adb` to your `PATH`. Restart the app afterward so it sees the change. |
| No device is connected. | Plug the phone in and turn on USB debugging. Try another cable: some only charge. |
| The device has not authorized this computer. | Unlock the phone and accept the "Allow USB debugging?" prompt, then click the button again. |
| adb did not answer within a few seconds. | Unplug and replug the phone, or run `adb kill-server` and try again. |
| adb could not forward port 6510. | Another tool may hold the forwarding. Run `adb reverse --remove-all` and try again. |

See [Troubleshooting](troubleshooting.md) for more.

## Phones and other computers over Wi-Fi

Use Wi-Fi when there is no cable, or to debug a game running on another computer (a test PC, a laptop, a Steam Deck).

1. **Let the app accept network connections.** Open **Debug > Settings...**, tick **Listen on all network interfaces**,
   and press **Save**. The status bar now shows `ws://0.0.0.0:6510/`.
2. **Find your computer's address** on the local network, such as `192.168.1.20`. (On Windows, run `ipconfig`; on macOS
   and Linux, `ip addr` or your network settings.)
3. **Allow the port through your firewall** if your system asks or blocks it. Allow private networks only.
4. **Tell the game the address**:

| Platform | How |
|----------|-----|
| Desktop | `-Dflixel.debugHost=192.168.1.20:6510` |
| Web | `?flixel.mode=debug&flixel.debugHost=192.168.1.20:6510` in the page address |
| Android | `adb shell am start -n <package>/<activity> -e flixel.debugHost 192.168.1.20:6510` |

> **[IMAGE NEEDED: `images/settings-network.png`]** The Settings dialog with "Listen on all network interfaces" ticked,
> and its note about trusted networks visible.

**Keep this setting off on networks you do not trust**, such as a cafe or a conference. While it is on, anyone on the
same network can connect a game to your app. (They cannot control your computer, but they could fill your app with
their own game's data.) The MCP server for AI agents always stays on your computer only, whatever this setting says.

## Emulators

The Android emulator works with **Connect Android device** like a real phone, since `adb` sees it as a device. It is
listed in the device picker when a phone is plugged in too.

## Games in a browser

Open the game with `?flixel.mode=debug` (or just `?debug`) in the address, or run `./gradlew :html5:debug`. It connects
to the app on the same computer like any other game. Its entry in the Game dropdown shows the web platform.

- Log lines also appear in the browser's own developer tools console, with correct file and line numbers.
- The browser's developer tools stay useful for network and loading questions, such as whether every asset downloaded.
- A game served from a secure `https://` site on another machine may be blocked by the browser from reaching an app on a
  different computer over plain `ws://`. Serve the game over `http://` while debugging it across machines, or run the
  browser on the same computer as the app.
- A browser tab in the background may slow down or pause the game. Keep the tab visible while debugging.

## Debugging without a keyboard

A phone has no keyboard for the debugger's hotkeys, so use the app for everything:

- **Viewport**: click to select, drag to move objects, right-drag to pan, and scroll to zoom the game's camera. See
  [Scene, Viewport, and Inspector](scene-viewport-inspector.md#the-viewport-panel).
- **Controls**, the **Game** menu, and F2, F3, and F4 in the app window: hitboxes, pause, step, and the free camera.
- **Console**: every command works the same.

A locked or dozing phone pauses the game, so keep the screen on while debugging (developer options have a "Stay awake"
setting for while the phone charges).

## Common mistakes

- **Forgetting to forward again.** After replugging the cable, the forwarding is gone. Click **Connect Android device**
  again.
- **Listening on all interfaces, but no `flixel.debugHost`.** The game still tries `127.0.0.1`. Give it your computer's
  address.
- **Using the wrong network.** The phone and the computer must be on the same network. A phone on mobile data, or on a
  guest Wi-Fi that isolates devices, cannot reach your computer.
- **Leaving "Listen on all network interfaces" on.** Turn it off when you are done.

## Check your understanding

1. You plugged a phone in and clicked Connect Android device. The game still does not connect. What else must be true?
2. Can you debug a phone over Wi-Fi without touching the app's settings?
3. Why does a game on a phone not just connect to `127.0.0.1:6510` like on desktop?

(Answers: the game must be a debug build, and the phone must have accepted USB debugging; no, the app must listen on
all network interfaces, otherwise it only accepts games on the same computer; because on the phone, `127.0.0.1` is the
phone itself.)

**Next:** [Letting an AI Agent Debug Your Game](ai-agents.md)

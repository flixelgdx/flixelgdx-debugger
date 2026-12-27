# Installing and Running the App

The debugger is a single, self-contained program. It needs nothing else installed: no .NET, no Java, no SDK. This guide
covers downloading it, starting it for the first time on each system, and building it from source if you want the
newest changes.

## Table of contents

1. [Which download do I need?](#which-download-do-i-need)
2. [Installing on Windows](#installing-on-windows)
3. [Installing on macOS](#installing-on-macos)
4. [Installing on Linux](#installing-on-linux)
5. [Building from source](#building-from-source)
6. [Updating](#updating)
7. [Common mistakes](#common-mistakes)
8. [Check your understanding](#check-your-understanding)

## Which download do I need?

Open the [Releases page](https://github.com/flixelgdx/flixelgdx-debugger/releases) and download the zip for your system
from the newest release:

| Your computer | Download |
|---------------|----------|
| Windows on a normal PC (Intel or AMD) | `flixelgdx-debugger-win-x64.zip` |
| Windows on an ARM PC (such as a Snapdragon laptop) | `flixelgdx-debugger-win-arm64.zip` |
| A Mac with Apple Silicon (M1 or newer) | `flixelgdx-debugger-osx-arm64.zip` |
| Linux on a normal PC (Intel or AMD) | `flixelgdx-debugger-linux-x64.zip` |
| Linux on ARM (such as a Raspberry Pi 4 or 5 with a 64-bit system) | `flixelgdx-debugger-linux-arm64.zip` |

Not sure which one? On Windows, open **Settings > System > About** and look at "System type". On Linux, run `uname -m`:
`x86_64` means x64, and `aarch64` means ARM64.

> **[IMAGE NEEDED: `images/releases-page.png`]** The GitHub Releases page of the debugger with the newest release
> expanded and its five zip files visible under "Assets", the one for the reader's system circled.

## Installing on Windows

1. Unzip the download into a folder of your choice, such as `C:\Tools\FlixelDebugger`.
2. Double-click `FlixelDebugger.App.exe`.
3. If Windows SmartScreen says it "protected your PC", click **More info**, then **Run anyway**.
4. If Windows Firewall asks whether to allow the app on networks, you can click **Cancel** for normal use: a game on the
   same computer does not need it. Allow private networks only if you plan to debug a phone over Wi-Fi (see
   [Phones, Browsers, and Other Computers](remote-debugging.md)).

Tip: right-click the exe and choose **Pin to Start** or **Send to > Desktop (create shortcut)** so it is one click away.

## Installing on macOS

1. Double-click the zip to unzip it.
2. Open the unzipped folder and double-click `FlixelDebugger.App`. (It is a plain program rather than an app bundle, so
   macOS opens a Terminal window next to it. That is normal; closing the Terminal window closes the app.)
3. If macOS says the app "cannot be opened because the developer cannot be verified", open **System Settings > Privacy
   & Security**, scroll down, and click **Open Anyway** next to the message about the app. You only need to do this once.

You can also start it from a terminal in the unzipped folder with `./FlixelDebugger.App`.

## Installing on Linux

1. Unzip the download, for example into `~/Applications/flixelgdx-debugger`.
2. Run the app from a terminal in that folder:

```bash
./FlixelDebugger.App
```

The zip keeps the file's "executable" permission. If your unzip tool lost it, run `chmod +x FlixelDebugger.App` first.

## Building from source

Build from source if you want changes that are not in a release yet, or if you want to help develop the app.

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download).
2. Clone the repository and run the app:

```bash
git clone https://github.com/flixelgdx/flixelgdx-debugger.git
```

```bash
cd flixelgdx-debugger
```

```bash
dotnet run --project src/FlixelDebugger.App
```

The first build downloads its packages and takes a minute; later runs start much faster. [`CONTRIBUTING.md`](../CONTRIBUTING.md)
has everything else you need to work on the app.

## Updating

Download the newest zip and unzip it over the old folder (or into a new one and delete the old one). Your settings and
your panel layout are stored outside the app's folder, so they survive the update. See
[Settings and Files](settings.md#where-the-settings-file-lives).

## Common mistakes

- **Running the app from inside the zip.** Some systems let you open files in a zip without unzipping it. The app may
  start but fail in odd ways. Always unzip first.
- **Downloading the wrong architecture.** An ARM64 build will not start on an x64 computer, and the other way around.
- **Starting two copies.** Only one program can listen on port 6510. The second copy shows a "port is already in use"
  banner. Close one, or give the other a different port (see [Troubleshooting](troubleshooting.md#port-6510-is-already-in-use)).

## Check your understanding

1. Does the debugger need Java or .NET installed to run?
2. You update the app by unzipping a new release. Do you lose your panel layout?

(Answers: no, each release is self-contained; no, the layout is saved in your user settings folder, not next to the
app.)

**Next:** [Connecting a Game](connecting.md)

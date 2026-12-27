# Connecting a Game

The app and the game find each other on their own in most cases. This guide covers turning on debug mode on every
platform, the connection itself, debugging several games at once, and what happens when a game quits or restarts.

Phones, browsers, and games on another computer need one extra step each, covered in
[Phones, Browsers, and Other Computers](remote-debugging.md).

## Table of contents

1. [The doorbell](#the-doorbell)
2. [Step 1: start the app](#step-1-start-the-app)
3. [Step 2: start the game in debug mode](#step-2-start-the-game-in-debug-mode)
4. [Step 3: watch it connect](#step-3-watch-it-connect)
5. [Several games at once](#several-games-at-once)
6. [When a game disconnects or restarts](#when-a-game-disconnects-or-restarts)
7. [Changing the port](#changing-the-port)
8. [Common mistakes](#common-mistakes)
9. [Check your understanding](#check-your-understanding)

## The doorbell

The app is like a house with a doorbell, and the game is a visitor. The house does not go looking for visitors; it just
waits with the porch light on. A visitor who finds nobody home waits a moment and rings again, and keeps doing that
until someone answers.

In real terms: the app listens on **port 6510** of your computer. A game in debug mode connects to `127.0.0.1:6510`
(which means "this same computer"), and if nobody answers, it tries again every couple of seconds. So you can start the
app and the game in either order.

## Step 1: start the app

Start the debugger (see [Installing and Running the App](installing.md)). With no game connected yet, a blue banner says
so, and the status bar at the bottom right shows the address it listens on, `ws://127.0.0.1:6510/`.

> **[IMAGE NEEDED: `images/no-game-connected.png`]** The main window right after launch with no game: the empty "Game"
> dropdown reading "No game connected", the blue banner under it, and the status bar showing `ws://127.0.0.1:6510/`.

## Step 2: start the game in debug mode

A FlixelGDX game runs in release mode unless told otherwise, so nothing debug-related ever reaches players by accident.
Pick the way that fits your platform:

| Platform | How to start in debug mode |
|----------|----------------------------|
| Desktop | Run `./gradlew :desktop:debug` in a generated project, or pass `-Dflixel.mode=debug` to the JVM. |
| Web | Run `./gradlew :html5:debug`, or add `?flixel.mode=debug` (or just `?debug`) to the page address. |
| Android | Any debuggable build (a normal debug build) runs in debug mode. It also needs the port forwarded; see [Phones](remote-debugging.md#phones-over-usb). |
| Any platform | Select a profile with `app.mode = "debug"` in `project.toml`, such as `-Pflixel.profile=dev`. |

If you run the game from an IDE, add `-Dflixel.mode=debug` to the "VM options" of its run configuration.

## Step 3: watch it connect

Within a second or two of the game starting:

1. The blue banner disappears.
2. The **Game** dropdown at the top shows the game, for example `My Game (Desktop, Linux) - 1 ms`: its title, its
   platform, its device, and its ping (how long a message takes to go to the game and back).
3. The panels fill in. The first time ever, the window arranges them in the default layout (see
   [Arranging Panels](layout.md)).
4. The status bar shows the game's frame rate, memory, and whether it is paused.

> **[GIF NEEDED: `images/first-connection.gif`]** About five seconds: the empty app window, then a game window
> starting next to it, then the banner disappearing and every panel filling in with live data at once.

That is it. No address to type, no button to press.

## Several games at once

Any number of games can connect at the same time, for example a desktop build and a phone build of the same game, or
two copies to test multiplayer. Each one gets its own entry in the **Game** dropdown.

- The **first game to connect is selected** automatically.
- The panels, the menus, and the status bar always show the **selected** game. Pick another game in the dropdown to
  switch; the panels refill with that game's data.
- Each entry shows its own ping, so you can tell them apart at a glance.

> **[IMAGE NEEDED: `images/game-list.png`]** The Game dropdown opened with three games in it: a desktop build, an
> Android build with a phone model as its device, and a web build, each with its own ping.

## When a game disconnects or restarts

When the selected game quits or crashes, the app **keeps its last data on screen**. The status bar adds
"Disconnected" after the game's name, and its entry in the dropdown says "disconnected" instead of a ping. This is
handy after a crash: the last logs, the scene, and the stats from just before it are still there to read.

When **the same game comes back** (the same title on the same device), it replaces the old entry and is selected again
by itself. So the normal edit, rebuild, and run loop needs no clicks in the app at all.

A disconnected game that is not selected is removed from the list after a moment, so the list never fills up with old
entries.

## Changing the port

Port 6510 is the default on both sides, so you rarely need to change it. If another program already uses it:

1. Open **Debug > Settings...**, type a new **Port**, and press **Save**. The app restarts its server on the new port.
2. Tell the game about the new port with `-Dflixel.debugHost=127.0.0.1:<port>` (or the matching option on other
   platforms; see [Phones, Browsers, and Other Computers](remote-debugging.md)).

## Common mistakes

- **Running the game normally.** A release-mode game never connects. If the banner stays, check the run configuration
  for `-Dflixel.mode=debug`.
- **Two debuggers at once.** Only one program can listen on a port. The second copy shows a yellow "port is already in
  use" banner and will not see any games.
- **A firewall or antivirus blocking local connections.** Rare, but some security tools block even connections inside
  one computer. Allow the app, or try another port.
- **Looking at the wrong game.** With several games connected, the panels show only the selected one. Check the
  dropdown.

## Check your understanding

1. The game started a minute before the app. Will it connect?
2. You restart the game after a code change. What do you have to click in the app?
3. The game crashed. Where can you read its last log lines?

(Answers: yes, it keeps retrying every couple of seconds; nothing, the same game reconnecting is selected again by
itself; in the Logs panel, which keeps the last data of a disconnected game.)

**Next:** [A Tour of the Window](the-window.md)

# What the Debugger Is: The Mental Model

Bugs in games are often about things you cannot see: an enemy one pixel inside a wall, a timer that never resets, a
texture loaded twice, a save value written under the wrong key. Printing log lines helps, but you have to guess what to
print *before* you run the game. The FlixelGDX Debugger turns that around: it shows the whole game while it runs, and
lets you pause it, step it one frame at a time, and change things.

This guide explains the ideas behind the app. Once they click, everything else in the handbook will feel obvious.

## Table of contents

1. [The race car and the pit wall](#the-race-car-and-the-pit-wall)
2. [Who builds the panels](#who-builds-the-panels)
3. [The server and the client](#the-server-and-the-client)
4. [Hidden panels cost nothing](#hidden-panels-cost-nothing)
5. [What the app does on its own](#what-the-app-does-on-its-own)
6. [What the debugger is not](#what-the-debugger-is-not)
7. [Check your understanding](#check-your-understanding)

## The race car and the pit wall

Think of a race car and its pit wall. The car (your game) is out on the track and carries sensors everywhere. A radio
link sends their readings to the pit wall (the debugger app, a separate desktop program), where the crew watches
screens and can radio instructions back: "pit this lap," "turn the engine down." The car never needs a screen of its
own, and the pit wall never needs to know how the car is built. It only shows what the car sends.

That split has three nice consequences:

- **One debugger for every platform.** The same app debugs a desktop game, a browser tab, or a phone.
- **The game stays fast.** Nothing heavy is drawn inside the game. It only sends data, and only what you are looking at.
- **The game decides what the debugger shows.** You can debug a game made with a newer FlixelGDX without updating the
  app, and a game can add panels of its own.

> **[IMAGE NEEDED: `images/pit-wall.png`]** A simple diagram: a game window on the left labeled "Your game (the car)",
> the debugger window on the right labeled "Debugger app (the pit wall)", and two arrows between them: "data: stats,
> logs, scene, panels" flowing right, and "what you clicked and typed" flowing left.

## Who builds the panels

The app has **no panels of its own**. Every panel you see, including Stats, Logs, Scene, and Inspector, is built by the
game out of small pieces called **widgets**: labels, buttons, checkboxes, tables, trees, graphs, a map canvas, and so
on. The game sends the app a description of each panel ("a table with these columns, a button labeled Clear"), the app
draws it, and when you click or type, the app tells the game what you did. The game decides what happens next.

A puppet show is a good picture: the game is the puppeteer, and the app is the stage. The stage gives the puppets a
place to stand and lights them up, but every move comes from the puppeteer's hands.

This is why:

- The panels in this handbook are the ones **FlixelGDX ships with**. A game can replace any of them with its own
  design, remove them, or add new ones. If a panel looks different from what this handbook describes, the game you are
  debugging probably changed it.
- A game's own panels (an "Enemy AI" panel, a "Level select" panel) work exactly like the built-in ones. See
  [Custom Panels](custom-panels.md).

## The server and the client

In networking terms, the app is a **server** and the game is a **client**. The app listens on a port on your computer
(port **6510** unless you change it), and a game running in debug mode connects to it.

That direction matters in practice:

- You never type an address into the app. Games find the app, not the other way around.
- You can start the app and the game in either order. A game that cannot find the app keeps retrying every couple of
  seconds.
- Several games can connect at once. The app lists all of them, and you pick which one the panels show.

[Connecting a Game](connecting.md) covers every platform.

## Hidden panels cost nothing

The game only builds and sends a panel while its tab is **visible** in the app. A panel behind another tab, or closed,
costs the game nothing at all. Opening a panel asks the game to start sending it; hiding it tells the game to stop.

So feel free to keep many panels around. Only the ones you are looking at do any work. (The one exception is the
performance history: the game keeps sampling stats while the Performance panel is closed, so its graphs already have
history when you open them.)

## What the app does on its own

A few things only change what is shown, and asking the game each time would feel slow. The app does these itself,
instantly:

- Sorting a table by a column, and filtering a table or tree with a filter box.
- Keeping the newest log line in view.
- Copying a row of a table or a node of a tree.
- Remembering which tree nodes you opened.
- Tab completion and Up and Down history in a command line.
- Asking "are you sure?" before a dangerous button.
- Moving a box on the viewport map while you drag it.

Everything else (what a button does, what a value means, where a dragged object really ends up) is the game's call.

## What the debugger is not

- **Not a code debugger.** It does not set breakpoints or step through Java lines. Use your IDE's debugger for that.
  The two work well together: the app to find *where* things go wrong, the IDE to see *why* in the code.
- **Not a profiler.** The Performance panel shows how long frames take and how much memory is used, which tells you
  *that* something is slow. To find *which method* is slow, use a profiler.
- **Not for players.** A game in release mode never connects, never samples, and never sends anything.

## Check your understanding

1. You are debugging a game, and its Logs panel has a column you have never seen in this handbook. Is the app out of
   date?
2. You have twelve panels open as tabs, but you only look at two. How many does the game build and send?
3. Do you need to start the app before the game?

(Answers: no, the game built that panel, so it probably uses a newer or customized Logs panel; only the two visible ones;
no, a game in debug mode keeps retrying until the app is there.)

**Next:** [Installing and Running the App](installing.md)

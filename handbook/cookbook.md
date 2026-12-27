# "How Do I...?" Cookbook

Quick answers to common questions, each in a line or two, with a link to the guide that explains more.

## Table of contents

1. [Getting started](#getting-started)
2. [The window and layout](#the-window-and-layout)
3. [Controlling the game](#controlling-the-game)
4. [Finding and changing objects](#finding-and-changing-objects)
5. [Logs and the console](#logs-and-the-console)
6. [Performance and memory](#performance-and-memory)
7. [Save data](#save-data)
8. [Phones, browsers, and other computers](#phones-browsers-and-other-computers)
9. [AI agents](#ai-agents)
10. [Settings](#settings)

## Getting started

**...get the app?**
Download the zip for your system from the [Releases page](https://github.com/flixelgdx/flixelgdx-debugger/releases),
unzip it, and run `FlixelDebugger.App`. ([Installing](installing.md))

**...connect my game?**
Start the app, then run the game with `-Dflixel.mode=debug`. It connects by itself. ([Connecting a Game](connecting.md))

**...debug two games at once?**
Start both. Pick the one the panels show in the **Game** dropdown. ([Connecting a Game](connecting.md#several-games-at-once))

## The window and layout

**...get a closed panel back?**
Click it in the **Debug** menu. ([Arranging Panels](layout.md#showing-and-hiding-panels))

**...put every panel back where it started?**
**Debug > Reset layout**. ([Arranging Panels](layout.md#reset-layout))

**...put two panels side by side?**
Drag one's tab to an edge of the other's group. ([Arranging Panels](layout.md#moving-and-tabbing-panels))

**...give a panel lots of room?**
Right-click its tab and choose **Dock as Tabbed Document**. ([Arranging Panels](layout.md#dock-as-tabbed-document))

## Controlling the game

**...pause the game?**
F3, **Game > Pause**, or the Pause checkbox in Controls. ([Controls](watches-trackers-controls.md#pausing-and-stepping))

**...run one frame at a time?**
Pause, then **Game > Step frame**, the Step button in Viewport or Controls, or `step` in the console.

**...see hitboxes?**
F2. Red is solid, green is immovable, blue does not collide. ([Hitboxes](watches-trackers-controls.md#hitboxes))

**...look around the level?**
F4 for the free camera, or right-drag and scroll in the Viewport. **Reset camera** gives it back.
([Flying the camera](scene-viewport-inspector.md#flying-the-camera))

**...restart the current level?**
**Reset state** in Controls or Viewport, or `resetState` in the console.

## Finding and changing objects

**...select an object?**
Alt + click it in the game, click it in the Scene or Viewport, or type its path in the Inspector.
([Selection](scene-viewport-inspector.md#one-selection-four-ways-to-make-it))

**...find one object among hundreds?**
Type part of its name in the Scene panel's **Filter objects** box.

**...change a property live?**
Select the object, edit the value in the Inspector, and press Enter. ([Editing a property](scene-viewport-inspector.md#editing-a-property))

**...move an object?**
Drag its box in the Viewport.

## Logs and the console

**...see only errors?**
Turn off Debug, Info, and Warn in the Logs toolbar. ([Logs](logs-and-console.md#filtering-by-level))

**...find every line about one thing?**
Type a word, tag, or file name in the Logs panel's Filter box.

**...copy a stack trace?**
Right-click the line and choose **Copy detail**.

**...see what commands a game has?**
Type `help` in the Console. ([The built-in commands](logs-and-console.md#the-built-in-commands))

**...run the last command again?**
Press Up in the Console, then Enter.

**...stop a chatty game from flooding the log?**
Set the log level to Warn in Controls, or run `loglevel Warn`. ([The log level](watches-trackers-controls.md#the-log-level))

## Performance and memory

**...see if the game creates garbage?**
Open the Memory section of Performance. A sawtooth Heap graph means garbage. ([Patterns](stats-and-performance.md#patterns-worth-knowing))

**...catch short spikes?**
Raise the sample rate to 30 Hz. ([The sample rate](stats-and-performance.md#the-sample-rate))

**...find the biggest textures?**
Sort the Textures panel by GPU MB. ([Textures](textures-and-save.md#finding-memory-waste))

## Save data

**...change a saved value?**
Click its row in Save, type the new value, click **Set**, then **Save now**. ([Changing a value](textures-and-save.md#changing-a-value))

**...test as a new player without losing my save?**
**Reset key** the values you want gone, test, and restart without pressing Save now.

## Phones, browsers, and other computers

**...debug an Android phone?**
Plug it in over USB and click **Connect Android device**. ([Phones over USB](remote-debugging.md#phones-over-usb))

**...debug over Wi-Fi?**
Turn on **Listen on all network interfaces** in Settings, and start the game with `flixel.debugHost=<your-ip>:6510`.
([Wi-Fi](remote-debugging.md#phones-and-other-computers-over-wi-fi))

**...debug a browser game?**
Add `?debug` to the page address. ([Browsers](remote-debugging.md#games-in-a-browser))

## AI agents

**...let Claude Code, Cursor, or Codex debug my game?**
Tick **Enable MCP server for AI agents** in Settings, then copy the connection text from the same dialog.
([AI Agents](ai-agents.md))

**...see what an agent is doing?**
Watch for the purple frame and hover the status bar badge. ([Seeing what an agent does](ai-agents.md#seeing-what-an-agent-does))

## Settings

**...change the port?**
**Debug > Settings...**, type a new Port, and Save. Then give the game the same port with `flixel.debugHost`.
([Settings](settings.md))

**...reset all settings?**
Close the app and delete `settings.json`. ([Starting fresh](settings.md#starting-fresh))

**Back to the [index](README.md).**

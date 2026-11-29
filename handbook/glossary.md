# Glossary

Plain-language definitions of the terms used throughout this handbook, in alphabetical order. Each entry links to the
guide that covers it.

## Table of contents

[A](#a) | [C](#c) | [D](#d) | [F](#f) | [G](#g) | [H](#h) | [I](#i) | [L](#l) | [M](#m) | [P](#p) | [R](#r) |
[S](#s) | [T](#t) | [V](#v) | [W](#w)

## A

**adb.** The Android Debug Bridge, a command-line tool from the Android SDK that talks to phones over USB. The app uses
it for **Connect Android device**. [Phones, Browsers, and Other Computers](remote-debugging.md)

**adb reverse.** An adb command that forwards a port on the phone to the same port on your computer, so a game on the
phone can reach the app at `127.0.0.1`. [Phones over USB](remote-debugging.md#phones-over-usb)

**Agent.** An AI coding assistant, such as Claude Code, Cursor, or Codex, that can use the debugger through the MCP
server. [Letting an AI Agent Debug Your Game](ai-agents.md)

**Agent badge.** The "agent" mark on an object an AI agent touched, and the status bar badge while an agent works.
[Seeing what an agent does](ai-agents.md#seeing-what-an-agent-does)

## C

**Camera.** What the game uses to decide which part of the world is drawn. A game can have several, such as one for the
level and one for the HUD. [The Viewport panel](scene-viewport-inspector.md#the-viewport-panel)

**Canvas.** A widget that draws boxes in a 2D view, which you can click, drag, pan, and zoom. The Viewport is one.
[Canvases](custom-panels.md#canvases)

**Client.** The side of a connection that reaches out. A game is the client. [Introduction](introduction.md#the-server-and-the-client)

**Console.** The panel where you type commands for the game to run. [Logs and the Console](logs-and-console.md#the-console-panel)

## D

**Debug mode.** The mode a FlixelGDX game must run in to connect to the debugger. Release mode never connects.
[Connecting a Game](connecting.md#step-2-start-the-game-in-debug-mode)

**Default layout.** Where every panel starts: Stats, Performance, and Logs on the left; Scene, Viewport, Inspector,
Textures, and Save in the middle; Watches, Controls, and Trackers on the right; Console at the bottom.
[Arranging Panels](layout.md#the-default-layout)

**Dock.** The area of the window where a panel sits: left, middle, right, or bottom. Also, to put a panel there.
[Arranging Panels](layout.md)

**Draw call.** One request from the renderer to the GPU to draw a batch of sprites. Fewer is faster.
[Stats and Performance](stats-and-performance.md)

**Duplicate texture.** A texture loaded more than once from the same file, which wastes memory.
[Textures and Save Data](textures-and-save.md#finding-memory-waste)

## F

**Feed.** A stream of data in a fixed format that the game sends for programs, such as stats or logs. The MCP tools read
feeds. [What an agent can do](ai-agents.md#what-an-agent-can-do)

**Filter box.** A text box that hides the rows or nodes that do not contain what you type. The app filters on its own,
instantly. [What the app does on its own](custom-panels.md#what-the-app-does-on-its-own)

**Frame.** One update and one drawing of the game. At 60 FPS, a frame lasts about 16.7 ms.

**Frame time.** How long one frame took, in milliseconds. [Stats and Performance](stats-and-performance.md)

**Free camera.** A mode where the debugger flies the game's main camera instead of the game. F4 toggles it.
[The free camera](watches-trackers-controls.md#the-free-camera)

## G

**Garbage.** Objects a game no longer uses that the garbage collector must clean up. Cleaning can cause stutters.
[Patterns worth knowing](stats-and-performance.md#patterns-worth-knowing)

**Game list.** The **Game** dropdown at the top of the window, listing every connected game.
[A Tour of the Window](the-window.md#the-game-list)

## H

**Heap.** The memory Java objects live in. Its graph shows whether a game creates garbage.
[Stats and Performance](stats-and-performance.md)

**Hitbox.** The rectangle an object collides with. F2 draws them. [Hitboxes](watches-trackers-controls.md#hitboxes)

## I

**Id.** A number that names one object (or texture, or panel) and never changes. Panels are remembered by their id.
[Ids and scene paths](scene-viewport-inspector.md#ids-and-scene-paths)

**Inspector.** The panel that shows every property of the selected object. [The Inspector panel](scene-viewport-inspector.md#the-inspector-panel)

## L

**Log level.** The lowest level of message the game prints: Debug, Info, Warn, or Error. Set in the Controls panel.
[The log level](watches-trackers-controls.md#the-log-level)

## M

**MCP.** The Model Context Protocol, a standard way for AI agents to use tools. The app has an MCP server built in.
[Letting an AI Agent Debug Your Game](ai-agents.md)

## P

**Panel.** A dockable tab in the app, built by the game out of widgets. [Introduction](introduction.md#who-builds-the-panels)

**Ping.** How long a message takes to go from the app to the game and back. [A Tour of the Window](the-window.md#the-status-bar)

**Port.** A numbered door on a computer that a program listens on. The app uses 6510 for games and 6511 for agents.
[Settings and Files](settings.md)

## R

**Release mode.** How a game runs for players. It never connects to the debugger. [Introduction](introduction.md#what-the-debugger-is-not)

**Reset state.** Restarting the game's current state from scratch. [Reset state and Reset layout](watches-trackers-controls.md#reset-state-and-reset-layout)

## S

**Sample rate.** How many stats samples the game takes per second, from 1 to 30. [The sample rate](stats-and-performance.md#the-sample-rate)

**Scene path.** A readable address of an object, such as `state.3.0`, counting members from 0. It can change when
objects are added or removed. [Ids and scene paths](scene-viewport-inspector.md#ids-and-scene-paths)

**Selection.** The one object the game has selected, shown in the Inspector and highlighted in the Scene and Viewport.
[One selection, four ways to make it](scene-viewport-inspector.md#one-selection-four-ways-to-make-it)

**Server.** The side of a connection that waits. The app is the server. [Introduction](introduction.md#the-server-and-the-client)

**State.** One screen of a game, such as the title screen or a level. **Substates** open on top of it, like a pause
menu. [The Scene panel](scene-viewport-inspector.md#the-scene-panel)

**Step frame.** Running exactly one more frame while the game is paused. [Pausing and stepping](watches-trackers-controls.md#pausing-and-stepping)

## T

**Toast.** A short message that pops up in a corner of the window and fades away. [Toasts](the-window.md#toasts)

**Tracker.** A named group of related live values about one thing, shown in the Trackers panel.
[The Trackers panel](watches-trackers-controls.md#the-trackers-panel)

## V

**Viewport.** The panel with a live map of what a camera draws. [The Viewport panel](scene-viewport-inspector.md#the-viewport-panel)

## W

**Watch.** A named live value the game registered, shown in the Watches panel. [The Watches panel](watches-trackers-controls.md#the-watches-panel)

**Widget.** One building block of a panel: a label, button, table, tree, graph, and so on. [Custom Panels](custom-panels.md)

**Back to the [index](README.md).**

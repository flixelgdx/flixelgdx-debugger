# The FlixelGDX Debugger Handbook

Welcome! This handbook is the main guide to using the FlixelGDX Debugger, the desktop app that shows you what a running
FlixelGDX game is doing: its frame rate, its logs, its scene, its objects, its textures, its save data, and any panel
the game's developer builds. It explains every part of the app in plain language, with analogies, step-by-step
instructions, and short quizzes, ordered from what you need on day one to what is good to know later.

This handbook is about **using the app**. Writing game code for the debugger (watches, console commands, inspector
sections, trackers, and custom panels) is covered in the
[FlixelGDX Handbook](https://github.com/flixelgdx/flixelgdx/tree/master/handbook), in its Part 5.

## Table of contents

1. [How to use this handbook](#how-to-use-this-handbook)
2. [Suggested reading paths](#suggested-reading-paths)
3. [Part 1: Getting started](#part-1-getting-started)
4. [Part 2: The built-in panels](#part-2-the-built-in-panels)
5. [Part 3: Beyond your desktop](#part-3-beyond-your-desktop)
6. [Part 4: Reference](#part-4-reference)
7. [Appendices](#appendices)
8. [Other documentation](#other-documentation)

## How to use this handbook

- **Every guide stands on its own.** Each one starts with its own table of contents and links to related guides when
  it touches their topics, so you can jump straight to what you need.
- **Guides follow the same shape:** why the feature exists, the mental model (usually an analogy), how to use it step by
  step, common mistakes, and a short "Check your understanding" quiz with answers.
- **Menu paths are written with `>`.** For example, **Debug > Settings...** means "open the Debug menu, then click
  Settings...".
- **The [Cookbook](cookbook.md)** answers quick "How do I...?" questions in one or two lines each, and the
  [Glossary](glossary.md) defines every term.
- **The built-in panels belong to the game.** The app draws whatever panels the connected game sends. The panel guides
  describe the panels FlixelGDX ships with; a game that replaced one may look different.

## Suggested reading paths

**Brand new to the debugger:** read Part 1 in order. Then open the panel guide for whatever you are trying to fix.

**Chasing a specific bug:** go straight to [Bug-Hunting Recipes](recipes.md), which points you at the right panel for
each symptom.

**Debugging a phone or a browser game:** [Connecting a Game](connecting.md), then
[Phones, Browsers, and Other Computers](remote-debugging.md).

**Setting up an AI agent:** [Letting an AI Agent Debug Your Game](ai-agents.md).

## Part 1: Getting started

What the debugger is, how to get it, and how to find your way around.

| # | Guide | What you will learn |
|---|-------|---------------------|
| 1 | [What the Debugger Is: The Mental Model](introduction.md) | The pit wall analogy, who builds the panels, and why hidden panels cost nothing. |
| 2 | [Installing and Running the App](installing.md) | Downloading a release, first launch on each system, and building from source. |
| 3 | [Connecting a Game](connecting.md) | Debug mode, the connection order, several games at once, and what happens on disconnect. |
| 4 | [A Tour of the Window](the-window.md) | The game list, banners, menus, the status bar, toasts, and panels. |
| 5 | [Arranging Panels: Docking, Tabs, and Layouts](layout.md) | Dragging, tabbing, showing and hiding, the default layout, and how the layout is saved. |

## Part 2: The built-in panels

The panels every FlixelGDX game ships with, grouped by the questions they answer.

| # | Guide | What you will learn |
|---|-------|---------------------|
| 6 | [Stats and Performance: How Fast Is the Game?](stats-and-performance.md) | Every number in the stats panel, reading graphs, and the sample rate. |
| 7 | [Logs and the Console: What Is the Game Saying?](logs-and-console.md) | Level and text filters, stack traces, copying lines, commands, Tab completion, and history. |
| 8 | [Scene, Viewport, and Inspector: Finding and Changing Objects](scene-viewport-inspector.md) | Selecting objects four ways, scene paths, moving objects, flying the camera, and editing properties. |
| 9 | [Textures and Save Data](textures-and-save.md) | Finding duplicate and oversized textures, and editing a save safely. |
| 10 | [Watches, Trackers, and Controls](watches-trackers-controls.md) | Live values, tracker tables, pausing, stepping, hitboxes, the free camera, and the log level. |
| 11 | [Custom Panels: Using What a Game Built](custom-panels.md) | Every kind of widget, and what the app does on its own (sorting, filtering, copying, confirming). |

## Part 3: Beyond your desktop

Debugging games that are not running next to the app.

| # | Guide | What you will learn |
|---|-------|---------------------|
| 12 | [Phones, Browsers, and Other Computers](remote-debugging.md) | USB with `adb reverse`, Wi-Fi debugging, browser games, and a game on another machine. |
| 13 | [Letting an AI Agent Debug Your Game](ai-agents.md) | The built-in MCP server, connecting Claude Code, Cursor, or Codex, and what an agent can do. |

## Part 4: Reference

| # | Guide | What you will learn |
|---|-------|---------------------|
| 14 | [Settings and Files](settings.md) | Every setting, where the settings file lives, and how to start fresh. |
| 15 | [Troubleshooting](troubleshooting.md) | Every error message the app shows, what it means, and how to fix it. |
| 16 | [Bug-Hunting Recipes](recipes.md) | Common game bugs and the panels that find them. |

## Appendices

| Guide | What it is |
|-------|------------|
| ["How Do I...?" Cookbook](cookbook.md) | Quick answers to common questions, grouped by topic. |
| [Glossary](glossary.md) | Plain-language definitions of every term in the handbook. |

## Other documentation

- **[The FlixelGDX Handbook](https://github.com/flixelgdx/flixelgdx/tree/master/handbook)**: the framework's guide,
  including [Debugging and the Debugger App](https://github.com/flixelgdx/flixelgdx/blob/master/handbook/debugging.md),
  [Extending the Debugger](https://github.com/flixelgdx/flixelgdx/blob/master/handbook/debugger-extending.md), and
  [Custom Debugger Panels](https://github.com/flixelgdx/flixelgdx/blob/master/handbook/debugger-panels.md).
- **[`README.md`](../README.md)**: the project overview, building, and the full MCP tool list.
- **[`CONTRIBUTING.md`](../CONTRIBUTING.md)**: conventions for working on the app itself.
- **`DEBUG_PROTOCOL.md`** in the framework repository: the wire protocol between a game and the app.

Happy debugging!

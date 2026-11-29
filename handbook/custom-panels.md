# Custom Panels: Using What a Game Built

Many games add panels of their own: an "Enemy AI" panel with each enemy's state, a "Level select" panel with a button
per level, a "Dialogue" panel that jumps to any line of a conversation. The app draws them with the same building
blocks as the built-in panels, so once you know one panel, you know them all. This guide covers every kind of widget
you can meet, and what the app does with them on its own.

Building panels is game code, covered in the framework's
[Custom Debugger Panels](https://github.com/flixelgdx/flixelgdx/blob/master/handbook/debugger-panels.md) guide.

## Table of contents

1. [Same bricks, any building](#same-bricks-any-building)
2. [Where custom panels appear](#where-custom-panels-appear)
3. [Layout widgets](#layout-widgets)
4. [Controls](#controls)
5. [Tables](#tables)
6. [Trees](#trees)
7. [Property grids](#property-grids)
8. [Graphs](#graphs)
9. [Canvases](#canvases)
10. [What the app does on its own](#what-the-app-does-on-its-own)
11. [Replaced built-in panels](#replaced-built-in-panels)
12. [Common mistakes](#common-mistakes)
13. [Check your understanding](#check-your-understanding)

## Same bricks, any building

A box of toy bricks has a few kinds of pieces, but you can build a house, a car, or a spaceship with them. Every debugger
panel is built from the same box of about two dozen **widgets**. The game decides how to put them together and what
happens when you use them; the app knows how to draw each kind of brick.

That means a custom panel behaves exactly like a built-in one: tables sort the same way, filter boxes filter the same
way, and the right-click menu has the same Copy items.

## Where custom panels appear

A custom panel shows up as a tab as soon as the game registers it, in the area the game chose (left, middle, right, or
bottom). It is listed in the **Debug** menu like any other panel, and you can move, hide, and reset it the same way
(see [Arranging Panels](layout.md)). The app remembers where you put it by its id, so it keeps its place between runs.

A game can also bring one of its panels to the front, close one, or show a toast, for example "Wave cleared!".

> **[IMAGE NEEDED: `images/custom-panel.png`]** An example custom "Enemy AI" panel docked on the right: a dropdown to
> pick an enemy, a property grid with its state, a progress bar for its health, and Kill and Respawn buttons.

## Layout widgets

These arrange other widgets. Most need no explanation, but a few can be used:

| Widget | What it looks like | What you can do |
|--------|--------------------|-----------------|
| Stack, Wrap, Grid | Rows, columns, flowing rows, or cells. | Nothing; they only arrange. |
| Split | Two areas with a bar between them. | Drag the bar to resize. |
| Tabs | Pages with tabs along the top. | Click a tab to switch page. |
| Scroll | An area with scroll bars. | Scroll. |
| Expander | A header with an arrow. | Click it to show or hide what is inside. |

## Controls

| Widget | What you can do |
|--------|-----------------|
| Label | Read it. Some labels are colored by tone: muted, success, warning, error, or accent. |
| Button | Click it. A dangerous one asks "Please confirm" first. |
| Checkbox | Tick or untick it. |
| Toggle | A button that stays pressed. Click to switch it on or off. |
| Dropdown | Pick one item from a list. |
| Text box | Type. Some send what you type as you go, others when you press Enter. Some keep a history (Up and Down) or complete commands (Tab), like the Console. |
| Number | Type a number or use the arrows. |
| Slider | Drag the thumb. |
| Color | Pick a color. |
| Progress | Read it: a bar that fills up. |
| Image | Look at it: a picture the game sent. |
| Separator | A thin line between groups of widgets. |

Rest the pointer on any widget to see its **tooltip**, if the game gave it one. Tooltips often explain exactly what a
button will do.

## Tables

Tables show rows of cells under column headers, like the Logs, Textures, and Save panels.

- **Click a row** to select it. **Double-click** it (or press **Enter**) to activate it, which usually means "open" or
  "go to" in the game's terms.
- **Click a header** to sort by that column, if the game made it sortable. Click again to reverse.
- **Type in the panel's filter box**, if it has one, to hide rows that do not contain the text in any cell.
- **Right-click a row** for its menu. **Copy row** (all cells, separated by tabs) is always there, and **Copy detail**
  appears when the row has extra text such as a stack trace. The game may add its own items.
- **Rest the pointer** on a row to see its detail text.

## Trees

Trees show nested nodes, like the Scene panel.

- Click the arrow to open or close a node. The app remembers which nodes you opened, even when the game sends a new
  tree.
- Click a node to select it. A filter box, if the panel has one, hides nodes that do not match.
- Right-click a node for its menu, which always has **Copy**.

## Property grids

Property grids show named values in sections, with an editor for each value the game lets you change, like the
Inspector. They work the same way: a checkbox for true or false, a text box for numbers and text that sends when you
press Enter or click elsewhere, and red `error: message` text for a value the game could not read. See
[Editing a property](scene-viewport-inspector.md#editing-a-property).

## Graphs

Graphs show one or more lines over time, like the Performance panel. The newest sample is on the right, the title shows
each line's latest value, and resting the pointer on the graph shows the values at that moment. See
[Reading a graph](stats-and-performance.md#reading-a-graph).

## Canvases

A canvas is a 2D view of boxes, like the Viewport. Depending on what the game allows:

- **Click** a box to pick it.
- **Drag** a box to move it. It follows your pointer at once, and the game then decides where it really ends up.
- **Right-drag** or **middle-drag** to pan.
- **Turn the mouse wheel** to zoom toward the pointer.

The view always keeps its proportions as you resize the panel.

## What the app does on its own

Some things only change what you see, and asking the game for each one would feel slow. The app does them itself,
instantly, even on a slow phone or over Wi-Fi:

- Sorting a table by a column.
- Filtering a table or tree with a filter box.
- Keeping the newest row of a table in view (until you scroll away).
- Copying a row, a detail, or a tree node.
- Remembering which tree nodes are open.
- Tab completion and Up and Down history in a command line.
- Asking "are you sure?" before a dangerous button.
- Moving a box on a canvas while you drag it.
- Keeping the history of a graph.

Everything else goes to the game, which decides what happens.

## Replaced built-in panels

A game can replace any built-in panel with its own design under the same id, so its tab keeps its place in your layout.
If a built-in panel looks different from this handbook, or is missing entirely, the game you are debugging changed it.
Its widgets still work as described above.

## Common mistakes

- **Waiting for a hidden tab to update.** A custom panel, like any panel, is only built while it is visible.
- **Expecting a new kind of widget in an old app.** A game made with a newer FlixelGDX may use a widget this version of
  the app does not know yet. The app leaves it out rather than crashing, so part of a panel can be missing. Update the
  app.
- **Pressing a button twice because nothing seemed to happen.** The game decides what a button does, and some actions
  only show their result in the game window or the logs.

## Check your understanding

1. A custom table has no sort arrows on its headers. Can you sort it?
2. You want to paste a row of a custom table into a bug report. How?
3. Part of a custom panel is missing, and the game is newer than your app. What is the likely cause?

(Answers: only by the columns the game made sortable, so probably not; right-click the row and choose Copy row; a
widget type the app does not know yet, which it skips safely, so update the app.)

**Next:** [Phones, Browsers, and Other Computers](remote-debugging.md)

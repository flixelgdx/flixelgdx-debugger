# Arranging Panels: Docking, Tabs, and Layouts

Every debugging session needs different panels. Chasing a collision bug, you want the Viewport and Inspector side by
side; hunting a memory leak, you want Performance and Textures. This guide covers moving panels around, showing and
hiding them, the default layout, and how the app remembers your arrangement.

## Table of contents

1. [The workbench](#the-workbench)
2. [The default layout](#the-default-layout)
3. [Moving and tabbing panels](#moving-and-tabbing-panels)
4. [Resizing](#resizing)
5. [Showing and hiding panels](#showing-and-hiding-panels)
6. [Dock as Tabbed Document](#dock-as-tabbed-document)
7. [Reset layout](#reset-layout)
8. [How the layout is saved](#how-the-layout-is-saved)
9. [Layouts for common jobs](#layouts-for-common-jobs)
10. [Common mistakes](#common-mistakes)
11. [Check your understanding](#check-your-understanding)

## The workbench

Think of the window as a workbench and the panels as tools. You can hang them anywhere, stack several in one spot
(only the front one is in reach), and put away the ones you do not need. Whatever you leave on the bench is still there
the next time you walk into the workshop.

One thing is special about this bench: a tool that is put away, or hidden behind another one in its stack, does not run.
The game only builds the panels you can see. So stacking panels as tabs is not just tidy; it also keeps the game fast.

## The default layout

Each panel tells the app where it belongs the first time: the left column, the middle tabs, the right column, or the
bottom. The first game that connects fills the empty window that way:

| Area | Panels |
|------|--------|
| Left column, stacked | Stats, Performance, Logs |
| Middle, as tabs | Scene, Viewport, Inspector, Textures, Save |
| Right column, stacked | Watches, Controls, Trackers |
| Bottom, across the full width | Console |

A game's own panels pick their area the same way, and appear there as soon as the game registers them.

> **[IMAGE NEEDED: `images/default-layout.png`]** The full window in the default layout with a game connected, the
> four areas outlined in different colors and labeled "Left", "Middle", "Right", and "Bottom".

## Moving and tabbing panels

- **Move a panel** by dragging its tab. While you drag, the app shows drop targets: drop on the middle of a group to add
  the panel as a tab there, or on an edge to split that group and put the panel beside it.
- **Switch tabs** by clicking a tab. The tab you leave stops being built by the game; the one you pick starts.
- **Reorder tabs** inside a group by dragging them sideways.

> **[GIF NEEDED: `images/drag-panel.gif`]** About eight seconds: dragging the Inspector tab out of the middle group, the
> drop targets appearing, and dropping it on the right edge of the middle group so the Viewport and Inspector sit side
> by side.

Panels stay inside the main window. They cannot float as separate windows.

## Resizing

Drag the thin gap between two groups to resize them. Sizes are saved with the rest of the layout.

## Showing and hiding panels

The **Debug** menu lists every panel the game has. A check mark means you can **see** that panel right now.

- **Click an unchecked panel** to show it. If it is closed, it reopens; if it is a tab hidden behind another tab, it
  comes to the front.
- **Click a checked panel** to close it.
- **Close a tab** with its X button. Its check mark goes away, and one click in the menu brings it back.

A closed tab reopens in the group it was closed from, so closing and reopening a panel never throws your layout around.

> **[IMAGE NEEDED: `images/debug-menu.png`]** The Debug menu opened, with checked panels (visible), unchecked panels
> (behind another tab or closed), and Reset layout and Settings... at the bottom.

The game can also bring a panel to the front by itself (for example, a "Show inventory" button in one panel that opens
another), and the console's `show <panel>` and `close <panel>` commands do the same from the keyboard.

## Dock as Tabbed Document

Right-click a tab (or open its tab menu) and choose **Dock as Tabbed Document** to move that panel into the middle
group, the big area in the center. It is the quickest way to give a panel lots of room, such as the Viewport when you
want a big map.

## Reset layout

**Debug > Reset layout** puts every panel back in its default place, as described above. Use it when a layout got messy
or a panel seems to have gone missing. The Controls panel has a **Reset layout** button that does the same.

## How the layout is saved

The layout is saved when you close the app and restored when you start it again. Only the shape is saved: the groups,
their sizes, which tabs sit in each, and which tabs are closed. It lives in your settings file (see
[Settings and Files](settings.md)), so it survives updates.

Panels are remembered by their **id**, not their title. That means:

- A saved layout keeps its tabs even before a game connects. They show "No game is connected." until one does.
- A game's custom panel keeps its place between runs, as long as the game keeps its id the same.
- If you debug two different games with different custom panels, a tab for a panel the current game does not have
  shows "The connected game has no panel with this id." Close it, or leave it for the next time you debug that game.

## Layouts for common jobs

| Job | Try this |
|-----|----------|
| Collisions and movement | Viewport and Inspector side by side in the middle, Controls on the right for pause and step. |
| Memory and stutters | Performance large on the left, Textures in the middle. |
| Gameplay logic | Watches and Trackers on the right, Logs and Console stacked at the bottom. |
| Save bugs | Save in the middle, Logs and Console at the bottom. |
| A phone without a keyboard | Viewport as a tabbed document, Controls on the right. |

## Common mistakes

- **"A panel disappeared."** It is closed or behind another tab. Check the Debug menu, or use **Reset layout**.
- **Expecting a hidden tab to keep updating.** A tab behind another tab is not built, so its content is stale until you
  bring it to the front. (Performance graphs are the exception: their history keeps growing in the game.)
- **Closing the app with the task manager.** The layout is saved on a normal close. A force-quit loses changes made in
  that session.

## Check your understanding

1. You stack Textures behind Scene in the middle group. Is the game still sending textures?
2. You customized your layout, then a new version of the game adds a panel. Where does it appear?
3. How do you get back the layout you had on day one?

(Answers: no, only the front tab is built; in the area its dock hint names, without disturbing the rest of your layout;
**Debug > Reset layout**.)

**Next:** [Stats and Performance](stats-and-performance.md)

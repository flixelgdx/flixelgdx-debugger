# A Tour of the Window

This guide walks through the main window from top to bottom: the menus, the game list, the banners, the panels, the
status bar, and the little messages that pop up in the corner.

## Table of contents

1. [The window at a glance](#the-window-at-a-glance)
2. [The Debug menu](#the-debug-menu)
3. [The Game menu and its shortcuts](#the-game-menu-and-its-shortcuts)
4. [The game list](#the-game-list)
5. [Banners](#banners)
6. [Panels](#panels)
7. [The status bar](#the-status-bar)
8. [Toasts](#toasts)
9. [Confirmation dialogs](#confirmation-dialogs)
10. [The purple frame](#the-purple-frame)
11. [Check your understanding](#check-your-understanding)

## The window at a glance

> **[IMAGE NEEDED: `images/main-window-labeled.png`]** A full screenshot of the main window with a game connected and
> the default layout, with numbered callouts: 1 the menu bar, 2 the Game dropdown, 3 the Connect Android device button,
> 4 the left column (Stats, Performance, Logs), 5 the middle tabs (Scene, Viewport, Inspector, Textures, Save), 6 the
> right column (Watches, Controls, Trackers), 7 the Console at the bottom, 8 the status bar.

From top to bottom:

1. **The menu bar**, with the Debug and Game menus.
2. **The game row**: the Game dropdown and the **Connect Android device** button.
3. **Banners**, which only appear when something needs your attention.
4. **The panels**, which fill most of the window.
5. **The status bar** along the bottom.

## The Debug menu

The Debug menu is about the app itself:

- **One entry per panel.** The game's panels are listed in the order the game registered them. A check mark means you
  can see that panel right now. Click an unchecked one to show it (or bring its tab to the front); click a checked one
  to close it. See [Arranging Panels](layout.md).
- **Reset layout** puts every panel back where it started.
- **Settings...** opens the settings dialog: the port, network access, and the MCP server for AI agents. See
  [Settings and Files](settings.md).

## The Game menu and its shortcuts

The Game menu talks to the selected game. Its items are grayed out while no game is connected.

| Item | Shortcut | What it does |
|------|----------|--------------|
| **Show hitboxes** | F2 | Draws every object's collision box in the game. |
| **Pause** | F3 | Pauses or resumes the game. |
| **Free camera** | F4 | Lets you fly the game's main camera around the level. |
| **Step frame** | | Runs exactly one more frame while the game is paused. |
| **Clear log** | | Empties the game's log. |

The check marks follow the game, not just the app: if you press F3 inside the game window, **Pause** gets its check
mark here too. The shortcuts work anywhere in the app window, except while you type in a text box (so typing in the
console never pauses the game by accident).

These are the same keys that work inside the game window itself, so your fingers only need to learn them once. What each
one does is covered in [Watches, Trackers, and Controls](watches-trackers-controls.md).

## The game list

The **Game** dropdown lists every connected game as `Title (Platform, Device) - ping`. Pick one to point every panel at
it. An "Agent" tag appears next to a game while an AI agent is driving it. [Connecting a Game](connecting.md#several-games-at-once)
has the details.

**Connect Android device** forwards the debugger's port to a phone plugged in over USB, so a game on the phone can
connect. See [Phones, Browsers, and Other Computers](remote-debugging.md#phones-over-usb).

## Banners

Two banners can appear under the game row:

- **Blue: no game is connected yet.** It reminds you how to start a game in debug mode. It disappears as soon as a game
  connects.
- **Yellow: the server could not start.** Usually because another program (often a second copy of the debugger) uses
  the port. It has a **Retry** button. See [Troubleshooting](troubleshooting.md#port-6510-is-already-in-use).

## Panels

Panels are the dockable tabs that fill the window. Each one shows a title on its tab. A panel can also show a short
message in place of its content:

| Message | Meaning |
|---------|---------|
| No game is connected. | There is no game to ask for this panel. |
| Waiting for the game to send this panel... | The game was asked and has not answered yet. Normally gone in a blink. |
| The game disconnected. | The game left. The tab keeps its place for when it comes back. |
| The connected game has no panel with this id. | Your saved layout has a panel that this game does not have, for example a custom panel from another game. |

[Arranging Panels](layout.md) covers moving them around, and Part 2 of this handbook covers each built-in panel.

## The status bar

The status bar shows, from left to right:

| Part | Example | Meaning |
|------|---------|---------|
| Game status | `60 FPS \| 142.5 MB \| Running` | The selected game's frame rate, Java heap memory, and `Running` or `PAUSED`. |
| Game | `My Game (Desktop)` | The selected game. Ends in "Disconnected" if it left. |
| Ping | `1 ms` | How long a message takes to go to the game and back. |
| Agent badge | `Agent: claude-code - get_scene` | Only while an AI agent is working. Hover it for its last calls. |
| MCP | `MCP: 127.0.0.1:6511` | Only while the MCP server for AI agents is on. |
| Listening on | `ws://127.0.0.1:6510/` | Where games connect. `0.0.0.0` means every network interface; `Server stopped` means it is not running. |

> **[IMAGE NEEDED: `images/status-bar.png`]** A close crop of the status bar with a game connected and the MCP server
> on, showing every part listed above.

## Toasts

Short messages pop up in a corner of the window and fade away by themselves. They come from two places:

- **The app**, for example "Port 6510 is forwarded. The game can connect to 127.0.0.1:6510." after connecting a phone,
  or a warning when the settings could not be saved.
- **The game**, which can send its own messages, such as "Wave cleared!". Their color shows their tone: normal, success,
  warning, or error.

> **[IMAGE NEEDED: `images/toast.png`]** A success toast in the corner of the window after connecting an Android device.

## Confirmation dialogs

Some buttons do things that cannot be undone, like erasing a save. When the game marks a button that way, the app asks
"Please confirm" with the game's question first, and only tells the game about the click if you agree.

## The purple frame

While an AI agent is using the debugger, the whole window gets a **purple frame**, and the status bar shows the agent
badge. Both fade about three seconds after the agent's last call. See [Letting an AI Agent Debug Your Game](ai-agents.md).

## Check your understanding

1. You are typing `goto 100 200` in the console and press F3 to see a capital letter you missed. Does the game pause?
2. The status bar ends in `Server stopped`. Can a game connect?
3. A tab says "The connected game has no panel with this id." Is something broken?

(Answers: no, the shortcuts are ignored while you type in a text box; no, the server is not listening, so check the
yellow banner and press Retry; no, your saved layout has a panel this game does not provide, so close the tab or connect
the game that has it.)

**Next:** [Arranging Panels](layout.md)

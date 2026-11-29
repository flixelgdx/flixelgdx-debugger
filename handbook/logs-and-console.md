# Logs and the Console: What Is the Game Saying?

The **Logs** panel shows everything the game prints, with filters so you can find the one line that matters among
thousands. The **Console** lets you talk back: type a command, and the game runs it. Together they are a conversation
with your game. This guide covers both.

## Table of contents

1. [The ship's log and the radio](#the-ships-log-and-the-radio)
2. [The Logs panel](#the-logs-panel)
3. [Filtering by level](#filtering-by-level)
4. [Filtering by text](#filtering-by-text)
5. [Reading a line and its stack trace](#reading-a-line-and-its-stack-trace)
6. [Auto-scroll, clearing, and copying](#auto-scroll-clearing-and-copying)
7. [The Console panel](#the-console-panel)
8. [Tab completion and history](#tab-completion-and-history)
9. [The built-in commands](#the-built-in-commands)
10. [Common mistakes](#common-mistakes)
11. [Check your understanding](#check-your-understanding)

## The ship's log and the radio

A ship's log is a running record of everything that happened, in order. You do not read it cover to cover; you look up
"what happened around noon?" or "every entry about the engine." A radio lets you send orders back to the crew.

The Logs panel is the ship's log, and the Console is the radio. What a command prints in reply shows up in the log, so
the two panels work best side by side.

## The Logs panel

The Logs panel sits at the bottom of the left column. Each line has five columns:

| Column | Meaning |
|--------|---------|
| Time | Seconds since the game started, when the line was printed. |
| Level | `Debug`, `Info`, `Warn`, or `Error`. |
| Tag | The logger's name, when the game used a tagged logger, such as `Audio` or `Enemy`. |
| Message | What was printed. |
| Where | The file and line of code that printed it. |

Lines are colored by level, so problems stand out: debug lines are muted, warnings are yellow, errors are red, and
**uncaught** errors (crashes the game did not handle) are bold red.

The panel keeps the newest **500 lines**. Older ones drop off the top.

> **[IMAGE NEEDED: `images/logs-panel.png`]** The Logs panel with a mix of levels: a few muted debug lines, normal info
> lines, a yellow warning, and a bold red uncaught error, with the toolbar visible above.

## Filtering by level

The toolbar has one toggle per level: **Debug**, **Info**, **Warn**, **Error**, and **Uncaught**. Turn one off to hide
those lines. For example, turn off Debug and Info to see only the problems.

These toggles are run by the game, so switching one rebuilds the list from the game's log. They only change what the
panel shows. They do not change what the game prints; that is the **log level** in the Controls panel (see
[Watches, Trackers, and Controls](watches-trackers-controls.md#the-log-level)).

## Filtering by text

Type in the **Filter** box to hide every line that does not contain the text in some column. It ignores capital
letters, and it works instantly because the app does it on its own.

Useful filters:

- A tag, such as `Audio`, to see one system's lines.
- A file name, such as `Player.java`, to see everything one class printed.
- A word from an error message, to find every time it happened.

## Reading a line and its stack trace

**Click a line** to show its full message and, for errors, its full stack trace in a box under the list. **Click the
same line again** to hide it. Resting the pointer on a line also shows its stack trace as a tooltip.

A stack trace reads from the top down: the first `at` line is where the error happened, and each line below it is the
code that called the one above. Look for the first line from your own code, and open that file and line in your IDE.

> **[IMAGE NEEDED: `images/log-details.png`]** The Logs panel with an error line selected and its stack trace shown in
> the details box below, the first line from the game's own code highlighted.

## Auto-scroll, clearing, and copying

- **Auto-scroll** keeps the newest line in view. If you scroll up to read something, the panel stops following until
  you scroll back to the bottom, so new lines never yank you away. Turn the toggle off to stop following entirely.
- **Clear** empties the log, in the game too. **Game > Clear log** and the `clear` command do the same.
- **Right-click a line** and choose **Copy row** to copy all its columns (separated by tabs), or **Copy detail** to copy
  its stack trace. Paste them into a bug report or a chat with a teammate.

## The Console panel

The Console sits at the bottom of the window. Type a command and press **Enter** (or click **Run**). The game prints
your line into the log as `> your command`, runs it, and whatever the command prints appears after it.

> **[GIF NEEDED: `images/console.gif`]** About eight seconds: typing `he`, the suggestion list showing `help`, pressing
> Tab to complete it, pressing Enter, and the list of commands appearing in the Logs panel above.

The console knows every command the game registered, including the game's own cheat and test commands, such as
`spawn` or `god`.

## Tab completion and history

The console does these by itself, without asking the game, so they are instant:

- **Suggestions.** As you type the first word, a list under the box shows every command that starts with it. When only
  one matches, it shows that command's usage and description instead.
- **Tab** completes the command name. Press it again (or **Shift+Tab** to go back) to cycle through several matches.
- **Up** and **Down** bring back lines you ran before.

Wrap an argument in double quotes to keep spaces inside it: `spawn "big slime" 3`.

## The built-in commands

Every FlixelGDX game has these. Type `help` to see them with the game's own commands.

| Command | Does |
|---------|------|
| `help [filter]` | Lists commands, or only those starting with the filter. |
| `pause [on\|off]` | Pauses or resumes the game. |
| `step` | Runs one frame while paused. |
| `hitboxes [on\|off]` | Shows or hides hitboxes. |
| `freecam [on\|off]` | Turns the free camera on or off. |
| `goto <x> <y>` | Centers the main camera on a world position (turns on the free camera). |
| `select [path]` | Selects the object at a scene path, or the one under the mouse. |
| `resetState` | Restarts the current state. |
| `loglevel [level]` | Shows or sets the log level (`Debug`, `Info`, `Warn`, `Error`, `Default`). |
| `rate [hz]` | Shows or sets how many times per second stats are sampled (1 to 30). |
| `clear` | Clears the log. |
| `show <panel>` | Brings a panel to the front, by id or title. |
| `close <panel>` | Closes a panel. |

## Common mistakes

- **"My log line is missing."** Check the level toggles and the Filter box first. Then check the log level in the
  Controls panel: a game set to `Warn` never prints its `Info` lines at all.
- **"The log stopped moving."** You scrolled up, so it stopped following. Scroll to the bottom.
- **Typing a command and seeing nothing.** Many commands print nothing on success. Look at the Logs panel, or check the
  game itself.
- **Looking for line 501.** Only the newest 500 lines are kept. For a long run, write a log file from the game (see
  the framework's Logging guide).

## Check your understanding

1. You want only lines from your `Enemy` logger that are warnings or worse. How?
2. You typed a long command a minute ago and want to run it again. What is the fastest way?
3. An uncaught error appeared. How do you send its stack trace to a teammate?

(Answers: turn off Debug and Info, and type `Enemy` in the Filter box; press Up until it comes back, then Enter;
right-click the line and choose Copy detail.)

**Next:** [Scene, Viewport, and Inspector](scene-viewport-inspector.md)

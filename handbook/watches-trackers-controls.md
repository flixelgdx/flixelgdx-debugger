# Watches, Trackers, and Controls

The right column of the default layout holds three small panels you will reach for all the time. **Watches** and
**Trackers** show live values the game chose to expose, like gauges on a machine. **Controls** holds the switches:
pause, step, hitboxes, the free camera, the sample rate, and the log level.

## Table of contents

1. [Gauges and switches](#gauges-and-switches)
2. [The Watches panel](#the-watches-panel)
3. [The Trackers panel](#the-trackers-panel)
4. [The Controls panel](#the-controls-panel)
5. [Pausing and stepping](#pausing-and-stepping)
6. [Hitboxes](#hitboxes)
7. [The free camera](#the-free-camera)
8. [The update rate](#the-update-rate)
9. [The log level](#the-log-level)
10. [Reset state and Reset layout](#reset-state-and-reset-layout)
11. [Keybinds in the game](#keybinds-in-the-game)
12. [Common mistakes](#common-mistakes)
13. [Check your understanding](#check-your-understanding)

## Gauges and switches

A machine in a factory has gauges (temperature, pressure, speed) and switches (on, off, slow, emergency stop). You
read the gauges to understand what the machine is doing, and flip the switches to change it.

Watches and Trackers are gauges: they show numbers the game's developer decided were worth watching. Controls are the
switches.

## The Watches panel

Watches is a simple **Name** and **Value** table of every value the game registered with `Flixel.debug.watches`, such
as "Player X", "Score", or "Enemies alive". It refreshes ten times a second, and rows keep the order the game added
them in.

- A value the game failed to read shows as a red `error: message` row, so a broken watch never hides the others.
- An empty panel says "No watches yet." The game has not registered any. Adding them is a one-liner in game code; see
  the framework's [Extending the Debugger](https://github.com/flixelgdx/flixelgdx/blob/master/handbook/debugger-extending.md)
  guide.

> **[IMAGE NEEDED: `images/watches-panel.png`]** The Watches panel with five or six watches (player position, velocity,
> score, enemies alive, current wave), one of them a red error row.

Watches shine when combined with pausing and stepping: pause, then step one frame at a time and watch a value change
to find the exact frame it goes wrong.

## The Trackers panel

A tracker is a tidy group of related values about one thing, such as "Boss" with its health, phase, and target, or
"Audio" with every playing sound. The Trackers panel shows **one section per tracker**, refreshed ten times a second.
Open the sections you care about and close the others.

An empty panel says "No trackers yet." Like watches, trackers are added in game code.

> **[IMAGE NEEDED: `images/trackers-panel.png`]** The Trackers panel with two sections, one opened (for example "Boss"
> with health, phase, and target rows) and one closed.

## The Controls panel

The Controls panel gathers every debugging switch in one place:

| Control | What it does |
|---------|--------------|
| **Show hitboxes** | Draws every object's collision box in the game (F2). |
| **Pause** | Pauses or resumes the game (F3). |
| **Free camera** | Lets the debugger fly the main camera (F4). |
| **Reset state** | Restarts the current state from scratch. |
| **Step frame** | Runs one more frame while paused. |
| **Update rate** | How many stats samples the game takes per second, with a **Reset** button. |
| **Log level** | The lowest level the game prints. |
| **Keybinds in the game** | The debugger keys that work in the game window. |
| **Reset layout** | Puts every panel of the app back in its first place. |

Every control is two-way. Press F3 in the game window, and **Pause** gets its check mark here, in the Viewport's
toolbar, and in the **Game** menu all at once.

> **[IMAGE NEEDED: `images/controls-panel.png`]** The Controls panel with Pause checked, the update rate slider at 20 Hz,
> the Info log level selected, and the keybinds list visible.

## Pausing and stepping

**Pause** stops the game's update completely: movement, tweens, timers, and audio all freeze. Drawing and the debugger
keep running, so you can still look around, select objects, and read every panel. The status bar says `PAUSED`.

**Step frame** then runs exactly one more frame and stays paused. Stepping frame by frame is the best way to understand
fast events like collisions: pause just before the moment, then step through it while watching the Inspector or your
watches.

Pause with **F3** or **Game > Pause**, and step with **Step frame** here, **Step** in the Viewport, **Game > Step
frame**, or the `step` console command.

> **[GIF NEEDED: `images/pause-step.gif`]** About eight seconds: pressing F3 to pause just before the player lands on a
> platform, then clicking Step frame several times while the player's Y position in the Inspector changes one frame at a
> time and the player touches the platform.

## Hitboxes

With hitboxes on, every object draws its collision box in the game. The colors tell you how it collides:

| Color | Meaning |
|-------|---------|
| Red | Solid: it collides and can be pushed. |
| Green | Immovable: it collides but never moves. |
| Blue | Does not collide. |

A character whose red box is much bigger than its picture, or a wall that shows blue, explains most "why am I stuck?"
and "why did I fall through?" bugs at a glance.

> **[IMAGE NEEDED: `images/hitboxes.png`]** A game screen with hitboxes on: the player in red, the ground and walls in
> green, and a decoration in blue.

## The free camera

The free camera takes over the game's main camera so you can look anywhere in the level, while the game ignores the keys
and mouse buttons the free camera uses. Turn it on here, with **F4**, or by panning or zooming the
[Viewport](scene-viewport-inspector.md#flying-the-camera). In the game window:

| Key | Action |
|-----|--------|
| W, A, S, D or the arrow keys | Move. |
| Mouse wheel, Q, E | Zoom. |
| Shift | Move four times faster. |
| Right mouse drag | Pan. |

Turn it off (or click **Reset camera** in the Viewport) and the camera goes back to exactly where the game had it.

## The update rate

The **Update rate** slider sets how many times a second the game samples stats, from 1 to 30 Hz (20 by default).
**Reset** puts it back to the default. It is the same setting as **Sample rate** in the Performance panel and the
`rate` console command. See [Stats and Performance](stats-and-performance.md#the-sample-rate).

## The log level

The **Log level** picks the lowest level the game prints: **Default**, **Debug**, **Info**, **Warn**, or **Error**.
Choose Warn, and the game stops printing Debug and Info lines altogether. **Default** returns to whatever the game set
up for itself.

This is different from the level toggles in the Logs panel. Those only hide lines that were already printed; the log
level decides what gets printed at all. Raise it when a chatty game floods the log, lower it to Debug when you need
every detail.

## Reset state and Reset layout

- **Reset state** destroys the current state and creates it again, the same as calling `Flixel.resetState()`. It is the
  quickest way to replay a level from the start after changing a value. Changes you made in the Inspector are gone
  afterward.
- **Reset layout** asks the app to put every panel back in its default place, the same as **Debug > Reset layout**.

## Keybinds in the game

The **Keybinds in the game** section lists the debugger keys the game window listens to, with what each one does. A game
can change them if they clash with its own controls, and this list always shows the current ones.

## Common mistakes

- **"The game froze!"** It is paused. Check the status bar for `PAUSED` and press F3.
- **"The camera stopped following the player."** The free camera is on. Press F4, or click **Reset camera** in the
  Viewport.
- **Confusing the log level with the Logs panel's toggles.** If lines never appear even with every toggle on, the log
  level is too high.
- **Forgetting that Step only works while paused.** While the game runs, there is nothing to step.

## Check your understanding

1. You want to see the exact frame your player's speed becomes negative. Which panels and controls do you use?
2. A wall's hitbox is blue. What does that mean?
3. You set the log level to Error. Are the Info lines from earlier deleted?

(Answers: a watch on the speed (or the Inspector), Pause, and Step frame; the wall does not collide, so things pass
through it; no, the log level only affects new lines; the old ones stay until you clear the log.)

**Next:** [Custom Panels](custom-panels.md)

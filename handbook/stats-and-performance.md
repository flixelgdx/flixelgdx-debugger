# Stats and Performance: How Fast Is the Game?

"It feels slow" is not something you can fix. "Frames take 22 ms instead of 16, and memory climbs by 3 MB every second"
is. The **Stats** panel gives you the numbers right now, and the **Performance** panel draws them over time so you can
see patterns: spikes, slow climbs, and sawtooth shapes. This guide explains every number in both.

## Table of contents

1. [The dashboard and the flight recorder](#the-dashboard-and-the-flight-recorder)
2. [The Stats panel](#the-stats-panel)
3. [The Performance panel](#the-performance-panel)
4. [Reading a graph](#reading-a-graph)
5. [Patterns worth knowing](#patterns-worth-knowing)
6. [The sample rate](#the-sample-rate)
7. [Common mistakes](#common-mistakes)
8. [Check your understanding](#check-your-understanding)

## The dashboard and the flight recorder

A car's dashboard tells you your speed right now. A flight recorder tells you what happened over the last few minutes.
You need both: the dashboard to notice a problem, the recorder to understand it.

The Stats panel is the dashboard. The Performance panel is the flight recorder. Both read the same **stats feed**, a
stream of samples the game sends 20 times a second by default.

## The Stats panel

The Stats panel lives at the top of the left column. It has three groups:

**Client** (the game's machine):

| Row | Meaning | A healthy value |
|-----|---------|-----------------|
| FPS | Frames drawn per second. | Your target, usually 60 (or your screen's refresh rate). |
| Frame ms | How long the whole last frame took, in milliseconds. | At most 16.7 ms for 60 FPS. |
| Java heap MB | Memory used by Java objects. | Steady. Slow growth is fine; a sawtooth means garbage (see below). |
| Native MB | Memory used outside the Java heap (native libraries, buffers). | Steady. |
| Objects | How many objects the current scene holds. | Whatever your game needs, but not climbing forever. |
| Draw calls | How many times the renderer asked the GPU to draw in the last frame. | Fewer is better; dozens is fine, thousands is not. |
| Triangles | Triangles drawn in the last frame. Each sprite is two. | Matches roughly twice your visible sprites. |
| Ping | How long a message takes to reach the app and come back. `n/a` until measured. | A few ms on one computer, more over Wi-Fi. |

**World:**

| Row | Meaning |
|-----|---------|
| State | `RUNNING` in green, or `PAUSED` in yellow. |
| Elapsed | Game time in seconds. It stops while the game is paused. |

**Camera:** the main camera's X, Y, and Zoom.

> **[IMAGE NEEDED: `images/stats-panel.png`]** The Stats panel of a running game with all three groups visible, the
> State row showing RUNNING in green.

The status bar at the bottom of the window repeats the three most useful numbers (FPS, heap, and paused or running), so
you can keep an eye on them even with the Stats panel hidden.

## The Performance panel

The Performance panel draws graphs of the last 120 samples (six seconds at the default rate), newest on the right. It keeps sampling **while it
is closed**, so its graphs already have history when you open it.

The graphs are grouped into sections you can open and close. Only **Core** starts open:

| Section | Graphs | What they tell you |
|---------|--------|--------------------|
| **Core** | FPS, Frame (ms), Draws | The overall health of the game. Start here. |
| **Render** | CPU (ms), Present (ms), Triangles, Vertices, Passes, Submits, Pipelines | Where render time goes. See below. |
| **Memory** | Heap, Native, Textures (MB), Ring (KB) | Where memory goes. |
| **Network** | Send, Receive (KB/s), Ping (ms) | How much the debugger link itself costs. |

The Render and Memory numbers, in plain words:

- **CPU ms:** time the game spent recording drawing commands. High means too many sprites, or costly drawing code.
- **Present ms:** time spent waiting to show the frame, which is usually the wait for vertical sync. A high value here is
  *good news*: the game finished early and is waiting for the screen.
- **Vertices:** corners uploaded to the GPU in the last frame.
- **Passes:** render passes, roughly "how many times the renderer started drawing to a target." Render targets and some
  effects add passes.
- **Submits:** command buffers sent to the GPU. More than one means a buffer ran full during the frame.
- **Pipelines:** how many GPU pipelines are cached. It grows when new blend modes or shaders are first used, then stays
  flat. A number that keeps growing is a bug.
- **Textures MB:** an estimate of GPU memory used by textures (four bytes per pixel). The [Textures panel](textures-and-save.md)
  breaks it down.
- **Ring KB:** vertex and uniform memory the renderer used in the last frame.

> **[IMAGE NEEDED: `images/performance-panel.png`]** The Performance panel with Core and Memory open, showing a steady
> FPS line at 60, a flat frame-time line, and the Heap graph with a clear sawtooth shape.

## Reading a graph

- The **title** of each graph shows its latest value, so you can read the number without hunting for the line.
- **Rest the pointer** on a graph to see the values at that moment.
- When the game gives no fixed range, the vertical axis fits the data and rounds up to a friendly number, so lines do
  not hug the top edge. That means a graph that looks dramatic may be swinging between 15.9 and 16.1 ms. Check the axis
  before you panic.

> **[GIF NEEDED: `images/graph-hover.gif`]** About four seconds: the pointer moving across the Frame graph and the
> readout following it, showing the frame time at each moment.

## Patterns worth knowing

| Pattern | What it usually means | What to do |
|---------|-----------------------|------------|
| Heap climbs, then drops sharply, again and again (a sawtooth) | The game creates garbage every frame, and the garbage collector cleans it up. Each drop can be a stutter. | Find the code that calls `new` every frame. See the framework's Optimization guide. |
| Heap climbs and never drops | A leak: objects kept alive forever, often in a list that never shrinks. | Check the Scene panel for objects that pile up. |
| A single tall spike in Frame | One slow frame: loading an asset, building a level, or a garbage collection. | Pause right after it and check the logs. |
| Spikes at a steady rhythm | Something periodic, such as a timer that does heavy work. | Look for timers or tweens with that period. |
| FPS steady, but the game "feels" choppy | Frame times vary even though the average is fine. | Watch Frame ms, not FPS. |
| Draw calls jump when something appears | That object breaks batching (a different texture, blend mode, or shader). | Use an atlas, or group objects by texture. |
| Textures MB grows with each level | Textures from old levels are never unloaded. | Check the Textures panel's Users column. |

## The sample rate

The **Sample rate** at the top of the Performance panel (and **Update rate** in the Controls panel) sets how many
times a second the game takes a stats sample, from 1 to 30 Hz. The default is 20.

- Raise it to catch short spikes that fall between samples.
- Lower it on a slow phone or over a weak Wi-Fi link, where sending samples itself costs something.

The console command `rate <hz>` does the same.

## Common mistakes

- **Measuring with the debugger link busy.** A big panel such as a full Scene tree costs the game a little to build. For
  a careful measurement, show only Stats and Performance.
- **Trusting FPS alone.** FPS is an average over a second. One 100 ms hitch barely moves it, but players feel it.
- **Measuring a debug build only.** Debug builds do extra work. Confirm a fix in a release build too.

## Check your understanding

1. Frame ms is 16.6 and Present ms is 12. Is the game close to its limit?
2. The Heap graph looks like the teeth of a saw. What is the game doing?
3. You opened the Performance panel for the first time a minute after the game started. Are its graphs empty?

(Answers: no, it spends 12 of those ms waiting for the screen, so the real work takes under 5 ms; creating garbage every
frame, which the collector keeps cleaning up; no, it samples while closed, so it already has history.)

**Next:** [Logs and the Console](logs-and-console.md)

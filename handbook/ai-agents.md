# Letting an AI Agent Debug Your Game

AI coding agents such as Claude Code, Cursor, and Codex are good at reading code, but on their own they cannot see your
game run. The debugger has a built-in **MCP server** that fixes that: it lets an agent use the debugger the way you do.
It can read stats, logs, and watches, walk the scene, inspect and edit properties, move objects, run console commands,
press keys, and look at screenshots. This guide covers turning it on, connecting an agent, and what to expect.

The full list of tools and their arguments is in the project [`README.md`](../README.md#using-with-ai-agents).

## Table of contents

1. [A second pair of hands at the pit wall](#a-second-pair-of-hands-at-the-pit-wall)
2. [Turning it on](#turning-it-on)
3. [Connecting an agent](#connecting-an-agent)
4. [What an agent can do](#what-an-agent-can-do)
5. [Several games at once](#several-games-at-once)
6. [Seeing what an agent does](#seeing-what-an-agent-does)
7. [Asking good questions](#asking-good-questions)
8. [Security](#security)
9. [Common mistakes](#common-mistakes)
10. [Check your understanding](#check-your-understanding)

## A second pair of hands at the pit wall

Back at the pit wall from the [Introduction](introduction.md): the MCP server adds a second crew member who can read the
same screens and use the same radio. You can ask them "why does the car pull to the left?", and they can check the
sensors, try a change, and report back, while you watch everything they do.

**MCP** (the [Model Context Protocol](https://modelcontextprotocol.io/)) is a standard way for AI agents to use tools.
The debugger speaks it, so any agent that supports MCP can connect.

## Turning it on

The MCP server is **off by default**, because it gives an agent real power over your game.

1. Open **Debug > Settings...**.
2. Tick **Enable MCP server for AI agents**.
3. Optionally change the **MCP port** (6511 by default; it must differ from the game port).
4. Press **Save**.

The status bar now shows `MCP: 127.0.0.1:6511`. The server is at `http://127.0.0.1:6511/mcp`, and it only listens on
your own computer. The setting is saved, so it stays on the next time you start the app.

> **[IMAGE NEEDED: `images/settings-mcp.png`]** The Settings dialog with "Enable MCP server for AI agents" ticked, the
> MCP port field, and the three "Connect your agent" boxes (Claude Code, Cursor, Codex), each with its Copy button.

## Connecting an agent

The settings dialog shows ready-to-copy connection text for three popular agents, and the text follows the port you
chose. Click **Copy** next to the one you use:

- **Claude Code**: run the command in a terminal. Add `--scope project` to share it with your team through the
  project's `.mcp.json`.

```bash
claude mcp add --transport http flixelgdx http://127.0.0.1:6511/mcp
```

- **Cursor**: put the JSON in `.cursor/mcp.json` (one project) or `~/.cursor/mcp.json` (all projects).
- **Codex**: put the TOML in `~/.codex/config.toml` (or a project's `.codex/config.toml`).

Any other agent that supports MCP over **Streamable HTTP** works with the same address. If an agent changes its
configuration format, its own documentation wins.

Then start your game in debug mode and ask the agent something, such as "What is the frame rate of my game right now?"

## What an agent can do

| Area | What the agent can do |
|------|------------------------|
| Reading | Stats (latest, minimum, maximum, and average), logs, watches, the console's commands, the save, and the textures. |
| Scene | Read the scene tree, inspect an object, and change its properties. |
| Viewport and camera | See object boxes, pick objects, move them, and pan, zoom, reset, or switch the camera. |
| Controls | Pause, step, toggle hitboxes and the free camera, and run console commands. |
| Save | Change save values and save. |
| Any panel | Read any panel, built-in or custom, and click, type into, select, or edit its widgets by name, like you would. |
| Pictures | Take a screenshot of the game, and read sprite and texture previews. |
| Input | Press and hold keys, click, move the pointer, scroll, click an object, and type text, as if a player did it. |

The input tools need a game whose framework sends input and screenshots. On an older framework, they answer with a
clear error, and every other tool still works.

Injected input is applied one key or button change per frame, so a tap takes two frames. While the game is paused, the
input waits until the agent steps or resumes.

## Several games at once

With **exactly one game connected**, the agent does not need to say which one. With several, every tool needs the game's
id, and the error the agent gets lists every game, so it can pick the right one instead of guessing. You can help by
saying which game you mean: "the Android build."

## Seeing what an agent does

You can always tell when an agent is at work:

- A **purple frame** appears around the whole window.
- The status bar shows a badge such as `Agent: claude-code - get_scene`. **Hover it** to see the agent's last few
  calls.
- The game it drives gets an **Agent** tag in the Game dropdown.
- The Scene, Viewport, and Inspector panels mark the object the agent touched last with an "agent" badge.

All of it fades about three seconds after the agent's last call.

> **[GIF NEEDED: `images/agent-at-work.gif`]** About eight seconds: an agent working, the purple frame fading in around
> the window, the status bar badge updating with each tool name, the Agent tag in the Game dropdown, an "agent" badge
> appearing on a Scene node, and then everything fading out after the last call.

## Asking good questions

Agents do best with a concrete goal and a way to check it. Some examples that work well:

- "The player falls through the floor on level 2. Pause the game when the player is above the floor, step frame by
  frame, and tell me what the player's velocity and the floor's properties are on the frame it falls through."
- "Watch the heap in the stats for ten seconds and tell me if the game creates garbage."
- "Take a screenshot of the title screen and check that every button's text fits."
- "Read the Logs panel and explain the most recent error, then find the code that causes it."

Combined with the agent's view of your source code, this closes the loop: it can see the bug happen, read the code,
suggest a fix, and check the fix in the running game.

## Security

- The server only listens on `127.0.0.1`, **even when the game server listens on all interfaces**, and it refuses
  requests from web pages, so a website you visit cannot talk to it.
- There is **no password**. Any program running as you on this computer can use it, and an agent can edit values, press
  keys, and run console commands in your game. Turn it on only while you want an agent to have that power.
- Inspecting an object or picking one in the viewport changes the selection you see in the Inspector, because the
  selection lives in the game. Expect your Inspector to jump around while an agent works.

## Common mistakes

- **"The agent says it cannot find the server."** The MCP server is off, or on another port. Check the status bar for
  `MCP: 127.0.0.1:6511`.
- **"The MCP port is already in use."** Another program (maybe a second copy of the debugger) uses it. Pick another MCP
  port in Settings, and update the agent's configuration to match.
- **"The agent says no game is connected."** Start the game in debug mode first.
- **Leaving it on all the time.** It is safe from the network, but any local program can use it. Turn it off when you
  are done.

## Check your understanding

1. You turned on "Listen on all network interfaces" for Wi-Fi debugging. Can an agent on another computer use the MCP
   server?
2. Two games are connected and the agent did not say which to use. What happens?
3. How can you tell which object an agent just changed?

(Answers: no, the MCP server only listens on this computer; the tool answers with an error that lists both games, so
the agent picks one instead of guessing; the "agent" badge in the Scene and Inspector panels.)

**Next:** [Settings and Files](settings.md)

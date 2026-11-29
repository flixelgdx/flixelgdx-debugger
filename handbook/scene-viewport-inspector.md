# Scene, Viewport, and Inspector: Finding and Changing Objects

Most game bugs are about one object: the enemy that will not die, the platform you fall through, the button that does
nothing. These three panels work as a team to find that object and look inside it. The **Scene** panel lists every
object, the **Viewport** shows where they are, and the **Inspector** shows (and lets you change) everything about the
one you selected.

## Table of contents

1. [The map, the directory, and the magnifying glass](#the-map-the-directory-and-the-magnifying-glass)
2. [One selection, four ways to make it](#one-selection-four-ways-to-make-it)
3. [Ids and scene paths](#ids-and-scene-paths)
4. [The Scene panel](#the-scene-panel)
5. [The Viewport panel](#the-viewport-panel)
6. [Flying the camera](#flying-the-camera)
7. [The Inspector panel](#the-inspector-panel)
8. [Editing a property](#editing-a-property)
9. [The agent badge](#the-agent-badge)
10. [Common mistakes](#common-mistakes)
11. [Check your understanding](#check-your-understanding)

## The map, the directory, and the magnifying glass

Picture a shopping mall. The **directory** board lists every shop by floor and wing. The **map** shows where each shop
physically is. And once you walk into a shop, you look closely at what is on the shelves with a **magnifying glass**.

- The Scene panel is the directory: every object, organized by which group it belongs to.
- The Viewport is the map: every object, drawn where the camera sees it.
- The Inspector is the magnifying glass: every property of one object.

Pick a shop on either the directory or the map, and the magnifying glass shows it.

## One selection, four ways to make it

The game keeps **one selected object** at a time. There are four ways to pick it, and they all lead to the same
Inspector:

1. **Alt + click** the object in the game window itself. It gets a yellow outline.
2. **Click its node** in the Scene panel.
3. **Click its box** in the Viewport panel.
4. **Type its scene path** in the Inspector, or run `select <path>` in the console.

The panels follow each other: select in the Viewport, and the Scene panel highlights the same node.

> **[GIF NEEDED: `images/selection-sync.gif`]** About eight seconds with Scene, Viewport, and Inspector visible side by
> side: clicking an enemy box in the Viewport, the matching Scene node highlighting, and the Inspector filling with
> the enemy's properties. Then clicking another node in the Scene, and the Viewport outline jumping to it.

## Ids and scene paths

The app is a separate program, so it cannot point at a Java object directly. Instead, every object gets names:

- **An id**, like a coat-check ticket. The same object always keeps the same number for as long as it lives, and a number
  is never reused. The Viewport labels boxes with it, as in `FlixelSprite #42`.
- **A scene path**, a readable address such as `state.3.0`, meaning "the first member of the fourth member of the
  current state." Counting starts at 0. A path can change when objects are added or removed before it, so use it to
  find an object, and its id to keep track of it.

## The Scene panel

The Scene panel shows the tree of the current **state**, its open **substates**, their **groups**, and every member.
Click the arrow next to a node to open it; the app remembers which nodes you opened.

- **Filter objects** hides every node that does not match the text you type, which is the quickest way to find
  "Player" among a thousand bullets.
- **Refresh** rebuilds the tree right away. Normally you never need it: the game checks the shape of the scene twice a
  second and sends a new tree when it changes.
- **Badges** mark special nodes. "tracked" means the game added the object to the debugger by hand with
  `Flixel.debug.inspector.track(...)`; "agent" means an AI agent touched it.
- **Right-click a node** and choose **Copy** to copy its text.

> **[IMAGE NEEDED: `images/scene-panel.png`]** The Scene panel with a state opened, a group of enemies expanded, one
> enemy selected, a node with a "tracked" badge, and "enem" typed in the filter box.

## The Viewport panel

The Viewport is a live map of every object a camera draws, as boxes. It works without the game's keyboard and mouse,
which makes it the main tool for debugging a phone.

- **The selected object** has an outline and a label with its type and id. **Groups** are drawn dashed, and
  **inactive** objects are dimmed.
- **Click a box** to select that object. Overlapping boxes pick the topmost one.
- **Drag a box** to move the object. The box moves under your pointer at once, and the game then puts the object where
  it really ended up (a wall may stop it, for example).
- The **camera dropdown** picks which camera the map shows, which matters in games with a separate HUD or split screen.
  User interface objects usually live on their own camera.
- The **toolbar** also has **Pause** (or **Resume**), **Step**, **Hitboxes**, **Reset camera**, and **Reset state**, so
  you can do a whole debugging session from this one panel.
- The **readout** shows the camera's zoom and scroll position.

> **[IMAGE NEEDED: `images/viewport-panel.png`]** The Viewport panel of a platformer level: solid boxes for sprites,
> dashed boxes for groups, a dimmed inactive object, the player selected with its outline and `Player #12` label, and
> the toolbar and readout visible.

## Flying the camera

You can move the game's camera from the Viewport to look somewhere else in the level:

- **Right-drag** (or middle-drag) the map to **pan**.
- **Turn the mouse wheel** to **zoom**, toward the point under the pointer.

Either one turns on the **free camera**, and a "Free cam" badge appears. While it is on, the debugger flies the camera
instead of the game. **Reset camera** turns it off and gives the camera back to the game exactly as it was, as if you
had never touched it.

> **[GIF NEEDED: `images/viewport-pan-zoom.gif`]** About eight seconds: right-dragging the map to pan across the level,
> the game window panning along with it, zooming out with the wheel, the "Free cam" badge appearing, and then Reset
> camera snapping everything back.

You can also fly the camera with keys in the game window (see [Watches, Trackers, and Controls](watches-trackers-controls.md#the-free-camera)),
or jump to a spot with the `goto <x> <y>` console command.

## The Inspector panel

The Inspector shows every property of the selected object, in **one section per class**. A sprite, for example, has a
section for each class it inherits from (its basic object fields, its position and size, its graphic) plus one for
your own class if the game registered it. Sections can be opened and closed.

Above the properties:

- **Parent** selects the group that holds the selected object. Click it again to climb further.
- **Go to** moves the camera to the object.
- **Clear** clears the selection.
- **The path box** takes a scene path (for example `state.3.0`). Press **Enter** to select that object.

For a sprite, a **Preview** shows the picture it currently draws, read back from the GPU, with **Refresh** and
**Zoom**. If it says the picture cannot be read right now, click Refresh in a moment.

> **[IMAGE NEEDED: `images/inspector-panel.png`]** The Inspector with a sprite selected: the Parent, Go to, and Clear
> buttons, the path box, several class sections with editable and read-only rows, and the preview showing the sprite's
> current frame.

## Editing a property

Rows the game lets you change have an editor. Read-only rows show plain text.

- A **true or false** value has a checkbox. It changes the moment you click it.
- A **number** or **text** value has a text box. Type a new value and press **Enter**, or click somewhere else, to send
  it. Nothing is sent while you type, and the game's updates do not overwrite your typing.
- Text that is not a valid value (letters in a number field, say) is dropped, and the game's value comes back.
- A value the game failed to read shows in red as `error: message`.

Edits take effect in the running game at once. Try a bigger jump height, a slower enemy, or a different color without
restarting. When you find a value you like, copy it into your code: edits are not saved anywhere.

> **[GIF NEEDED: `images/inspector-edit.gif`]** About six seconds: clicking the player's gravity or jump-speed value,
> typing a new number, pressing Enter, and the player jumping much higher in the game window.

## The agent badge

When an AI agent selects, moves, or edits an object, the Scene panel gives that node an "agent" badge and the Inspector
says "An AI agent selected this object". So you can always see what a tool did to your game. See
[Letting an AI Agent Debug Your Game](ai-agents.md).

## Common mistakes

- **Saving a scene path for later.** Paths shift when objects are added or removed in front of them. Re-select by
  clicking, or keep the id.
- **Looking for a HUD element on the main camera.** The Viewport shows one camera at a time. Pick the HUD camera in the
  dropdown.
- **Forgetting the free camera is on.** If the game's camera no longer follows the player, the free camera is probably
  still on. Click **Reset camera** or press F4.
- **Expecting edits to stick.** Inspector edits change the running game only. Restart the state and they are gone.

## Check your understanding

1. You selected an enemy with Alt + click in the game. Which panels show it?
2. You dragged the player through a wall in the Viewport, but it snapped back. Is the app broken?
3. You zoomed the Viewport and now the game camera will not follow the player. How do you fix it?

(Answers: all of them: the Inspector shows its properties, and the Scene and Viewport highlight it; no, the game
decides where a dragged object really ends up, and the game's own code (such as its collision checks on the next
frame) moved it back; click **Reset camera**.)

**Next:** [Textures and Save Data](textures-and-save.md)

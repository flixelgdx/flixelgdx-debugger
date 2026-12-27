# Bug-Hunting Recipes

Each recipe starts from a symptom you can see in the game and walks you to the panels that explain it. They are
starting points, not scripts: once a panel shows you something surprising, follow it.

## Table of contents

1. [The quick table](#the-quick-table)
2. [I fall through the floor](#i-fall-through-the-floor)
3. [An object is not where I think it is](#an-object-is-not-where-i-think-it-is)
4. [The game stutters every few seconds](#the-game-stutters-every-few-seconds)
5. [Memory keeps growing](#memory-keeps-growing)
6. [A value is wrong, but I do not know when](#a-value-is-wrong-but-i-do-not-know-when)
7. [A button or menu does nothing](#a-button-or-menu-does-nothing)
8. [The game crashed](#the-game-crashed)
9. [A save loads wrong](#a-save-loads-wrong)
10. [It only happens on my phone](#it-only-happens-on-my-phone)
11. [A level is hard to reach for testing](#a-level-is-hard-to-reach-for-testing)

## The quick table

| Symptom | Start with |
|---------|------------|
| "I fall through the floor." | F2 (hitboxes), then Pause and Step frame. |
| "This object is not where I think it is." | Alt + click it, read the Inspector, drag it in the Viewport. |
| "The game stutters every few seconds." | The Heap graph in Performance. |
| "Memory keeps growing." | Textures (sort by GPU MB), then Scene for piles of objects. |
| "A value is wrong, but I do not know when." | A watch, then Pause and Step frame. |
| "A button does nothing." | The Viewport on the HUD camera, then Logs. |
| "The game crashed." | Logs, with only Error and Uncaught on. |
| "A save loads wrong." | The Save panel. |
| "It only happens on my phone." | Connect Android device, then Viewport and Inspector. |
| "A level is hard to reach for testing." | The Console, or the Save panel. |

## I fall through the floor

1. Press **F2** to show hitboxes. Is the floor **green** (immovable)? A **blue** floor does not collide at all.
2. Is the player's red box where its picture is? A box offset from the picture lands in the wrong place.
3. Pause (**F3**) just before landing and click **Step frame** repeatedly while watching the player's Y position and
   velocity in the **Inspector**. A very fast fall can move the player past a thin floor in a single frame.

## An object is not where I think it is

1. **Alt + click** it in the game, or find it in the **Scene** panel with **Filter objects**.
2. Read its position and size in the **Inspector**, and check its parent with **Parent**: an object inside a moved
   group may not be where its own numbers suggest.
3. Check the **camera** in the Viewport dropdown. A HUD object lives on its own camera.
4. Drag it in the **Viewport** to see whether the game puts it back, which tells you some code keeps setting its
   position.

## The game stutters every few seconds

1. Open **Performance** and the **Memory** section. A **sawtooth** in the Heap graph (a climb, then a sharp drop, again
   and again) means the game creates garbage every frame, and each drop is the garbage collector at work.
2. Check that the drops line up with the stutters in the **Frame** graph.
3. Look for code that runs every frame and creates objects: `new` in `update()`, string building, lambdas, and
   iterators. The framework's Optimization guide has the fixes.

If the heap is flat but frame time still spikes, pause right after a spike and read the **Logs**: loading an asset or
building a level in the middle of play is a common cause.

## Memory keeps growing

1. In **Textures**, sort by **GPU MB** and look for **Duplicate** marks and textures with **0 users**.
2. Restart the level a few times. If the texture list grows each time, textures are not unloaded between levels.
3. In **Scene**, look for groups whose member count keeps climbing: bullets or particles that are added but never
   recycled.
4. Watch **Objects** in the **Stats** panel while you play. It should rise and fall, not only rise.

## A value is wrong, but I do not know when

1. Add a watch for the value in game code (or find it in the **Inspector**).
2. Pause before the problem, then **Step frame** one frame at a time and watch the value.
3. When it changes, check the **Logs** for what happened on that frame, and put a breakpoint in your IDE on the code
   that writes the value.

## A button or menu does nothing

1. Pick the **HUD camera** in the Viewport dropdown. Is the button's box there, and is it the one on top?
2. Is something invisible on top of it? Click its spot in the Viewport: picking selects the topmost object there, so
   if something other than the button gets selected, that object may be covering it.
3. Is the button **inactive** (dimmed in the Viewport)? Check its active flag in the **Inspector**.
4. Check the **Logs** for errors when you click.

## The game crashed

1. The app keeps the last data of a disconnected game. Open **Logs**, turn off everything but **Error** and
   **Uncaught**.
2. Click the last error to see its stack trace, and find the first line from your own code.
3. Right-click it, **Copy detail**, and paste it into your bug report or your AI agent.

## A save loads wrong

1. Open the **Save** panel and filter for the key in question.
2. A highlighted row differs from what is stored on disk; a muted "(removed)" row is on disk but no longer in memory.
3. Try **Reset key** to see how the game behaves with its default, or **Set** a different value and watch the game react.
4. Check the status line: it says when the last load or write failed.

## It only happens on my phone

1. Plug the phone in and click **Connect Android device**.
2. Use the **Viewport** to select objects and fly the camera, since the phone has no keyboard.
3. Compare **Stats** with the desktop build: a much higher frame time or memory use points at the phone's limits.
4. Keep the phone's screen on; a dozing phone pauses the game.

## A level is hard to reach for testing

- Ask the game's developer for (or add) a **console command** that jumps there, and run it from the **Console**.
- Or edit the save in the **Save** panel: set the "levels unlocked" value, press **Save now**, and use **Reset state**.

**Back to the [index](README.md).**

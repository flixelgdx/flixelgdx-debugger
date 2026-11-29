# Textures and Save Data

Two kinds of data outlive a single frame: the pictures the game keeps in GPU memory, and the progress it keeps on disk.
Both cause bugs that are hard to see from inside the game: memory that slowly fills up, a save value that went wrong
three play sessions ago. The **Textures** panel shows every loaded picture, and the **Save** panel is a full editor for
the game's save data.

## Table of contents

1. [The Textures panel](#the-textures-panel)
2. [Finding memory waste](#finding-memory-waste)
3. [The Save panel](#the-save-panel)
4. [Reading the save](#reading-the-save)
5. [Changing a value](#changing-a-value)
6. [Removing, writing, and erasing](#removing-writing-and-erasing)
7. [Games with several saves](#games-with-several-saves)
8. [Common mistakes](#common-mistakes)
9. [Check your understanding](#check-your-understanding)

## The Textures panel

Think of GPU memory as a wall of shelves in a small storeroom. Every texture takes up shelf space, and the room never
grows. The Textures panel is the inventory sheet: what is on each shelf, how big it is, and who is using it.

Each row is one texture the game's asset manager keeps:

| Column | Meaning |
|--------|---------|
| Id | A stable number for the texture. |
| Name | The asset path, such as `images/player.png`, or `flixel://synthetic/N` for a graphic made in code. |
| Size | Width x height in pixels. |
| Format | The pixel format. |
| GPU MB | GPU memory the texture uses. |
| Users | How many sprites in the current state show this texture right now. |
| Duplicate | Marked when another texture in the list was loaded from the same file. |

- **Click a column header** to sort by it. Click again to reverse the order.
- **Filter by name** hides every row whose name does not contain what you type.
- **Select a row** to see a **preview** of the texture below the list, read back from the GPU. Use **Zoom** to enlarge
  it, and the **<** and **>** buttons to step through the textures one by one.

The list is rebuilt about once a second. Textures that belong to the framework itself (the font atlas, render targets)
are not listed.

> **[IMAGE NEEDED: `images/textures-panel.png`]** The Textures panel sorted by GPU MB, largest first, with one row
> marked as a duplicate and a selected texture's preview below the list.

## Finding memory waste

| What you see | What it means | What to do |
|--------------|---------------|------------|
| A row marked **Duplicate** | The same file was loaded twice, often through a custom loader or a second path spelling. | Load it one way only. |
| **Users** is `0` | Nothing in the current state shows it. It may be left over from an earlier state. | Unload it when the state that needed it ends. |
| A huge texture at the top of **GPU MB** | One big picture can cost more than all the others together. | Shrink it, or split it into an atlas. |
| The list grows each time you replay a level | Textures from old levels are never unloaded. | Check where each level releases its assets. |

Sorting by **GPU MB** (largest first) and then by **Users** finds most problems in under a minute.

## The Save panel

The Save panel is a spreadsheet that sits next to the game. Every cell is one value of the save, and a cell lights up
when it no longer matches what is stored on disk. You can type a new value and watch the game react, throw a value away
to see how the game behaves with its default, and save when you are happy.

Everything happens **in the game's memory first**. Nothing reaches the disk until you press **Save now** (or the game
saves on its own).

> **[IMAGE NEEDED: `images/save-panel.png`]** The Save panel with a few dozen rows, two highlighted as unsaved, one
> muted "(removed)" row, a row selected so its path and value fill the fields below, and the Set, Reset key, Save now,
> and Reset all buttons.

## Reading the save

- **The status line** at the top sums up the save, for example `game/1: 42 values, 2 unsaved, 1 removed`. It also
  says when the last load or write failed, or when the platform keeps no storage at all.
- **Each row** is one plain value, named by its **dotted path**: `player.coins`, `settings.volume`, or
  `inventory.2.name` (list items are named by their index, counting from 0). An empty map or list shows as `{}` or `[]`.
- **Highlighted rows** differ from what is stored on disk: they are new or changed.
- **Muted "(removed)" rows** are stored on disk but no longer in memory.
- **Filter keys** hides rows that do not match, and the **Path** and **Value** headers sort.

At most 300 rows are shown; filter to find values beyond that.

## Changing a value

1. **Click a row.** Its path and value are copied into the **Path** and **Value** fields below the list.
2. **Type the new value** in the Value field.
3. **Click Set.** The status line says whether it worked.

The value keeps its type:

- **Text** can be typed with or without double quotes.
- **True or false** values take `true` or `false`, in any case.
- **Numbers** are read as the type they already have, so a whole number refuses `1.5`.

**Set** only changes values that already exist. To add a new key, let the game write it.

> **[GIF NEEDED: `images/save-edit.gif`]** About eight seconds: clicking the `player.coins` row, typing `9999` in the
> Value field, clicking Set, the row turning highlighted as unsaved, the coin counter in the game updating, then
> clicking Save now and the highlight going away.

## Removing, writing, and erasing

| Button | Does | Undo? |
|--------|------|-------|
| **Reset key** | Removes the value at the Path (or a whole branch, such as `player`) from memory. The game then uses the default it asks for, as in `getInt("coins", 0)`. | Yes, until you save: restart the game without saving. |
| **Save now** | Writes the data in memory to storage. | No. |
| **Reset all** | Erases all of this save, **in memory and in storage**. It asks for confirmation first. | No. |

**Reset key** is a great way to test a first-time player: remove `tutorial.done` and see if the tutorial starts.

## Games with several saves

A game that keeps more than one save (a settings file and a few profile slots, for example) can list them for the
debugger. A **Save** dropdown then appears at the top of the panel, with entries such as `settings` or `profile/1`.
Pick one to show and edit it. The first entry is always the game's main save.

## Common mistakes

- **Expecting Set to save to disk.** It only changes memory. Press **Save now**, or your change disappears when the
  game restarts.
- **Pressing Reset all to "clean up".** It erases the save from storage too. Use **Reset key** for one value.
- **Typing a decimal into a whole number.** It is refused. Check the status line.
- **"The save is not bound to a name yet."** The game has not opened its save yet. Play until it does (often after the
  title screen), and the rows appear.

## Check your understanding

1. You want to see how the game behaves for a player who never finished the tutorial, without losing your real save.
   What do you do?
2. A texture shows `0` users. Is it a bug?
3. You changed `settings.volume` with Set, then restarted the game. The old value is back. Why?

(Answers: Reset key on the tutorial value, test, then restart the game without pressing Save now; not always, but it is
worth checking whether a state forgot to unload it; Set changes memory only, and you did not press Save now.)

**Next:** [Watches, Trackers, and Controls](watches-trackers-controls.md)

// MIT License
//
// Copyright (c) 2026 stringdotjar
//
// Permission is hereby granted, free of charge, to any person obtaining a copy
// of this software and associated documentation files (the "Software"), to deal
// in the Software without restriction, including without limitation the rights
// to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
// copies of the Software, and to permit persons to whom the Software is
// furnished to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all
// copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
// AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
// SOFTWARE.

using System.ComponentModel;
using System.Text.Json;
using FlixelDebugger.Core.Sessions;
using FlixelDebugger.Mcp.Support;
using FlixelDebugger.Protocol;
using FlixelDebugger.Protocol.Actions;
using FlixelDebugger.Protocol.Feeds;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace FlixelDebugger.Mcp.Tools;

/// <summary>
/// Tools that press keys, move and click a pointer, scroll, type text, and press the buttons of
/// any input device in the game.
/// </summary>
/// <remarks>
/// The game queues injected input and applies one key or button change per frame, so a tap takes
/// two frames. While the game is paused the queue waits for step or resume. Input needs a game with
/// the input feed.
/// </remarks>
[McpServerToolType]
internal sealed class InputTools(ToolContext ctx)
{
  private const string Queued = "queued; the game applies one key or button change per frame";

  [McpServerTool(Name = "press_key")]
  [Description(
      "Taps a key: press, then release, which takes two frames. The key is a name such as A, " +
      "SPACE, ENTER, ESCAPE, UP, LEFT, SHIFT, F1 or a raw framework key code. If the game is " +
      "paused, call step afterwards so the game sees it.")]
  public async Task<string> PressKey(
      [Description("The key name, for example SPACE.")] string key,
      [Description("How many times to tap it (1 to 20).")] int count = 1,
      [Description("Game id from list_games; optional with one game.")] string? session = null,
      CancellationToken cancellationToken = default)
  {
    var game = Require(session, InputSupport.Key, "key input");
    var code = Code(key);
    count = Math.Clamp(count, 1, 20);
    for (var i = 0; i < count; i++)
    {
      await ToolContext.SendAsync(
          game, BuiltInFeeds.Input, () => game.InputKeyAsync(true, code, cancellationToken))
          .ConfigureAwait(false);
      await ToolContext.SendAsync(
          game, BuiltInFeeds.Input, () => game.InputKeyAsync(false, code, cancellationToken))
          .ConfigureAwait(false);
    }

    return Queued;
  }

  [McpServerTool(Name = "key_down")]
  [Description(
      "Presses and holds a key until key_up is called (or the debugger disconnects, which " +
      "releases everything). Use it to walk a character, then step or wait.")]
  public async Task<string> KeyDown(
      [Description("The key name, for example RIGHT.")] string key,
      [Description("Game id from list_games; optional with one game.")] string? session = null,
      CancellationToken cancellationToken = default)
  {
    var game = Require(session, InputSupport.Key, "key input");
    var code = Code(key);
    await ToolContext.SendAsync(
        game, BuiltInFeeds.Input, () => game.InputKeyAsync(true, code, cancellationToken))
        .ConfigureAwait(false);
    return Queued;
  }

  [McpServerTool(Name = "key_up")]
  [Description("Releases a key that key_down is holding.")]
  public async Task<string> KeyUp(
      [Description("The key name, for example RIGHT.")] string key,
      [Description("Game id from list_games; optional with one game.")] string? session = null,
      CancellationToken cancellationToken = default)
  {
    var game = Require(session, InputSupport.Key, "key input");
    var code = Code(key);
    await ToolContext.SendAsync(
        game, BuiltInFeeds.Input, () => game.InputKeyAsync(false, code, cancellationToken))
        .ConfigureAwait(false);
    return Queued;
  }

  [McpServerTool(Name = "click")]
  [Description(
      "Clicks at a point of the view (press, then release, two frames). The position is in " +
      "view units of the camera the viewport panel shows (see set_camera): 0,0 is the top " +
      "left of what that camera shows, the same space as get_viewport boxes. User interface " +
      "widgets are usually on their own camera, so a point on the game camera does not hit " +
      "them. To press a UI button use click_object with its id instead.")]
  public async Task<string> Click(
      [Description("The x position in view units.")] float x,
      [Description("The y position in view units.")] float y,
      [Description("'left' (default), 'right', or 'middle'.")] string button = "left",
      [Description("Game id from list_games; optional with one game.")] string? session = null,
      CancellationToken cancellationToken = default)
  {
    var game = Require(session, InputSupport.Pointer, "pointer input");
    var code = Button(button);
    await ToolContext.SendAsync(
        game,
        BuiltInFeeds.Input,
        () => game.InputPointerAsync(InputPointerAction.Down, code, x, y, cancellationToken))
        .ConfigureAwait(false);
    await ToolContext.SendAsync(
        game,
        BuiltInFeeds.Input,
        () => game.InputPointerAsync(InputPointerAction.Up, code, x, y, cancellationToken))
        .ConfigureAwait(false);
    return Queued;
  }

  [McpServerTool(Name = "pointer")]
  [Description(
      "Moves the pointer, or presses or releases a button at a point of the view. Coordinates " +
      "are in view units of the camera the viewport panel shows (see click and set_camera). " +
      "Use it for hovering and dragging: move, down, move, up. The pointer stays where it " +
      "was put until the real mouse moves.")]
  public async Task<string> Pointer(
      [Description("'move', 'down', or 'up'.")] string phase,
      [Description("The x position in view units.")] float x,
      [Description("The y position in view units.")] float y,
      [Description("'left' (default), 'right', or 'middle'.")] string button = "left",
      [Description("Game id from list_games; optional with one game.")] string? session = null,
      CancellationToken cancellationToken = default)
  {
    var game = Require(session, InputSupport.Pointer, "pointer input");
    var action = phase?.Trim().ToLowerInvariant() switch
    {
      "move" => InputPointerAction.Move,
      "down" => InputPointerAction.Down,
      "up" => InputPointerAction.Up,
      _ => throw new McpException("'phase' must be 'move', 'down', or 'up'."),
    };
    var code = Button(button);
    await ToolContext.SendAsync(
        game,
        BuiltInFeeds.Input,
        () => game.InputPointerAsync(action, code, x, y, cancellationToken))
        .ConfigureAwait(false);
    return Queued;
  }

  [McpServerTool(Name = "scroll")]
  [Description("Turns the mouse wheel. A positive amount scrolls down.")]
  public async Task<string> Scroll(
      [Description("The wheel amount; positive scrolls down.")] float amount,
      [Description("Game id from list_games; optional with one game.")] string? session = null,
      CancellationToken cancellationToken = default)
  {
    var game = Require(session, InputSupport.Scroll, "scroll input");
    await ToolContext.SendAsync(
        game, BuiltInFeeds.Input, () => game.InputScrollAsync(amount, cancellationToken))
        .ConfigureAwait(false);
    return Queued;
  }

  [McpServerTool(Name = "click_object")]
  [Description(
      "Clicks the center of an object's box. This is the main way to press UI buttons: find " +
      "the widget with get_scene and pass its id or scene path. User interface widgets usually " +
      "live on their own camera; the game looks for the object on its own camera, so you do " +
      "not need to switch cameras first. Does nothing when the object is not drawn at all. An " +
      "id that is not in the scene tree is an error.")]
  public async Task<string> ClickObject(
      [Description(
          "The object: a numeric id (preferred) or a scene path like state.3.0. A number or " +
          "a string.")]
      JsonElement target,
      [Description("'left' (default), 'right', or 'middle'.")] string button = "left",
      [Description("Game id from list_games; optional with one game.")] string? session = null,
      CancellationToken cancellationToken = default)
  {
    var game = Require(session, InputSupport.Pointer, "pointer input");
    var text = ToolArgs.Text(target, "target");
    if (!SceneAddress.TryResolveId(game.Scene, text, out var id) ||
        !game.Scene.TryGetNode(id, out _))
    {
      throw new McpException(
          $"No object '{text}' is in the scene tree, so nothing was clicked. Use a numeric id " +
          "or a scene path from get_scene (pass refresh=true if the scene just changed).");
    }

    var code = Button(button);
    await ToolContext.SendAsync(
        game,
        BuiltInFeeds.Input,
        () => game.InputClickObjectAsync(id, code, cancellationToken))
        .ConfigureAwait(false);
    return Queued;
  }

  [McpServerTool(Name = "type_text")]
  [Description(
      "Types text into the game as keyboard characters, so a focused text box receives it. It " +
      "presses no keys: use press_key for ENTER, BACKSPACE, and arrows. Text longer than 1000 " +
      "characters is cut.")]
  public async Task<string> TypeText(
      [Description("The text to type.")] string text,
      [Description("Game id from list_games; optional with one game.")] string? session = null,
      CancellationToken cancellationToken = default)
  {
    var game = Require(session, InputSupport.Text, "text input");
    var typed = text ?? string.Empty;
    await ToolContext.SendAsync(
        game, BuiltInFeeds.Input, () => game.InputTextAsync(typed, cancellationToken))
        .ConfigureAwait(false);
    return Queued;
  }

  [McpServerTool(Name = "list_input_devices", ReadOnly = true)]
  [Description(
      "Lists every input device of the game: the keyboard (flixel.keys), the mouse " +
      "(flixel.mouse), the touch screen (flixel.touches), each gamepad slot (flixel.gamepad0 " +
      "and up), and devices the game added itself, such as a MIDI pad. Each device has its " +
      "buttons and axes with their names. Use a device's name and a button name or number " +
      "with press_device_button.")]
  public string ListInputDevices(
      [Description("Game id from list_games; optional with one game.")] string? session = null)
  {
    var game = Require(session, InputSupport.Devices, "device input");
    return Json.Object(w =>
    {
      w.WriteStartArray("devices");
      foreach (var device in game.InputDevices)
      {
        w.WriteStartObject();
        w.WriteString("name", device.Name);
        w.WriteBoolean("connected", device.Connected);
        w.WriteBoolean("enabled", device.Enabled);
        w.WriteBoolean("canPress", device.Injectable);
        w.WriteNumber("buttonCount", device.ButtonCount);
        w.WriteNumber("axisCount", device.AxisCount);
        WriteNames(w, "buttons", device.ButtonNames);
        WriteNames(w, "axes", device.AxisNames);
        w.WriteEndObject();
      }

      w.WriteEndArray();
    });
  }

  [McpServerTool(Name = "press_device_button")]
  [Description(
      "Taps a button of any input device (press, then release, two frames). The device is a " +
      "name from list_input_devices and the button is one of its button names or a number. " +
      "If the game is paused, call step afterwards so the game sees it.")]
  public async Task<string> PressDeviceButton(
      [Description("The device name, for example midi.")] string device,
      [Description("The button name or number, for example Kick or 36.")] string button,
      [Description("How many times to tap it (1 to 20).")] int count = 1,
      [Description("Game id from list_games; optional with one game.")] string? session = null,
      CancellationToken cancellationToken = default)
  {
    var game = Require(session, InputSupport.Devices, "device input");
    var (name, code) = DeviceButton(game, device, button);
    count = Math.Clamp(count, 1, 20);
    for (var i = 0; i < count; i++)
    {
      await SendButtonAsync(game, name, code, true, cancellationToken).ConfigureAwait(false);
      await SendButtonAsync(game, name, code, false, cancellationToken).ConfigureAwait(false);
    }

    return Queued;
  }

  [McpServerTool(Name = "device_button_down")]
  [Description(
      "Presses and holds a button of any input device until device_button_up is called (or " +
      "the debugger disconnects, which releases everything).")]
  public async Task<string> DeviceButtonDown(
      [Description("The device name, for example midi.")] string device,
      [Description("The button name or number.")] string button,
      [Description("Game id from list_games; optional with one game.")] string? session = null,
      CancellationToken cancellationToken = default)
  {
    var game = Require(session, InputSupport.Devices, "device input");
    var (name, code) = DeviceButton(game, device, button);
    await SendButtonAsync(game, name, code, true, cancellationToken).ConfigureAwait(false);
    return Queued;
  }

  [McpServerTool(Name = "device_button_up")]
  [Description("Releases a device button that device_button_down is holding.")]
  public async Task<string> DeviceButtonUp(
      [Description("The device name, for example midi.")] string device,
      [Description("The button name or number.")] string button,
      [Description("Game id from list_games; optional with one game.")] string? session = null,
      CancellationToken cancellationToken = default)
  {
    var game = Require(session, InputSupport.Devices, "device input");
    var (name, code) = DeviceButton(game, device, button);
    await SendButtonAsync(game, name, code, false, cancellationToken).ConfigureAwait(false);
    return Queued;
  }

  [McpServerTool(Name = "set_device_axis")]
  [Description(
      "Moves an axis of any input device, such as a knob or slider, to a value. The value " +
      "lasts until the device itself reports a new one.")]
  public async Task<string> SetDeviceAxis(
      [Description("The device name, for example midi.")] string device,
      [Description("The axis name or number.")] string axis,
      [Description("The new value, usually -1 to 1 or 0 to 1.")] float value,
      [Description("Game id from list_games; optional with one game.")] string? session = null,
      CancellationToken cancellationToken = default)
  {
    var game = Require(session, InputSupport.Devices, "device input");
    if (!float.IsFinite(value))
    {
      throw new McpException("'value' must be a finite number.");
    }

    var found = Device(game, device);
    var code = found.FindAxis(axis ?? string.Empty)
        ?? throw new McpException(
            $"Device '{found.Name}' has no axis '{axis}'. See list_input_devices.");
    await ToolContext.SendAsync(
        game,
        BuiltInFeeds.Input,
        () => game.InputDeviceAxisAsync(found.Name, code, value, cancellationToken))
        .ConfigureAwait(false);
    return "queued";
  }

  private static void WriteNames(
      Utf8JsonWriter w, string property, IReadOnlyList<InputCodeName> names)
  {
    w.WriteStartObject(property);
    foreach (var entry in names)
    {
      w.WriteNumber(entry.Name, entry.Code);
    }

    w.WriteEndObject();
  }

  private static InputDevice Device(GameSession game, string? name)
  {
    var text = name?.Trim() ?? string.Empty;
    foreach (var device in game.InputDevices)
    {
      if (string.Equals(device.Name, text, StringComparison.OrdinalIgnoreCase))
      {
        return device.Injectable
            ? device
            : throw new McpException(
                $"Device '{device.Name}' cannot be pressed by the debugger.");
      }
    }

    throw new McpException($"Unknown input device '{name}'. See list_input_devices.");
  }

  private static (string Name, ushort Code) DeviceButton(
      GameSession game, string? device, string? button)
  {
    var found = Device(game, device);
    var code = found.FindButton(button?.Trim() ?? string.Empty)
        ?? throw new McpException(
            $"Device '{found.Name}' has no button '{button}'. See list_input_devices.");
    return (found.Name, code);
  }

  private static Task SendButtonAsync(
      GameSession game, string device, ushort code, bool down, CancellationToken token) =>
      ToolContext.SendAsync(
          game,
          BuiltInFeeds.Input,
          () => game.InputDeviceButtonAsync(device, code, down, token));

  private GameSession Require(string? session, InputSupport needed, string what)
  {
    var game = ctx.Game(session);
    ToolContext.RequireFeed(game, BuiltInFeeds.Input, what);
    if (game.InputFlags is { } flags && (flags & needed) == 0)
    {
      throw new McpException($"This game does not support {what}.");
    }

    return game;
  }

  private static int Code(string key) => KeyNames.TryGet(key, out var code)
      ? code
      : throw new McpException($"Unknown key '{key}'. Examples: {KeyNames.Examples()}.");

  private static byte Button(string? button) => button?.Trim().ToLowerInvariant() switch
  {
    null or "" or "left" or "0" => 0,
    "right" or "1" => 1,
    "middle" or "2" => 2,
    "back" or "3" => 3,
    "forward" or "4" => 4,
    _ => throw new McpException("'button' must be left, right, or middle."),
  };
}

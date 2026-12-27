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

namespace FlixelDebugger.Protocol.Feeds;

/// <summary>
/// What kinds of input the game accepts, from the <c>input</c> feed (kind 13).
/// </summary>
/// <remarks>
/// Sent on connect and whenever it changes. The feed has a single payload, so there is no
/// subtype byte.
/// </remarks>
/// <param name="Flags">The raw support bits, see <see cref="InputSupport"/>.</param>
/// <param name="Devices">
/// Every input device of the game, in the game's order: the keyboard, the mouse, the gamepad
/// slots, then the game's own devices. Empty for games older than protocol 1.2, which do not send
/// the list.
/// </param>
public sealed record InputStatePayload(InputSupport Flags, IReadOnlyList<InputDevice> Devices)
    : FeedPayload
{
  /// <summary>
  /// Initializes a new instance of the <see cref="InputStatePayload"/> class with no device list,
  /// as games older than protocol 1.2 send it.
  /// </summary>
  /// <param name="flags">The raw support bits.</param>
  public InputStatePayload(InputSupport flags)
      : this(flags, [])
  {
  }

  /// <summary>Gets a value indicating whether key actions work.</summary>
  public bool Key => Flags.HasFlag(InputSupport.Key);

  /// <summary>Gets a value indicating whether pointer and click-object actions work.</summary>
  public bool Pointer => Flags.HasFlag(InputSupport.Pointer);

  /// <summary>Gets a value indicating whether scroll actions work.</summary>
  public bool Scroll => Flags.HasFlag(InputSupport.Scroll);

  /// <summary>Gets a value indicating whether text actions work.</summary>
  public bool Text => Flags.HasFlag(InputSupport.Text);

  /// <summary>Gets a value indicating whether touch input is on.</summary>
  public bool Touch => Flags.HasFlag(InputSupport.Touch);

  /// <summary>Gets a value indicating whether device button and axis actions work.</summary>
  public bool DeviceInput => Flags.HasFlag(InputSupport.Devices);

  /// <summary>
  /// Finds a device by its name.
  /// </summary>
  /// <param name="name">The name, for example <c>flixel.keys</c> or <c>midi</c>.</param>
  /// <returns>The device, or <see langword="null"/> when none has that name.</returns>
  public InputDevice? Find(string name)
  {
    foreach (var device in Devices)
    {
      if (string.Equals(device.Name, name, StringComparison.Ordinal))
      {
        return device;
      }
    }

    return null;
  }

  /// <summary>
  /// Reads an input state payload.
  /// </summary>
  /// <param name="reader">The reader, positioned at the flags byte.</param>
  /// <returns>The payload that was read.</returns>
  /// <exception cref="ProtocolException">The message is too short.</exception>
  public static InputStatePayload Read(ref MessageReader reader)
  {
    var flags = (InputSupport)reader.ReadU8();

    // Only a game that sets the devices bit sends the list; anything else after the flags is
    // a later addition this reader does not know, and is ignored.
    var devices = flags.HasFlag(InputSupport.Devices)
        ? reader.ReadArray(InputDevice.Read)
        : [];
    return new InputStatePayload(flags, devices);
  }

  /// <inheritdoc/>
  /// <remarks>
  /// The device list is written only when <see cref="InputSupport.Devices"/> is set, so a payload
  /// read from an older game encodes back to the same bytes.
  /// </remarks>
  public override void Write(MessageWriter writer)
  {
    ArgumentNullException.ThrowIfNull(writer);
    writer.WriteU8((byte)Flags);
    if (DeviceInput)
    {
      writer.WriteArray(Devices, static (w, d) => d.Write(w));
    }
  }
}

/// <summary>
/// One input device of the game, from the <c>input</c> feed (since protocol 1.2).
/// </summary>
/// <param name="Name">The device's unique name, used by the device actions.</param>
/// <param name="State">Whether it is connected, enabled, and can be pressed.</param>
/// <param name="ButtonCount">Buttons are numbered from 0 to this count minus one.</param>
/// <param name="AxisCount">Axes are numbered from 0 to this count minus one.</param>
/// <param name="ButtonNames">The buttons that have a name.</param>
/// <param name="AxisNames">The axes that have a name.</param>
public sealed record InputDevice(
    string Name,
    InputDeviceState State,
    ushort ButtonCount,
    ushort AxisCount,
    IReadOnlyList<InputCodeName> ButtonNames,
    IReadOnlyList<InputCodeName> AxisNames)
{
  /// <summary>Gets a value indicating whether the device is plugged in.</summary>
  public bool Connected => State.HasFlag(InputDeviceState.Connected);

  /// <summary>Gets a value indicating whether the device reports input.</summary>
  public bool Enabled => State.HasFlag(InputDeviceState.Enabled);

  /// <summary>Gets a value indicating whether the device actions can press it.</summary>
  public bool Injectable => State.HasFlag(InputDeviceState.Injectable);

  /// <summary>
  /// Finds a button code by name, ignoring case, or reads a plain number as a code.
  /// </summary>
  /// <param name="text">A button name such as <c>Kick</c>, or a code such as <c>36</c>.</param>
  /// <returns>
  /// The code, or <see langword="null"/> when nothing matches or it is out of range.
  /// </returns>
  public ushort? FindButton(string text) => Find(ButtonNames, ButtonCount, text);

  /// <summary>
  /// Finds an axis code by name, ignoring case, or reads a plain number as a code.
  /// </summary>
  /// <param name="text">An axis name such as <c>LeftX</c>, or a code such as <c>0</c>.</param>
  /// <returns>
  /// The code, or <see langword="null"/> when nothing matches or it is out of range.
  /// </returns>
  public ushort? FindAxis(string text) => Find(AxisNames, AxisCount, text);

  /// <summary>
  /// Reads one device.
  /// </summary>
  /// <param name="reader">The reader, positioned at the device's name.</param>
  /// <returns>The device that was read.</returns>
  /// <exception cref="ProtocolException">The message is too short.</exception>
  public static InputDevice Read(ref MessageReader reader)
  {
    var name = reader.ReadString();
    var flags = (InputDeviceState)reader.ReadU8();
    var buttons = reader.ReadU16();
    var axes = reader.ReadU16();
    var buttonNames = reader.ReadArray(InputCodeName.Read);
    var axisNames = reader.ReadArray(InputCodeName.Read);
    return new InputDevice(name, flags, buttons, axes, buttonNames, axisNames);
  }

  /// <summary>
  /// Writes this device.
  /// </summary>
  /// <param name="writer">The writer.</param>
  public void Write(MessageWriter writer)
  {
    ArgumentNullException.ThrowIfNull(writer);
    writer.WriteString(Name).WriteU8((byte)State).WriteU16(ButtonCount).WriteU16(AxisCount);
    writer.WriteArray(ButtonNames, static (w, n) => n.Write(w));
    writer.WriteArray(AxisNames, static (w, n) => n.Write(w));
  }

  private static ushort? Find(IReadOnlyList<InputCodeName> names, ushort count, string text)
  {
    foreach (var entry in names)
    {
      if (string.Equals(entry.Name, text, StringComparison.OrdinalIgnoreCase))
      {
        return entry.Code;
      }
    }

    return ushort.TryParse(text, out var code) && code < count ? code : null;
  }
}

/// <summary>
/// The name of one button or axis of an <see cref="InputDevice"/>.
/// </summary>
/// <param name="Code">The button or axis code.</param>
/// <param name="Name">Its readable name.</param>
public sealed record InputCodeName(ushort Code, string Name)
{
  /// <summary>
  /// Reads one entry.
  /// </summary>
  /// <param name="reader">The reader, positioned at the code.</param>
  /// <returns>The entry that was read.</returns>
  /// <exception cref="ProtocolException">The message is too short.</exception>
  public static InputCodeName Read(ref MessageReader reader)
  {
    var code = reader.ReadU16();
    return new InputCodeName(code, reader.ReadString());
  }

  /// <summary>
  /// Writes this entry.
  /// </summary>
  /// <param name="writer">The writer.</param>
  public void Write(MessageWriter writer)
  {
    ArgumentNullException.ThrowIfNull(writer);
    writer.WriteU16(Code).WriteString(Name);
  }
}

/// <summary>
/// The state bits of an <see cref="InputDevice"/>.
/// </summary>
[Flags]
public enum InputDeviceState : byte
{
  /// <summary>Nothing is set.</summary>
  None = 0,

  /// <summary>The device is plugged in.</summary>
  Connected = 1,

  /// <summary>The device reports input.</summary>
  Enabled = 2,

  /// <summary>The device actions can press its buttons and move its axes.</summary>
  Injectable = 4,
}

/// <summary>
/// The support bits of an <see cref="InputStatePayload"/>.
/// </summary>
[Flags]
public enum InputSupport : byte
{
  /// <summary>No input works.</summary>
  None = 0,

  /// <summary>Key actions work.</summary>
  Key = 1,

  /// <summary>Pointer and click-object actions work.</summary>
  Pointer = 2,

  /// <summary>Scroll actions work.</summary>
  Scroll = 4,

  /// <summary>Text actions work.</summary>
  Text = 8,

  /// <summary>Touch input is on.</summary>
  Touch = 16,

  /// <summary>Device button and axis actions work (since protocol 1.2).</summary>
  Devices = 32,
}

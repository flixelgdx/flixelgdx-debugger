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

using FlixelDebugger.Protocol.Actions;
using FlixelDebugger.Protocol.Messages;
using A = FlixelDebugger.Protocol.ProtocolConstants.Actions;

namespace FlixelDebugger.Protocol.Tests;

public class FixtureActionTests
{
  [Fact]
  public void ActionLogsClear() =>
      Fixture.Action<LogsClearAction>("action_logs_clear", 1, A.Logs.Clear);

  [Fact]
  public void ActionTexturesRequestThumbnail()
  {
    var action = Fixture.Action<TexturesRequestThumbnailAction>(
        "action_textures_request_thumbnail", 4, A.Textures.RequestThumbnail);
    Assert.Equal(7, action.Id);
  }

  [Fact]
  public void ActionControlsSetPaused()
  {
    var action = Fixture.Action<ControlsSetPausedAction>(
        "action_controls_set_paused", 5, A.Controls.SetPaused);
    Assert.True(action.Paused);
  }

  [Fact]
  public void ActionControlsStep() =>
      Fixture.Action<ControlsStepAction>("action_controls_step", 5, A.Controls.Step);

  [Fact]
  public void ActionControlsSetHitboxes()
  {
    var action = Fixture.Action<ControlsSetHitboxesAction>(
        "action_controls_set_hitboxes", 5, A.Controls.SetHitboxes);
    Assert.True(action.Hitboxes);
  }

  [Fact]
  public void ActionControlsSetFreeCam()
  {
    var action = Fixture.Action<ControlsSetFreeCamAction>(
        "action_controls_set_freecam", 5, A.Controls.SetFreeCam);
    Assert.False(action.FreeCam);
  }

  [Fact]
  public void ActionControlsSetRate()
  {
    var action = Fixture.Action<ControlsSetRateAction>(
        "action_controls_set_rate", 5, A.Controls.SetRate);
    Assert.Equal(30, action.Rate);
  }

  [Fact]
  public void ActionControlsSetLogLevel()
  {
    var action = Fixture.Action<ControlsSetLogLevelAction>(
        "action_controls_set_log_level", 5, A.Controls.SetLogLevel);
    Assert.Equal(LogLevel.Warn, action.Level);
  }

  [Fact]
  public void ActionConsoleRun()
  {
    var action = Fixture.Action<ConsoleRunAction>("action_console_run", 6, A.Console.Run);
    Assert.Equal("god on", action.Line);
  }

  [Fact]
  public void ActionSceneRequestTree() =>
      Fixture.Action<SceneRequestTreeAction>("action_scene_request_tree", 7, A.Scene.RequestTree);

  [Fact]
  public void ActionPropertiesSelect()
  {
    var action = Fixture.Action<PropertiesSelectAction>(
        "action_properties_select", 8, A.Properties.Select);
    Assert.Equal(2, action.Id);
  }

  [Fact]
  public void ActionPropertiesSelectPath()
  {
    var action = Fixture.Action<PropertiesSelectPathAction>(
        "action_properties_select_path", 8, A.Properties.SelectPath);
    Assert.Equal("play/player", action.Path);
  }

  [Fact]
  public void ActionPropertiesSelectParent() =>
      Fixture.Action<PropertiesSelectParentAction>(
          "action_properties_select_parent", 8, A.Properties.SelectParent);

  [Fact]
  public void ActionPropertiesClear() =>
      Fixture.Action<PropertiesClearAction>("action_properties_clear", 8, A.Properties.Clear);

  [Fact]
  public void ActionPropertiesGoTo() =>
      Fixture.Action<PropertiesGoToAction>("action_properties_go_to", 8, A.Properties.GoTo);

  [Fact]
  public void ActionPropertiesSetProperty()
  {
    var action = Fixture.Action<PropertiesSetPropertyAction>(
        "action_properties_set_property", 8, A.Properties.SetProperty);
    Assert.Equal(2, action.Id);
    Assert.Equal(0, action.SectionIndex);
    Assert.Equal(0, action.PropertyIndex);
    Assert.Equal(PropertyValue.FromFloat(12.5f), action.Value);
  }

  [Fact]
  public void ActionPropertiesRequestThumbnail()
  {
    var action = Fixture.Action<PropertiesRequestThumbnailAction>(
        "action_properties_request_thumbnail", 8, A.Properties.RequestThumbnail);
    Assert.Equal(2, action.Id);
  }

  [Fact]
  public void ActionSaveSet()
  {
    var action = Fixture.Action<SaveSetAction>("action_save_set", 9, A.Save.Set);
    Assert.Equal("player.level", action.Path);
    Assert.Equal("13", action.Text);
  }

  [Fact]
  public void ActionSaveResetKey()
  {
    var action = Fixture.Action<SaveResetKeyAction>("action_save_reset_key", 9, A.Save.ResetKey);
    Assert.Equal("player.level", action.Path);
  }

  [Fact]
  public void ActionSaveSaveNow() =>
      Fixture.Action<SaveSaveNowAction>("action_save_save_now", 9, A.Save.SaveNow);

  [Fact]
  public void ActionSaveResetAll() =>
      Fixture.Action<SaveResetAllAction>("action_save_reset_all", 9, A.Save.ResetAll);

  [Fact]
  public void ActionSaveSelect()
  {
    var action = Fixture.Action<SaveSelectAction>("action_save_select", 9, A.Save.Select);
    Assert.Equal(1, action.Index);
  }

  [Fact]
  public void SaveSelectEncodesToTheFixtureBytes()
  {
    var bytes = new FeedAction(9, new SaveSelectAction(1)).ToArray();
    Assert.Equal(new byte[] { 5, 9, 0, 5, 1, 0 }, bytes);
    Assert.Equal(Fixture.Load("action_save_select"), bytes);
  }

  [Fact]
  public void ActionViewportSetCamera()
  {
    var action = Fixture.Action<ViewportSetCameraAction>(
        "action_viewport_set_camera", 10, A.Viewport.SetCamera);
    Assert.Equal(1, action.Index);
  }

  [Fact]
  public void ActionViewportPick()
  {
    var action = Fixture.Action<ViewportPickAction>("action_viewport_pick", 10, A.Viewport.Pick);
    Assert.Equal(40.5f, action.ViewX);
    Assert.Equal(30f, action.ViewY);
  }

  [Fact]
  public void ActionViewportMove()
  {
    var action = Fixture.Action<ViewportMoveAction>("action_viewport_move", 10, A.Viewport.Move);
    Assert.Equal(2, action.Id);
    Assert.Equal(16f, action.Dx);
    Assert.Equal(-4.25f, action.Dy);
  }

  [Fact]
  public void ActionViewportPan()
  {
    var action = Fixture.Action<ViewportPanAction>("action_viewport_pan", 10, A.Viewport.Pan);
    Assert.Equal(-12f, action.Dx);
    Assert.Equal(8.5f, action.Dy);
  }

  [Fact]
  public void ActionViewportZoom()
  {
    var action = Fixture.Action<ViewportZoomAction>("action_viewport_zoom", 10, A.Viewport.Zoom);
    Assert.Equal(1.25f, action.Factor);
    Assert.Equal(160f, action.AnchorViewX);
    Assert.Equal(90f, action.AnchorViewY);
  }

  [Fact]
  public void ActionViewportResetCamera() =>
      Fixture.Action<ViewportResetCameraAction>(
          "action_viewport_reset_camera", 10, A.Viewport.ResetCamera);

  [Fact]
  public void ViewportActionsEncodeToTheFixtureBytes()
  {
    Assert.Equal(
        Fixture.Load("action_viewport_set_camera"),
        new FeedAction(10, new ViewportSetCameraAction(1)).ToArray());
    Assert.Equal(
        Fixture.Load("action_viewport_pick"),
        new FeedAction(10, new ViewportPickAction(40.5f, 30f)).ToArray());
    Assert.Equal(
        Fixture.Load("action_viewport_move"),
        new FeedAction(10, new ViewportMoveAction(2, 16f, -4.25f)).ToArray());
    Assert.Equal(
        Fixture.Load("action_viewport_pan"),
        new FeedAction(10, new ViewportPanAction(-12f, 8.5f)).ToArray());
    Assert.Equal(
        Fixture.Load("action_viewport_zoom"),
        new FeedAction(10, new ViewportZoomAction(1.25f, 160f, 90f)).ToArray());
    Assert.Equal(
        Fixture.Load("action_viewport_reset_camera"),
        new FeedAction(10, new ViewportResetCameraAction()).ToArray());
  }

  [Fact]
  public void ActionCaptureRequest()
  {
    var action = Fixture.Action<CaptureRequestAction>(
        "action_capture_request", 11, A.Capture.Request);
    Assert.Equal(7, action.RequestId);
    Assert.Equal(640, action.MaxSide);
  }

  [Fact]
  public void ActionInputKey()
  {
    var action = Fixture.Action<InputKeyAction>("action_input_key", 12, A.Input.Key);
    Assert.True(action.Down);
    Assert.Equal(62, action.Key);
  }

  [Fact]
  public void ActionInputPointer()
  {
    var action = Fixture.Action<InputPointerAction>(
        "action_input_pointer", 12, A.Input.Pointer);
    Assert.Equal(InputPointerAction.Down, action.Phase);
    Assert.Equal(0, action.Button);
    Assert.Equal(40.5f, action.ViewX);
    Assert.Equal(30.25f, action.ViewY);
  }

  [Fact]
  public void ActionInputScroll()
  {
    var action = Fixture.Action<InputScrollAction>("action_input_scroll", 12, A.Input.Scroll);
    Assert.Equal(-2.5f, action.Amount);
  }

  [Fact]
  public void ActionInputText()
  {
    var action = Fixture.Action<InputTextAction>("action_input_text", 12, A.Input.Text);
    Assert.Equal(Fixture.Unicode, action.Text);
  }

  [Fact]
  public void ActionInputDeviceButton()
  {
    var action = Fixture.Action<InputDeviceButtonAction>(
        "action_input_device_button", 12, A.Input.DeviceButton);
    Assert.Equal("midi", action.Device);
    Assert.Equal(36, action.Button);
    Assert.True(action.Down);
  }

  [Fact]
  public void ActionInputDeviceAxis()
  {
    var action = Fixture.Action<InputDeviceAxisAction>(
        "action_input_device_axis", 12, A.Input.DeviceAxis);
    Assert.Equal("midi", action.Device);
    Assert.Equal(1, action.Axis);
    Assert.Equal(0.75f, action.Value);
  }

  [Fact]
  public void ActionInputClickObject()
  {
    var action = Fixture.Action<InputClickObjectAction>(
        "action_input_click_object", 12, A.Input.ClickObject);
    Assert.Equal(12, action.Id);
    Assert.Equal(0, action.Button);
  }
}

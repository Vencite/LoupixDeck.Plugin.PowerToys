# PowerToys for LoupixDeck

Control Microsoft PowerToys from [LoupixDeck](https://github.com/RadiatorTwo/LoupixDeck) using the shortcuts configured in PowerToys. Version 1.0.0 provides 23 button actions and an opacity dial.

<p align="center">
  <img src="images/deck-overview.png" alt="PowerToys actions on a LoupixDeck device" width="900">
</p>

## Actions

The command picker groups 23 `PowerToys` actions into category folders under Plugins:

<p align="center">
  <img src="images/command-picker.png" alt="PowerToys actions in the LoupixDeck command picker" width="760">
</p>

- Advanced Paste
- Paste as Plain Text
- Paste as Markdown
- Paste as JSON
- Always On Top
- Increase Opacity
- Decrease Opacity
- FancyZones Editor
- Crop and Lock Thumbnail
- Crop and Lock Reparent
- Crop and Lock Screenshot
- Workspaces
- Gliding Cursor
- Mouse Highlighter
- Mouse Jump
- Mouse Pointer Crosshairs
- Cursor Wrap
- Color Picker
- Text Extractor
- Screen Ruler
- Peek
- PowerToys Run
- Shortcut Guide

## Requirements

- Windows with LoupixDeck and Microsoft PowerToys installed.
- LoupixDeck 1.72.0 or later.

## Installation

Download `powertoys-1.0.0-windows.zip` from the [GitHub Releases page](https://github.com/Vencite/LoupixDeck.Plugin.PowerToys/releases). In LoupixDeck, open the Plugins window and install the downloaded ZIP. Restart LoupixDeck if requested.

The release package is built by the official LoupixDeck Plugin SDK workflow. For a local build, follow [DEVELOPMENT.md](DEVELOPMENT.md).

## Use

Add a PowerToys action from the LoupixDeck command picker to a button. Button artwork uses LoupixDeck's standard layers, which you can edit in LoupixDeck. For existing buttons, reassign the action or change its symbol manually. The plugin reads its current shortcut from PowerToys settings each time the button is pressed and sends it through LoupixDeck. You do not need to copy shortcuts into the plugin. Changes made in PowerToys take effect without restarting LoupixDeck. A missing or invalid shortcut is reported in the plugin log.

Assign **Window opacity** to a dial. Turn to change opacity or press to toggle Always On Top. The dial uses the three shortcuts configured in PowerToys.

In plugin settings, **Check shortcuts** reports whether PowerToys is running and lists the shortcuts it can read. A configured shortcut may belong to a disabled module. Availability depends on your PowerToys version.

## Development

Build, validation and release instructions are in [DEVELOPMENT.md](DEVELOPMENT.md).

## License

Plugin code is available under the MIT License. See [LICENSE](LICENSE). MDI icon attribution is in [Assets/Mdi/NOTICE.md](Assets/Mdi/NOTICE.md).

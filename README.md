<p align="center">
  <img src="icon.png" alt="PowerToys logo" width="128">
</p>

<h1 align="center">PowerToys for LoupixDeck</h1>

<p align="center">
  <a href="https://github.com/Vencite/LoupixDeck.Plugin.PowerToys/releases"><img src="https://img.shields.io/github/v/release/Vencite/LoupixDeck.Plugin.PowerToys?style=flat-square&label=version&color=4fc3f7" alt="Latest version"></a>
  <a href="https://github.com/RadiatorTwo/LoupixDeck"><img src="https://img.shields.io/badge/LoupixDeck-1.72%2B-2a2a32?style=flat-square" alt="LoupixDeck 1.72 or later"></a>
  <img src="https://img.shields.io/badge/platform-Windows-2a2a32?style=flat-square" alt="Windows">
  <a href="https://github.com/Vencite/LoupixDeck.Plugin.PowerToys/actions/workflows/ci.yml"><img src="https://img.shields.io/github/actions/workflow/status/Vencite/LoupixDeck.Plugin.PowerToys/ci.yml?branch=main&style=flat-square&label=CI" alt="CI status"></a>
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-2a2a32?style=flat-square" alt="MIT license"></a>
</p>

Use Microsoft PowerToys from the keys and dials of your [LoupixDeck](https://github.com/RadiatorTwo/LoupixDeck).

Pick a color, grab text from the screen or keep a window on top with one press. There are 23 actions and a dial for window opacity.

![All 23 PowerToys actions on two pages of the deck](images/deck.webp)

You don't have to copy any shortcuts. The plugin reads them from PowerToys every time you press a key, so your own changes work right away.

## Install

You need Windows, [Microsoft PowerToys](https://github.com/microsoft/PowerToys) and LoupixDeck 1.72.0 or later.

1. In LoupixDeck, open the Plugins window and install **PowerToys** from the store. You can also download the ZIP from [Releases](https://github.com/Vencite/LoupixDeck.Plugin.PowerToys/releases) and install it there.
2. Turn the plugin on for your deck.
3. Drag actions from the **PowerToys** group to your keys.

## What you get

| Folder | Actions |
| --- | --- |
| **Clipboard** | Advanced Paste, Paste as Plain Text, Paste as Markdown, Paste as JSON |
| **Window & Layout** | Always On Top, Increase Opacity, Decrease Opacity, FancyZones Editor, Crop and Lock (Thumbnail, Reparent, Screenshot), Workspaces |
| **Mouse** | Mouse Highlighter, Mouse Jump, Mouse Pointer Crosshairs, Cursor Wrap, Gliding Cursor |
| **Tools** | Color Picker, Text Extractor, Screen Ruler, Peek |
| **Launch & Search** | PowerToys Run, Shortcut Guide |

**Window opacity** is for a dial. Turn it to change the opacity of a window that is always on top. Press it to turn Always On Top on or off.

Icons and labels are normal LoupixDeck layers, so you can change them.

## Something doesn't work?

Open the plugin settings and press **Check shortcuts**. It tells you if PowerToys is running and lists the shortcuts the plugin can read.

- **A key does nothing.** Check that the tool is turned on in PowerToys and has a shortcut.
- **A shortcut is missing on the list.** Your PowerToys version may not have this tool yet. The LoupixDeck log says which shortcut is missing.
- **An older key has the old icon.** Add the action again, or change the icon in the button editor.

## License

[MIT](LICENSE). To build the plugin yourself, see [DEVELOPMENT.md](DEVELOPMENT.md). The icons are from Material Design Icons, see [NOTICE](Assets/Mdi/NOTICE.md).

This is an unofficial, community-made plugin. It is not affiliated with or endorsed by Microsoft.

The animation is drawn from the plugin's own icons and labels. The keys have a dark gray background set in LoupixDeck.

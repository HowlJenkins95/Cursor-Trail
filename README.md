# Cursor Trail for Blish HUD

Never lose your cursor again. **Cursor Trail** is a [Blish HUD](https://blishhud.com) module that draws a configurable particle trail behind your mouse cursor and shows a visual alert when you shake the mouse, so you can always find it on screen.

## Features

- **7 trail designs:** Comet, Laser, Fairy dust, Stars, Bubbles, Fire and Double helix.
- **Colour:** automatic (depends on the design), Cyan, Blue, Green, Gold, Orange, Red, Pink, Purple, White or Rainbow.
- **Adjustable thickness, length and opacity.**
- **Cursor ornament:** None, Glow, Ring or Star.
- **Cursor finder:** shake the mouse to trigger a visual alert. Choose its design (Vortex, Burst, Arrows, Giant star or Orbit), size and duration, and test it from the settings window.
- **Visibility options:** show only in combat, show while turning the camera, hide while the map is open.
- **4 languages:** English, Spanish, German and French. Changing the language translates the whole settings window instantly.
- **Persistent settings:** every option is saved and restored in each session.

## Installation

### From Blish HUD

Open the module list in Blish HUD, find **Cursor Trail** and enable it.

### Manual installation

1. Close Blish HUD.
2. Download `CursorTrail.bhm` from the [Releases](../../releases) page.
3. Copy it to `Documents\Guild Wars 2\addons\blishhud\modules`.
4. Open Blish HUD and enable **Cursor Trail**.

## Usage

Click the Cursor Trail icon at the top left of the screen to open or close the settings window. The window stays open while you change options, so you can adjust everything and see the result right away.

## Building from source

Requirements: the [.NET SDK](https://dotnet.microsoft.com/download) (8 or later).

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

This generates `CursorTrail.bhm`, which contains only `manifest.json` and `CursorTrail.dll`.

## Author

Howl.5796

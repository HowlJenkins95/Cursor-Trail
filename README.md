# Cursor Trail for Blish HUD

1. Close Blish HUD.
2. Copy `CursorTrail.bhm` to `Documents\Guild Wars 2\addons\blishhud\modules`.
3. Open Blish HUD, enable "Cursor Trail" and set it up from its icon at the top left.

To build from source: install the .NET SDK (8 or later) and run `powershell -ExecutionPolicy Bypass -File .\build.ps1`

## 2.8.0
- The menu is now a standard Blish HUD window that stays open: changing the language retranslates every label and list instantly. Click the icon again (or the window's X) to hide it.
- All options (on/off, language, design, colour, thickness, length, opacity, ornament, alert settings, combat/camera/map toggles) are stored in Blish HUD's settings and restored on every session.

# Changelog

## Pre-release

- made `Source/ShowScenePopup.cs` the single authoritative runtime source file
- stopped Release builds from emitting a public `ChatterBox.pdb` into `GameData/ChatterBox/Plugins`
- hardened scene popup startup so bad portrait/config data falls back to a placeholder static window
- added a dedicated `ProbalismInWork` contract group for ChatterBox and Probalism testing
- added audio credits for ogg files included with ChatterBox
- added two separate modes of popup. Action and Dialogue
- text justification and color changing. global defaults configurable.
- audio file support with scene and line triggers.

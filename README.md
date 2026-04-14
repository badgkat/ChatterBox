# ChatterBox

`ChatterBox` is a `Contract Configurator` behaviour I made because I wanted contract dialogue to feel more like actual scenes than the provided dialogue boxes.

Use it like this:

```cfg
type = ChatterBox
```

## Why I Made It

I wanted:

- a place i could write a story built around kerbal contracts
- one character scenes that included a model/image
- two character scenes that read like a conversation
- had 80's console games in my mind, wanted to chase that 'click through message dialogue' storytelling vibe
- control over portraits, scale, aspect ratio (still a WIP), and audio cues

## What It Does

`ChatterBox` is a triggered contract behaviour for Contract Configurator.

It can fire on:

- `CONTRACT_ACCEPTED`
- `CONTRACT_SUCCESS`
- `CONTRACT_FAILED`
- `PARAMETER_COMPLETED`
- `PARAMETER_FAILED`

It can render:

- a solo layout if you only define a characterA image/model/kerbal
- a two-speaker layout if you define both `characterA...` and `characterB...`

It supports:

- animated instructor portraits
- Contract Configurator style kerbal portraits
- static portrait images loaded from `GameData`
- dialogue broken into `LINE` nodes
- a `presentation = Action` mode for live, non-pausing comms scenes
- control of justification for individual lines
- scene audio
- optional audio on individual lines, if you wanna try your hand at voice acting
- fadeout for scene audio when the popup closes (does so by default, configurable)
- dimming of the rest of the game's audio while the scene is open
- global, contract and individual line level control of text colors

Speaker setup is simpler than the full reference can make it look:

- `characterAName` / `characterBName` are the normal display-name fields
- then pick exactly one portrait source for each speaker:
  - `character?Model` : see [Stock Instructor Models And Animations](#stock-instructor-models-and-animations) for the supported model list
  - `character?Image`
  - `character?Kerbal = Valentina Kerman`

## Defaults

If `scale` is not defined:

- `scale = 0.50`

If `aspect` is not defined:

- solo scenes default to `4:3`
- two-speaker scenes default to `16:9`

## Example: Solo Scene

```cfg
BEHAVIOUR
{
    name = ChatterBox
    type = ChatterBox
    onState = CONTRACT_ACCEPTED
    title = VAB Update
    aspect = 4:3
    scale = 0.50
    sceneAudio = YourStoryMod/Audio/YourAudioSceneFile

    characterAName = Gus
    characterAModel = Strategy_MechanicGuy
    characterAAnimation = idle
    characterAColor = #FFC9DA55

    LINE
    {
        speaker = A
        text = Look, all the folks in HQ are behind you.
        audio = YourStoryMod/Audio/YourAudioFile
    }
    LINE
    {
        speaker = A
        text = Head over to the VAB and see what we have for you.
    }
}
```

## Example: Two Speakers

```cfg
BEHAVIOUR
{
    name = ChatterBox
    type = ChatterBox
    onState = CONTRACT_ACCEPTED
    title = Padside Argument
    aspect = 16:9
    scale = 0.50
    sceneAudio = YourStoryMod/Audio/YourAudioFile
    titleColor = #FFF0C050
    defaultTextColor = #FFE0E0E0

    characterAName = Valentina Kerman
    characterAImage = Probalism-CTT/Portraits/Valentina
    characterAColor = #FF9FD3FF

    characterBName = Jebediah Kerman
    characterBModel = Instructor_Gene
    characterBAnimation = true_smileA
    characterBColor = #FFFFD27A

    LINE
    {
        speaker = A
        text = Take this seriously for once.
        audio = YourStoryMod/Audio/val_take_this_seriously
    }
    LINE
    {
        speaker = B
        text = I am taking it seriously. I am also enjoying it.
        textColor = #FFFFE08A
        audio = YourStoryMod/Audio/jeb_enjoying_it
    }
}
```

## Stock Instructor Models And Animations

Use these values with `characterAModel` or `characterBModel` when you want a stock animated KSP instructor-style portrait.

Supported stock model names:

- `Instructor_Gene`
- `Instructor_Wernher`
- `Strategy_Mortimer`
- `Strategy_PRGuy` for Walt
- `Strategy_ScienceGuy` for Linus
- `Strategy_MechanicGuy` for Gus

Supported animation names for instructor portraits:
Preview video of all stock instructor portrait animations: https://youtu.be/Rapt42xb8oY

- `idle`
- `idle_lookAround`
- `idle_sigh`
- `idle_wonder`
- `true_thumbUp`
- `true_thumbsUp`
- `true_nodA`
- `true_nodB`
- `true_smileA`
- `true_smileB`
- `false_disappointed`
- `false_disagreeA`
- `false_disagreeB`
- `false_disagreeC`
- `false_sadA`

Example:

```cfg
characterAName = Gus
characterAModel = Strategy_MechanicGuy
characterAAnimation = true_nodA
```

## Example: Live Action Comms

```cfg
BEHAVIOUR
{
    name = ChatterBox
    type = ChatterBox
    onState = PARAMETER_COMPLETED
    parameter = FinalApproach
    title = Flight Deck
    presentation = Action
    anchor = TopRight
    pauseGame = false
    scale = 0.42
    aspect = 4:3
    dimGameAudio = false

    characterAKerbal = Crew0
    characterAColor = #FF9FD3FF

    characterBKerbal = Crew1
    characterBColor = #FFFFD27A

    LINE
    {
        speaker = A
        text = Closing to capture range now.
    }
    LINE
    {
        speaker = B
        text = Copy, <characterA>. Hold steady and keep the nose aligned.
    }
}
```

Notes:

- `Action` shows one active speaker in a picture-in-picture feed, swapping between A/B as each `LINE` advances.
- The current line is rendered as subtitle-style text over the feed instead of in the scrolling transcript column.
- `LINE` text can insert resolved speaker names with `<characterA>`, `<characterB>`, `<speakerA>`, and `<speakerB>`.
- `anchor = TopRight` and `anchor = TopLeft` are meant for the non-pausing corner-feed layout.
- Default behavior for Dialogue is `pauseGame = true`. Default behavior for `Action` is `pauseGame = false`.
- If you omit `anchor`, `Action` defaults to `TopRight`.
- Action handoff audio is global, not per-scene. By default ChatterBox uses `ChatterBox/Audio/static`.
- If an `image` or instructor `model` cannot resolve, ChatterBox keeps the same feed frame and shows a blinking no-signal overlay instead of failing the popup.

## Example: Prelaunch Mission Control

An example of using Contract Configurator parameters to wait until the player has switched to the vessel and it is sitting in `PRELAUNCH`, add a short hidden `Duration` to make the ChatterBox appearance less abrupt.

```cfg
PARAMETER
{
    name = PadReady
    type = VesselParameterGroup
    title = Switch to the launch vessel
    define = CBX_TestVessel

    PARAMETER
    {
        name = OnPad
        type = ReachState
        situation = PRELAUNCH
    }
}

PARAMETER
{
    name = PadReadyDelay
    type = Duration
    duration = 2s
    hidden = true
    startCriteria = PARAMETER_COMPLETION
    parameter = PadReady
}

BEHAVIOUR
{
    name = ChatterBox
    type = ChatterBox
    onState = PARAMETER_COMPLETED
    parameter = PadReadyDelay
    title = Prelaunch Briefing
    presentation = Dialogue
    pauseGame = true

    characterAName = Gene
    characterAModel = Instructor_Gene

    LINE
    {
        speaker = A
        text = This scene fires a couple seconds after the vessel becomes active and enters PRELAUNCH.
    }
}
```

## Example: Kerbal Portraits

```cfg
BEHAVIOUR
{
    name = ChatterBox
    type = ChatterBox
    onState = CONTRACT_ACCEPTED
    title = Crew Debrief
    sceneAudio = Probalism-CTT/Audio/BlueBlood

    characterAKerbal = Jebediah Kerman
    characterAColor = #FFFFD27A

    characterBKerbal = Crew0
    characterBGender = Female
    characterBExcludeName = Jebediah Kerman
    characterBColor = #FF9FD3FF

    LINE
    {
        speaker = A
        text = We made it back with all the bolts still attached.
    }
    LINE
    {
        speaker = B
        text = Most of the bolts, anyway.
    }
}
```

Notes:

- `character?Kerbal = Some Kerbal Name` is the normal way to target a specific kerbal.
- `character?Kerbal = Crew0` through `Crew12` selects a crew member from the active vessel by slot.
- `character?ExcludeName` can be repeated to skip specific crew names when using `Crew0`-style selection.
- If `character?Name` is omitted, ChatterBox shows the resolved kerbal's name automatically.
- Kerbal portraits follow stock/Contract Configurator style fallbacks: live avatar when available, IVA when assigned, and stock EVA/astronaut-complex portraits otherwise.
## Reference

- [ChatterBox Behavior](ChatterBox-Behavior.md)
- In-work test contracts: `GameData/ChatterBox-InWork/Contracts/ChatterBoxInWorkContracts.cfg`

## Dependencies

- Kerbal Space Program `1.12.x`
- Contract Configurator `2.12.0` or newer

## Compatibility

- tested target: KSP `1.12.x`
- assembly dependency: `ContractConfigurator >= 2.12.0`
- public release payload: `GameData/ChatterBox`
- optional author/dev test payload: `GameData/ChatterBox-InWork`

## Install

Public release install:

- install `GameData/ChatterBox` in your KSP folder

Expected layout:

```text
GameData/
  ChatterBox/
    ChatterBox.version
    ChatterBoxSettings.cfg
    Plugins/
      ChatterBox.dll
    Audio/
    ...
```

## Uninstall

- remove `GameData/ChatterBox`
- active contracts created by other contract packs will lose this behaviour after uninstall, so do not remove ChatterBox mid-campaign unless you accept that those scenes will no longer run

## Filenames, Paths, and Formats

Audio and image paths are `GameData` relative.

Folder names are not special. You can keep separate folders like `Audio/` and `Portraits/`, or put both under something like `Media/`, as long as the referenced path is correct.

All of these work:

```cfg
sceneAudio = ChatterBox/Audio/shoreline_loop
sceneAudio = ChatterBox/Audio/shoreline_loop.ogg
sceneAudio = GameData/ChatterBox/Audio/shoreline_loop.wav
characterAImage = Probalism-CTT/Portraits/Valentina
characterAImage = Probalism-CTT/Portraits/Valentina.png
```

Supported image file types for `characterAImage` and `characterBImage`:

- `.png`
- `.dds`
- `.jpg`
- `.jpeg`
- `.tga`

### Image notes

- Static portrait images are rendered in a square portrait slot.
- A `1:1` image ratio is recommended, non-square images are center-cropped to fill the square portrait area.
- Missing portrait assets now degrade to a placeholder portrait with a warning instead of throwing.
- The error/fallback feed label text and color are controlled globally by `noSignalText` and `noSignalTextColor`.

### Audio Notes

- ChatterBox normalizes `.ogg` and `.wav` extensions before lookup.
- Put audio anywhere under `GameData/YourModFolder`; the examples use `Audio/`, but a shared `Media/` folder works too.
- If `sceneAudio` is defined, ChatterBox automatically fades stock game audio down while the popup is open and fades it back up on close.
- Missing audio paths log a warning and skip that clip instead of hard-failing the whole popup.

Use:

- `sceneLevel` to adjust volume for background audio playback
- `lineLevel` to adjust volume for a line audio playback

Both use a `-10` (quieter) to `10` (louder) scale: 0 is default

### Text Notes

- If a behavior omits `defaultTextColor`, it falls back to the global `defaultTextColor` from `ChatterBoxSettings.cfg`. A `LINE` node with `textColor` overrides both.

## Global settings 'ChatterBoxSettings.cfg':

`ChatterBoxSettings.cfg` controls the global settings. You won't likely need or care to edit it, but its there.

```cfg
CHATTERBOX_SETTINGS
{
    defaultTextColor = #FFE0E0E0
    gameAudioLevel = -5
    initialLineAudioDelay = 0.8
    actionTransitionAudio = ChatterBox/Audio/static
    actionTransitionLevel = 0
    playActionTransitionOnOpen = true
    playActionTransitionOnSwap = true
    noSignalText = SIGNAL LOST
    noSignalTextColor = #FFFF6E57
    sceneAudioFadeDuration = 1.4
    gameAudioFadeDuration = 0.3
}
```

## Known Issues

- Action-mode placement uses a fixed corner margin and may need adjustment in some toolbar configurations. Window is moveable, but location will not persist for future ChatterBox pop ups.
- Animations only work for Wernher and Gene's models. In my testing, this issue carries over to ContractConfigurator's dialog box behavior as well.

## Audio Credits

There are a few audio loops along with the static file used for action cam transitions. Add more for your story in your mod's folder.

- `GameData/ChatterBox/Audio/static.ogg`
  Sound Effect by <a href="https://pixabay.com/users/freesound_community-46691455/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=6382">freesound_community</a> from <a href="https://pixabay.com/sound-effects//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=6382">Pixabay</a>
- `GameData/ChatterBox/Audio/space-chords-loop.ogg`
  Sound Effect by <a href="https://pixabay.com/users/idoberg-34953295/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=310493">ido berg</a> from <a href="https://pixabay.com//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=310493">Pixabay</a>
- `GameData/ChatterBox/Audio/emotional-guitar-loop-02.ogg`
  Sound Effect by <a href="https://pixabay.com/users/idoberg-34953295/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=301396">ido berg</a> from <a href="https://pixabay.com//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=301396">Pixabay</a>
- `GameData/ChatterBox/Audio/christmas-melody-loop-v1.ogg`
  Sound Effect by <a href="https://pixabay.com/users/idoberg-34953295/?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=266605">ido berg</a> from <a href="https://pixabay.com//?utm_source=link-attribution&utm_medium=referral&utm_campaign=music&utm_content=266605">Pixabay</a>

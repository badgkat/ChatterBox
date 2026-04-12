# ChatterBox Behavior

Behaviour for displaying a dialogue scene popup.  Supports one-speaker and two-speaker layouts, a corner `Action` comms mode, animated instructor portraits, Contract Configurator style kerbal portraits, static images, and optional scene and line audio.

```cfg
BEHAVIOUR
{
    name = ChatterBox
    type = ChatterBox

    // The condition under which the popup should be displayed.
    //
    // Type:      DialogBox.TriggerCondition
    // Required:  Yes
    // Values:
    //     CONTRACT_ACCEPTED
    //     CONTRACT_SUCCESS
    //     CONTRACT_FAILED
    //     PARAMETER_COMPLETED
    //     PARAMETER_FAILED
    //
    onState = CONTRACT_ACCEPTED

    // Required when using PARAMETER_COMPLETED or PARAMETER_FAILED.  May be
    // supplied multiple times.
    //
    // Type:      string
    // Required:  See above
    //
    parameter = SomeParameter

    // Optional title shown at the top of the popup.
    //
    // Type:      string
    // Required:  No
    //
    title = Dialogue Test

    // Scales the popup based on the available screen height.
    //
    // Type:      float
    // Required:  No (defaulted)
    // Default:   0.50
    //
    scale = 0.50

    // Aspect ratio for the popup.  Accepts values like 4:3, 16:9, 21:9, 1:1,
    // or a numeric ratio.
    //
    // Type:      string
    // Required:  No (defaulted)
    // Default:   4:3 (solo scenes)
    //            16:9 (dual-speaker scenes)
    //
    aspect = 4:3

    // Determines how the popup behaves if the requested aspect ratio would
    // exceed the available screen width.
    //
    // Type:      ClampToMode
    // Required:  No (defaulted)
    // Default:   Aspect
    // Values:
    //     Aspect
    //     Height
    //
    // Note: This setting is not currently working as intended.
    // It remains documented for forward compatibility, but should not be expected to work consistently.
    clampTo = Aspect

    // Horizontal offset from the centered position.
    //
    // Type:      float
    // Required:  No (defaulted)
    // Default:   0.0
    //
    offsetHorizontal = 0

    // Vertical offset from the centered position.
    //
    // Type:      float
    // Required:  No (defaulted)
    // Default:   0.0
    //
    offsetVertical = 0

    // Whether the inactive speaker portrait should be dimmed in dual-speaker
    // scenes.
    //
    // Type:      bool
    // Required:  No (defaulted)
    // Default:   true
    //
    dimInactiveSpeaker = true

    // Presentation mode for the popup. `Dialogue` uses the existing centered
    // transcript layout. `Action` swaps to a single speaker picture-in-picture style feed with
    // subtitle text over the image and is intended for flight scene use.
    //
    //
    // Type:      ScenePresentationMode
    // Required:  No (defaulted)
    // Default:   Dialogue
    // Values:
    //     Dialogue
    //     Action
    //
    presentation = Dialogue

    // Anchor point for the popup window on the screen. `TopLeft` and
    // `TopRight` are most useful with `presentation = Action`.
    //
    // Type:      SceneAnchor
    // Required:  No (defaulted)
    // Default:   Center
    //            TopRight (when presentation = Action)
    // Values:
    //     Center
    //     TopLeft
    //     TopRight
    //
    anchor = TopRight

    // Whether the game should be paused while the popup is displayed in flight.
    // Standard dialogue defaults to true. In `Action` mode this defaults to
    // false.
    //
    // Type:      bool
    // Required:  No (defaulted)
    // Default:   true
    //            false (when presentation = Action)
    //
    pauseGame = true

    // Whether the behaviour should only trigger once.
    //
    // Type:      bool
    // Required:  No (defaulted)
    // Default:   true
    //
    triggerOnce = true

    // Text for the advance button.
    //
    // Type:      string
    // Required:  No (defaulted)
    // Default:   Next
    //
    nextButtonText = Next

    // Text for the dismiss button.
    //
    // Type:      string
    // Required:  No (defaulted)
    // Default:   Close
    //
    closeButtonText = Close

    // Color of the title text.
    //
    // Type:      Color
    // Required:  No (defaulted)
    // Default:   #FFFFFFFF
    //
    titleColor = #FFF0C050

    // Default color for dialogue lines. If omitted, ChatterBox falls back to
    // the global defaultTextColor value from ChatterBoxSettings.cfg.
    //
    // Type:      Color
    // Required:  No (defaulted)
    // Default:   #FFE6E6E6
    //
    defaultTextColor = #FFE0E0E0

    // Optional looping scene audio.  Path is relative to the GameData/
    // directory.  Supported clip extensions are .ogg and .wav, and the file
    // extension is optional in the config path.
    //
    // Type:      string
    // Required:  No
    //
    sceneAudio = ChatterBox/Audio/shoreline_loop

    // Optional level trim applied to the scene audio.
    //
    // Type:      float
    // Required:  No (defaulted)
    // Default:   0.0
    // Range:     -10.0 to 10.0
    //
    sceneLevel = -3

    // Optional level trim applied to line audio clips.
    //
    // Type:      float
    // Required:  No (defaulted)
    // Default:   0.0
    // Range:     -10.0 to 10.0
    //
    lineLevel = 0

    // Whether game audio should be dimmed while the popup is displayed.  If
    // sceneAudio is defined, ChatterBox will dim game audio automatically using
    // the global gameAudioLevel setting from ChatterBoxSettings.cfg. Scene
    // audio fade-out on close and the game-audio fade timing are also
    // controlled globally there. Action appearance/swap effects are also
    // configured globally there. This flag can still be used to force dimming
    // for silent scenes.
    //
    // Type:      bool
    // Required:  No (defaulted)
    // Default:   true
    //
    dimGameAudio = true

    // Character A is the left-side speaker.  A single-speaker scene requires
    // Character A only.  Character B is optional - when supplied, a two-speaker
    // layout is used.

    // Display name for the speaker. If omitted, ChatterBox falls back to the resolved
    // kerbal name or the localized instructor name.
    //
    // Type:      string
    // Required:  No (defaulted)
    //
    characterAName = Gus

    // Instructor prefab used for an animated portrait.  Exactly one portrait
    // source must be supplied: characterAModel, characterAImage, or
    // characterAKerbal = <selector>. If the prefab cannot be found, ChatterBox
    // falls back to the no-signal placeholder feed using the global
    // noSignalText and noSignalTextColor settings.
    //
    // Type:      string
    // Required:  Yes (unless characterAImage or characterAKerbal is supplied)
    //
    characterAModel = Strategy_MechanicGuy

    // Static image used for the portrait.  Path is relative to the GameData/
    // directory.  File extensions are optional. Supported image types are
    // .png, .dds, .jpg, .jpeg, and .tga. Exactly one portrait source must be
    // supplied: characterAImage, characterAModel, or characterAKerbal = <selector>.
    // Static images are drawn into a square portrait slot, so a 1:1 image
    // ratio is recommended. Non-square images are center-cropped to fill the
    // square. If the image cannot be found, ChatterBox falls back to the
    // no-signal placeholder feed using the global noSignalText and
    // noSignalTextColor settings.
    //
    // Type:      string
    // Required:  Yes (unless characterAModel or characterAKerbal is supplied)
    //
    characterAImage = Probalism-CTT/Portraits/Gus

    // Uses the stock kerbal portrait mode for this speaker.  Supply either a
    // kerbal name such as "Valentina Kerman" or a crew slot selector such as
    // "Crew0". ChatterBox resolves a live avatar when possible and otherwise
    // falls back to stock astronaut complex style portraits.
    //
    // Type:      string
    // Required:  No
    //
    characterAKerbal = Jebediah Kerman
    characterBKerbal = Crew1

    // Optional gender fallback used when a specific kerbal is not resolved.
    //
    // Type:      ProtoCrewMember.Gender
    // Required:  No (defaulted)
    // Default:   Male
    // Values:
    //     Male
    //     Female
    //
    characterAGender = Female

    // Optional advanced crew slot field for kerbal portrait mode. This is most
    // useful when a Contract Configurator expression or variable resolves to an
    // integer slot index. For fixed authored slots, prefer
    // characterAKerbal = Crew0 style selectors instead.
    //
    // Type:      int
    // Required:  No (defaulted)
    // Default:   0
    //
    characterACrewIndex = 0

    // Optional repeated crew names to skip when resolving Crew0-style kerbal
    // selection from the active vessel.
    //
    // Type:      string
    // Required:  No
    //
    characterAExcludeName = Jebediah Kerman

    // Animation used for the instructor portrait.
    //
    // Type:      string
    // Required:  No
    // Values:
    //     idle
    //     idle_lookAround
    //     idle_sigh
    //     idle_wonder
    //     true_thumbUp
    //     true_thumbsUp
    //     true_nodA
    //     true_nodB
    //     true_smileA
    //     true_smileB
    //     false_disappointed
    //     false_disagreeA
    //     false_disagreeB
    //     false_disagreeC
    //     false_sadA
    //
    characterAAnimation = idle

    // Color of the speaker name text.
    //
    // Type:      Color
    // Required:  No (defaulted)
    // Default:   #FFFFFFFF
    //
    characterAColor = #FFC9DA55

    // Display name for the optional right-side speaker.  This is the normal
    // name field you will usually want to use. If omitted, ChatterBox falls
    // back to the resolved kerbal name or the localized instructor name.
    //
    // Type:      string
    // Required:  No (defaulted)
    //
    characterBName = Jebediah Kerman

    // Instructor prefab used for an animated portrait.  Exactly one portrait
    // source may be supplied: characterBModel, characterBImage, or
    // characterBKerbal = <selector>.
    //
    // Type:      string
    // Required:  No
    //
    characterBModel = Instructor_Gene

    // Static image used for the portrait.  Path is relative to the GameData/
    // directory.  File extensions are optional. Supported image types are
    // .png, .dds, .jpg, .jpeg, and .tga. Exactly one portrait source may be
    // supplied: characterBImage, characterBModel, or characterBKerbal = <selector>.
    // Static images are drawn into a square portrait slot, so a 1:1 image
    // ratio is recommended. Non-square images are center-cropped to fill the
    // square.
    //
    // Type:      string
    // Required:  No
    //
    characterBImage = Probalism-CTT/Portraits/Jeb

    // Uses the stock kerbal portrait mode for this speaker.  Supply either a
    // kerbal name such as "Valentina Kerman" or a crew slot selector such as
    // "Crew0".
    //
    // Type:      string
    // Required:  No
    //
    characterBKerbal = Valentina Kerman

    // Optional gender fallback used when a specific kerbal is not resolved.
    //
    // Type:      ProtoCrewMember.Gender
    // Required:  No (defaulted)
    // Default:   Male
    // Values: Male
    //         Female
    //
    characterBGender = Female

    // Optional advanced crew slot field for kerbal portrait mode. This is most
    // useful when a Contract Configurator expression or variable resolves to an
    // integer slot index. For fixed authored slots, prefer
    // characterBKerbal = Crew0 style selectors instead.
    //
    // Type:      int
    // Required:  No (defaulted)
    // Default:   0
    //
    characterBCrewIndex = 0

    // Optional repeated crew names to skip when resolving Crew0-style kerbal
    // selection from the active vessel.
    //
    // Type:      string
    // Required:  No
    //
    characterBExcludeName = Jebediah Kerman

    // Animation used for the optional right-side instructor portrait.
    //
    // Type:      string
    // Required:  No
    //
    characterBAnimation = true_smileA

    // Color of the optional right-side speaker name text.
    //
    // Type:      Color
    // Required:  No (defaulted)
    // Default:   #FFFFFFFF
    //
    characterBColor = #FFFFD27A

    // The LINE node indicates a line of dialogue.  The LINE node may be
    // specified multiple times.
    LINE
    {
        // Which speaker owns the line.
        //
        // Type:      SceneSpeaker
        // Required:  Yes
        // Values:
        //     A
        //     B
        //
        speaker = A

        // Dialogue text.  Supports \n for line breaks.  You can also insert the
        // resolved display name of a speaker with <characterA>, <characterB>,
        // <speakerA>, or <speakerB>.
        //
        // Type:      string
        // Required:  Yes
        //
        text = Easy does it, <characterB>.

        // Optional color override for this line.
        //
        // Type:      Color
        // Required:  No
        //
        textColor = #FFFFE08A

        // Optional text alignment override.  When omitted, ChatterBox aligns
        // speaker A to the left and speaker B to the right. In `Action`
        // presentation only the active line is shown, over the speaker feed.
        //
        // Type:      LineJustify
        // Required:  No
        // Values:
        //     Auto
        //     Left
        //     Center
        //     Right
        //
        justify = Center

        // Optional audio clip for this line.  Path is relative to the
        // GameData/ directory.  Supported clip extensions are .ogg and .wav,
        // and the file extension is optional in the config path.
        //
        // Type:      string
        // Required:  No
        //
        audio = ChatterBox/Audio/gus_line_4
    }
}
```

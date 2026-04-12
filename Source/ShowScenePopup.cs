using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ContractConfigurator;
using ContractConfigurator.Behaviour;
using UnityEngine;

namespace ChatterBox
{
    internal static class ChatterBoxSettings
    {
        private const float DefaultGameAudioLevel = -5.0f;
        private const float DefaultActionTransitionLevel = 0.0f;
        private const float DefaultInitialLineAudioDelay = 0.80f;
        private const float DefaultSceneAudioFadeDuration = 1.40f;
        private const float DefaultGameAudioFadeDuration = 0.30f;
        private const string DefaultNoSignalText = "SIGNAL LOST";
        private const bool DefaultPlayActionTransitionOnOpen = true;
        private const bool DefaultPlayActionTransitionOnSwap = true;
        private const string DefaultActionTransitionAudio = "ChatterBox/Audio/static";
        private static readonly Color DefaultDialogueTextColor = new Color(0.90f, 0.90f, 0.90f, 1.0f);
        private static readonly Color DefaultNoSignalTextColor = new Color(1.0f, 0.43f, 0.34f, 1.0f);
        private static bool loaded;
        private static float gameAudioLevel = DefaultGameAudioLevel;
        private static float actionTransitionLevel = DefaultActionTransitionLevel;
        private static float initialLineAudioDelay = DefaultInitialLineAudioDelay;
        private static float sceneAudioFadeDuration = DefaultSceneAudioFadeDuration;
        private static float gameAudioFadeDuration = DefaultGameAudioFadeDuration;
        private static Color defaultTextColor = DefaultDialogueTextColor;
        private static Color noSignalTextColor = DefaultNoSignalTextColor;
        private static string noSignalText = DefaultNoSignalText;
        private static bool playActionTransitionOnOpen = DefaultPlayActionTransitionOnOpen;
        private static bool playActionTransitionOnSwap = DefaultPlayActionTransitionOnSwap;
        private static string actionTransitionAudio = DefaultActionTransitionAudio;

        public static float GameAudioLevel
        {
            get
            {
                EnsureLoaded();
                return gameAudioLevel;
            }
        }

        public static float InitialLineAudioDelay
        {
            get
            {
                EnsureLoaded();
                return initialLineAudioDelay;
            }
        }

        public static float SceneAudioFadeDuration
        {
            get
            {
                EnsureLoaded();
                return sceneAudioFadeDuration;
            }
        }

        public static float GameAudioFadeDuration
        {
            get
            {
                EnsureLoaded();
                return gameAudioFadeDuration;
            }
        }

        public static float ActionTransitionLevel
        {
            get
            {
                EnsureLoaded();
                return actionTransitionLevel;
            }
        }

        public static bool PlayActionTransitionOnOpen
        {
            get
            {
                EnsureLoaded();
                return playActionTransitionOnOpen;
            }
        }

        public static bool PlayActionTransitionOnSwap
        {
            get
            {
                EnsureLoaded();
                return playActionTransitionOnSwap;
            }
        }

        public static string ActionTransitionAudio
        {
            get
            {
                EnsureLoaded();
                return actionTransitionAudio;
            }
        }

        public static Color DefaultTextColor
        {
            get
            {
                EnsureLoaded();
                return defaultTextColor;
            }
        }

        public static string NoSignalText
        {
            get
            {
                EnsureLoaded();
                return noSignalText;
            }
        }

        public static Color NoSignalTextColor
        {
            get
            {
                EnsureLoaded();
                return noSignalTextColor;
            }
        }

        private static void EnsureLoaded()
        {
            if (loaded)
            {
                return;
            }

            GameDatabase database = GameDatabase.Instance;
            if (database == null)
            {
                return;
            }

            foreach (ConfigNode node in database.GetConfigNodes("CHATTERBOX_SETTINGS"))
            {
                gameAudioLevel = ParseFloat(node, "gameAudioLevel", gameAudioLevel, -10.0f, 10.0f);
                actionTransitionLevel = ParseFloat(node, "actionTransitionLevel", actionTransitionLevel, -10.0f, 10.0f);
                initialLineAudioDelay = ParseFloat(node, "initialLineAudioDelay", initialLineAudioDelay, 0.0f, 10.0f);
                sceneAudioFadeDuration = ParseFloat(node, "sceneAudioFadeDuration", sceneAudioFadeDuration, 0.0f, 10.0f);
                gameAudioFadeDuration = ParseFloat(node, "gameAudioFadeDuration", gameAudioFadeDuration, 0.0f, 10.0f);
                playActionTransitionOnOpen = ParseBool(node, "playActionTransitionOnOpen", playActionTransitionOnOpen);
                playActionTransitionOnSwap = ParseBool(node, "playActionTransitionOnSwap", playActionTransitionOnSwap);
                actionTransitionAudio = ParseString(node, "actionTransitionAudio", actionTransitionAudio);
                defaultTextColor = ParseColor(node, "defaultTextColor", defaultTextColor);
                noSignalText = ParseString(node, "noSignalText", noSignalText);
                noSignalTextColor = ParseColor(node, "noSignalTextColor", noSignalTextColor);
            }

            loaded = true;
        }

        private static float ParseFloat(ConfigNode node, string key, float fallback, float min, float max)
        {
            string raw = node.GetValue(key);
            if (string.IsNullOrEmpty(raw))
            {
                return fallback;
            }

            float parsed;
            if (!float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out parsed))
            {
                Debug.LogWarning(string.Format("[ChatterBox] Invalid {0} value '{1}' in CHATTERBOX_SETTINGS. Using {2}.", key, raw, fallback.ToString(CultureInfo.InvariantCulture)));
                return fallback;
            }

            return Mathf.Clamp(parsed, min, max);
        }

        private static Color ParseColor(ConfigNode node, string key, Color fallback)
        {
            string raw = node.GetValue(key);
            if (string.IsNullOrEmpty(raw))
            {
                return fallback;
            }

            try
            {
                return ConfigNode.ParseColor(raw);
            }
            catch
            {
                Debug.LogWarning(string.Format("[ChatterBox] Invalid {0} value '{1}' in CHATTERBOX_SETTINGS. Using fallback color.", key, raw));
                return fallback;
            }
        }

        private static bool ParseBool(ConfigNode node, string key, bool fallback)
        {
            string raw = node.GetValue(key);
            if (string.IsNullOrEmpty(raw))
            {
                return fallback;
            }

            bool parsed;
            if (!bool.TryParse(raw, out parsed))
            {
                Debug.LogWarning(string.Format("[ChatterBox] Invalid {0} value '{1}' in CHATTERBOX_SETTINGS. Using {2}.", key, raw, fallback));
                return fallback;
            }

            return parsed;
        }

        private static string ParseString(ConfigNode node, string key, string fallback)
        {
            string raw = node.GetValue(key);
            return string.IsNullOrEmpty(raw) ? fallback : raw.Trim();
        }
    }

    public class ChatterBoxFactory : BehaviourFactory
    {
        private TriggeredBehaviour.State onState = TriggeredBehaviour.State.CONTRACT_ACCEPTED;
        private readonly List<string> parameter = new List<string>();
        private string title;
        private float scale = 0.50f;
        private string aspect;
        private ClampToMode clampTo = ClampToMode.Aspect;
        private string sceneAudio;
        private float sceneAudioLevel;
        private float lineAudioLevel;
        private bool dimGameAudio = true;
        private float offsetHorizontal;
        private float offsetVertical;
        private bool dimInactiveSpeaker = true;
        private ScenePresentationMode presentation = ScenePresentationMode.Dialogue;
        private SceneAnchor anchor = SceneAnchor.Center;
        private bool pauseGame = true;
        private bool triggerOnce = true;
        private string nextButtonText = "Next";
        private string closeButtonText = "Close";
        private Color titleColor = Color.white;
        private Color defaultTextColor = ChatterBoxSettings.DefaultTextColor;
        private CharacterConfig characterA;
        private CharacterConfig characterB;
        private readonly List<LineConfig> lines = new List<LineConfig>();

        public override bool Load(ConfigNode configNode)
        {
            bool valid = base.Load(configNode);

            if (configNode.HasValue("onState"))
            {
                try
                {
                    Enum.Parse(typeof(TriggeredBehaviour.LegacyState), configNode.GetValue("onState"));
                    valid &= ConfigNodeUtil.ParseValue<TriggeredBehaviour.LegacyState>(
                        configNode,
                        "onState",
                        x =>
                        {
                            switch (x)
                            {
                                case TriggeredBehaviour.LegacyState.ContractAccepted:
                                    onState = TriggeredBehaviour.State.CONTRACT_ACCEPTED;
                                    break;
                                case TriggeredBehaviour.LegacyState.ContractCompletedFailure:
                                    onState = TriggeredBehaviour.State.CONTRACT_FAILED;
                                    break;
                                case TriggeredBehaviour.LegacyState.ContractCompletedSuccess:
                                    onState = TriggeredBehaviour.State.CONTRACT_SUCCESS;
                                    break;
                                case TriggeredBehaviour.LegacyState.ParameterCompleted:
                                    onState = TriggeredBehaviour.State.PARAMETER_COMPLETED;
                                    break;
                            }
                        },
                        this);
                }
                catch
                {
                    valid &= ConfigNodeUtil.ParseValue<TriggeredBehaviour.State>(
                        configNode,
                        "onState",
                        x => onState = x,
                        this,
                        TriggeredBehaviour.State.CONTRACT_ACCEPTED);
                }
            }
            else
            {
                valid &= ConfigNodeUtil.ParseValue<TriggeredBehaviour.State>(
                    configNode,
                    "onState",
                    x => onState = x,
                    this,
                    TriggeredBehaviour.State.CONTRACT_ACCEPTED);
            }

            if (onState == TriggeredBehaviour.State.PARAMETER_COMPLETED || onState == TriggeredBehaviour.State.PARAMETER_FAILED)
            {
                valid &= ConfigNodeUtil.ParseValue<List<string>>(
                    configNode,
                    "parameter",
                    x =>
                    {
                        parameter.Clear();
                        parameter.AddRange(x);
                    },
                    this,
                    new List<string>());
            }

            valid &= ConfigNodeUtil.ParseValue<string>(configNode, "title", x => title = x, this, (string)null);
            valid &= ConfigNodeUtil.ParseValue<float>(configNode, "scale", x => scale = x, this, 0.50f, x => Validation.Between(x, 0.10f, 1.0f));
            valid &= ConfigNodeUtil.ParseValue<string>(configNode, "aspect", x => aspect = x, this, (string)null);
            valid &= ConfigNodeUtil.ParseValue<ClampToMode>(configNode, "clampTo", x => clampTo = x, this, ClampToMode.Aspect);
            valid &= ConfigNodeUtil.ParseValue<float>(configNode, "offsetHorizontal", x => offsetHorizontal = x, this, 0.0f, x => Validation.Between(x, -1.0f, 1.0f));
            valid &= ConfigNodeUtil.ParseValue<float>(configNode, "offsetVertical", x => offsetVertical = x, this, 0.0f, x => Validation.Between(x, -1.0f, 1.0f));
            valid &= ConfigNodeUtil.ParseValue<bool>(configNode, "dimInactiveSpeaker", x => dimInactiveSpeaker = x, this, true);
            valid &= ConfigNodeUtil.ParseValue<ScenePresentationMode>(configNode, "presentation", x => presentation = x, this, ScenePresentationMode.Dialogue);
            valid &= ConfigNodeUtil.ParseValue<SceneAnchor>(configNode, "anchor", x => anchor = x, this, SceneAnchor.Center);
            valid &= ConfigNodeUtil.ParseValue<bool>(configNode, "pauseGame", x => pauseGame = x, this, true);
            valid &= ConfigNodeUtil.ParseValue<bool>(configNode, "triggerOnce", x => triggerOnce = x, this, true);
            valid &= ConfigNodeUtil.ParseValue<string>(configNode, "nextButtonText", x => nextButtonText = x, this, "Next");
            valid &= ConfigNodeUtil.ParseValue<string>(configNode, "closeButtonText", x => closeButtonText = x, this, "Close");
            valid &= ConfigNodeUtil.ParseValue<Color>(configNode, "titleColor", x => titleColor = x, this, Color.white);
            valid &= ConfigNodeUtil.ParseValue<Color>(configNode, "defaultTextColor", x => defaultTextColor = x, this, ChatterBoxSettings.DefaultTextColor);
            valid &= ConfigNodeUtil.ParseValue<string>(configNode, "sceneAudio", x => sceneAudio = x, this, (string)null);
            valid &= ConfigNodeUtil.ParseValue<float>(configNode, "sceneLevel", x => sceneAudioLevel = x, this, 0.0f, x => Validation.Between(x, -10.0f, 10.0f));
            valid &= ConfigNodeUtil.ParseValue<float>(configNode, "lineLevel", x => lineAudioLevel = x, this, 0.0f, x => Validation.Between(x, -10.0f, 10.0f));
            valid &= ConfigNodeUtil.ParseValue<bool>(configNode, "dimGameAudio", x => dimGameAudio = x, this, true);

            if (!configNode.HasValue("anchor") && presentation == ScenePresentationMode.Action)
            {
                anchor = SceneAnchor.TopRight;
            }
            if (!configNode.HasValue("pauseGame") && presentation == ScenePresentationMode.Action)
            {
                pauseGame = false;
            }

            valid &= CharacterConfig.Load(configNode, "A", x => characterA = x, this, true);
            valid &= CharacterConfig.Load(configNode, "B", x => characterB = x, this, false);

            lines.Clear();
            foreach (ConfigNode lineNode in ConfigNodeUtil.GetChildNodes(configNode, "LINE"))
            {
                LineConfig line = new LineConfig();
                valid &= line.Load(lineNode, this);
                lines.Add(line);
            }

            if (lines.Count == 0)
            {
                LoggingUtil.LogError(this, "{0}: requires at least one LINE node.", ErrorPrefix());
                valid = false;
            }
            if (characterB == null)
            {
                foreach (LineConfig line in lines)
                {
                    if (line.Speaker == SceneSpeaker.B)
                    {
                        LoggingUtil.LogError(this, "{0}: speaker B requires character B to be defined.", ErrorPrefix());
                        valid = false;
                        break;
                    }
                }
            }
            if ((onState == TriggeredBehaviour.State.PARAMETER_COMPLETED || onState == TriggeredBehaviour.State.PARAMETER_FAILED) && parameter.Count == 0)
            {
                LoggingUtil.LogError(this, "{0}: parameter-based triggers require at least one 'parameter' entry.", ErrorPrefix());
                valid = false;
            }

            return valid;
        }

        public override ContractBehaviour Generate(ConfiguredContract contract)
        {
            return new ChatterBox(
                onState,
                parameter,
                title,
                scale,
                aspect,
                clampTo,
                sceneAudio,
                sceneAudioLevel,
                lineAudioLevel,
                dimGameAudio,
                offsetHorizontal,
                offsetVertical,
                dimInactiveSpeaker,
                presentation,
                anchor,
                pauseGame,
                triggerOnce,
                nextButtonText,
                closeButtonText,
                titleColor,
                defaultTextColor,
                characterA,
                characterB,
                lines);
        }
    }

    internal enum SceneSpeaker
    {
        A,
        B
    }

    internal enum ClampToMode
    {
        Aspect,
        Height
    }

    internal enum ScenePresentationMode
    {
        Dialogue,
        Action
    }

    internal enum SceneAnchor
    {
        Center,
        TopLeft,
        TopRight
    }

    internal enum LineJustify
    {
        Auto,
        Left,
        Center,
        Right
    }

    internal enum PortraitSourceMode
    {
        Instructor,
        Image,
        Kerbal
    }

    internal sealed class CharacterConfig
    {
        public string Name;
        public bool HasExplicitName;
        public string Model;
        public string Image;
        public string Animation;
        public PortraitSourceMode SourceMode;
        public string KerbalSelector;
        public ProtoCrewMember.Gender KerbalGender = ProtoCrewMember.Gender.Male;
        public int CrewIndex;
        public readonly List<string> ExcludeNames = new List<string>();
        public Color Color = Color.white;

        public static bool Load(ConfigNode configNode, string suffix, Action<CharacterConfig> setter, IContractConfiguratorFactory source, bool required)
        {
            string nameField = "character" + suffix + "Name";
            string modelField = "character" + suffix + "Model";
            string imageField = "character" + suffix + "Image";
            string animationField = "character" + suffix + "Animation";
            string kerbalField = "character" + suffix + "Kerbal";
            string genderField = "character" + suffix + "Gender";
            string crewIndexField = "character" + suffix + "CrewIndex";
            string excludeNameField = "character" + suffix + "ExcludeName";
            string colorField = "character" + suffix + "Color";

            bool present = configNode.HasValue(nameField) || configNode.HasValue(modelField) ||
                           configNode.HasValue(imageField) || configNode.HasValue(animationField) || configNode.HasValue(kerbalField) ||
                           configNode.HasValue(genderField) || configNode.HasValue(crewIndexField) ||
                           configNode.HasValue(excludeNameField) || configNode.HasValue(colorField);
            if (!present && !required)
            {
                setter(null);
                return true;
            }

            bool valid = true;
            CharacterConfig character = new CharacterConfig();
            valid &= ConfigNodeUtil.ParseValue<string>(configNode, nameField, x => character.Name = x, source, (string)null);
            character.HasExplicitName = configNode.HasValue(nameField);
            valid &= ConfigNodeUtil.ParseValue<string>(configNode, modelField, x => character.Model = x, source, (string)null);
            valid &= ConfigNodeUtil.ParseValue<string>(configNode, imageField, x => character.Image = x, source, (string)null);
            valid &= ConfigNodeUtil.ParseValue<string>(configNode, animationField, x => character.Animation = x, source, (string)null);
            bool useKerbalPortrait = configNode.HasValue(kerbalField) ||
                                     configNode.HasValue(genderField) ||
                                     configNode.HasValue(crewIndexField) ||
                                     configNode.HasValue(excludeNameField);
            valid &= ConfigNodeUtil.ParseValue<string>(configNode, kerbalField, x => character.KerbalSelector = x, source, (string)null);
            valid &= ConfigNodeUtil.ParseValue<ProtoCrewMember.Gender>(configNode, genderField, x => character.KerbalGender = x, source, ProtoCrewMember.Gender.Male);
            valid &= ConfigNodeUtil.ParseValue<int>(configNode, crewIndexField, x => character.CrewIndex = x, source, 0);
            valid &= ConfigNodeUtil.ParseValue<List<string>>(configNode, excludeNameField, x =>
            {
                character.ExcludeNames.Clear();
                if (x != null)
                {
                    character.ExcludeNames.AddRange(x.Where(name => !string.IsNullOrEmpty(name)));
                }
            }, source, new List<string>());
            valid &= ConfigNodeUtil.ParseValue<Color>(configNode, colorField, x => character.Color = x, source, Color.white);

            if (!string.IsNullOrEmpty(character.KerbalSelector))
            {
                string selector = character.KerbalSelector.Trim();
                if (selector.Equals("false", StringComparison.OrdinalIgnoreCase))
                {
                    useKerbalPortrait = false;
                }
                else
                {
                    useKerbalPortrait = true;
                }
            }

            int sourceCount = 0;
            if (!string.IsNullOrEmpty(character.Model))
            {
                character.SourceMode = PortraitSourceMode.Instructor;
                sourceCount++;
            }
            if (!string.IsNullOrEmpty(character.Image))
            {
                character.SourceMode = PortraitSourceMode.Image;
                sourceCount++;
            }
            if (useKerbalPortrait)
            {
                character.SourceMode = PortraitSourceMode.Kerbal;
                sourceCount++;
            }

            if (sourceCount == 0)
            {
                LoggingUtil.LogError(source, "ChatterBox speaker {0} requires one portrait source: {1}, {2}, or {3}.", suffix, modelField, imageField, kerbalField);
                valid = false;
            }
            else if (sourceCount > 1)
            {
                LoggingUtil.LogError(source, "ChatterBox speaker {0} can only use one portrait source at a time ({1}, {2}, or {3}).", suffix, modelField, imageField, kerbalField);
                valid = false;
            }

            setter(character);
            return valid;
        }

        public CharacterConfig Clone()
        {
            CharacterConfig clone = new CharacterConfig
            {
                Name = Name,
                HasExplicitName = HasExplicitName,
                Model = Model,
                Image = Image,
                Animation = Animation,
                SourceMode = SourceMode,
                KerbalSelector = KerbalSelector,
                KerbalGender = KerbalGender,
                CrewIndex = CrewIndex,
                Color = Color
            };
            clone.ExcludeNames.AddRange(ExcludeNames);
            return clone;
        }
    }

    internal sealed class LineConfig
    {
        public SceneSpeaker Speaker;
        public string Text;
        public Color? TextColor;
        public string Audio;
        public LineJustify Justify;

        public bool Load(ConfigNode configNode, IContractConfiguratorFactory source)
        {
            bool valid = true;
            valid &= ConfigNodeUtil.ParseValue<SceneSpeaker>(configNode, "speaker", x => Speaker = x, source);
            valid &= ConfigNodeUtil.ParseValue<string>(configNode, "text", x => Text = x, source);
            valid &= ConfigNodeUtil.ParseValue<Color?>(configNode, "textColor", x => TextColor = x, source, (Color?)null);
            valid &= ConfigNodeUtil.ParseValue<string>(configNode, "audio", x => Audio = x, source, (string)null);
            valid &= ConfigNodeUtil.ParseValue<LineJustify>(configNode, "justify", x => Justify = x, source, LineJustify.Auto);
            return valid;
        }

        public LineConfig Clone()
        {
            return new LineConfig
            {
                Speaker = Speaker,
                Text = Text,
                TextColor = TextColor,
                Audio = Audio,
                Justify = Justify
            };
        }
    }

    internal sealed class ScenePopupDefinition
    {
        public string Title;
        public float Scale;
        public string Aspect;
        public ClampToMode ClampTo;
        public string SceneAudio;
        public float SceneAudioLevel;
        public float LineAudioLevel;
        public bool DimGameAudio;
        public float OffsetH;
        public float OffsetV;
        public bool DimInactiveSpeaker;
        public ScenePresentationMode Presentation;
        public SceneAnchor Anchor;
        public bool PauseGame;
        public string NextButtonText;
        public string CloseButtonText;
        public Color TitleColor;
        public Color DefaultTextColor;
        public CharacterConfig CharacterA;
        public CharacterConfig CharacterB;
        public List<LineConfig> Lines;
    }

    internal sealed class ScenePopupRuntime
            : IDisposable
        {
            public ScenePopupRuntime(ScenePopupDefinition definition)
            {
                Definition = definition;
                CurrentIndex = 0;
                LastActivatedLineIndex = -1;
                FirstLineAudioPending = true;
                FirstLineAudioReadyAt = Time.unscaledTime + ScenePopupController.InitialLineAudioDelay;
                TransitionFromSpeaker = definition.Lines != null && definition.Lines.Count > 0 ? definition.Lines[0].Speaker : SceneSpeaker.A;
                TransitionToSpeaker = TransitionFromSpeaker;
                PortraitA = definition.CharacterA == null ? null : new InstructorPortrait(definition.CharacterA);
                PortraitB = definition.CharacterB == null ? null : new InstructorPortrait(definition.CharacterB);
            }

            public ScenePopupDefinition Definition { get; private set; }

            public int CurrentIndex { get; set; }
            public int LastActivatedLineIndex { get; set; }
            public bool FirstLineAudioPending { get; set; }
            public float FirstLineAudioReadyAt { get; set; }
            public bool Paused { get; set; }
            public bool TransitionActive { get; set; }
            public float TransitionStartedAt { get; set; }
            public SceneSpeaker TransitionFromSpeaker { get; set; }
            public SceneSpeaker TransitionToSpeaker { get; set; }
            public InstructorPortrait PortraitA { get; private set; }
            public InstructorPortrait PortraitB { get; private set; }

        public void Dispose()
        {
            if (PortraitA != null)
            {
                PortraitA.Dispose();
                PortraitA = null;
            }
            if (PortraitB != null)
            {
                PortraitB.Dispose();
                PortraitB = null;
            }
        }
    }

    internal sealed class InstructorPortrait : IDisposable
    {
        internal static readonly string[] SupportedAnimationNames =
        {
            "idle",
            "idle_lookAround",
            "idle_sigh",
            "idle_wonder",
            "true_thumbUp",
            "true_thumbsUp",
            "true_nodA",
            "true_nodB",
            "true_smileA",
            "true_smileB",
            "false_disappointed",
            "false_disagreeA",
            "false_disagreeB",
            "false_disagreeC",
            "false_sadA"
        };

        private readonly CharacterConfig config;
        private KerbalInstructor instructor;
        private Texture2D staticTexture;
        private Texture kerbalTexture;
        private RenderTexture renderTexture;
        private GameObject lightObject;
        private CharacterAnimationState animationState;
        private float nextAnimationTime = float.MaxValue;
        private float lastAnimationSampleTime = float.NaN;
        private ProtoCrewMember kerbal;
        private bool kerbalSelected;
        private float nextKerbalCheck;
        private bool initialized;
        private bool staticRendering;
        private bool signalLost;
        private bool warningLogged;
        private static Material portraitMaterial;
        private static Texture2D fallbackTexture;
        private static float nextFallbackTextureUpdate;
        private static float offset;
        private static bool kerbalTexturesLoaded;
        private static Texture evaAcFemale;
        private static Texture evaAcMale;
        private static Texture evaKerbinFemale;
        private static Texture evaKerbinMale;
        private static Texture evaSpaceFemale;
        private static Texture evaSpaceMale;
        private static Texture ivaFemale;
        private static Texture ivaMale;

        public InstructorPortrait(CharacterConfig config)
        {
            this.config = config;
        }

        public string DisplayName
        {
            get
            {
                if (config == null)
                {
                    return "Unknown";
                }

                EnsureInitialized();
                if (config.HasExplicitName && !string.IsNullOrEmpty(config.Name))
                {
                    return config.Name;
                }
                if (kerbal != null && !string.IsNullOrEmpty(kerbal.name))
                {
                    return kerbal.name;
                }
                if (!string.IsNullOrEmpty(config.Name))
                {
                    return config.Name;
                }
                if (IsNamedKerbalSelector(config.KerbalSelector))
                {
                    return config.KerbalSelector.Trim();
                }
                if (instructor != null)
                {
                    return KSP.Localization.Localizer.GetStringByTag(instructor.CharacterName);
                }
                if (!string.IsNullOrEmpty(config.Image))
                {
                    return DeriveNameForLabel(config.Image);
                }
                if (!string.IsNullOrEmpty(config.Model))
                {
                    return DeriveNameForLabel(config.Model);
                }
                return null;
            }
        }

        public Texture Texture
        {
            get
            {
                EnsureInitialized();
                if (kerbalTexture != null)
                {
                    return kerbalTexture;
                }
                if (staticTexture != null)
                {
                    return staticTexture;
                }
                if (renderTexture != null)
                {
                    return renderTexture;
                }
                return GetFallbackTexture();
            }
        }

        public bool IsStaticImage
        {
            get { return staticRendering || (config != null && !string.IsNullOrEmpty(config.Image)); }
        }

        public bool IsKerbalPortrait
        {
            get { return config.SourceMode == PortraitSourceMode.Kerbal; }
        }

        public bool IsSignalLost
        {
            get
            {
                EnsureInitialized();
                return signalLost;
            }
        }

        public static Material PortraitMaterial
        {
            get
            {
                if (portraitMaterial == null)
                {
                    GameObject genePrefab = AssetBase.GetPrefab("Instructor_Gene");
                    KerbalInstructor gene = genePrefab != null ? genePrefab.GetComponent<KerbalInstructor>() : null;
                    if (gene != null)
                    {
                        portraitMaterial = gene.PortraitRenderMaterial;
                    }
                }
                return portraitMaterial;
            }
        }

        public void Tick()
        {
            EnsureInitialized();
            if (signalLost)
            {
                UpdateFallbackTexture();
            }
            if (config.SourceMode == PortraitSourceMode.Kerbal)
            {
                UpdateKerbalTexture();
                return;
            }
            if (instructor == null)
            {
                return;
            }
            if (animationState != null && nextAnimationTime <= Time.unscaledTime)
            {
                instructor.PlayEmote(animationState);
                if (animationState.audioClip != null)
                {
                    animationState.audioClip = null;
                }
                nextAnimationTime = Time.unscaledTime + animationState.clip.length;
            }
            UpdateInstructorAnimation();
            if (instructor.instructorCamera != null)
            {
                instructor.instructorCamera.Render();
            }
        }

        public void Dispose()
        {
            if (instructor != null)
            {
                UnityEngine.Object.Destroy(instructor.gameObject);
                instructor = null;
            }
            if (lightObject != null)
            {
                UnityEngine.Object.Destroy(lightObject);
                lightObject = null;
            }
            if (renderTexture != null)
            {
                renderTexture.Release();
                UnityEngine.Object.Destroy(renderTexture);
                renderTexture = null;
            }
            kerbalTexture = null;
        }

        private void EnsureInitialized()
        {
            if (initialized)
            {
                return;
            }
            initialized = true;

            if (config == null)
            {
                UseFallbackTexture("Speaker portrait configuration was null.");
                return;
            }

            if (!string.IsNullOrEmpty(config.Image))
            {
                string imagePath = NormalizeImagePath(config.Image);
                GameDatabase database = GameDatabase.Instance;
                staticTexture = database != null ? database.GetTexture(imagePath, false) : null;
                if (staticTexture == null)
                {
                    UseFallbackTexture("Could not find dialogue image '{0}'.", config.Image);
                }
                return;
            }

            if (config.SourceMode == PortraitSourceMode.Kerbal)
            {
                LoadKerbalTextures();
                SelectKerbal();
                UpdateKerbalTexture();
                if (kerbalTexture == null)
                {
                    kerbalTexture = GetFallbackTexture();
                    staticRendering = true;
                }
                return;
            }

            if (string.IsNullOrEmpty(config.Model))
            {
                UseFallbackTexture("No instructor prefab was configured for '{0}'.", DisplayName ?? config.Name ?? "speaker");
                return;
            }

            GameObject prefab = AssetBase.GetPrefab(config.Model);
            if (prefab == null)
            {
                UseFallbackTexture("Could not find instructor prefab '{0}'.", config.Model);
                return;
            }

            GameObject instance = UnityEngine.Object.Instantiate(prefab);
            instructor = instance != null ? instance.GetComponent<KerbalInstructor>() : null;
            if (instructor == null)
            {
                if (instance != null)
                {
                    UnityEngine.Object.Destroy(instance);
                }
                UseFallbackTexture("Instructor prefab '{0}' does not contain a KerbalInstructor component.", config.Model);
                return;
            }

            if (instructor.instructorCamera == null)
            {
                UseFallbackTexture("Instructor prefab '{0}' is missing its portrait camera.", config.Model);
                return;
            }

            renderTexture = new RenderTexture(128, 128, 8);
            instructor.instructorCamera.targetTexture = renderTexture;
            instructor.instructorCamera.ResetAspect();

            Light mainLight = instructor.GetComponentsInChildren<Light>(true).FirstOrDefault(l => l.name == "mainlight");
            if (mainLight != null)
            {
                UnityEngine.Object.Destroy(mainLight);
            }
            Light backLight = instructor.GetComponentsInChildren<Light>(true).FirstOrDefault(l => l.name == "backlight");
            if (backLight != null)
            {
                UnityEngine.Object.Destroy(backLight);
            }

            offset += 25f;
            instructor.gameObject.transform.Translate(offset, 0f, 0f);

            lightObject = new GameObject("ChatterBoxPortraitLight");
            Light light = lightObject.AddComponent<Light>();
            light.color = new Color(0.4f, 0.4f, 0.4f);
            lightObject.transform.position = instructor.instructorCamera.transform.position;

            instructor.SetupAnimations();
            Animator instructorAnimator = instructor.GetComponentInChildren<Animator>(true);
            if (instructorAnimator != null)
            {
                instructorAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
            }
            if (instructor.anim != null)
            {
                instructor.anim.cullingType = AnimationCullingType.AlwaysAnimate;
            }
            animationState = ResolveAnimation(instructor, config.Animation);
            if (animationState != null)
            {
                instructor.PlayEmote(animationState);
                if (animationState.audioClip != null)
                {
                    animationState.audioClip = null;
                }
                nextAnimationTime = Time.unscaledTime + animationState.clip.length;
                lastAnimationSampleTime = Time.unscaledTime;
            }
            if (instructor.instructorCamera != null)
            {
                instructor.instructorCamera.Render();
            }
        }

        private void UpdateInstructorAnimation()
        {
            if (instructor == null || animationState == null || Time.timeScale > 0.0f)
            {
                return;
            }

            float now = Time.unscaledTime;
            if (float.IsNaN(lastAnimationSampleTime))
            {
                lastAnimationSampleTime = now;
                return;
            }

            float delta = Mathf.Max(0.0f, now - lastAnimationSampleTime);
            lastAnimationSampleTime = now;
            if (delta <= 0.0f)
            {
                return;
            }

            Animator instructorAnimator = instructor.GetComponentInChildren<Animator>(true);
            if (instructorAnimator != null)
            {
                instructorAnimator.Update(delta);
            }

            if (instructor.anim == null || animationState.clip == null)
            {
                return;
            }

            AnimationState state = instructor.anim[animationState.name] ?? instructor.anim[animationState.clip.name];
            if (state == null)
            {
                return;
            }

            float clipLength = Mathf.Max(0.0001f, animationState.clip.length);
            float speed = Mathf.Approximately(animationState.speed, 0.0f) ? 1.0f : Mathf.Abs(animationState.speed);
            state.enabled = true;
            state.weight = animationState.weight > 0.0f ? animationState.weight : 1.0f;
            state.time += delta * speed;
            state.wrapMode = animationState.wrapMode;

            switch (animationState.wrapMode)
            {
                case WrapMode.Once:
                case WrapMode.ClampForever:
                    state.time = Mathf.Min(state.time, clipLength);
                    break;
                default:
                    state.time = Mathf.Repeat(state.time, clipLength);
                    break;
            }

            instructor.anim.Sample();
        }

        private void SelectKerbal()
        {
            if (kerbalSelected)
            {
                return;
            }

            kerbalSelected = true;
            if (HighLogic.CurrentGame == null || HighLogic.CurrentGame.CrewRoster == null)
            {
                return;
            }

            if (TryResolveCrewSelector(config.KerbalSelector, out int selectorCrewIndex))
            {
                if (FlightGlobals.ActiveVessel != null)
                {
                    kerbal = FlightGlobals.ActiveVessel.GetVesselCrew()
                        .Where(pcm => !config.ExcludeNames.Contains(pcm.name))
                        .ElementAtOrDefault(selectorCrewIndex);
                }
            }
            else if (IsNamedKerbalSelector(config.KerbalSelector))
            {
                kerbal = FindKerbalByName(config.KerbalSelector.Trim());
            }
            else if (FlightGlobals.ActiveVessel != null)
            {
                int crewIndex = config.CrewIndex < 0 ? 0 : config.CrewIndex;
                kerbal = FlightGlobals.ActiveVessel.GetVesselCrew()
                    .Where(pcm => !config.ExcludeNames.Contains(pcm.name))
                    .ElementAtOrDefault(crewIndex);
            }
            if (kerbal == null && !IsNamedKerbalSelector(config.KerbalSelector))
            {
                ProtoCrewMember fallback = HighLogic.CurrentGame.CrewRoster.AllKerbals()
                    .Where(pcm => !config.ExcludeNames.Contains(pcm.name) && pcm.gender == config.KerbalGender)
                    .FirstOrDefault();
                if (fallback != null)
                {
                    kerbal = fallback;
                }
            }
        }

        private void UpdateKerbalTexture()
        {
            LoadKerbalTextures();
            SelectKerbal();

            if (kerbalTexture == null || (kerbal != null && kerbal.KerbalRef == null && kerbalTexture is RenderTexture) || nextKerbalCheck < Time.fixedTime)
            {
                nextKerbalCheck = Time.fixedTime + 0.5f;
                if (kerbal == null)
                {
                    kerbalTexture = config.KerbalGender == ProtoCrewMember.Gender.Male ? evaAcMale : evaAcFemale;
                    return;
                }

                if (kerbal.KerbalRef != null)
                {
                    kerbalTexture = kerbal.KerbalRef.avatarTexture;
                    return;
                }

                Vessel kerbalVessel = null;
                if (kerbal.rosterStatus == ProtoCrewMember.RosterStatus.Assigned)
                {
                    kerbalVessel = FlightGlobals.Vessels.FirstOrDefault(v => v.GetVesselCrew().Contains(kerbal));
                }

                if (kerbalVessel == null)
                {
                    kerbalTexture = kerbal.gender == ProtoCrewMember.Gender.Male ? evaAcMale : evaAcFemale;
                }
                else if (!kerbalVessel.isEVA)
                {
                    kerbalTexture = kerbal.gender == ProtoCrewMember.Gender.Male ? ivaMale : ivaFemale;
                }
                else if (kerbalVessel.mainBody != null && kerbalVessel.mainBody.isHomeWorld &&
                         kerbalVessel.altitude < kerbalVessel.mainBody.atmosphereDepth / 2.0)
                {
                    kerbalTexture = kerbal.gender == ProtoCrewMember.Gender.Male ? evaKerbinMale : evaKerbinFemale;
                }
                else
                {
                    kerbalTexture = kerbal.gender == ProtoCrewMember.Gender.Male ? evaSpaceMale : evaSpaceFemale;
                }
            }
        }

        private static void LoadKerbalTextures()
        {
            if (kerbalTexturesLoaded)
            {
                return;
            }

            kerbalTexturesLoaded = true;
            GameDatabase database = GameDatabase.Instance;
            evaAcFemale = database != null ? database.GetTexture("ContractConfigurator/ui/eva_ac_female", false) : null;
            evaAcMale = database != null ? database.GetTexture("ContractConfigurator/ui/eva_ac_male", false) : null;
            evaKerbinFemale = database != null ? database.GetTexture("ContractConfigurator/ui/eva_kerbin_female", false) : null;
            evaKerbinMale = database != null ? database.GetTexture("ContractConfigurator/ui/eva_kerbin_male", false) : null;
            evaSpaceFemale = database != null ? database.GetTexture("ContractConfigurator/ui/eva_space_female", false) : null;
            evaSpaceMale = database != null ? database.GetTexture("ContractConfigurator/ui/eva_space_male", false) : null;
            ivaFemale = database != null ? database.GetTexture("ContractConfigurator/ui/iva_female", false) : null;
            ivaMale = database != null ? database.GetTexture("ContractConfigurator/ui/iva_male", false) : null;

            Texture2D fallback = GetFallbackTexture();
            evaAcFemale = evaAcFemale ?? fallback;
            evaAcMale = evaAcMale ?? fallback;
            evaKerbinFemale = evaKerbinFemale ?? fallback;
            evaKerbinMale = evaKerbinMale ?? fallback;
            evaSpaceFemale = evaSpaceFemale ?? fallback;
            evaSpaceMale = evaSpaceMale ?? fallback;
            ivaFemale = ivaFemale ?? fallback;
            ivaMale = ivaMale ?? fallback;
        }

        private static string NormalizeImagePath(string rawPath)
        {
            if (string.IsNullOrEmpty(rawPath))
            {
                return null;
            }

            string path = rawPath.Trim().Replace('\\', '/');
            if (path.StartsWith("GameData/", StringComparison.OrdinalIgnoreCase))
            {
                path = path.Substring("GameData/".Length);
            }

            string[] extensions = { ".png", ".dds", ".jpg", ".jpeg", ".tga" };
            for (int i = 0; i < extensions.Length; i++)
            {
                string extension = extensions[i];
                if (path.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
                {
                    path = path.Substring(0, path.Length - extension.Length);
                    break;
                }
            }

            return path;
        }

        internal static string DeriveNameForLabel(string rawPath)
        {
            if (string.IsNullOrEmpty(rawPath))
            {
                return null;
            }

            string path = rawPath.Trim().Replace('\\', '/');
            int slashIndex = path.LastIndexOf('/');
            if (slashIndex >= 0 && slashIndex < path.Length - 1)
            {
                path = path.Substring(slashIndex + 1);
            }

            int dotIndex = path.LastIndexOf('.');
            if (dotIndex > 0)
            {
                path = path.Substring(0, dotIndex);
            }

            return path.Replace('_', ' ').Replace('-', ' ').Trim();
        }

        private static bool IsNamedKerbalSelector(string selector)
        {
            if (string.IsNullOrEmpty(selector))
            {
                return false;
            }

            string value = selector.Trim();
            if (value.Equals("true", StringComparison.OrdinalIgnoreCase) || value.Equals("false", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return !TryResolveCrewSelector(value, out _);
        }

        private static bool TryResolveCrewSelector(string selector, out int crewIndex)
        {
            crewIndex = 0;
            if (string.IsNullOrEmpty(selector))
            {
                return false;
            }

            string value = selector.Trim();
            if (!value.StartsWith("Crew", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            string suffix = value.Substring(4);
            if (string.IsNullOrEmpty(suffix))
            {
                return false;
            }

            return int.TryParse(suffix, NumberStyles.Integer, CultureInfo.InvariantCulture, out crewIndex) && crewIndex >= 0;
        }

        private static ProtoCrewMember FindKerbalByName(string rawName)
        {
            if (string.IsNullOrEmpty(rawName) || HighLogic.CurrentGame == null || HighLogic.CurrentGame.CrewRoster == null)
            {
                return null;
            }

            string targetName = rawName.Trim();
            return HighLogic.CurrentGame.CrewRoster.AllKerbals().FirstOrDefault(pcm => pcm.name == targetName);
        }

        private static CharacterAnimationState ResolveAnimation(KerbalInstructor instructor, string animation)
        {
            if (string.IsNullOrEmpty(animation))
            {
                return null;
            }

            switch (animation)
            {
                case "idle": return instructor.anim_idle;
                case "idle_lookAround": return instructor.anim_idle_lookAround;
                case "idle_sigh": return instructor.anim_idle_sigh;
                case "idle_wonder": return instructor.anim_idle_wonder;
                case "true_thumbUp": return instructor.anim_true_thumbUp;
                case "true_thumbsUp": return instructor.anim_true_thumbsUp;
                case "true_nodA": return instructor.anim_true_nodA;
                case "true_nodB": return instructor.anim_true_nodB;
                case "true_smileA": return instructor.anim_true_smileA;
                case "true_smileB": return instructor.anim_true_smileB;
                case "false_disappointed": return instructor.anim_false_disappointed;
                case "false_disagreeA": return instructor.anim_false_disagreeA;
                case "false_disagreeB": return instructor.anim_false_disagreeB;
                case "false_disagreeC": return instructor.anim_false_disagreeC;
                case "false_sadA": return instructor.anim_false_sadA;
                default: return null;
            }
        }

        private void UseFallbackTexture(string message, params object[] args)
        {
            if (!warningLogged)
            {
                Debug.LogWarning(string.Format("[ChatterBox] " + message, args));
                warningLogged = true;
            }

            staticRendering = true;
            signalLost = true;
            if (instructor != null || renderTexture != null || lightObject != null)
            {
                Dispose();
            }
            staticTexture = GetFallbackTexture();
            kerbalTexture = null;
        }

        private static Texture2D GetFallbackTexture()
        {
            if (fallbackTexture == null)
            {
                fallbackTexture = new Texture2D(64, 64, TextureFormat.ARGB32, false);
                fallbackTexture.wrapMode = TextureWrapMode.Clamp;
                fallbackTexture.filterMode = FilterMode.Point;
                UpdateFallbackTexture(force: true);
            }

            return fallbackTexture;
        }

        private static void UpdateFallbackTexture(bool force = false)
        {
            if (fallbackTexture == null)
            {
                return;
            }

            if (!force && Time.unscaledTime < nextFallbackTextureUpdate)
            {
                return;
            }

            nextFallbackTextureUpdate = Time.unscaledTime + 0.08f;
            int width = fallbackTexture.width;
            int height = fallbackTexture.height;
            Color[] pixels = new Color[width * height];
            float time = Time.unscaledTime * 37.0f;
            for (int y = 0; y < height; y++)
            {
                float band = 0.16f + (0.10f * Mathf.PerlinNoise((y * 0.17f) + time, 0.41f));
                for (int x = 0; x < width; x++)
                {
                    float noise = Mathf.PerlinNoise((x * 0.23f) + time, (y * 0.21f) + (time * 0.53f));
                    float value = Mathf.Clamp01(band + (noise * 0.34f));
                    pixels[(y * width) + x] = new Color(value, value, value, 1.0f);
                }
            }

            fallbackTexture.SetPixels(pixels);
            fallbackTexture.Apply(false, false);
        }
    }

    internal sealed class RenderedLine
    {
        public SceneSpeaker Speaker;
        public string Text;
        public float Width;
        public float Height;
        public Color Color;
        public float Alpha;
        public LineJustify Justify;
    }

    [KSPAddon(KSPAddon.Startup.MainMenu, true)]
    internal sealed class ScenePopupController : MonoBehaviour
    {
        private const string LockId = "ChatterBoxScenePopup";
        private static readonly Queue<ScenePopupDefinition> queue = new Queue<ScenePopupDefinition>();
        private static ScenePopupController instance;
        private ScenePopupRuntime current;
        private Rect windowRect;
        private GUIStyle windowStyle;
        private GUIStyle actionWindowStyle;
        private GUIStyle titleStyle;
        private GUIStyle nameStyle;
        private GUIStyle buttonStyle;
        private GUIStyle subtitleStyle;
        private GUIStyle speakerTagStyle;
        private GUIStyle signalStyle;
        private Texture2D fillTexture;
        private static readonly Color DialogueBackdropColor = new Color(0.04f, 0.05f, 0.06f, 0.94f);
        private AudioSource sceneAudioSource;
        private AudioSource lineAudioSource;
        private AudioSource effectAudioSource;
        private bool fadeOutSceneAudio;
        private float fadeStartVolume;
        private float fadeElapsed;
        private float sceneFadeMultiplier = 1.0f;
        private float previousListenerVolume = 1.0f;
        private bool listenerVolumeOverridden;
        private float lastAppliedListenerVolume = 1.0f;
        private bool gameAudioFadeActive;
        private float gameAudioFadeStart;
        private float gameAudioFadeTarget;
        private float gameAudioFadeElapsed;
        private const float SceneAudioBaseVolume = 0.35f;
        private const float ActionTransitionDuration = 0.24f;
        internal static float InitialLineAudioDelay
        {
            get { return ChatterBoxSettings.InitialLineAudioDelay; }
        }

        private static float SceneAudioFadeDuration
        {
            get { return ChatterBoxSettings.SceneAudioFadeDuration; }
        }

        private static float GameAudioFadeDuration
        {
            get { return ChatterBoxSettings.GameAudioFadeDuration; }
        }

        public static void Enqueue(ScenePopupDefinition definition)
        {
            if (definition == null)
            {
                return;
            }
            if (definition.Lines == null || definition.Lines.Count == 0)
            {
                Debug.LogWarning("[ChatterBox] Ignoring a queued popup with no dialogue lines.");
                return;
            }

            queue.Enqueue(definition);
            EnsureInstance();
        }

        private static void EnsureInstance()
        {
            if (instance != null)
            {
                return;
            }

            GameObject existing = GameObject.Find("ChatterBoxScenePopupController");
            if (existing != null)
            {
                instance = existing.GetComponent<ScenePopupController>();
                if (instance != null)
                {
                    return;
                }
            }

            GameObject controller = new GameObject("ChatterBoxScenePopupController");
            DontDestroyOnLoad(controller);
            instance = controller.AddComponent<ScenePopupController>();
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Update()
        {
            try
            {
                if (current == null && queue.Count > 0)
                {
                    current = new ScenePopupRuntime(queue.Dequeue());
                    windowRect = Rect.zero;
                    EnsureAudioSources();
                    CancelSceneFade();
                    ApplyGameAudioDim(current.Definition);
                    PlaySceneAudio(current.Definition.SceneAudio);
                    if (current.Definition.Presentation == ScenePresentationMode.Action && ChatterBoxSettings.PlayActionTransitionOnOpen)
                    {
                        PlayActionTransition();
                    }

                    if (current.Definition.PauseGame && HighLogic.LoadedSceneIsFlight)
                    {
                        current.Paused = !IsGameplayPaused();
                        if (current.Paused)
                        {
                            FlightDriver.SetPause(true, false);
                        }
                    }

                    if (current.Definition.PauseGame)
                    {
                        InputLockManager.SetControlLock(ControlTypes.All ^ ControlTypes.PAUSE ^ ControlTypes.QUICKLOAD, LockId);
                    }
                    else
                    {
                        InputLockManager.RemoveControlLock(LockId);
                    }
                }

                if (current != null)
                {
                    if (current.PortraitA != null)
                    {
                        current.PortraitA.Tick();
                    }
                    if (current.PortraitB != null)
                    {
                        current.PortraitB.Tick();
                    }

                    if (current.TransitionActive && Time.unscaledTime - current.TransitionStartedAt >= ActionTransitionDuration)
                    {
                        current.TransitionActive = false;
                    }

                    SyncLineAudio();
                }
            }
            catch (Exception ex)
            {
                FailCurrentPopup("Update", ex);
            }

            UpdateGameAudioFade();
            UpdateAudioFade();
            UpdatePopupAudioLevels();
        }

        private void OnDestroy()
        {
            InputLockManager.RemoveControlLock(LockId);
            StopAllPopupAudio();
            RestoreGameAudioImmediate();
            CloseCurrent();
        }

        private void OnGUI()
        {
            if (current == null)
            {
                return;
            }
            try
            {
                float uiScale = GameSettings.UIELEMENTSCALINGENABLED ? Mathf.Max(0.50f, GameSettings.UI_SCALE) : 1.0f;
                if (windowRect == Rect.zero)
                {
                    windowRect = CalculateWindowRect(current.Definition, uiScale);
                }

                EnsureStyles(uiScale);
                int windowId = GetType().FullName.GetHashCode();
                if (current.Definition.Presentation == ScenePresentationMode.Action)
                {
                    windowRect = GUI.Window(windowId, windowRect, id => DrawWindow(uiScale), string.Empty, actionWindowStyle);
                }
                else
                {
                    windowRect = GUI.ModalWindow(windowId, windowRect, id => DrawWindow(uiScale), string.Empty, windowStyle);
                }
            }
            catch (Exception ex)
            {
                FailCurrentPopup("OnGUI", ex);
            }
        }

        private Rect CalculateWindowRect(ScenePopupDefinition definition, float uiScale)
        {
            bool action = definition.Presentation == ScenePresentationMode.Action;
            if (action)
            {
                float leftMargin = 16f * uiScale;
                float rightMargin = (definition.Anchor == SceneAnchor.TopRight ? 92f : 16f) * uiScale;
                float topMargin = 16f * uiScale;
                float bottomMargin = 16f * uiScale;
                float availableWidth = Mathf.Max(220f * uiScale, Screen.width - leftMargin - rightMargin);
                float availableHeight = Mathf.Max(220f * uiScale, Screen.height - topMargin - bottomMargin);
                float framePadding = 6f * uiScale;
                float minSide = 260f * uiScale;
                float maxSide = Mathf.Min(Mathf.Min(availableWidth, availableHeight), 620f * uiScale);
                float side = Mathf.Clamp(Mathf.Min(availableWidth, availableHeight) * Mathf.Clamp(definition.Scale, 0.10f, 1.0f), minSide, maxSide);
                float actionWidth = side + (framePadding * 2f);
                float actionHeight = side + (framePadding * 2f);
                float actionHorizontalTravel = Mathf.Max(0f, availableWidth - actionWidth);
                float actionVerticalTravel = Mathf.Max(0f, availableHeight - actionHeight);
                float actionX;
                float actionY;

                switch (definition.Anchor)
                {
                    case SceneAnchor.TopLeft:
                        actionX = leftMargin;
                        actionY = topMargin;
                        break;
                    case SceneAnchor.TopRight:
                        actionX = leftMargin + actionHorizontalTravel;
                        actionY = topMargin;
                        break;
                    default:
                        actionX = leftMargin + (actionHorizontalTravel * 0.5f);
                        actionY = topMargin + (actionVerticalTravel * 0.5f);
                        break;
                }

                float actionHorizontalOffsetRange = actionHorizontalTravel * (definition.Anchor == SceneAnchor.Center ? 0.5f : 0.35f);
                float actionVerticalOffsetRange = actionVerticalTravel * (definition.Anchor == SceneAnchor.Center ? 0.5f : 0.35f);
                actionX += definition.OffsetH * actionHorizontalOffsetRange;
                actionY -= definition.OffsetV * actionVerticalOffsetRange;
                actionX = Mathf.Clamp(actionX, leftMargin, leftMargin + actionHorizontalTravel);
                actionY = Mathf.Clamp(actionY, topMargin, topMargin + actionVerticalTravel);
                return new Rect(actionX, actionY, actionWidth, actionHeight);
            }

            float safeWidth = Screen.width - 24f;
            float safeHeight = Screen.height - 24f;
            float minWidth = (action ? 360f : 520f) * uiScale;
            float minHeight = (action ? 240f : 280f) * uiScale;
            float maxWidth = Mathf.Min(safeWidth, (action ? 860f : 1200f) * uiScale);
            float maxHeight = Mathf.Min(safeHeight, (action ? 620f : 760f) * uiScale);

            float aspectRatio;
            if (!TryParseAspectRatio(definition.Aspect, out aspectRatio))
            {
                aspectRatio = action ? (4.0f / 3.0f) : (definition.CharacterB == null ? (4.0f / 3.0f) : (16.0f / 9.0f));
            }

            float height = Mathf.Clamp(safeHeight * Mathf.Clamp(definition.Scale, 0.10f, 1.0f), minHeight, maxHeight);
            float width = height * aspectRatio;

            if (definition.ClampTo == ClampToMode.Aspect)
            {
                if (width > maxWidth)
                {
                    width = maxWidth;
                    height = width / aspectRatio;
                }
                if (width < minWidth)
                {
                    width = minWidth;
                    height = width / aspectRatio;
                }
                if (height > maxHeight)
                {
                    height = maxHeight;
                    width = height * aspectRatio;
                }
                if (height < minHeight)
                {
                    height = minHeight;
                    width = height * aspectRatio;
                }
            }
            else
            {
                width = Mathf.Clamp(width, minWidth, maxWidth);
                height = Mathf.Clamp(height, minHeight, maxHeight);
            }

            float safeMargin = 12f;
            float horizontalTravel = Mathf.Max(0f, Screen.width - width - (safeMargin * 2f));
            float verticalTravel = Mathf.Max(0f, Screen.height - height - (safeMargin * 2f));
            float x;
            float y;
            switch (definition.Anchor)
            {
                case SceneAnchor.TopLeft:
                    x = safeMargin;
                    y = safeMargin;
                    break;
                case SceneAnchor.TopRight:
                    x = safeMargin + horizontalTravel;
                    y = safeMargin;
                    break;
                default:
                    x = safeMargin + (horizontalTravel * 0.5f);
                    y = safeMargin + (verticalTravel * 0.5f);
                    break;
            }

            float horizontalOffsetRange = horizontalTravel * (definition.Anchor == SceneAnchor.Center ? 0.5f : 0.35f);
            float verticalOffsetRange = verticalTravel * (definition.Anchor == SceneAnchor.Center ? 0.5f : 0.35f);
            x += definition.OffsetH * horizontalOffsetRange;
            y -= definition.OffsetV * verticalOffsetRange;
            x = Mathf.Clamp(x, safeMargin, safeMargin + horizontalTravel);
            y = Mathf.Clamp(y, safeMargin, safeMargin + verticalTravel);
            return new Rect(x, y, width, height);
        }

        private void EnsureStyles(float uiScale)
        {
            GUIStyle baseWindow = HighLogic.Skin != null ? HighLogic.Skin.window : GUI.skin.window;
            GUIStyle baseLabel = HighLogic.Skin != null ? HighLogic.Skin.label : GUI.skin.label;
            GUIStyle baseButton = HighLogic.Skin != null ? HighLogic.Skin.button : GUI.skin.button;

            int titleSize = Mathf.RoundToInt(22f * uiScale);
            int nameSize = Mathf.RoundToInt(16f * uiScale);
            int buttonSize = Mathf.RoundToInt(16f * uiScale);

            if (windowStyle == null)
            {
                windowStyle = new GUIStyle(baseWindow);
            }
            if (actionWindowStyle == null)
            {
                actionWindowStyle = new GUIStyle(GUIStyle.none);
                actionWindowStyle.padding = new RectOffset(0, 0, 0, 0);
                actionWindowStyle.margin = new RectOffset(0, 0, 0, 0);
            }
            if (titleStyle == null || titleStyle.fontSize != titleSize)
            {
                titleStyle = new GUIStyle(baseLabel);
                titleStyle.fontSize = titleSize;
                titleStyle.fontStyle = FontStyle.Bold;
                titleStyle.alignment = TextAnchor.UpperLeft;
                titleStyle.wordWrap = false;
            }
            if (nameStyle == null || nameStyle.fontSize != nameSize)
            {
                nameStyle = new GUIStyle(baseLabel);
                nameStyle.fontSize = nameSize;
                nameStyle.fontStyle = FontStyle.Bold;
                nameStyle.alignment = TextAnchor.UpperCenter;
                nameStyle.wordWrap = false;
            }
            if (buttonStyle == null || buttonStyle.fontSize != buttonSize)
            {
                buttonStyle = new GUIStyle(baseButton);
                buttonStyle.fontSize = buttonSize;
            }
            if (subtitleStyle == null || subtitleStyle.fontSize != buttonSize)
            {
                subtitleStyle = new GUIStyle(baseLabel);
                subtitleStyle.fontSize = buttonSize;
                subtitleStyle.wordWrap = true;
                subtitleStyle.alignment = TextAnchor.UpperLeft;
            }
            if (speakerTagStyle == null || speakerTagStyle.fontSize != nameSize)
            {
                speakerTagStyle = new GUIStyle(baseLabel);
                speakerTagStyle.fontSize = nameSize;
                speakerTagStyle.fontStyle = FontStyle.Bold;
                speakerTagStyle.wordWrap = false;
                speakerTagStyle.alignment = TextAnchor.UpperLeft;
            }
            int signalSize = Mathf.RoundToInt(18f * uiScale);
            if (signalStyle == null || signalStyle.fontSize != signalSize)
            {
                signalStyle = new GUIStyle(baseLabel);
                signalStyle.fontSize = signalSize;
                signalStyle.fontStyle = FontStyle.Bold;
                signalStyle.wordWrap = false;
                signalStyle.alignment = TextAnchor.MiddleCenter;
            }
            if (fillTexture == null)
            {
                fillTexture = new Texture2D(1, 1, TextureFormat.ARGB32, false);
                fillTexture.SetPixel(0, 0, Color.white);
                fillTexture.Apply();
            }
        }

        private void DrawWindow(float uiScale)
        {
            if (current.Definition.Presentation == ScenePresentationMode.Action)
            {
                DrawActionWindow(uiScale);
                return;
            }

            DrawDialogueWindow(uiScale);
        }

        private void DrawDialogueWindow(float uiScale)
        {
            ScenePopupDefinition definition = current.Definition;
            DrawFilledRect(new Rect(0f, 0f, windowRect.width, windowRect.height), DialogueBackdropColor);
            float innerPadding = 14f * uiScale;
            float buttonHeight = Mathf.Max(32f * uiScale, 36f * uiScale);
            float titleHeight = string.IsNullOrEmpty(definition.Title) ? 0f : 44f * uiScale;
            float nameHeight = 26f * uiScale;
            float portraitWidth = Mathf.Clamp(windowRect.width * 0.18f, 120f * uiScale, 180f * uiScale);
            bool dualSpeaker = definition.CharacterB != null;
            float dialogueWidth = windowRect.width - (innerPadding * 4f) - portraitWidth - (dualSpeaker ? portraitWidth : 0f);
            float contentTop = 18f * uiScale;

            if (!string.IsNullOrEmpty(definition.Title))
            {
                titleStyle.normal.textColor = definition.TitleColor;
                GUI.Label(new Rect(innerPadding, 10f * uiScale, windowRect.width - innerPadding * 2f, titleHeight), definition.Title, titleStyle);
                contentTop += titleHeight;
            }

            float buttonY = windowRect.height - buttonHeight - innerPadding;
            float contentHeight = buttonY - contentTop - (18f * uiScale);
            float portraitSquare = Mathf.Clamp(Mathf.Min(portraitWidth, contentHeight - nameHeight - (18f * uiScale)), 96f * uiScale, 160f * uiScale);
            float leftPortraitX = innerPadding + ((portraitWidth - portraitSquare) * 0.5f);
            Rect leftPortraitRect = new Rect(leftPortraitX, contentTop, portraitSquare, portraitSquare);
            Rect leftNameRect = new Rect(innerPadding, leftPortraitRect.yMax + 6f * uiScale, portraitWidth, nameHeight);
            Rect dialogueRect = new Rect(leftPortraitRect.xMax + innerPadding, contentTop, dialogueWidth, contentHeight);
            float rightPortraitColumnX = dialogueRect.xMax + innerPadding;
            float rightPortraitX = rightPortraitColumnX + ((portraitWidth - portraitSquare) * 0.5f);
            Rect rightPortraitRect = new Rect(rightPortraitX, contentTop, portraitSquare, portraitSquare);
            Rect rightNameRect = new Rect(rightPortraitColumnX, rightPortraitRect.yMax + 6f * uiScale, portraitWidth, nameHeight);

            DrawPortrait(current.PortraitA, leftPortraitRect, leftNameRect, definition.CharacterA != null ? definition.CharacterA.Color : Color.white, IsActiveSpeaker(SceneSpeaker.A) || !definition.DimInactiveSpeaker, uiScale);
            if (dualSpeaker)
            {
                DrawPortrait(current.PortraitB, rightPortraitRect, rightNameRect, definition.CharacterB != null ? definition.CharacterB.Color : Color.white, IsActiveSpeaker(SceneSpeaker.B) || !definition.DimInactiveSpeaker, uiScale);
            }

            DrawDialogue(dialogueRect, uiScale);

            bool isLastLine = current.CurrentIndex >= current.Definition.Lines.Count - 1;
            float buttonGap = 12f * uiScale;
            float buttonMinWidth = 130f * uiScale;
            float buttonTextPadding = 28f * uiScale;
            if (!isLastLine)
            {
                float maxDualButtonWidth = Mathf.Max(buttonMinWidth, ((windowRect.width - (innerPadding * 2f)) - buttonGap) * 0.5f);
                float measuredDualButtonWidth = Mathf.Max(
                    buttonStyle.CalcSize(new GUIContent(definition.NextButtonText)).x,
                    buttonStyle.CalcSize(new GUIContent(definition.CloseButtonText)).x) + buttonTextPadding;
                float dualButtonWidth = Mathf.Min(maxDualButtonWidth, Mathf.Max(buttonMinWidth, measuredDualButtonWidth));

                if (GUI.Button(new Rect((windowRect.width * 0.5f) - dualButtonWidth - (buttonGap * 0.5f), buttonY, dualButtonWidth, buttonHeight), definition.NextButtonText, buttonStyle))
                {
                    AdvanceCurrentLine();
                }
                if (GUI.Button(new Rect((windowRect.width * 0.5f) + (buttonGap * 0.5f), buttonY, dualButtonWidth, buttonHeight), definition.CloseButtonText, buttonStyle))
                {
                    CloseCurrent();
                }
            }
            else
            {
                float maxSingleButtonWidth = Mathf.Max(buttonMinWidth, windowRect.width - (innerPadding * 2f));
                float measuredSingleButtonWidth = buttonStyle.CalcSize(new GUIContent(definition.CloseButtonText)).x + buttonTextPadding;
                float singleButtonWidth = Mathf.Min(maxSingleButtonWidth, Mathf.Max(buttonMinWidth, measuredSingleButtonWidth));
                if (GUI.Button(new Rect((windowRect.width - singleButtonWidth) * 0.5f, buttonY, singleButtonWidth, buttonHeight), definition.CloseButtonText, buttonStyle))
                {
                    CloseCurrent();
                }
            }

            float dragHeight = Mathf.Max(32f * uiScale, titleHeight > 0f ? titleHeight + innerPadding : 32f * uiScale);
            GUI.DragWindow(new Rect(0f, 0f, windowRect.width, dragHeight));
        }

        private void DrawActionWindow(float uiScale)
        {
            ScenePopupDefinition definition = current.Definition;
            float innerPadding = 6f * uiScale;
            Rect feedRect = new Rect(
                innerPadding,
                innerPadding,
                windowRect.width - (innerPadding * 2f),
                windowRect.height - (innerPadding * 2f));

            LineConfig activeLine = GetActiveLine();
            SceneSpeaker activeSpeaker = activeLine != null ? activeLine.Speaker : SceneSpeaker.A;
            float transitionT = GetActionTransitionProgress();
            bool transitioning = transitionT < 1.0f;
            InstructorPortrait activePortrait = transitioning
                ? GetTransitionPortrait(transitionT)
                : (GetPortrait(activeSpeaker) ?? current.PortraitA ?? current.PortraitB);
            DrawFeedPortrait(activePortrait, feedRect, uiScale);
            if (transitioning)
            {
                DrawActionTransitionOverlay(feedRect, transitionT);
            }

            if (activeLine != null)
            {
                DrawSubtitleOverlay(feedRect, activeLine, activeSpeaker, uiScale);
            }

            bool isLastLine = current.CurrentIndex >= current.Definition.Lines.Count - 1;
            float buttonSize = Mathf.Max(26f * uiScale, 30f * uiScale);
            float buttonInset = 10f * uiScale;
            Rect closeRect = new Rect(feedRect.xMax - buttonInset - buttonSize, feedRect.y + buttonInset, buttonSize, buttonSize);
            if (GUI.Button(closeRect, "X", buttonStyle))
            {
                CloseCurrent();
            }
            if (!isLastLine)
            {
                Rect nextRect = new Rect(closeRect.x, closeRect.yMax + (6f * uiScale), buttonSize, buttonSize);
                if (GUI.Button(nextRect, ">", buttonStyle))
                {
                    AdvanceCurrentLine();
                }
            }

            GUI.DragWindow(new Rect(0f, 0f, windowRect.width - (buttonSize + (buttonInset * 2f)), 28f * uiScale));
        }

        private void AdvanceCurrentLine()
        {
            if (current == null || current.Definition == null)
            {
                return;
            }

            int nextIndex = Mathf.Min(current.CurrentIndex + 1, current.Definition.Lines.Count - 1);
            if (nextIndex == current.CurrentIndex)
            {
                return;
            }

            if (current.Definition.Presentation == ScenePresentationMode.Action)
            {
                SceneSpeaker fromSpeaker = GetSpeakerForIndex(current.CurrentIndex);
                SceneSpeaker toSpeaker = GetSpeakerForIndex(nextIndex);
                if (fromSpeaker != toSpeaker)
                {
                    current.TransitionFromSpeaker = fromSpeaker;
                    current.TransitionToSpeaker = toSpeaker;
                    current.TransitionStartedAt = Time.unscaledTime;
                    current.TransitionActive = true;
                    if (ChatterBoxSettings.PlayActionTransitionOnSwap)
                    {
                        PlayActionTransition();
                    }
                }
            }

            current.CurrentIndex = nextIndex;
        }

        private SceneSpeaker GetSpeakerForIndex(int index)
        {
            if (current == null || current.Definition == null || current.Definition.Lines == null || current.Definition.Lines.Count == 0)
            {
                return SceneSpeaker.A;
            }

            int clampedIndex = Mathf.Clamp(index, 0, current.Definition.Lines.Count - 1);
            return current.Definition.Lines[clampedIndex].Speaker;
        }

        private float GetActionTransitionProgress()
        {
            if (current == null || !current.TransitionActive)
            {
                return 1.0f;
            }

            return Mathf.Clamp01((Time.unscaledTime - current.TransitionStartedAt) / ActionTransitionDuration);
        }

        private InstructorPortrait GetTransitionPortrait(float transitionT)
        {
            SceneSpeaker speaker = transitionT < 0.5f ? current.TransitionFromSpeaker : current.TransitionToSpeaker;
            return GetPortrait(speaker) ?? current.PortraitA ?? current.PortraitB;
        }

        private void DrawActionTransitionOverlay(Rect feedRect, float transitionT)
        {
            float intensity = 1.0f - Mathf.Abs((transitionT * 2.0f) - 1.0f);
            if (intensity <= 0.0f)
            {
                return;
            }

            Rect innerRect = new Rect(feedRect.x + 1f, feedRect.y + 1f, feedRect.width - 2f, feedRect.height - 2f);
            DrawFilledRect(innerRect, new Color(0f, 0f, 0f, 0.18f + (0.22f * intensity)));

            // Brief scanline noise sells the camera-cut without adding moving UI chrome.
            int lineCount = 8;
            float lineHeight = Mathf.Max(2f, feedRect.height * 0.012f);
            for (int i = 0; i < lineCount; i++)
            {
                float y = innerRect.y + UnityEngine.Random.Range(0f, Mathf.Max(1f, innerRect.height - lineHeight));
                float alpha = UnityEngine.Random.Range(0.05f, 0.20f) * intensity;
                DrawFilledRect(new Rect(innerRect.x, y, innerRect.width, lineHeight), new Color(1f, 1f, 1f, alpha));
            }

            float flashAlpha = Mathf.Lerp(0.26f, 0.0f, transitionT);
            if (flashAlpha > 0.0f)
            {
                DrawFilledRect(innerRect, new Color(1f, 1f, 1f, flashAlpha * intensity));
            }
        }

        private void EnsureAudioSources()
        {
            if (sceneAudioSource == null)
            {
                sceneAudioSource = gameObject.AddComponent<AudioSource>();
                sceneAudioSource.playOnAwake = false;
                sceneAudioSource.loop = true;
                sceneAudioSource.spatialBlend = 0.0f;
                sceneAudioSource.ignoreListenerPause = true;
            }
            if (lineAudioSource == null)
            {
                lineAudioSource = gameObject.AddComponent<AudioSource>();
                lineAudioSource.playOnAwake = false;
                lineAudioSource.loop = false;
                lineAudioSource.spatialBlend = 0.0f;
                lineAudioSource.ignoreListenerPause = true;
            }
            if (effectAudioSource == null)
            {
                effectAudioSource = gameObject.AddComponent<AudioSource>();
                effectAudioSource.playOnAwake = false;
                effectAudioSource.loop = false;
                effectAudioSource.spatialBlend = 0.0f;
                effectAudioSource.ignoreListenerPause = true;
            }
        }

        private void SyncLineAudio()
        {
            if (current == null)
            {
                return;
            }

            if (current.FirstLineAudioPending && current.CurrentIndex == 0)
            {
                if (Time.unscaledTime < current.FirstLineAudioReadyAt)
                {
                    return;
                }

                current.FirstLineAudioPending = false;
            }
            else if (current.CurrentIndex != 0)
            {
                current.FirstLineAudioPending = false;
            }

            if (current.CurrentIndex == current.LastActivatedLineIndex)
            {
                return;
            }

            current.LastActivatedLineIndex = current.CurrentIndex;
            if (current.CurrentIndex < 0 || current.CurrentIndex >= current.Definition.Lines.Count)
            {
                StopLineAudio();
                return;
            }

            PlayLineAudio(current.Definition.Lines[current.CurrentIndex].Audio);
        }

        private void PlaySceneAudio(string rawPath)
        {
            EnsureAudioSources();
            string path = NormalizeAudioPath(rawPath);
            if (string.IsNullOrEmpty(path))
            {
                sceneAudioSource.Stop();
                sceneAudioSource.clip = null;
                return;
            }

            if (!GameDatabase.Instance.ExistsAudioClip(path))
            {
                LoggingUtil.LogWarning(typeof(ScenePopupController), "ChatterBox sceneAudio '{0}' could not be found.", rawPath);
                sceneAudioSource.Stop();
                sceneAudioSource.clip = null;
                return;
            }

            AudioClip clip = GameDatabase.Instance.GetAudioClip(path);
            if (clip == null)
            {
                LoggingUtil.LogWarning(typeof(ScenePopupController), "ChatterBox sceneAudio '{0}' resolved, but no clip was returned.", rawPath);
                sceneAudioSource.Stop();
                sceneAudioSource.clip = null;
                return;
            }

            if (sceneAudioSource.isPlaying)
            {
                sceneAudioSource.Stop();
            }
            sceneAudioSource.clip = clip;
            sceneFadeMultiplier = 1.0f;
            sceneAudioSource.volume = ComputeTargetSceneVolume();
            sceneAudioSource.loop = true;
            sceneAudioSource.Play();
        }

        private void PlayLineAudio(string rawPath)
        {
            EnsureAudioSources();
            StopLineAudio();

            string path = NormalizeAudioPath(rawPath);
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            if (!GameDatabase.Instance.ExistsAudioClip(path))
            {
                LoggingUtil.LogWarning(typeof(ScenePopupController), "ChatterBox line audio '{0}' could not be found.", rawPath);
                return;
            }

            AudioClip clip = GameDatabase.Instance.GetAudioClip(path);
            if (clip == null)
            {
                LoggingUtil.LogWarning(typeof(ScenePopupController), "ChatterBox line audio '{0}' resolved, but no clip was returned.", rawPath);
                return;
            }

            lineAudioSource.clip = clip;
            lineAudioSource.volume = ComputeTargetLineVolume();
            lineAudioSource.Play();
        }

        private void StopLineAudio()
        {
            if (lineAudioSource == null)
            {
                return;
            }
            if (lineAudioSource.isPlaying)
            {
                lineAudioSource.Stop();
            }
            lineAudioSource.clip = null;
        }

        private void PlayActionTransition()
        {
            EnsureAudioSources();

            string path = NormalizeAudioPath(ChatterBoxSettings.ActionTransitionAudio);
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            if (!GameDatabase.Instance.ExistsAudioClip(path))
            {
                LoggingUtil.LogWarning(typeof(ScenePopupController), "ChatterBox actionTransitionAudio '{0}' could not be found.", ChatterBoxSettings.ActionTransitionAudio);
                return;
            }

            AudioClip clip = GameDatabase.Instance.GetAudioClip(path);
            if (clip == null)
            {
                LoggingUtil.LogWarning(typeof(ScenePopupController), "ChatterBox actionTransitionAudio '{0}' resolved, but no clip was returned.", ChatterBoxSettings.ActionTransitionAudio);
                return;
            }

            effectAudioSource.Stop();
            effectAudioSource.clip = clip;
            effectAudioSource.volume = ComputeTargetActionTransitionVolume();
            effectAudioSource.Play();
        }

        private void FadeOutSceneAudio()
        {
            if (sceneAudioSource == null || !sceneAudioSource.isPlaying)
            {
                return;
            }
            fadeOutSceneAudio = true;
            fadeElapsed = 0.0f;
            fadeStartVolume = sceneAudioSource.volume;
        }

        private void CancelSceneFade()
        {
            fadeOutSceneAudio = false;
            fadeElapsed = 0.0f;
            sceneFadeMultiplier = 1.0f;
        }

        private void UpdateAudioFade()
        {
            if (!fadeOutSceneAudio || sceneAudioSource == null)
            {
                return;
            }

            fadeElapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(fadeElapsed / SceneAudioFadeDuration);
            sceneFadeMultiplier = fadeStartVolume <= 0.0f ? 0.0f : Mathf.Clamp01(Mathf.Lerp(fadeStartVolume, 0.0f, t) / fadeStartVolume);
            sceneAudioSource.volume = Mathf.Lerp(fadeStartVolume, 0.0f, t);
            if (t >= 1.0f)
            {
                sceneAudioSource.Stop();
                sceneAudioSource.clip = null;
                sceneAudioSource.volume = SceneAudioBaseVolume;
                fadeOutSceneAudio = false;
                sceneFadeMultiplier = 1.0f;
            }
        }

        private void StopAllPopupAudio()
        {
            fadeOutSceneAudio = false;
            fadeElapsed = 0.0f;
            sceneFadeMultiplier = 1.0f;
            if (sceneAudioSource != null)
            {
                sceneAudioSource.Stop();
                sceneAudioSource.clip = null;
                sceneAudioSource.volume = SceneAudioBaseVolume;
            }
            if (lineAudioSource != null)
            {
                lineAudioSource.Stop();
                lineAudioSource.clip = null;
            }
            if (effectAudioSource != null)
            {
                effectAudioSource.Stop();
                effectAudioSource.clip = null;
            }
        }

        private void ApplyGameAudioDim(ScenePopupDefinition definition)
        {
            RestoreGameAudioImmediate();
            if (!ShouldDimGameAudio(definition))
            {
                return;
            }

            previousListenerVolume = AudioListener.volume;
            listenerVolumeOverridden = true;
            lastAppliedListenerVolume = previousListenerVolume;
            BeginGameAudioFade(previousListenerVolume, Mathf.Clamp01(previousListenerVolume * LevelToLinear(ChatterBoxSettings.GameAudioLevel)));
        }

        private bool ShouldDimGameAudio(ScenePopupDefinition definition)
        {
            if (definition == null)
            {
                return false;
            }

            return definition.DimGameAudio || !string.IsNullOrEmpty(NormalizeAudioPath(definition.SceneAudio));
        }

        private void BeginRestoreGameAudioFade()
        {
            if (!listenerVolumeOverridden)
            {
                return;
            }

            if (!IsOwnedListenerVolume())
            {
                ReleaseListenerOwnership();
                return;
            }

            BeginGameAudioFade(AudioListener.volume, previousListenerVolume);
        }

        private void RestoreGameAudioImmediate()
        {
            if (!listenerVolumeOverridden)
            {
                return;
            }

            if (IsOwnedListenerVolume())
            {
                SetOwnedListenerVolume(previousListenerVolume);
            }

            ReleaseListenerOwnership();
        }

        private float GetPopupAudioCompensation()
        {
            if (!listenerVolumeOverridden)
            {
                return 1.0f;
            }

            float currentListenerVolume = Mathf.Max(0.01f, AudioListener.volume);
            return Mathf.Clamp(1.0f / currentListenerVolume, 1.0f, 4.0f);
        }

        private static float LevelToLinear(float level)
        {
            return Mathf.Clamp(1.0f + (level / 10.0f), 0.0f, 2.0f);
        }

        private void BeginGameAudioFade(float start, float target)
        {
            gameAudioFadeStart = Mathf.Clamp01(start);
            gameAudioFadeTarget = Mathf.Clamp01(target);
            gameAudioFadeElapsed = 0.0f;
            gameAudioFadeActive = true;
            SetOwnedListenerVolume(gameAudioFadeStart);
        }

        private void UpdateGameAudioFade()
        {
            if (!gameAudioFadeActive)
            {
                return;
            }

            if (listenerVolumeOverridden && !IsOwnedListenerVolume())
            {
                ReleaseListenerOwnership();
                return;
            }

            gameAudioFadeElapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(gameAudioFadeElapsed / GameAudioFadeDuration);
            SetOwnedListenerVolume(Mathf.Lerp(gameAudioFadeStart, gameAudioFadeTarget, t));
            if (t >= 1.0f)
            {
                SetOwnedListenerVolume(gameAudioFadeTarget);
                gameAudioFadeActive = false;
                if (listenerVolumeOverridden && Mathf.Approximately(gameAudioFadeTarget, previousListenerVolume))
                {
                    ReleaseListenerOwnership();
                }
            }
        }

        private void UpdatePopupAudioLevels()
        {
            if (current == null)
            {
                return;
            }

            if (sceneAudioSource != null && sceneAudioSource.clip != null && !fadeOutSceneAudio)
            {
                sceneAudioSource.volume = ComputeTargetSceneVolume() * sceneFadeMultiplier;
            }
            if (lineAudioSource != null && lineAudioSource.clip != null)
            {
                lineAudioSource.volume = ComputeTargetLineVolume();
            }
            if (effectAudioSource != null && effectAudioSource.clip != null)
            {
                effectAudioSource.volume = ComputeTargetActionTransitionVolume();
            }
        }

        private float ComputeTargetSceneVolume()
        {
            return Mathf.Clamp01(SceneAudioBaseVolume * LevelToLinear(current != null ? current.Definition.SceneAudioLevel : 0.0f) * GetPopupAudioCompensation());
        }

        private float ComputeTargetLineVolume()
        {
            return Mathf.Clamp01(LevelToLinear(current != null ? current.Definition.LineAudioLevel : 0.0f) * GetPopupAudioCompensation());
        }

        private float ComputeTargetActionTransitionVolume()
        {
            return Mathf.Clamp01(LevelToLinear(ChatterBoxSettings.ActionTransitionLevel) * GetPopupAudioCompensation());
        }

        private void DrawPortrait(InstructorPortrait portrait, Rect portraitRect, Rect nameRect, Color nameColor, bool active, float uiScale)
        {
            if (portrait == null)
            {
                return;
            }

            GUI.Box(portraitRect, GUIContent.none);
            Texture texture = portrait.Texture;
            Color tint = active ? Color.white : new Color(1f, 1f, 1f, 0.35f);
            if (Event.current.type == EventType.Repaint && texture != null)
            {
                Rect drawRect = new Rect(portraitRect.x + 1f, portraitRect.y + 1f, portraitRect.width - 2f, portraitRect.height - 2f);
                if (portrait.IsStaticImage)
                {
                    Color oldGuiColor = GUI.color;
                    GUI.color = tint;
                    GUI.DrawTexture(drawRect, texture, ScaleMode.ScaleAndCrop, true);
                    GUI.color = oldGuiColor;
                }
                else
                {
                    Material material = InstructorPortrait.PortraitMaterial;
                    if (material != null)
                    {
                        Graphics.DrawTexture(drawRect, texture, new Rect(0f, 0f, 1f, 1f), 0, 0, 0, 0, tint, material);
                    }
                    else
                    {
                        Color oldGuiColor = GUI.color;
                        GUI.color = tint;
                        GUI.DrawTexture(drawRect, texture, ScaleMode.ScaleAndCrop, true);
                        GUI.color = oldGuiColor;
                    }
                }
            }

            if (portrait.IsSignalLost)
            {
                DrawSignalOverlay(portraitRect, uiScale, true);
            }

            Color oldColor = GUI.color;
            GUI.color = active ? oldColor : new Color(oldColor.r, oldColor.g, oldColor.b, 0.65f);
            GUIStyle portraitNameStyle = new GUIStyle(nameStyle);
            portraitNameStyle.normal.textColor = nameColor;
            portraitNameStyle.clipping = TextClipping.Clip;
            string displayName = portrait.DisplayName ?? string.Empty;
            int minimumSize = Mathf.Max(10, Mathf.RoundToInt(nameStyle.fontSize * 0.60f));
            while (portraitNameStyle.fontSize > minimumSize &&
                   portraitNameStyle.CalcSize(new GUIContent(displayName)).x > nameRect.width)
            {
                portraitNameStyle.fontSize--;
            }

            GUI.Label(nameRect, displayName, portraitNameStyle);
            GUI.color = oldColor;
        }

        private void DrawFeedPortrait(InstructorPortrait portrait, Rect feedRect, float uiScale)
        {
            GUI.Box(feedRect, GUIContent.none);
            if (portrait == null)
            {
                return;
            }

            Texture texture = portrait.Texture;
            if (Event.current.type != EventType.Repaint || texture == null)
            {
                return;
            }

            Rect drawRect = new Rect(feedRect.x + 1f, feedRect.y + 1f, feedRect.width - 2f, feedRect.height - 2f);
            if (portrait.IsStaticImage || portrait.IsKerbalPortrait)
            {
                GUI.DrawTexture(drawRect, texture, ScaleMode.ScaleAndCrop, true);
            }
            else
            {
                Material material = InstructorPortrait.PortraitMaterial;
                if (material != null)
                {
                    Graphics.DrawTexture(drawRect, texture, new Rect(0f, 0f, 1f, 1f), 0, 0, 0, 0, Color.white, material);
                }
                else
                {
                    GUI.DrawTexture(drawRect, texture, ScaleMode.ScaleAndCrop, true);
                }
            }

            if (portrait.IsSignalLost)
            {
                DrawSignalOverlay(feedRect, uiScale, false);
            }
        }

        private void DrawSignalOverlay(Rect rect, float uiScale, bool compact)
        {
            string text = ChatterBoxSettings.NoSignalText;
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            float blinkAlpha = 0.35f + (0.65f * Mathf.Clamp01((Mathf.Sin(Time.unscaledTime * 4.2f) * 0.5f) + 0.5f));
            float bandHeight = compact ? Mathf.Max(18f * uiScale, rect.height * 0.24f) : Mathf.Max(30f * uiScale, rect.height * 0.18f);
            Rect bandRect = new Rect(rect.x + (6f * uiScale), rect.center.y - (bandHeight * 0.5f), rect.width - (12f * uiScale), bandHeight);
            DrawFilledRect(bandRect, new Color(0f, 0f, 0f, compact ? 0.52f : 0.58f));

            GUIStyle style = new GUIStyle(signalStyle);
            style.fontSize = compact ? Mathf.Max(10, Mathf.RoundToInt(signalStyle.fontSize * 0.70f)) : signalStyle.fontSize;
            Color textColor = ChatterBoxSettings.NoSignalTextColor;
            textColor.a *= blinkAlpha;
            style.normal.textColor = textColor;
            GUI.Label(bandRect, text, style);
        }

        private void DrawSubtitleOverlay(Rect feedRect, LineConfig line, SceneSpeaker speaker, float uiScale)
        {
            string speakerName = ShouldShowInlineSpeakerName(speaker) ? GetSpeakerName(speaker) : string.Empty;
            string subtitleText = ResolveLineText(line);
            if (string.IsNullOrEmpty(speakerName) && string.IsNullOrEmpty(subtitleText))
            {
                return;
            }

            float contentWidth = Mathf.Max(120f * uiScale, feedRect.width - (24f * uiScale));
            GUIStyle subtitleMeasure = new GUIStyle(subtitleStyle);
            GUIStyle speakerMeasure = new GUIStyle(speakerTagStyle);
            float speakerHeight = string.IsNullOrEmpty(speakerName) ? 0f : speakerMeasure.CalcHeight(new GUIContent(speakerName), contentWidth);
            float targetOverlayHeight = feedRect.height * 0.20f;
            float minimumOverlayHeight = 68f * uiScale;
            float overlayHeight = Mathf.Clamp(targetOverlayHeight, minimumOverlayHeight, feedRect.height * 0.22f);
            Rect overlayRect = new Rect(
                feedRect.x + (12f * uiScale),
                feedRect.yMax - overlayHeight - (12f * uiScale),
                feedRect.width - (24f * uiScale),
                overlayHeight);

            DrawFilledRect(overlayRect, new Color(0f, 0f, 0f, 0.70f));
            GUI.BeginGroup(overlayRect);

            Rect contentRect = new Rect(
                10f * uiScale,
                8f * uiScale,
                overlayRect.width - (20f * uiScale),
                overlayRect.height - (16f * uiScale));

            float availableTextHeight = contentRect.height - (string.IsNullOrEmpty(speakerName) ? 0f : speakerHeight + (3f * uiScale));
            GUIStyle fittedSubtitleStyle = CreateFittedSubtitleStyle(subtitleText, contentRect.width, availableTextHeight);

            float contentY = contentRect.y;
            if (!string.IsNullOrEmpty(speakerName))
            {
                speakerTagStyle.normal.textColor = GetSpeakerColor(speaker);
                GUI.Label(new Rect(contentRect.x, contentY, contentRect.width, speakerHeight), speakerName, speakerTagStyle);
                contentY += speakerHeight + (3f * uiScale);
            }

            fittedSubtitleStyle.normal.textColor = line.TextColor ?? current.Definition.DefaultTextColor;
            GUI.Label(new Rect(contentRect.x, contentY, contentRect.width, Mathf.Max(0f, contentRect.yMax - contentY)), subtitleText, fittedSubtitleStyle);
            GUI.EndGroup();
        }

        private GUIStyle CreateFittedSubtitleStyle(string subtitleText, float width, float maxHeight)
        {
            GUIStyle fitted = new GUIStyle(subtitleStyle);
            int baseSize = subtitleStyle != null ? subtitleStyle.fontSize : Mathf.RoundToInt(16f);
            for (int fontSize = baseSize; fontSize >= 12; fontSize--)
            {
                fitted.fontSize = fontSize;
                float requiredHeight = fitted.CalcHeight(new GUIContent(subtitleText), width);
                if (requiredHeight <= maxHeight)
                {
                    return fitted;
                }
            }

            fitted.fontSize = 12;
            return fitted;
        }

        private void DrawDialogue(Rect dialogueRect, float uiScale)
        {
            int fontSize = Mathf.RoundToInt(18f * uiScale);
            float spacing = 10f * uiScale;
            float maxLineWidth = dialogueRect.width * 0.82f;
            List<RenderedLine> renderedLines = BuildRenderedLines(fontSize, maxLineWidth, dialogueRect.height, spacing);

            GUI.BeginGroup(dialogueRect);
            float y = 0f;
            for (int i = 0; i < renderedLines.Count; i++)
            {
                RenderedLine line = renderedLines[i];
                GUIStyle style = new GUIStyle(HighLogic.Skin != null ? HighLogic.Skin.label : GUI.skin.label);
                style.fontSize = fontSize;
                style.wordWrap = true;
                style.alignment = ResolveTextAnchor(line);

                Color color = line.Color;
                color.a *= line.Alpha;
                style.normal.textColor = color;

                float x = ResolveLineX(line, dialogueRect.width);
                GUI.Label(new Rect(x, y, line.Width, line.Height), line.Text, style);
                y += line.Height + spacing;
            }
            GUI.EndGroup();
        }

        private List<RenderedLine> BuildRenderedLines(int fontSize, float maxLineWidth, float maxHeight, float spacing)
        {
            List<RenderedLine> rendered = new List<RenderedLine>();
            GUIStyle measure = new GUIStyle(HighLogic.Skin != null ? HighLogic.Skin.label : GUI.skin.label);
            measure.fontSize = fontSize;
            measure.wordWrap = true;

            int visibleLineCount = Mathf.Min(current.CurrentIndex + 1, current.Definition.Lines.Count);
            for (int i = 0; i < visibleLineCount; i++)
            {
                LineConfig line = current.Definition.Lines[i];
                string speakerName = ShouldShowInlineSpeakerName(line.Speaker) ? GetSpeakerName(line.Speaker) : string.Empty;
                string text = ResolveLineText(line);
                string displayText = string.IsNullOrEmpty(speakerName) ? text : (speakerName + "\n" + text);
                float width = Mathf.Min(maxLineWidth, Mathf.Max(180f, measure.CalcSize(new GUIContent(displayText)).x + 24f));
                float height = measure.CalcHeight(new GUIContent(displayText), width);

                rendered.Add(new RenderedLine
                {
                    Speaker = line.Speaker,
                    Text = displayText,
                    Width = width,
                    Height = height,
                    Color = line.TextColor ?? current.Definition.DefaultTextColor,
                    Justify = line.Justify
                });
            }

            float totalHeight = 0f;
            for (int i = 0; i < rendered.Count; i++)
            {
                totalHeight += rendered[i].Height;
                if (i < rendered.Count - 1)
                {
                    totalHeight += spacing;
                }
            }

            while (rendered.Count > 1 && totalHeight > maxHeight)
            {
                totalHeight -= rendered[0].Height + spacing;
                rendered.RemoveAt(0);
            }

            for (int i = 0; i < rendered.Count; i++)
            {
                rendered[i].Alpha = rendered.Count == 1 ? 1.0f : Mathf.Lerp(0.45f, 1.0f, (float)i / (rendered.Count - 1));
            }
            return rendered;
        }

        private static TextAnchor ResolveTextAnchor(RenderedLine line)
        {
            switch (line.Justify)
            {
                case LineJustify.Left:
                    return TextAnchor.UpperLeft;
                case LineJustify.Center:
                    return TextAnchor.UpperCenter;
                case LineJustify.Right:
                    return TextAnchor.UpperRight;
                default:
                    return line.Speaker == SceneSpeaker.A ? TextAnchor.UpperLeft : TextAnchor.UpperRight;
            }
        }

        private static float ResolveLineX(RenderedLine line, float dialogueWidth)
        {
            switch (line.Justify)
            {
                case LineJustify.Left:
                    return 0f;
                case LineJustify.Center:
                    return (dialogueWidth - line.Width) * 0.5f;
                case LineJustify.Right:
                    return dialogueWidth - line.Width;
                default:
                    return line.Speaker == SceneSpeaker.A ? 0f : dialogueWidth - line.Width;
            }
        }

        private string GetSpeakerName(SceneSpeaker speaker)
        {
            InstructorPortrait portrait = speaker == SceneSpeaker.A ? current.PortraitA : current.PortraitB;
            if (portrait != null)
            {
                string portraitName = portrait.DisplayName;
                if (!string.IsNullOrEmpty(portraitName))
                {
                    return portraitName;
                }
            }

            CharacterConfig character = speaker == SceneSpeaker.A ? current.Definition.CharacterA : current.Definition.CharacterB;
            if (character == null)
            {
                return speaker == SceneSpeaker.A ? "A" : "B";
            }
            if (!string.IsNullOrEmpty(character.Name))
            {
                return character.Name;
            }
            if (!string.IsNullOrEmpty(character.KerbalSelector) &&
                !character.KerbalSelector.Equals("true", StringComparison.OrdinalIgnoreCase) &&
                !character.KerbalSelector.Equals("false", StringComparison.OrdinalIgnoreCase))
            {
                return character.KerbalSelector;
            }
            if (!string.IsNullOrEmpty(character.Image))
            {
                return InstructorPortrait.DeriveNameForLabel(character.Image);
            }
            if (!string.IsNullOrEmpty(character.Model))
            {
                return InstructorPortrait.DeriveNameForLabel(character.Model);
            }
            return speaker == SceneSpeaker.A ? "A" : "B";
        }

        private string ResolveLineText(LineConfig line)
        {
            return ResolveTextTokens((line != null ? line.Text : string.Empty) ?? string.Empty).Replace("\\n", "\n");
        }

        private string ResolveTextTokens(string rawText)
        {
            if (string.IsNullOrEmpty(rawText) || current == null)
            {
                return rawText ?? string.Empty;
            }

            return rawText
                .Replace("<characterA>", GetSpeakerName(SceneSpeaker.A))
                .Replace("<characterB>", GetSpeakerName(SceneSpeaker.B))
                .Replace("<speakerA>", GetSpeakerName(SceneSpeaker.A))
                .Replace("<speakerB>", GetSpeakerName(SceneSpeaker.B));
        }

        private bool ShouldShowInlineSpeakerName(SceneSpeaker speaker)
        {
            return false;
        }

        private Color GetSpeakerColor(SceneSpeaker speaker)
        {
            CharacterConfig character = speaker == SceneSpeaker.A ? current.Definition.CharacterA : current.Definition.CharacterB;
            return character != null ? character.Color : Color.white;
        }

        private InstructorPortrait GetPortrait(SceneSpeaker speaker)
        {
            return speaker == SceneSpeaker.A ? current.PortraitA : current.PortraitB;
        }

        private LineConfig GetActiveLine()
        {
            if (current == null || current.Definition == null || current.Definition.Lines == null || current.Definition.Lines.Count == 0)
            {
                return null;
            }

            int index = Mathf.Clamp(current.CurrentIndex, 0, current.Definition.Lines.Count - 1);
            return current.Definition.Lines[index];
        }

        private void DrawFilledRect(Rect rect, Color color)
        {
            if (fillTexture == null || Event.current.type != EventType.Repaint)
            {
                return;
            }

            Color oldColor = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, fillTexture, ScaleMode.StretchToFill, true);
            GUI.color = oldColor;
        }

        private void CloseCurrent()
        {
            if (current != null)
            {
                StopLineAudio();
                FadeOutSceneAudio();

                if (current.Paused && HighLogic.LoadedSceneIsFlight && IsGameplayPaused())
                {
                    FlightDriver.SetPause(false, false);
                }

                BeginRestoreGameAudioFade();
                current.Dispose();
                current = null;
            }
            InputLockManager.RemoveControlLock(LockId);
            windowRect = Rect.zero;
        }

        private void FailCurrentPopup(string phase, Exception ex)
        {
            Debug.LogError(string.Format("[ChatterBox] Closing popup during {0}: {1}", phase, ex));

            try
            {
                CloseCurrent();
            }
            catch (Exception closeException)
            {
                Debug.LogError(string.Format("[ChatterBox] Failed while closing a broken popup: {0}", closeException));
                current = null;
                windowRect = Rect.zero;
                StopAllPopupAudio();
                RestoreGameAudioImmediate();
                InputLockManager.RemoveControlLock(LockId);
            }
        }

        private static bool TryParseAspectRatio(string rawAspect, out float aspectRatio)
        {
            aspectRatio = 0f;
            if (string.IsNullOrEmpty(rawAspect))
            {
                return false;
            }

            string text = rawAspect.Trim();
            string[] parts = text.Split(':');
            if (parts.Length == 2)
            {
                float width;
                float height;
                if (!float.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out width) ||
                    !float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out height) ||
                    width <= 0f || height <= 0f)
                {
                    return false;
                }

                aspectRatio = width / height;
                return true;
            }

            return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out aspectRatio) && aspectRatio > 0f;
        }

        private static string NormalizeAudioPath(string rawPath)
        {
            if (string.IsNullOrEmpty(rawPath))
            {
                return null;
            }

            string path = rawPath.Trim().Replace('\\', '/');
            if (path.StartsWith("GameData/", StringComparison.OrdinalIgnoreCase))
            {
                path = path.Substring("GameData/".Length);
            }

            if (path.EndsWith(".ogg", StringComparison.OrdinalIgnoreCase) ||
                path.EndsWith(".wav", StringComparison.OrdinalIgnoreCase))
            {
                int lastDot = path.LastIndexOf('.');
                if (lastDot > 0)
                {
                    path = path.Substring(0, lastDot);
                }
            }

            return path;
        }

        private static bool IsGameplayPaused()
        {
            return Time.timeScale <= 0.0f;
        }

        private bool IsOwnedListenerVolume()
        {
            return Mathf.Abs(AudioListener.volume - lastAppliedListenerVolume) <= 0.0001f;
        }

        private void SetOwnedListenerVolume(float value)
        {
            float clamped = Mathf.Clamp01(value);
            AudioListener.volume = clamped;
            lastAppliedListenerVolume = clamped;
        }

        private void ReleaseListenerOwnership()
        {
            listenerVolumeOverridden = false;
            gameAudioFadeActive = false;
            gameAudioFadeElapsed = 0.0f;
            lastAppliedListenerVolume = AudioListener.volume;
        }

        private bool IsActiveSpeaker(SceneSpeaker speaker)
        {
            if (current == null || current.Definition.Lines.Count == 0)
            {
                return false;
            }

            int index = Mathf.Clamp(current.CurrentIndex, 0, current.Definition.Lines.Count - 1);
            return current.Definition.Lines[index].Speaker == speaker;
        }
    }

    public class ChatterBox : TriggeredBehaviour
    {
        private string title;
        private float scale;
        private string aspect;
        private ClampToMode clampTo;
        private string sceneAudio;
        private float sceneAudioLevel;
        private float lineAudioLevel;
        private bool dimGameAudio;
        private float offsetHorizontal;
        private float offsetVertical;
        private bool dimInactiveSpeaker;
        private ScenePresentationMode presentation;
        private SceneAnchor anchor;
        private bool pauseGame;
        private bool triggerOnce;
        private string nextButtonText;
        private string closeButtonText;
        private Color titleColor;
        private Color defaultTextColor;
        private CharacterConfig characterA;
        private CharacterConfig characterB;
        private readonly List<LineConfig> lines = new List<LineConfig>();
        private bool shown;

        public ChatterBox()
        {
        }

        internal ChatterBox(
            State onState,
            List<string> parameter,
            string title,
            float scale,
            string aspect,
            ClampToMode clampTo,
            string sceneAudio,
            float sceneAudioLevel,
            float lineAudioLevel,
            bool dimGameAudio,
            float offsetHorizontal,
            float offsetVertical,
            bool dimInactiveSpeaker,
            ScenePresentationMode presentation,
            SceneAnchor anchor,
            bool pauseGame,
            bool triggerOnce,
            string nextButtonText,
            string closeButtonText,
            Color titleColor,
            Color defaultTextColor,
            CharacterConfig characterA,
            CharacterConfig characterB,
            List<LineConfig> lines)
            : base(onState, new List<string>(parameter ?? new List<string>()))
        {
            this.title = title;
            this.scale = scale;
            this.aspect = aspect;
            this.clampTo = clampTo;
            this.sceneAudio = sceneAudio;
            this.sceneAudioLevel = sceneAudioLevel;
            this.lineAudioLevel = lineAudioLevel;
            this.dimGameAudio = dimGameAudio;
            this.offsetHorizontal = offsetHorizontal;
            this.offsetVertical = offsetVertical;
            this.dimInactiveSpeaker = dimInactiveSpeaker;
            this.presentation = presentation;
            this.anchor = anchor;
            this.pauseGame = pauseGame;
            this.triggerOnce = triggerOnce;
            this.nextButtonText = nextButtonText;
            this.closeButtonText = closeButtonText;
            this.titleColor = titleColor;
            this.defaultTextColor = defaultTextColor;
            this.characterA = characterA != null ? characterA.Clone() : null;
            this.characterB = characterB != null ? characterB.Clone() : null;
            if (lines != null)
            {
                foreach (LineConfig line in lines)
                {
                    this.lines.Add(line.Clone());
                }
            }
        }

        protected override void TriggerAction()
        {
            if (triggerOnce && shown)
            {
                return;
            }

            ScenePopupController.Enqueue(new ScenePopupDefinition
            {
                Title = title,
                Scale = scale,
                Aspect = aspect,
                ClampTo = clampTo,
                SceneAudio = sceneAudio,
                SceneAudioLevel = sceneAudioLevel,
                LineAudioLevel = lineAudioLevel,
                DimGameAudio = dimGameAudio,
                OffsetH = offsetHorizontal,
                OffsetV = offsetVertical,
                DimInactiveSpeaker = dimInactiveSpeaker,
                Presentation = presentation,
                Anchor = anchor,
                PauseGame = pauseGame,
                NextButtonText = nextButtonText,
                CloseButtonText = closeButtonText,
                TitleColor = titleColor,
                DefaultTextColor = defaultTextColor,
                CharacterA = characterA != null ? characterA.Clone() : null,
                CharacterB = characterB != null ? characterB.Clone() : null,
                Lines = CloneLines()
            });

            shown = true;
        }

        protected override void OnLoad(ConfigNode configNode)
        {
            base.OnLoad(configNode);
            title = ConfigNodeUtil.ParseValue<string>(configNode, "title", (string)null);
            scale = ConfigNodeUtil.ParseValue<float>(configNode, "scale", 0.50f);
            aspect = ConfigNodeUtil.ParseValue<string>(configNode, "aspect", (string)null);
            clampTo = ConfigNodeUtil.ParseValue<ClampToMode>(configNode, "clampTo", ClampToMode.Aspect);
            sceneAudio = ConfigNodeUtil.ParseValue<string>(configNode, "sceneAudio", (string)null);
            sceneAudioLevel = ConfigNodeUtil.ParseValue<float>(configNode, "sceneLevel", 0.0f);
            lineAudioLevel = ConfigNodeUtil.ParseValue<float>(configNode, "lineLevel", 0.0f);
            dimGameAudio = ConfigNodeUtil.ParseValue<bool>(configNode, "dimGameAudio", true);
            offsetHorizontal = ConfigNodeUtil.ParseValue<float>(configNode, "offsetHorizontal", 0.0f);
            offsetVertical = ConfigNodeUtil.ParseValue<float>(configNode, "offsetVertical", 0.0f);
            dimInactiveSpeaker = ConfigNodeUtil.ParseValue<bool>(configNode, "dimInactiveSpeaker", true);
            presentation = ConfigNodeUtil.ParseValue<ScenePresentationMode>(configNode, "presentation", ScenePresentationMode.Dialogue);
            anchor = ConfigNodeUtil.ParseValue<SceneAnchor>(configNode, "anchor", presentation == ScenePresentationMode.Action ? SceneAnchor.TopRight : SceneAnchor.Center);
            pauseGame = ConfigNodeUtil.ParseValue<bool>(configNode, "pauseGame", presentation == ScenePresentationMode.Action ? false : true);
            triggerOnce = ConfigNodeUtil.ParseValue<bool>(configNode, "triggerOnce", true);
            nextButtonText = ConfigNodeUtil.ParseValue<string>(configNode, "nextButtonText", "Next");
            closeButtonText = ConfigNodeUtil.ParseValue<string>(configNode, "closeButtonText", "Close");
            titleColor = ConfigNodeUtil.ParseValue<Color>(configNode, "titleColor", Color.white);
            defaultTextColor = ConfigNodeUtil.ParseValue<Color>(configNode, "defaultTextColor", ChatterBoxSettings.DefaultTextColor);
            shown = ConfigNodeUtil.ParseValue<bool>(configNode, "shown", false);
            characterA = LoadRuntimeCharacter(configNode, "A");
            characterB = LoadRuntimeCharacter(configNode, "B");

            lines.Clear();
            foreach (ConfigNode lineNode in ConfigNodeUtil.GetChildNodes(configNode, "LINE"))
            {
                lines.Add(new LineConfig
                {
                    Speaker = ConfigNodeUtil.ParseValue<SceneSpeaker>(lineNode, "speaker"),
                    Text = ConfigNodeUtil.ParseValue<string>(lineNode, "text"),
                    TextColor = ConfigNodeUtil.ParseValue<Color?>(lineNode, "textColor", (Color?)null),
                    Audio = ConfigNodeUtil.ParseValue<string>(lineNode, "audio", (string)null),
                    Justify = ConfigNodeUtil.ParseValue<LineJustify>(lineNode, "justify", LineJustify.Auto)
                });
            }
        }

        protected override void OnSave(ConfigNode configNode)
        {
            base.OnSave(configNode);
            AddOptionalValue(configNode, "title", title);
            configNode.AddValue("scale", scale);
            AddOptionalValue(configNode, "aspect", aspect);
            configNode.AddValue("clampTo", clampTo);
            AddOptionalValue(configNode, "sceneAudio", sceneAudio);
            if (sceneAudioLevel != 0.0f)
            {
                configNode.AddValue("sceneLevel", sceneAudioLevel);
            }
            if (lineAudioLevel != 0.0f)
            {
                configNode.AddValue("lineLevel", lineAudioLevel);
            }
            configNode.AddValue("dimGameAudio", dimGameAudio);
            configNode.AddValue("offsetHorizontal", offsetHorizontal);
            configNode.AddValue("offsetVertical", offsetVertical);
            configNode.AddValue("dimInactiveSpeaker", dimInactiveSpeaker);
            configNode.AddValue("presentation", presentation);
            configNode.AddValue("anchor", anchor);
            configNode.AddValue("pauseGame", pauseGame);
            configNode.AddValue("triggerOnce", triggerOnce);
            AddOptionalValue(configNode, "nextButtonText", nextButtonText);
            AddOptionalValue(configNode, "closeButtonText", closeButtonText);
            configNode.AddValue("titleColor", EncodeColor(titleColor));
            configNode.AddValue("defaultTextColor", EncodeColor(defaultTextColor));
            configNode.AddValue("shown", shown);

            SaveCharacter(configNode, "A", characterA);
            SaveCharacter(configNode, "B", characterB);

            foreach (LineConfig line in lines)
            {
                ConfigNode lineNode = configNode.AddNode("LINE");
                lineNode.AddValue("speaker", line.Speaker);
                lineNode.AddValue("text", line.Text);
                if (line.TextColor.HasValue)
                {
                    lineNode.AddValue("textColor", EncodeColor(line.TextColor.Value));
                }
                AddOptionalValue(lineNode, "audio", line.Audio);
                if (line.Justify != LineJustify.Auto)
                {
                    lineNode.AddValue("justify", line.Justify);
                }
            }
        }

        private List<LineConfig> CloneLines()
        {
            List<LineConfig> clone = new List<LineConfig>();
            foreach (LineConfig line in lines)
            {
                clone.Add(line.Clone());
            }
            return clone;
        }

        private void SaveCharacter(ConfigNode configNode, string suffix, CharacterConfig character)
        {
            if (character == null)
            {
                return;
            }

            if (character.HasExplicitName)
            {
                AddOptionalValue(configNode, "character" + suffix + "Name", character.Name);
            }
            AddOptionalValue(configNode, "character" + suffix + "Model", character.Model);
            AddOptionalValue(configNode, "character" + suffix + "Image", character.Image);
            AddOptionalValue(configNode, "character" + suffix + "Animation", character.Animation);
            if (character.SourceMode == PortraitSourceMode.Kerbal)
            {
                configNode.AddValue("character" + suffix + "Kerbal", string.IsNullOrEmpty(character.KerbalSelector) ? "true" : character.KerbalSelector);
            }
            configNode.AddValue("character" + suffix + "Gender", character.KerbalGender);
            if (character.CrewIndex != 0)
            {
                configNode.AddValue("character" + suffix + "CrewIndex", character.CrewIndex);
            }
            foreach (string excludeName in character.ExcludeNames)
            {
                AddOptionalValue(configNode, "character" + suffix + "ExcludeName", excludeName);
            }
            configNode.AddValue("character" + suffix + "Color", EncodeColor(character.Color));
        }

        private static string EncodeColor(Color color)
        {
            int a = (int)(color.a * 255f);
            int r = (int)(color.r * 255f);
            int g = (int)(color.g * 255f);
            int b = (int)(color.b * 255f);
            return string.Format("#{0:X2}{1:X2}{2:X2}{3:X2}", a, r, g, b);
        }

        private static void AddOptionalValue(ConfigNode configNode, string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                configNode.AddValue(key, value);
            }
        }

        private static CharacterConfig LoadRuntimeCharacter(ConfigNode configNode, string suffix)
        {
            string name = ConfigNodeUtil.ParseValue<string>(configNode, "character" + suffix + "Name", (string)null);
            string model = ConfigNodeUtil.ParseValue<string>(configNode, "character" + suffix + "Model", (string)null);
            string image = ConfigNodeUtil.ParseValue<string>(configNode, "character" + suffix + "Image", (string)null);
            string animation = ConfigNodeUtil.ParseValue<string>(configNode, "character" + suffix + "Animation", (string)null);
            string kerbalSelector = ConfigNodeUtil.ParseValue<string>(configNode, "character" + suffix + "Kerbal", (string)null);
            ProtoCrewMember.Gender kerbalGender = ConfigNodeUtil.ParseValue<ProtoCrewMember.Gender>(configNode, "character" + suffix + "Gender", ProtoCrewMember.Gender.Male);
            int crewIndex = ConfigNodeUtil.ParseValue<int>(configNode, "character" + suffix + "CrewIndex", 0);
            List<string> excludeNames = ConfigNodeUtil.ParseValue<List<string>>(configNode, "character" + suffix + "ExcludeName", new List<string>());
            bool kerbal = !string.IsNullOrEmpty(kerbalSelector) && !kerbalSelector.Equals("false", StringComparison.OrdinalIgnoreCase);
            bool hasAny = !string.IsNullOrEmpty(name) || !string.IsNullOrEmpty(model) ||
                          !string.IsNullOrEmpty(image) || !string.IsNullOrEmpty(animation) || !string.IsNullOrEmpty(kerbalSelector) ||
                          configNode.HasValue("character" + suffix + "Gender") || configNode.HasValue("character" + suffix + "CrewIndex") ||
                          configNode.HasValue("character" + suffix + "ExcludeName") || configNode.HasValue("character" + suffix + "Color");
            if (!hasAny)
            {
                return null;
            }

            CharacterConfig character = new CharacterConfig
            {
                Name = name,
                HasExplicitName = !string.IsNullOrEmpty(name),
                Model = model,
                Image = image,
                Animation = animation,
                SourceMode = kerbal ? PortraitSourceMode.Kerbal : (!string.IsNullOrEmpty(image) ? PortraitSourceMode.Image : PortraitSourceMode.Instructor),
                KerbalSelector = kerbalSelector,
                KerbalGender = kerbalGender,
                CrewIndex = crewIndex,
                Color = ConfigNodeUtil.ParseValue<Color>(configNode, "character" + suffix + "Color", Color.white)
            };
            character.ExcludeNames.AddRange(excludeNames.Where(excludeName => !string.IsNullOrEmpty(excludeName)));
            return character;
        }
    }

}

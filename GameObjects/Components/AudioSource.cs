using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using TCEngine.GameObjects;
using TCEngine.Timing;

namespace TCEngine.GameObjects.Components
{
    /// <summary>
    /// Component for playing audio sounds for a <see cref="GameObject"/><br/>
    /// </summary>
    public class AudioSource : Component, IUpdatableComponent
    {
        /// <summary>
        /// The <see cref="Raylib_cs.Sound"/> to be played.
        /// </summary>
        public Sound Sound;
        
        private float volume = 1.0f;
        /// <summary>
        /// The volume to play <see cref="Sound"/> at.
        /// </summary>
        public float Volume
        {
            get => volume;
            set
            {
                volume = value;
                Raylib.SetSoundVolume(Sound, volume);
            }
        }
        private float pitch = 1.0f;
        /// <summary>
        /// The pitch to play <see cref="Sound"/> at.
        /// </summary>
        public float Pitch
        {
            get => pitch;
            set
            {
                pitch = value;
                SetPitch(pitch);
            }
        }
        /// <summary>
        /// Whether to repeat <see cref="Sound"/> upon finishing.
        /// </summary>
        public bool Loop { get; set; } = false;
        private readonly bool playImmediately;

        /// <summary>
        /// Whether the audio should be directional.<br/>
        /// Note that audio can only pan left and right, not up and down.
        /// </summary>
        public bool DirectionalAudio { get; set; } = false;

        /// <summary>
        /// Whether the audio volume should fade with distance from the listener.
        /// </summary>
        public bool FadeWithDistance { get; set; } = false;

        private bool useUnscaledTime = false;
        /// <summary>
        /// Whether the audio playback should be affected by the game's time scale.<br/>
        /// If true, the audio will play at its normal speed regardless of the time scale.
        /// </summary>
        public bool UseUnscaledTime {
            get => useUnscaledTime;
            set
            {
                useUnscaledTime = value;
                SetPitch(Pitch);
            }
        }

        /// <summary>
        /// The maximum distance at which the audio will be heard. Beyond this distance, the audio will not be heard.<br/>
        /// Only used if <see cref="FadeWithDistance"/> is true.
        /// </summary>
        public float MaxDistance { get; set; } = 1000f; // Maximum distance for full fade

        /// <summary>
        /// Creates an AudioSource component for playing sounds on a <see cref="GameObject"/><br/>
        /// </summary>
        /// <param name="owner">The <see cref="GameObject"/> the audio originates from</param>
        /// <param name="sound">The <see cref="Raylib_cs.Sound"/> to be played</param>
        /// <param name="volume">The volume to play <paramref name="sound"/> at</param>
        /// <param name="pitch">The pitch to play <paramref name="sound"/> at</param>
        /// <param name="loop">Replay the sound immediately after it is finished</param>
        /// <param name="playImmediately">Play the sound as soon as the component is attached to <paramref name="owner"/></param>
        public AudioSource(GameObject owner, Sound sound, float volume = 1.0f, float pitch = 1.0f, bool loop = false, bool playImmediately = false)
            : base(owner)
        {
            Sound = sound;
            Volume = volume;
            Pitch = pitch;
            Loop = loop;
            this.playImmediately = playImmediately;
        }
        /// <summary>
        /// Called when the <see cref="AudioSource"/> is attached to a <see cref="GameObject"/>.
        /// </summary>
        protected override void OnAttach()
        {
            if (playImmediately)
            {
                Play();
            }
        }
        /// <summary>
        /// Play the audio to the default audio device.
        /// </summary>
        public void Play()
        {
            Enabled = true;
            if (!Raylib.IsAudioDeviceReady())
            {
                Debug.LogWarning("Audio device is not ready. Cannot play sound. Please ensure initAudio is passed as true to Screen.CreateScreen.");
                return;
            }
            Raylib.PlaySound(Sound);
        }
        /// <summary>
        /// Forcefully stops the sound from playing.
        /// </summary>
        public void Stop()
        {
            Enabled = false;
            Raylib.StopSound(Sound);
        }
        /// <summary>
        /// Update the AudioSource component to check if looping requires a refresh of the sound
        /// </summary>
        public void Update()
        {
            if (Enabled && Loop && !Raylib.IsSoundPlaying(Sound))
            {
                Play();
            }
            if (DirectionalAudio || FadeWithDistance)
            {
                CheckOwnerTransform();
                CheckListenerTransform();
            }
            if (Enabled)
            {
                Transform? ownerTransform = Owner?.GetComponent<Transform>(false);
                if (DirectionalAudio || FadeWithDistance)
                {
                    if (ownerTransform == null)
                    {
                        Debug.LogError($"({Owner?.GetType().Name}) AudioSource requires Transform for directional audio and fading with distance. Please ensure the GameObject has a Transform component.");
                        DirectionalAudio = false;
                        FadeWithDistance = false;
                        return;
                    }
                    if (AudioListener.ActiveListener?.ownerTransform == null)
                    {
                        Debug.LogError($"(AudioListener) ActiveListener requires Transform for directional audio and fading with distance. Please ensure the AudioListener has a Transform component.");
                        DirectionalAudio = false;
                        FadeWithDistance = false;
                        return;
                    }
                    Vector2 sourcePosition = ownerTransform.Position;
                    Vector2 listenerPosition = AudioListener.ActiveListener.ownerTransform.Position;
                    if (FadeWithDistance)
                    {
                        float distance = Vector2.Distance(sourcePosition, listenerPosition);
                        // Assuming a simple linear fade with distance for demonstration purposes
                        float volumeFactor = Math.Max(0, 1 - (distance / MaxDistance));
                        Raylib.SetSoundVolume(Sound, Volume * volumeFactor);
                    }
                    if (DirectionalAudio)
                    {
                        float pan = 0.5f + 0.5f * Math.Clamp((listenerPosition.X - sourcePosition.X) / 500f, -1f, 1f); // Simple left-right panning
                        Raylib.SetSoundPan(Sound, pan);
                    }
                }
                if (!FadeWithDistance)
                    Raylib.SetSoundVolume(Sound, Volume);
                if (!DirectionalAudio)
                    Raylib.SetSoundPan(Sound, 0.5f);
            }
        }
        private void CheckOwnerTransform()
        {
            if (!DirectionalAudio && !FadeWithDistance)
            {
                return;
            }
            Transform? ownerTransform = Owner?.GetComponent<Transform>(false);
            if (ownerTransform == null)
            {
                if (DirectionalAudio)
                {
                    Debug.LogError($"({Owner?.GetType().Name}) AudioSource requires Transform for directional audio. Disabling directional audio.");
                    DirectionalAudio = false;
                }
                else if (FadeWithDistance)
                {
                    Debug.LogError($"({Owner?.GetType().Name}) AudioSource requires Transform for fading with distance. Disabling fade with distance.");
                    FadeWithDistance = false;
                }
            }
        }
        private void CheckListenerTransform()
        {
            if (!DirectionalAudio && !FadeWithDistance)
            {
                return;
            }
            if (AudioListener.ActiveListener == null)
            {
                Debug.LogError("No active AudioListener found. Please ensure an AudioListener is attached to a GameObject in the scene.");
                DirectionalAudio = false;
                FadeWithDistance = false;
                return;
            }
            if (AudioListener.ActiveListener.ownerTransform == null)
            {
                Debug.LogError("AudioListener requires Transform for directional audio and fading with distance. Please ensure an AudioListener is attached to a GameObject with a Transform.");
                DirectionalAudio = false;
                FadeWithDistance = false;
            }
        }
        private void SetPitch(float pitch)
        {
            float adjustedPitch = UseUnscaledTime ? pitch : pitch * Time.TimeScale;
            Debug.LogInfo("Adjusted pitch for AudioSource: " + adjustedPitch);
            Raylib.SetSoundPitch(Sound, adjustedPitch);
        }
        internal void UpdateSoundPitch()
        {
            Debug.LogInfo($"AudioSource.UpdateSoundPitch() for {Owner?.GetType().Name}");
            SetPitch(Pitch);
        }
    }
}

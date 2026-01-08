using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;
using TCEngine.GameObjects;

namespace TCEngine.Components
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
        /// <summary>
        /// The volume to play <see cref="Sound"/> at.
        /// </summary>
        public float Volume { get; set; } = 1.0f;
        /// <summary>
        /// The pitch to play <see cref="Sound"/> at.
        /// </summary>
        public float Pitch { get; set; } = 1.0f;
        /// <summary>
        /// Whether to repeat <see cref="Sound"/> upon finishing.
        /// </summary>
        public bool Loop { get; set; } = false;
        private readonly bool playImmediately;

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
            Raylib.SetSoundVolume(Sound, Volume);
            Raylib.SetSoundPitch(Sound, Pitch);
            this.playImmediately = playImmediately;
        }
        /// <summary>
        /// Called when the <see cref="AudioSource"/> is attached to a <see cref="GameObject"/>.
        /// </summary>
        protected override void OnAttach()
        {
            base.OnAttach();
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
                Debug.LogWarning("Audio device is not ready. Cannot play sound.");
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
        }
    }
}

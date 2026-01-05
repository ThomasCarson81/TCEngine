using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;
using TCEngine.GameObjects;

namespace TCEngine.Components
{
    public class AudioSource : Component, IUpdatableComponent
    {
        public Sound Sound;
        public float Volume { get; set; } = 1.0f;
        public float Pitch { get; set; } = 1.0f;
        public bool Loop { get; set; } = false;

        public AudioSource(GameObject owner, Sound sound, float volume = 1.0f, float pitch = 1.0f, bool loop = false, bool playImmediately = false)
            : base(owner)
        {
            Sound = sound;
            Volume = volume;
            Pitch = pitch;
            Loop = loop;
            Raylib.SetSoundVolume(Sound, Volume);
            Raylib.SetSoundPitch(Sound, Pitch);
            if (playImmediately)
            {
                Play();
            }
        }
        protected override void OnAttach()
        {
            base.OnAttach();
        }
        public void Play()
        {
            Enabled = true;
            Debug.LogInfo($"Playing sound");
            if (!Raylib.IsAudioDeviceReady())
            {
                Debug.LogWarning("Audio device is not ready. Cannot play sound.");
                return;
            }
            Raylib.PlaySound(Sound);
        }
        public void Stop()
        {
            Enabled = false;
            Raylib.StopSound(Sound);
        }

        public void Update()
        {
            if (Enabled && Loop && !Raylib.IsSoundPlaying(Sound))
            {
                Play();
            }
        }
    }
}

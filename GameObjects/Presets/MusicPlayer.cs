using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;
using TCEngine.GameObjects.Components;
using TCEngine.SceneManagement;

namespace TCEngine.GameObjects.Presets
{
    /// <summary>
    /// A class that represents a music player in the game.
    /// </summary>
    public class MusicPlayer : GameObject
    {

        /// <summary>
        /// The <see cref="AudioSource"/> component that handles the music playback.
        /// </summary>
        public AudioSource Source { get; set; }
        /// <summary>
        /// Initializes a new instance of the <see cref="MusicPlayer"/> class.
        /// </summary>
        /// <param name="scene">The scene to which the music player belongs.</param>
        /// <param name="music">The sound to play as music.</param>
        /// <param name="volume">The volume of the music.</param>
        /// <param name="pitch">The pitch of the music.</param>
        /// <param name="loop">Whether the music should loop.</param>
        /// <param name="playImmediately">Whether the music should play immediately.</param>
        public MusicPlayer(Scene scene, Sound music, float volume = 1f, float pitch = 1f, bool loop = true, bool playImmediately = true) : base(scene, true, false, false)
        {
            Source = new(this, music, volume, pitch, loop, playImmediately);
        }
    }
}

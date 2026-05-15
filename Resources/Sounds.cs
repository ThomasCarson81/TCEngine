using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.Resources
{
    /// <summary>
    /// A class for managing sound resources automatically.<br/>
    /// It loads sounds from disk and keeps track of them, so that they can be unloaded when no longer needed.<br/>
    /// It also prevents loading the same sound multiple times, by returning the already loaded sound if it exists.
    /// </summary>
    public sealed class Sounds : IResourceManager<Sound>
    {
        private static readonly Dictionary<string, Sound> sounds = new();

        /// <summary>
        /// Loads a new sound into memory, or retrieves an already loaded sound if it exists.<br/>
        /// </summary>
        /// <param name="path">The file path of the sound.</param>
        /// <returns>The sound from the file.</returns>
        public static Sound Load(string path)
        {
            if (sounds.TryGetValue(path, out Sound value))
                return value;
            Sound sound = Raylib.LoadSound(path);
            sounds.Add(path, sound);
            return sound;
        }

        /// <summary>
        /// Unloads a sound previously loaded using <see cref="Load(string)"/>.<br/>
        /// After a sound is unloaded, it should not be used anymore, and a new sound should be loaded if needed again.<br/>
        /// </summary>
        /// <param name="path">The file path used when loading the sound.</param>
        /// <remarks>If the sound is not found in the cache, an error is logged and no action is
        /// taken.</remarks>
        public static void Unload(string path)
        {
            if (sounds.TryGetValue(path, out Sound value))
            {
                Raylib.UnloadSound(value);
                sounds.Remove(path);
            }
            else
            {
                Debug.LogError($"Sound at path {path} not found in resources.");
            }
        }

        /// <summary>
        /// Unloads all sounds managed by this class, and clears the cache.<br/>
        /// This is called automatically when the engine is shutting down, but can also be called manually if needed to free up memory.
        /// </summary>
        public static void UnloadAll()
        {
            foreach (Sound sound in sounds.Values)
            {
                Raylib.UnloadSound(sound);
            }
            sounds.Clear();
        }
    }
}

using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.Resources
{
    /// <summary>
    /// A class for managing font resources automatically.<br/>
    /// It loads fonts from disk and keeps track of them, so that they can be unloaded when no longer needed.<br/>
    /// It also prevents loading the same font multiple times, by returning the already loaded font if it exists.
    /// </summary>
    public class Fonts : IResourceManager<Font>
    {
        private static Dictionary<string, Font> fonts = new();

        /// <summary>
        /// Loads a new font into memory, or retrieves an already loaded font if it exists.<br/>
        /// </summary>
        /// <param name="path">The file path of the font.</param>
        /// <returns>The font from the file.</returns>
        public static Font Load(string path)
        {
            if (fonts.TryGetValue(path, out Font value))
                return value;
            Font font = Raylib.LoadFont(path);
            fonts.Add(path, font);
            return font;
        }

        /// <summary>
        /// Unloads a font previously loaded using <see cref="Load(string)"/>.<br/>
        /// After a font is unloaded, it should not be used anymore, and a new font should be loaded if needed again.<br/>
        /// </summary>
        /// <param name="path">The file path used when loading the font.</param>
        /// <remarks>If the font is not found in the cache, an error is logged and no action is
        /// taken.</remarks>
        public static void Unload(string path)
        {
            if (fonts.TryGetValue(path, out Font value))
            {
                Raylib.UnloadFont(value);
                fonts.Remove(path);
            }
            else
            {
                Debug.LogError($"Font at path {path} not found in resources.");
            }
        }

        /// <summary>
        /// Unloads all fonts managed by this class, and clears the cache.<br/>
        /// This is called automatically when the engine is shutting down, but can also be called manually if needed to free up GPU memory.
        /// </summary>
        public static void UnloadAll()
        {
            foreach (Font font in fonts.Values)
            {
                Raylib.UnloadFont(font);
            }
            fonts.Clear();
        }
    }
}

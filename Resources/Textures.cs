using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.Resources
{
    /// <summary>
    /// A class for managing texture resources automatically.<br/>
    /// It loads textures from disk and keeps track of them, so that they can be unloaded when no longer needed.<br/>
    /// It also prevents loading the same texture multiple times, by returning the already loaded texture if it exists.
    /// </summary>
    public sealed class Textures : IResourceManager<Texture2D>
    {
        private static Dictionary<string, Texture2D> textures = new();

        /// <summary>
        /// Loads a new texture into GPU memory, or retrieves an already loaded texture if it exists.<br/>
        /// </summary>
        /// <param name="path">The file path of the texture.</param>
        /// <returns>The texture from the file.</returns>
        public static Texture2D Load(string path)
        {
            if (textures.TryGetValue(path, out Texture2D value))
                return value;
            Texture2D texture = Raylib.LoadTexture(path);
            textures.Add(path, texture);
            return texture;
        }

        /// <summary>
        /// Unloads a texture previously loaded using <see cref="Load(string)"/>.<br/>
        /// After a texture is unloaded, it should not be used anymore, and a new texture should be loaded if needed again.<br/>
        /// </summary>
        /// <param name="path">The file path used when loading the texture.</param>
        /// /// <remarks>If the texture is not found in the cache, an error is logged and no action is
        /// taken.</remarks>
        public static void Unload(string path)
        {
            if (textures.TryGetValue(path, out Texture2D value))
            {
                Raylib.UnloadTexture(value);
                textures.Remove(path);
            }
            else
            {
                Debug.LogError($"Texture at path {path} not found in resources.");
            }
        }

        /// <summary>
        /// Unloads all textures managed by this class, and clears the cache.<br/>
        /// This is called automatically when the engine is shutting down, but can also be called manually if needed to free up GPU memory.
        /// </summary>
        public static void UnloadAll()
        {
            foreach (Texture2D texture in textures.Values)
            {
                Raylib.UnloadTexture(texture);
            }
            textures.Clear();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.Resources
{
    /// <summary>
    /// This class allows you to load and unload multiple texture resources at once,<br/>
    /// which can be useful for managing related textures in a game or application.<br/>
    /// Each texture resource is identified by its file path, and the group can be loaded or unloaded as needed to optimize memory usage.
    /// </summary>
    public class TextureGroup : ResourceGroup
    {
        /// <summary>
        /// Loads all the textures in the <see cref="TextureGroup"/>
        /// </summary>
        public override void LoadAll()
        {
            foreach (string path in Paths)
            {
                Textures.Load(path);
            }
        }

        /// <summary>
        /// Unloads all the textures in the <see cref="TextureGroup"/>
        /// </summary>
        public override void UnloadAll()
        {
            foreach (string path in Paths)
            {
                Textures.Unload(path);
            }
        }
    }
}

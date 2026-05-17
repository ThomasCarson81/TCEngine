using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.Resources
{
    /// <summary>
    /// This class allows you to load and unload multiple font resources at once,<br/>
    /// which can be useful for managing related fonts in a game or application.<br/>
    /// Each font resource is identified by its file path, and the group can be loaded or unloaded as needed to optimize memory usage.
    /// </summary>
    public class FontGroup : ResourceGroup
    {
        /// <summary>
        /// Loads all the fonts in the <see cref="FontGroup"/>
        /// </summary>
        public override void LoadAll()
        {
            foreach (string path in Paths)
            {
                Textures.Load(path);
            }
        }

        /// <summary>
        /// Unloads all the fonts in the <see cref="FontGroup"/>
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

using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.Resources
{
    /// <summary>
    /// This class allows you to load and unload multiple sound resources at once,<br/>
    /// which can be useful for managing related sounds in a game or application.<br/>
    /// Each sound resource is identified by its file path, and the group can be loaded or unloaded as needed to optimize memory usage.
    /// </summary>
    public class SoundGroup : ResourceGroup
    {
        /// <summary>
        /// Loads all the sounds in the <see cref="SoundGroup"/>
        /// </summary>
        public override void LoadAll()
        {
            foreach (string path in Paths)
            {
                Sounds.Load(path);
            }
        }

        /// <summary>
        /// Unloads all the sounds in the <see cref="SoundGroup"/>
        /// </summary>
        public override void UnloadAll()
        {
            foreach (string path in Paths)
            {
                Sounds.Unload(path);
            }
        }
    }
}

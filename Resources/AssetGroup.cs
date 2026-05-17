using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.Resources
{
    /// <summary>
    /// A class for managing game assets together in groups, so that they can be loaded and unloaded together.<br/>
    /// Adding resources to a group does not automatically load them, but they will be loaded and unloaded together when the group is loaded or unloaded.<br/>
    /// </summary>
    public class AssetGroup
    {
        /// <summary>
        /// The textures in the <see cref="AssetGroup"/>
        /// </summary>
        public TextureGroup Textures { get; private set; }
        /// <summary>
        /// The sounds in the <see cref="AssetGroup"/>
        /// </summary>
        public SoundGroup Sounds { get; private set; }

        /// <summary>
        /// The fonts in the <see cref="AssetGroup"/>
        /// </summary>
        public FontGroup Fonts { get; private set; }

        /// <summary>
        /// Creates a new asset group, which can be used to manage multiple resources together.<br/>
        /// Adding resources to a group does not automatically load them, but they will be loaded and unloaded together when the group is loaded or unloaded.<br/>
        /// </summary>
        public AssetGroup()
        {
            Textures = new TextureGroup();
            Sounds = new SoundGroup();
            Fonts = new FontGroup();
        }

        /// <summary>
        /// Loads all resources in the group.<br/>
        /// If a resource is already loaded, it will not be loaded again, but it will still be unloaded when the group is unloaded.<br/>
        /// </summary>
        public void LoadAll()
        {
            Textures.LoadAll();
            Sounds.LoadAll();
            Fonts.LoadAll();
        }

        /// <summary>
        /// Unloads all resources in the group.<br/>
        /// If a resource is not loaded, an error is logged and no action is taken on it.<br/>
        /// </summary>
        public void UnloadAll()
        {
            Textures.UnloadAll();
            Sounds.UnloadAll();
            Fonts.UnloadAll();
        }
    }
}

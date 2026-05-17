using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.Resources
{
    /// <summary>
    /// Base class for grouping resources together.<br/>
    /// This allows for easier management of related resources, such as loading and unloading them together.<br/>
    /// Adding and removing resources from the group is handled, but child classes must provide their own load/unload logic.<br/>
    /// </summary>
    public abstract class ResourceGroup
    {
        /// <summary>
        /// The paths to the resources in this group. The specific type of resource is determined by the child class implementation.<br/>
        /// </summary>
        public List<string> Paths { get; private set; }

        /// <summary>
        /// Constructor initializes the Paths list. Child classes can add paths to this list as needed.<br/>
        /// </summary>
        public ResourceGroup()
        {
            Paths = [];
        }

        /// <summary>
        /// Adds a resource path to the group. The specific type of resource is determined by the child class implementation.<br/>
        /// </summary>
        /// <param name="path">The file path to the resource.</param>
        public void Add(string path)
        {
            Paths.Add(path);
        }
        /// <summary>
        /// Removes a resource path from the group. The specific type of resource is determined by the child class implementation.<br/>
        /// </summary>
        /// <param name="path">The file path to the resource.</param>
        public void Remove(string path)
        {
            if (!Paths.Remove(path))
            {
                Debug.LogError($"Resource at path {path} not found in resource group.");
            }
        }

        /// <summary>
        /// Loads all resources in the group.<br/>
        /// Loading logic is determined by the child class implementation.<br/>
        /// </summary>
        public abstract void LoadAll();

        /// <summary>
        /// Unloads all resources in the group. The specific type of resource is determined by the child class implementation.<br/>
        /// Unloading logic is determined by the child class implementation.<br/>
        /// </summary>
        public abstract void UnloadAll();
    }
}

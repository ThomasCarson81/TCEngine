using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.Resources
{
    internal interface IResourceManager<T>
    {
        public static abstract T Load(string path);
        public static abstract void Unload(string path);
        public static abstract void UnloadAll();
    }
}

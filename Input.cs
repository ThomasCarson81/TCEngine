using System;
using System.Collections.Generic;
using System.Text;
using Raylib_cs;

namespace TCEngine.Input
{
    public class KeyBind
    {
        private MultiKeyBindMode mode;
        private List<KeyboardKey> binds;
        
        public List<KeyboardKey> Binds
        {
            get => binds;
            set => binds = value;
        }
        public MultiKeyBindMode Mode
        {
            get => mode;
            set => mode = value;
        }

        public KeyBind(params KeyboardKey[] keys)
        {
            binds = [.. keys];
        }

        public bool IsDown()
        {
            return  (mode == MultiKeyBindMode.Any) ? IsAnyDown() :  IsAllDown();
        }
        public bool IsPressed()
        {
            return (mode == MultiKeyBindMode.Any) ? IsAnyPressed() : IsAllPressed();
        }
        private bool IsAllDown()
        {
            foreach (var key in binds)
            {
                if (!Raylib.IsKeyDown(key))
                    return false;
            }
            return true;
        }
        private bool IsAnyDown()
        {
            foreach (var key in binds)
            {
                if (Raylib.IsKeyDown(key))
                    return true;
            }
            return false;
        }
        private bool IsAllPressed()
        {
            foreach (var key in binds)
            {
                if (!Raylib.IsKeyPressed(key))
                    return false;
            }
            return true;
        }
        private bool IsAnyPressed()
        {
            foreach (var key in binds)
            {
                if (Raylib.IsKeyPressed(key))
                    return true;
            }
            return false;
        }
    }
    public class KeyBindGroup
    {
        private List<KeyBind> keyBinds;
        public List<KeyBind> KeyBinds
        {
            get => keyBinds;
            set => keyBinds = value;
        }
        public KeyBindGroup(params KeyBind[] binds)
        {
            keyBinds = [.. binds];
        }

        public bool IsAllDown()
        {
            foreach (var keyBind in keyBinds)
            {
                if (!keyBind.IsDown())
                    return false;
            }
            return true;
        }
        public bool IsAnyDown()
        {
            foreach (var keyBind in keyBinds)
            {
                if (keyBind.IsDown())
                    return true;
            }
            return false;
        }
        public bool IsAllUp()
        {
            foreach (var keyBind in keyBinds)
            {
                if (keyBind.IsDown())
                    return false;
            }
            return true;
        }
        public bool IsAnyUp()
        {
            foreach (var keyBind in keyBinds)
            {
                if (!keyBind.IsDown())
                    return true;
            }
            return false;
        }

    }
    public enum MultiKeyBindMode
    {
        All,
        Any
    }
}

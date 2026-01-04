using System;
using System.Collections.Generic;
using System.Text;
using Raylib_cs;

namespace TCEngine.Input
{
    /// <summary>
    /// Represents a key binding that can consist of multiple keys and supports different modes for checking key states.
    /// </summary>
    public class KeyBind
    {
        private MultiBindMode mode;
        private List<KeyboardKey> binds;

        /// <summary>
        /// The list of keys associated with this key binding.<br/>
        /// Keys can be bound to many KeyBinds.
        /// </summary>
        public List<KeyboardKey> Binds
        {
            get => binds;
            set => binds = value;
        }
        /// <summary>
        /// The mode that determines how multiple keys are evaluated.<br/>
        /// If set to Any, the KeyBind is considered active if any of the keys are pressed or down.<br/>
        /// If set to All, all keys must be pressed or down for the KeyBind to be active.<br/>
        /// If only one key is bound, the mode has no effect.
        /// </summary>
        public MultiBindMode Mode
        {
            get => mode;
            set => mode = value;
        }
        /// <summary>
        /// Initializes a new instance of the KeyBind class with the specified keys.
        /// </summary>
        /// <param name="keys">The keys used to trigger this KeyBind</param>
        public KeyBind(params KeyboardKey[] keys)
        {
            binds = [.. keys];
        }

        /// <summary>
        /// Checks if the key bind is currently held down based on the specified mode.
        /// </summary>
        /// <returns>True if the key bind is down, false otherwise.</returns>
        public bool IsDown()
        {
            return  (mode == MultiBindMode.Any) ? IsAnyDown() :  IsAllDown();
        }
        /// <summary>
        /// Checks if the key bind has been pressed on this frame based on the specified mode.
        /// </summary>
        /// <returns>True if the key bind was pressed on this frame, false otherwise.</returns>
        public bool IsPressed()
        {
            return (mode == MultiBindMode.Any) ? IsAnyPressed() : IsAllPressed();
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
    /// <summary>
    /// Represents a group of KeyBinds that can be evaluated together.
    /// </summary>
    public class KeyBindGroup
    {
        private List<KeyBind> keyBinds;
        /// <summary>
        /// The list of KeyBinds in this group.
        /// </summary>
        public List<KeyBind> KeyBinds
        {
            get => keyBinds;
            set => keyBinds = value;
        }
        public KeyBindGroup(params KeyBind[] binds)
        {
            keyBinds = [.. binds];
        }

        /// <summary>
        /// Checks if all KeyBinds in the group are currently held down.
        /// </summary>
        /// <returns>True if all KeyBinds are down, false otherwise.</returns>
        public bool IsAllDown()
        {
            foreach (var keyBind in keyBinds)
            {
                if (!keyBind.IsDown())
                    return false;
            }
            return true;
        }
        /// <summary>
        /// Checks if any KeyBind in the group is currently held down.
        /// </summary>
        /// <returns>True if any KeyBind is down, false otherwise</returns>
        public bool IsAnyDown()
        {
            foreach (var keyBind in keyBinds)
            {
                if (keyBind.IsDown())
                    return true;
            }
            return false;
        }
        /// <summary>
        /// Checks if all KeyBinds in the group are currently up. (not pressed)
        /// </summary>
        /// <returns>True if all KeyBinds are up, false otherwise</returns>
        public bool IsAllUp()
        {
            foreach (var keyBind in keyBinds)
            {
                if (keyBind.IsDown())
                    return false;
            }
            return true;
        }
        /// <summary>
        /// Checks if any KeyBind in the group is currently up. (not pressed)
        /// </summary>
        /// <returns>True if any KeyBind is up, false otherwise</returns>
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
    /// <summary>
    /// Specifies the mode for evaluating multiple key bindings. <br/>
    /// All: All keys must be pressed or down for the KeyBind to be active.<br/>
    /// Any: Any key being pressed or down will activate the KeyBind.
    /// </summary>
    public enum MultiBindMode
    {
        All,
        Any
    }

    public class MouseBind
    {
        private MultiBindMode mode;
        private List<MouseButton> binds;

        /// <summary>
        /// The list of buttons associated with this mouse button binding.<br/>
        /// Buttons can be bound to many MouseBinds.
        /// </summary>
        public List<MouseButton> Binds
        {
            get => binds;
            set => binds = value;
        }
        /// <summary>
        /// The mode that determines how multiple buttons are evaluated.<br/>
        /// If set to Any, the MouseBind is considered active if any of the buttons are pressed or down.<br/>
        /// If set to All, all buttons must be pressed or down for the MouseBind to be active.<br/>
        /// If only one button is bound, the mode has no effect.
        /// </summary>
        public MultiBindMode Mode
        {
            get => mode;
            set => mode = value;
        }
        /// <summary>
        /// Initializes a new instance of the MouseBind class with the specified buttons.
        /// </summary>
        /// <param name="buttons">The buttons used to trigger this MouseBind</param>
        public MouseBind(params MouseButton[] buttons)
        {
            binds = [.. buttons];
        }

        /// <summary>
        /// Checks if the button bind is currently held down based on the specified mode.
        /// </summary>
        /// <returns>True if the button bind is down, false otherwise.</returns>
        public bool IsDown()
        {
            return (mode == MultiBindMode.Any) ? IsAnyDown() : IsAllDown();
        }
        /// <summary>
        /// Checks if the button bind has been pressed on this frame based on the specified mode.
        /// </summary>
        /// <returns>True if the button bind was pressed on this frame, false otherwise.</returns>
        public bool IsPressed()
        {
            return (mode == MultiBindMode.Any) ? IsAnyPressed() : IsAllPressed();
        }
        private bool IsAllDown()
        {
            foreach (var button in binds)
            {
                if (!Raylib.IsMouseButtonDown(button))
                    return false;
            }
            return true;
        }
        private bool IsAnyDown()
        {
            foreach (var button in binds)
            {
                if (Raylib.IsMouseButtonDown(button))
                    return true;
            }
            return false;
        }
        private bool IsAllPressed()
        {
            foreach (var button in binds)
            {
                if (!Raylib.IsMouseButtonPressed(button))
                    return false;
            }
            return true;
        }
        private bool IsAnyPressed()
        {
            foreach (var button in binds)
            {
                if (Raylib.IsMouseButtonPressed(button))
                    return true;
            }
            return false;
        }
    }

}

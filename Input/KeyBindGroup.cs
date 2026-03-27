namespace TCEngine.Input
{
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
        /// <summary>
        /// A group of <see cref="KeyBind"/>s that can be acted upon simultaneously.
        /// </summary>
        /// <param name="binds">The <see cref="KeyBind"/>s to store in the group.</param>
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
}
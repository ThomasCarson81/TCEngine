namespace TCEngine.Input
{
    /// <summary>
    /// Specifies the mode for evaluating multiple key bindings. <br/>
    /// All: All keys must be pressed or down for the KeyBind to be active.<br/>
    /// Any: Any key being pressed or down will activate the KeyBind.
    /// </summary>
    public enum MultiBindMode
    {
        /// <summary>
        /// <see cref="MultiBindMode"/> for requiring every element in a bind or bind in a group to return the same value.
        /// </summary>
        All,
        /// <summary>
        /// <see cref="MultiBindMode"/> for requiring any one element in a bind or bind in a group to return true.
        /// </summary>
        Any
    }
}
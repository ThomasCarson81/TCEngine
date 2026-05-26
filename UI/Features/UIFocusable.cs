using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.UI.Features
{
    public class UIFocusable
    {
        private bool focused = false;
        public bool Focused
        {
            get { return focused; }
            set
            {
                if (focused != value)
                {
                    focused = value;
                    if (focused)
                        FocusGained?.Invoke(this, EventArgs.Empty);
                    else
                        FocusLost?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public event EventHandler? FocusGained;
        public event EventHandler? FocusLost;
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.UI.Presets
{
    public class NumberInput : TextInput
    {
        public bool AllowNegative
        {
            get
            {
                return AllowedCharacters.Contains('-');
            }
            set
            {
                if (value)
                {
                    if (!AllowNegative)
                        AllowedCharacters.Add('-');
                }
                else
                {
                    AllowedCharacters.Remove('-');
                }
            }
        }
        public bool AllowDecimal
        {
            get
            {
                return AllowedCharacters.Contains('.');
            }
            set
            {
                if (value)
                {
                    if (!AllowDecimal)
                        AllowedCharacters.Add('.');
                }
                else
                {
                    AllowedCharacters.Remove('.');
                }
            }
        }
        //public int? AllowedDecimalPlaces { get; set; }
        public NumberInput() : base()
        {
            AllowedCharacters = [.. "0123456789".ToCharArray()];
        }
    }
}

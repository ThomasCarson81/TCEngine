using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Numerics;
using TCEngine.UI.Features;
using System.Net.Http.Headers;

namespace TCEngine.UI.Presets
{
    public class Slider : UIObject
    {
        public Color BackgroundColor
        {
            get
            {
                Background ??= new UIBackground()
                    {
                        Color = Color.White,
                        CornerRadius = 1
                    };    
                return Background.Color;
            }
            set
            {
                Background ??= new UIBackground()
                {
                    Color = value,
                    CornerRadius = 1
                };
                Background.Color = value;
            }
        }
        public Color NotchColor
        {
            get
            {
                SliderNotch ??= new UISliderNotch()
                {
                    Color = Color.White,
                    Scale = 15
                };
                return SliderNotch.Color;
            }
            set
            {
                SliderNotch ??= new UISliderNotch()
                {
                    Color = value,
                    Scale = 15
                };
                SliderNotch.Color = value;
            }
        }
        public bool Discrete
        {
            get => SliderNotch?.Discrete ?? false;
            set => SliderNotch?.Discrete = value;
        }
        public int DiscreteValues
        {
            get => SliderNotch?.DiscreteValues ?? 2;
            set => SliderNotch?.DiscreteValues = value;
        }
        public bool Horizontal
        {
            get => SliderNotch?.Horizontal ?? false;
            set => SliderNotch?.Horizontal = value;
        }

        public Slider()
        {
            Size = new Vector2(150, 15);
            Clickable = new UIClickable();
            Background = new UIBackground()
            {
                Color = Color.White,
                CornerRadius = 1
            };
            SliderNotch = new UISliderNotch()
            {
                Color = Color.LightGray,
                Scale = 15
            };
        }
    }
}

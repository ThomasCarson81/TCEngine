using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Threading;
using TCEngine;
using TCEngine.Scenes;

namespace TCEngine.UI
{
    /// <summary>
    /// Represents a singular element of a UI in a game.
    /// </summary>
    public abstract class UIObject
    {
        /// <summary>
        /// The <see cref="Rectangle"/> used to draw the <see cref="UIObject"/>
        /// </summary>
        protected Rectangle rect;
        /// <summary>
        /// The colour of the main part of the <see cref="UIObject"/>
        /// </summary>
        protected Color color;
        /// <summary>
        /// Whether to draw a rectangle to the screen.<br/>
        /// Draws in <see cref="color"/>.<br/>
        /// Rectangle is rounded if <see cref="rounded"/> is true.
        /// </summary>
        protected bool drawRect;
        /// <summary>
        /// Whether to draw the rectangle with rounded corners.<br/>
        /// Default rounding is .25f but may be customisable in the future.
        /// </summary>
        protected bool rounded;
        /// <summary>
        /// The <see cref="Font"/> used to render text parts of a <see cref="UIObject"/>
        /// </summary>
        protected Font font = Raylib.GetFontDefault();

        /// <summary>
        /// Whether or not the <see cref="UIObject"/> is being pressed by the user.
        /// </summary>
        protected bool isPressed = false;
        /// <summary>
        /// The delay in seconds between instances of scroll events invoking when the user scrolls on the <see cref="UIObject"/>.<br/>
        /// Set to 0 to invoke on every frame.
        /// </summary>
        protected const float scrollCooldown = 0.01f;
        /// <summary>
        /// The last time the user scrolled on this <see cref="UIObject"/>.<br/>
        /// Used to calculate time since scrolling to check for new scrolls after <see cref="scrollCooldown"/>.
        /// </summary>
        protected float lastScrollTime = -1000;
        /// <summary>
        /// The offset in pixels between text shadow and actual text.<br/>
        /// This is independant of font so this may be updated in the future.
        /// </summary>
        protected const int shadowOffset = 2;

        /// <summary>
        /// The <see cref="Scene"/> this <see cref="UIObject"/> belongs to.
        /// </summary>
        public Scene? OwningScene { get; private set; }
        /// <summary>
        /// Whether this <see cref="UIObject"/> is to be simulated (updated and drawn) by the game.
        /// </summary>
        public bool Enabled { get; set; } = true;
        /// <summary>
        /// The <see cref="Font"/> used to render text parts of a <see cref="UIObject"/>
        /// </summary>
        public Font TextFont
        {
            get { return font; }
            set { font = value; }
        }
        /// <summary>
        /// The default <see cref="Font"/> used to render text parts of all <see cref="UIObject"/>s.<br/>
        /// The <see cref="TextFont"/> property can be used to set a <see cref="Font"/> for an individual <see cref="UIObject"/>
        /// </summary>
        public static Font DefaultFont { get; private set; } = Raylib.GetFontDefault();

        /// <summary>
        /// Invoked when a mouse button is released after having clicked on this <see cref="UIObject"/>.
        /// </summary>
        public event UIEventHandler? OnMouseUp;
        /// <summary>
        /// Invoked when the mouse cursor is on this <see cref="UIObject"/> and a mouse button is pressed.
        /// </summary>
        public event UIEventHandler? OnMouseDown;
        /// <summary>
        /// Invoked when the mouse cursor is on this <see cref="UIObject"/> and a mouse button is pressed and released.
        /// </summary>
        public event UIEventHandler? OnClick;
        /// <summary>
        /// Invoked when the mouse cursor is on this <see cref="UIObject"/> and the mouse wheel is scrolled up.
        /// </summary>
        public event UIEventHandler? OnScrollUp;
        /// <summary>
        /// Invoked when the mouse cursor is on this <see cref="UIObject"/> and the mouse wheel is scrolled down.
        /// </summary>
        public event UIEventHandler? OnScrollDown;

        /// <summary>
        /// An event handler for when a user interacts with a <see cref="UIObject"/> using the mouse.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public delegate void UIEventHandler(object sender, UIEventArgs e);

        /// <summary>
        /// Creates a new instance of a UIObject class.
        /// </summary>
        /// <param name="scene">The <see cref="Scene"/> in which this <see cref="UIObject"/> exists.</param>
        /// <param name="position">The position on the screen this <see cref="UIObject"/> should be rendered.</param>
        /// <param name="size">The size of the <see cref="UIObject"/>'s interactable area on the screen.</param>
        /// <param name="color">The colour the <see cref="UIObject"/> should be rendered in</param>
        /// <param name="rounded">Whether to draw the rectangle with rounded corners.</param>
        public UIObject(Scene scene, Vector2 position, Vector2 size, Color color, bool rounded)
        {
            rect = new Rectangle(position.X, position.Y, size.X, size.Y);
            this.color = color;
            this.rounded = rounded;
            OwningScene = scene;
            OwningScene.AddUIObject(this);
        }
        /// <summary>
        /// Update the <see cref="UIObject"/>, checking for UI Events.
        /// </summary>
        internal void Update()
        {
            Vector2 mousePos = Raylib.GetMousePosition();
            bool hovered = Raylib.CheckCollisionPointRec(mousePos, rect);

            // run checks for every mouse button (not including scroll wheel)
            for (int btn = 0; btn < 7; btn++)
            {
                MouseButton button = (MouseButton)btn;

                if (Raylib.IsMouseButtonPressed(button))
                {
                    if (hovered)
                    {
                        isPressed = true;
                        OnMouseDown?.Invoke(this, new UIEventArgs(button));
                    }
                }

                if (Raylib.IsMouseButtonReleased(button))
                {
                    if (isPressed)
                    {
                        OnMouseUp?.Invoke(this, new UIEventArgs(button));
                        isPressed = false;

                        if (hovered)
                        {
                            OnClick?.Invoke(this, new UIEventArgs(button));
                        }
                    }
                }
            }
            // check for scrolling after mousebuttons
            if (Raylib.GetMouseWheelMoveV() != Vector2.Zero && hovered) // if the mouse wheel moved on this object
            {
                if (Raylib.GetTime() > lastScrollTime + scrollCooldown) // if scroll cooldown is over
                {
                    int scrollDirection = (int)Raylib.GetMouseWheelMoveV().Y;
                    if (scrollDirection > 0) // up
                    {
                        OnScrollUp?.Invoke(this, new UIEventArgs(MouseButton.Middle));
                    }
                    else if (scrollDirection < 0) // down
                    {
                        OnScrollDown?.Invoke(this, new UIEventArgs(MouseButton.Middle));
                    }
                    lastScrollTime = (float)Raylib.GetTime();
                }
            }
            OnUpdate();
        }
        /// <summary>
        /// Called after <see cref="Update"/> checks for UI Events.
        /// </summary>
        public virtual void OnUpdate() { }
        /// <summary>
        /// Draws this <see cref="UIObject"/> to the screen by drawing <see cref="rect"/>.<br/>
        /// If <see cref="drawRect"/> is false, nothing happens.
        /// </summary>
        internal void Draw()
        {
            if (drawRect)
            {    
                if (rounded)
                    Raylib.DrawRectangleRounded(rect, .25f, 60, color);
                else
                    Raylib.DrawRectangleRec(rect, color);
            }
            OnDraw();
        }
        /// <summary>
        /// Called after <see cref="Draw"/> draws the <see cref="UIObject"/> to the screen.
        /// Called regardless if <see cref="Draw"/> actually drew anything.
        /// </summary>
        public virtual void OnDraw() { }
        /// <summary>
        /// Remove this <see cref="UIObject"/> from its <see cref="Scene"/>.
        /// </summary>
        internal void Destroy()
        {
            OwningScene?.RemoveUIObject(this);
        }
        /// <summary>
        /// Called after <see cref="Destroy"/> is finished.
        /// </summary>
        public virtual void OnDestroy() { }
    }

    /// <summary>
    /// Holds data relating to a UI Event.
    /// </summary>
    /// <param name="button"></param>
    public class UIEventArgs(MouseButton button) : EventArgs
    {
        /// <summary>
        /// The <see cref="MouseButton"/> the user interacted with the <see cref="UIObject"/> with.<br/>
        /// In the case of Scroll events, this is set to NULL. (subject to change)
        /// </summary>
        public MouseButton Button { get; } = button;
    }
    /// <summary>
    /// A <see cref="UIObject"/> entirely for rendering text to the screen.
    /// </summary>
    public class Label : UIObject
    {
        /// <summary>
        /// The text to be displayed in the <see cref="Label"/>.
        /// </summary>
        public string Text { get; set; }
        /// <summary>
        /// The font size used for <see cref="Text"/>.
        /// </summary>
        public int FontSize { get; set; }
        /// <summary>
        /// Whether to display <see cref="Text"/> with a black shadow to the bottom right.
        /// </summary>
        public bool TextShadow { get; set; }
        /// <summary>
        /// The space in pixels between each character of <see cref="Text"/>.
        /// </summary>
        public int Spacing { get; set; }
        
        /// <summary>
        /// The colour that <see cref="Text"/> is to be rendered in.
        /// </summary>
        public Color Colour
        {
            get
            {
                return color;
            }
            set
            {
                color = value;
            }
        }

        /// <summary>
        /// Creates a <see cref="Label"/> with the specified parameters.
        /// </summary>
        /// <param name="scene">The <see cref="Scene"/> the <see cref="Label"/> is to exist in.</param>
        /// <param name="text">The text for the <see cref="Label"/> to display.</param>
        /// <param name="position">The position on the screen to display the text. Aligned to the top left.</param>
        /// <param name="size">The size of the interactable area on screen.</param>
        /// <param name="color">The colour that <paramref name="text"/> is to be rendered in.</param>
        /// <param name="fontSize">The font size that <paramref name="text"/> is to be rendered in.</param>
        /// <param name="textShadow">Whether to use text shadows.</param>
        /// <param name="spacing">The spacing in pixels between each character of <paramref name="text"/></param>
        public Label(Scene scene, string text, Vector2 position, Vector2 size, Color color, int fontSize, bool textShadow, int spacing)
            : base(scene, position, size, color, false)
        {
            Text = text;
            FontSize = fontSize;
            TextShadow = textShadow;
            Spacing = spacing;
            drawRect = false; // Labels have no background rectangle
        }
        /// <summary>
        /// Draws the <see cref="Label"/> to the screen.
        /// </summary>
        public override void OnDraw()
        {
            if (TextShadow)
                Raylib.DrawTextPro(TextFont, Text, rect.Position + new Vector2(shadowOffset), Vector2.Zero, 0.0f, FontSize, Spacing, Color.Black);
            Raylib.DrawTextPro(TextFont, Text, rect.Position, Vector2.Zero, 0.0f, FontSize, Spacing, color);
        }
    }
    /// <summary>
    /// A <see cref="UIObject"/> intended to be clicked by the user to perform an action.
    /// </summary>
    public class Button : UIObject
    {
        private bool highlighted = false;
        /// <summary>
        /// Highlight the <see cref="Button"/> when it is clicked by the user.
        /// </summary>
        public bool HighlightOnClick { get; set; }
        /// <summary>
        /// Highlight the <see cref="Button"/> when the user scrolls the mouse wheel on it.
        /// </summary>
        public bool HighlightOnScroll { get; set; }
        
        /// <summary>
        /// The colour the <see cref="Button"/> should return to when it stops being highlighted
        /// </summary>
        protected Color DefaultColor { get; set; }
        /// <summary>
        /// The colour the <see cref="Button"/> should turn when it becomes highlighted. 
        /// </summary>
        public Color HighlightedColor { get; set; }
        /// <summary>
        /// Creates an instance of the <see cref="Button"/> class with the given parameters.
        /// </summary>
        /// <param name="scene">The <see cref="Scene"/> in which this <see cref="Button"/> exists</param>
        /// <param name="position">The position on the screen this <see cref="Button"/> should be rendered.</param>
        /// <param name="size">The size of the <see cref="Button"/>'s interactable area on the screen.</param>
        /// <param name="color">The colour the <see cref="Button"/> should be rendered in</param>
        /// <param name="rounded">Whether to draw the <see cref="Button"/> with rounded corners.</param>
        /// <param name="highlightOnClick">Highlight the <see cref="Button"/> when it is clicked by the user.</param>
        /// <param name="highlightOnScroll">Highlight the <see cref="Button"/> when the user scrolls on it.</param>
        public Button(Scene scene, Vector2 position, Vector2 size, Color color, bool rounded, bool highlightOnClick, bool highlightOnScroll)
            : base(scene, position, size, color, rounded)
        {
            drawRect = true;
            DefaultColor = color;
            HighlightedColor = new Color(Math.Clamp(color.R + 20, 0, 255), Math.Clamp(color.G + 20, 0, 255), Math.Clamp(color.B + 20, 0, 255));
            OnMouseDown += MouseDown;
            OnMouseUp += MouseUp;
            OnScrollUp += Scroll;
            OnScrollDown += Scroll;
            HighlightOnClick = highlightOnClick;
            HighlightOnScroll = highlightOnScroll;
        }
        private void MouseDown(object? sender, UIEventArgs e)
        {
            if (HighlightOnClick)
                Highlight(sender, e);
        }
        private void MouseUp(object? sender, UIEventArgs e)
        {
            if (HighlightOnClick)
                UnHighlight(sender, e);
        }
        private void Highlight(object? sender, UIEventArgs e)
        {
            color = HighlightedColor;
        }
        private void UnHighlight(object? sender, UIEventArgs e)
        {
            color = DefaultColor;
        }
        private void Scroll(object? sender, UIEventArgs e)
        {
            if (HighlightOnScroll)
            {
                Highlight(sender, e);
                highlighted = true;
            }
        }
        /// <summary>
        /// Updates the button, adjusting colour based on highlighting status.
        /// </summary>
        public override void OnUpdate()
        {
            if (Raylib.GetTime() > lastScrollTime + 5 * scrollCooldown && highlighted)
            {
                highlighted = false;
                UnHighlight(this, new(MouseButton.Middle));
            }
        }
    }
    /// <summary>
    /// A <see cref="UIObject"/> intended to be clicked by the user to perform an action, <br/>
    /// while displaying text on the button.
    /// </summary>
    public class TextButton : Button
    {
        /// <summary>
        /// The text to be displayed in the <see cref="Label"/>.
        /// </summary>
        public string Text { get; set; }
        /// <summary>
        /// The font size used for <see cref="Text"/>.
        /// </summary>
        public int FontSize { get; set; }
        /// <summary>
        /// Whether to display <see cref="Text"/> with a black shadow to the bottom right.
        /// </summary>
        public bool TextShadow { get; set; }
        /// <summary>
        /// The space in pixels between each character of <see cref="Text"/>.
        /// </summary>
        public int Spacing { get; set; }
        /// <summary>
        /// The colour that <see cref="Text"/> is to be rendered in.
        /// </summary>
        public Color TextColor { get; set; }

        /// <summary>
        /// Creates an instance of the <see cref="TextButton"/> class with the given parameters.
        /// </summary>
        /// <param name="scene">The <see cref="Scene"/> the <see cref="TextButton"/> is to exist in.</param>
        /// <param name="text">The text for the <see cref="TextButton"/> to display.</param>
        /// <param name="position">The position on the screen to display the text. Aligned to the top left.</param>
        /// <param name="size">The size of the interactable area on screen.</param>
        /// <param name="textColor">The colour that <paramref name="text"/> is to be rendered in.</param>
        /// <param name="fontSize">The font size that <paramref name="text"/> is to be rendered in.</param>
        /// <param name="textShadow">Whether to use text shadows.</param>
        /// <param name="spacing">The spacing in pixels between each character of <paramref name="text"/></param>
        /// <param name="bgColor">The color of the button part behind the text.</param>
        /// <param name="rounded">Whether to draw the <see cref="TextButton"/> with rounded corners.</param>
        /// <param name="highlightOnClick">Highlight the <see cref="TextButton"/> when it is clicked by the user.</param>
        /// <param name="highlightOnScroll">Highlight the <see cref="TextButton"/> when the user scrolls on it.</param>
        public TextButton(Scene scene, string text, Vector2 position, Vector2 size, Color textColor, int fontSize, int spacing, bool textShadow, Color bgColor, bool rounded, bool highlightOnClick, bool highlightOnScroll) 
            : base(scene, position, size, bgColor, rounded, highlightOnClick, highlightOnScroll)
        {
            Text = text;
            TextColor = textColor;
            Spacing = spacing;
            TextShadow = textShadow;
            FontSize = fontSize;
            drawRect = true;
        }
        /// <summary>
        /// Draws the <see cref="TextButton"/> to the screen.
        /// </summary>
        public override void OnDraw()
        {
            Vector2 rectCenter = new(
                rect.X + rect.Width / 2,
                rect.Y + rect.Height / 2
            );
            Vector2 textSize = Raylib.MeasureTextEx(TextFont, Text, FontSize, Spacing);
            Vector2 textPos = new(
                rectCenter.X - textSize.X / 2,
                rectCenter.Y - textSize.Y / 2
            );
            if (TextShadow)
                Raylib.DrawTextPro(TextFont, Text, textPos + new Vector2(shadowOffset), Vector2.Zero, 0.0f, FontSize, Spacing, Color.Black);
            Raylib.DrawTextPro(TextFont, Text, textPos, Vector2.Zero, 0.0f, FontSize, Spacing, TextColor);
        }
    }

    /// <summary>
    /// A <see cref="UIObject"/> intended to be clicked by the user to perform an action, <br/>
    /// while displaying a texture icon on the button.
    /// </summary>
    public class IconButton : Button
    {
        /// <summary>
        /// The texture icon to display on the <see cref="IconButton"/>.
        /// </summary>
        public Texture2D Icon { get; set; }

        /// <summary>
        /// Creates an instance of the <see cref="IconButton"/> class with the given parameters.
        /// </summary>
        /// <param name="scene">The <see cref="Scene"/> the <see cref="IconButton"/> is to exist in.</param>
        /// <param name="position">The position on the screen to display the text. Aligned to the top left.</param>
        /// <param name="size">The size of the interactable area on screen.</param>
        /// <param name="icon">The icon to be rendered on the <see cref="IconButton"/></param>
        /// <param name="color">The color of the button part behind the text.</param>
        /// <param name="rounded">Whether to draw the <see cref="IconButton"/> with rounded corners.</param>
        /// <param name="highlightOnClick">Highlight the <see cref="IconButton"/> when it is clicked by the user.</param>
        /// <param name="highlightOnScroll">Highlight the <see cref="IconButton"/> when the user scrolls on it.</param>
        public IconButton(Scene scene, Vector2 position, Vector2 size, Texture2D icon, Color color, bool rounded, bool highlightOnClick, bool highlightOnScroll)
            : base(scene, position, size, color, rounded, highlightOnClick, highlightOnScroll)
        {
            Icon = icon;
            drawRect = true;
        }
        /// <summary>
        /// Draws the <see cref="IconButton"/> to the screen.<br/>
        /// <see cref="Icon"/> is rendered in the center of the button.
        /// </summary>
        public override void OnDraw()
        {
            Vector2 rectCenter = new(
                rect.X + rect.Width / 2,
                rect.Y + rect.Height / 2
            );
            Vector2 iconCorner = new(
                rectCenter.X - Icon.Width / 2,
                rectCenter.Y - Icon.Height / 2
            );
            Raylib.DrawTextureEx(Icon, iconCorner, 0.0f, 1.0f, Color.White);
        }
    }

}

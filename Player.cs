using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using TCEngine.Scenes;
using TCEngine.GameObjects;
using TCEngine.Input;

namespace TCEngine.Testing
{
    public class Player : GameObject, ISpritesheetAnimated
    {
        static Texture2D spritesheet;
        public Rectangle sourceRect = new(1, 11, 16, 16);
        public Rectangle rect = new(0, 0, 64, 64);
        public static State idle = new();
        public static State walk = new();
        public static State run = new();

        public SpritesheetAnimation upAnimation;
        public SpritesheetAnimation downAnimation;
        public SpritesheetAnimation horizontalAnimation;
        readonly Vector2[] upWalkingAnimationVectors = [new(69, 11), new(86, 11)];
        readonly Vector2[] downWalkingAnimationVectors = [new(01, 11), new(18, 11)];
        readonly Vector2[] horizontalWalkingAnimationVectors = [new(35, 11), new(52, 11)];
        
        StateMachine stateMachine;
        private int speed = 5;

        KeyBind walkLeft = new()
        {
            Binds = [KeyboardKey.A, KeyboardKey.Left],
            Mode = Input.MultiBindMode.Any
        };
        KeyBind walkRight = new()
        {
            Binds = [KeyboardKey.D, KeyboardKey.Right],
            Mode = Input.MultiBindMode.Any
        };
        KeyBind walkUp = new()
        {
            Binds = [KeyboardKey.W, KeyboardKey.Up],
            Mode = Input.MultiBindMode.Any
        };
        KeyBind walkDown = new()
        {
            Binds = [KeyboardKey.S, KeyboardKey.Down],
            Mode = Input.MultiBindMode.Any
        };

        KeyBindGroup walkBinds = new();

        public Player(State initialState, Vector2 position, Scene scene, bool enabled=true, bool visible=true, bool drawDebug=false)
            : base(scene, enabled, visible, drawDebug)
        {
            walk.OnUpdate += WalkUpdate;
            walk.OnEnter += WalkEnter;
            idle.OnUpdate += IdleUpdate;
            idle.OnEnter += IdleEnter;
            walkBinds = new KeyBindGroup()
            {
                KeyBinds = [walkLeft, walkRight, walkUp, walkDown]
            };
            rect.Position = position;
            LoadTextures();
            upAnimation = new SpritesheetAnimation(this, spritesheet, upWalkingAnimationVectors, 0.2f, true);
            downAnimation = new SpritesheetAnimation(this, spritesheet, downWalkingAnimationVectors, 0.2f, true);
            horizontalAnimation = new SpritesheetAnimation(this, spritesheet, horizontalWalkingAnimationVectors, 0.2f, true);
            stateMachine = new StateMachine(initialState);
        }
        public void ChangeSprite(Texture2D spritesheet, Vector2 spritePosition)
        {
            Player.spritesheet = spritesheet;
            sourceRect.Position = spritePosition;
        }
        public void StopAllAnimations()
        {
            upAnimation.Stop();
            downAnimation.Stop();
            horizontalAnimation.Stop();
        }
        public override void Update()
        {
            stateMachine.Update();
        }
        public override void Draw()
        {
            Raylib.DrawTexturePro(spritesheet, sourceRect, rect, new Vector2(0, 0), 0f, Color.White);
        }
        public void IdleUpdate()
        {
            if (walkBinds.IsAnyDown())
            {
                stateMachine.CurrentState = walk;
            }
        }
        public void IdleEnter()
        {
            StopAllAnimations();
            ChangeSprite(spritesheet, new(01, 11)); // idle sprite
        }
        public void WalkUpdate()
        {
            if (walkLeft.IsDown())
            {
                rect.X -= speed;
            }
            if (walkRight.IsDown())
            {
                rect.X += speed;
            }
            if (walkUp.IsDown())
            {
                rect.Y -= speed;
            }
            if (walkDown.IsDown())
            {
                rect.Y += speed;
            }
            if (walkBinds.IsAllUp()) 
            {
                stateMachine.CurrentState = idle;
            }
        }
        public void WalkEnter()
        {
            StopAllAnimations();
            horizontalAnimation.Start();
        }
        public static void LoadTextures()
        {
            Color spritesheetBackground = new(116, 116, 116);
            Color transparent = new(0, 0, 0, 0);
            Image spritesheetImg = Raylib.LoadImage("linkspritesheet.png");
            Raylib.ImageColorReplace(ref spritesheetImg, spritesheetBackground, transparent);
            spritesheet = Raylib.LoadTextureFromImage(spritesheetImg);
            Raylib.UnloadImage(spritesheetImg);
            Raylib.SetTextureFilter(spritesheet, TextureFilter.Point);
        }
    }
}

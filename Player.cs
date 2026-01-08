using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using TCEngine.Scenes;
using TCEngine.GameObjects;
using TCEngine.Input;
using TCEngine.Components;

namespace TCEngine.Testing
{
    internal class Player : GameObject
    {
        static Texture2D spritesheet;
        public Rectangle rect = new(0, 0, 80, 80);
        public Sound walkSound;

        public static State idle = new(PlayerCaps.Walk, PlayerCaps.Crouch, PlayerCaps.Jump, PlayerCaps.Dash);
        public static State walk = new(PlayerCaps.Walk, PlayerCaps.Crouch, PlayerCaps.Jump, PlayerCaps.Dash);
        public static State sprint = new(PlayerCaps.Walk, PlayerCaps.Crouch, PlayerCaps.Jump, PlayerCaps.Dash);
        
        public Components.Transform transform;

        public SpriteRenderer spriteRenderer;
        public SpritesheetAnimator upAnimator;
        public SpritesheetAnimator downAnimator;
        public SpritesheetAnimator horizontalAnimator;
        readonly Vector2[] upWalkingAnimationVectors = [new(69, 11), new(86, 11)];
        readonly Vector2[] downWalkingAnimationVectors = [new(01, 11), new(18, 11)];
        readonly Vector2[] horizontalWalkingAnimationVectors = [new(35, 11), new(52, 11)];

        public AudioSource walkSource;

        public Collider collider;

        readonly StateMachine stateMachine;
        private readonly int speed = 5;
        private Vector2 walkDelta = Vector2.Zero;

        readonly KeyBind walkLeft = new()
        {
            Binds = [KeyboardKey.A, KeyboardKey.Left],
            Mode = MultiBindMode.Any
        };
        readonly KeyBind walkRight = new()
        {
            Binds = [KeyboardKey.D, KeyboardKey.Right],
            Mode = MultiBindMode.Any
        };
        readonly KeyBind walkUp = new()
        {
            Binds = [KeyboardKey.W, KeyboardKey.Up],
            Mode = MultiBindMode.Any
        };
        readonly KeyBind walkDown = new()
        {
            Binds = [KeyboardKey.S, KeyboardKey.Down],
            Mode = MultiBindMode.Any
        };

        readonly KeyBind shakeCam = new()
        {
            Binds = [KeyboardKey.F],
            Mode = MultiBindMode.Any
        };

        readonly KeyBindGroup walkBinds = new();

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
            transform = new Components.Transform(this, position, scale: new Vector2(5,5));
            spriteRenderer = new SpriteRenderer(this, spritesheet, new(1, 11, 16, 16));
            upAnimator = new SpritesheetAnimator(this, spritesheet, upWalkingAnimationVectors, 0.2f, true);
            downAnimator = new SpritesheetAnimator(this, spritesheet, downWalkingAnimationVectors, 0.2f, true);
            horizontalAnimator = new SpritesheetAnimator(this, spritesheet, horizontalWalkingAnimationVectors, 0.2f, true);

            walkSound = Raylib.LoadSound("sounds/03_Step_grass_03.wav");
            walkSource = new AudioSource(this, walkSound, loop: true);

            collider = new Collider(this, rect);

            stateMachine = new StateMachine(this, initialState);
        }
        public void StopAllAnimations()
        {
            upAnimator.Stop();
            downAnimator.Stop();
            horizontalAnimator.Stop();
        }
        public void HandleKeyBinds()
        {
            if (shakeCam.IsDown())
            {
                if (Camera.Active != null && !Camera.Active.Shaking)
                {
                    Camera.Active?.Shake(intensity: 10f, infinite: true);
                }
            }
            else if (Camera.Active != null && Camera.Active.Shaking)
            {
                Camera.Active?.StopShake();
            }
        }
        public override void Update()
        {
            stateMachine.Update();
            HandleKeyBinds();
        }
        public void IdleUpdate()
        {
            if (walkBinds.IsAnyDown())
            {
                stateMachine.RequestChange(walk);
            }
        }
        public void IdleEnter()
        {
            StopAllAnimations();
            walkSource.Stop();
            spriteRenderer.ChangeSpriteLocation(new(01, 11)); // idle sprite
        }
        public void WalkUpdate()
        {
            if (transform == null)
                return;
            float xChange = 0f;
            float yChange = 0f;
            if (walkLeft.IsDown())
            {
                xChange -= speed;
            }
            if (walkRight.IsDown())
            {
                xChange += speed;
            }
            if (walkUp.IsDown())
            {
                yChange -= speed;
            }
            if (walkDown.IsDown())
            {
                yChange += speed;
            }
            walkDelta = new(xChange, yChange);
            transform.Position += walkDelta;
            if (walkBinds.IsAllUp()) 
            {
                stateMachine.RequestChange(idle);
            }
        }
        public void WalkEnter()
        {
            StopAllAnimations();
            PlayWalkAnimation(walkDelta);
            walkSource.Play();
        }
        public void PlayWalkAnimation(Vector2 direction)
        {
            // Reset flips
            spriteRenderer.FlipX = false;
            spriteRenderer.FlipY = false;

            // Determine if the player is moving more horizontally than vertically
            // Or perfectly diagonally, in which case we prioritize horizontal movement
            if (Math.Abs(direction.X) >= Math.Abs(direction.Y))
            {
                if (direction.X > 0) // Moving right
                {
                    spriteRenderer.FlipX = false;
                    if (!horizontalAnimator.Enabled)
                    {
                        upAnimator.Stop();
                        downAnimator.Stop();
                        horizontalAnimator.Start();
                    }
                }
                else if (direction.X < 0) // Moving left
                {
                    spriteRenderer.FlipX = true;
                    if (!horizontalAnimator.Enabled)
                    {
                        upAnimator.Stop();
                        downAnimator.Stop();
                        horizontalAnimator.Start();
                    }
                }
            }
            else
            {
                if (direction.Y > 0) // Moving down
                {
                    if (!downAnimator.Enabled)
                    {
                        upAnimator.Stop();
                        horizontalAnimator.Stop();
                        downAnimator.Start();
                    }
                }
                else if (direction.Y < 0) // Moving up
                {
                    if (!upAnimator.Enabled)
                    {
                        downAnimator.Stop();
                        horizontalAnimator.Stop();
                        upAnimator.Start();
                    }
                }
            }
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
    internal static class PlayerCaps
    {
        public readonly static Capability Walk = new("walk");
        public readonly static Capability Jump = new("jump");
        public readonly static Capability Crouch = new("crouch");
        public readonly static Capability Sprint = new("sprint");
        public readonly static Capability Dash = new("dash");
    }
}

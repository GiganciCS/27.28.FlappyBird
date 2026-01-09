using System.Numerics;
using Raylib_cs;

namespace flappyBird
{
   public class Bird
    {
        private Vector2 position;
        private Vector2 velocity;

        public const int Size = 20;
        private const float FlapStrength = -8.0f;
        private const float MaxVelocity = 10.0f;

        public Vector2 Position => position;

        public Bird(Vector2 startPosition)
        {
            this.position = startPosition;
            this.velocity = new Vector2(0,0);
        }

        public void Update()
        {
            velocity.Y += Game.Gravity;
            position += velocity;

            if (velocity.Y > MaxVelocity) velocity.Y = MaxVelocity;
            if(position.Y < 0) position.Y = velocity.Y = 0;
            // position.Y = 0;
            // velocity.Y = 0;
        }

        public void Flap()
        {
            velocity.Y = FlapStrength;
        }

        public void Draw()
        {
            Raylib.DrawCircleV(position, Size, Color.Yellow);
        }

        public bool CheckCollisionWithGround()
        {
            return position.Y + Size > Game.ScreenHeight;
        }
    } 


}
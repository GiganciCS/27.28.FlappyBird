using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using Raylib_cs;

namespace flappyBird
{
    public class Pipe
    {
        private Vector2 position;
        private readonly int width;
        private readonly int height;
        private readonly int gap;

        private readonly Color color;

        private const int MoveSpeed = 2;

        public Vector2 Position => position;
        public int Width => width;

        public bool Passed {get; set;}

        public Pipe(Vector2 position, int width, int height, int gap, Color color)
        {
            this.position = position;
            this.width = width;
            this.height = height;
            this.gap = gap;
            this.color = color;
            this.Passed = false;
        }

        public void Update()
        {
            position.X -= MoveSpeed;
        }

        public void Draw()
        {
            Raylib.DrawRectangleV(position, new Vector2(width, height), color);
            Raylib.DrawRectangle((int)position.X, (int)position.Y + height + gap, width, Game.ScreenHeight - height - gap, color);
        }

        public bool IsOffScreen()
        {
            return position.X + width < 0;
        }

        public bool CheckCollision(Vector2 birdPosition, int birdRadius)
        {
            bool ptakWRurzePoziomo = birdPosition.X + birdRadius > position.X && birdPosition.X - birdRadius < position.X + width;

            if(!ptakWRurzePoziomo) return false;

            return birdPosition.Y - birdRadius < position.Y + height || birdPosition.Y + birdRadius > position.Y + height + gap;
        }

    }
}
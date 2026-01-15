using System.Collections.Generic;
using System.Numerics;
using Raylib_cs;
namespace flappyBird
{
    public class PipeManager
    {
        private const int PipeWidth = 80;
        private const int SpawnInterval = 90;

        private List<Pipe> pipes;
        private int frameCounter;
        private Color pipeColor;
        public List<Pipe> Pipes => pipes; 

        public PipeManager()
        {
            pipeColor = Color.Green;
            pipes = new List<Pipe>();
            frameCounter = 0;
        }

        private void AddPipe()
        {
            int pipeGap = Raylib.GetRandomValue(150, 250);
            int pipeHeight = Raylib.GetRandomValue(100, Game.ScreenHeight - pipeGap - 100);
            Vector2 pipePosition = new Vector2(Game.ScreenWidth, 0);
            pipes.Add(new Pipe(pipePosition, PipeWidth, pipeHeight, pipeGap, pipeColor));
        }

        public void Update()
        {
            frameCounter++;

            if(frameCounter >= SpawnInterval)
            {
                AddPipe();
                frameCounter = 0;
            }

            for(int i = pipes.Count - 1; i >= 0; i--)
            {
                pipes[i].Update();
                if(pipes[i].IsOffScreen())
                {
                    pipes.RemoveAt(i);
                }
            }
        }

        public void Draw()
        {
            foreach(var pipe in pipes)
            {
                pipe.Draw();
            }
        }

        public int AddPoint(int score)
        {
            foreach(var pipe in pipes)
            {
                if(pipe.Position.X <= (Game.ScreenWidth / 4) && (pipe.Position.X + PipeWidth >= (Game.ScreenWidth / 4)))
                {
                    if(!pipe.Passed)
                    {
                        pipe.Passed = true;
                        score += 1;
                    }
                }
            }
            return score;
        }

        public bool CheckCollision(Vector2 birdPosition)
        {
            foreach(var pipe in pipes)
            {
                if(pipe.CheckCollision(birdPosition, Bird.Size / 2)) return true;
            }
            return false;
        }


    }
}
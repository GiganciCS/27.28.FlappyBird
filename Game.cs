using System.Numerics;
using Raylib_cs;

namespace flappyBird
{
    public class Game
    {
       private GameStatus gameStatus;
       private Bird bird;

       private PipeManager pipeManager;
       public const int ScreenWidth = 800;
       public const int ScreenHeight = 600;
       public const float Gravity = 0.5f;
       private int countdown = 3;
       private float countdownTimer = 0;
       private int score = 0;


       public void Initialize()
        {
            Raylib.InitWindow(ScreenWidth, ScreenHeight, "Flappy Bird Game");
            Raylib.SetTargetFPS(60);
            bird = new Bird(new Vector2(ScreenWidth / 4, ScreenHeight / 2));
            pipeManager = new PipeManager();
            gameStatus = GameStatus.Ready;
            countdown = 3;
            countdownTimer = 0;
            score = 0;
        }

       public void Update()
        {
            if(gameStatus == GameStatus.Ready)
            {
                countdownTimer += Raylib.GetFrameTime();
                if(countdownTimer >= 1)
                {
                    countdown--;
                    countdownTimer = 0;
                }
                if(countdown <= 0) gameStatus = GameStatus.Playing;
            }
            else if (gameStatus == GameStatus.Playing)
            {
                bird.Update();
                if (Raylib.IsKeyPressed(KeyboardKey.Space)) bird.Flap();

                score = pipeManager.AddPoint(score);
                pipeManager.Update();

                if(bird.CheckCollisionWithGround() || pipeManager.CheckCollision(bird.Position)) gameStatus = GameStatus.GameOver;
            }
            else
            {
                if(Raylib.IsKeyPressed(KeyboardKey.Enter))
                {
                    Restart();
                }
            }
        }

        private void Restart()
        {
            Raylib.CloseWindow();
            Initialize();
        }

       public void Draw()
        {
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.SkyBlue);

            if(gameStatus == GameStatus.Ready) Raylib.DrawText(countdown.ToString(), ScreenWidth / 2 - 20, ScreenHeight / 2 - 20, 60, Color.Black);
            else
            {
                bird.Draw();
                pipeManager.Draw();
                if(gameStatus == GameStatus.GameOver)
                {
                    Raylib.DrawText("Game Over", ScreenWidth / 2 - 160, ScreenHeight / 2 - 50, 70, Color.White);
                    Raylib.DrawText("Press Enter to Restart", ScreenWidth / 2 - 170, ScreenHeight / 2 + 30, 30, Color.White);
                }
                Raylib.DrawText($"Score: {score}", 10, 10, 30, Color.Black);
            }
            Raylib.EndDrawing();
        }

       public void Run()
        {
            Initialize();

            while(!Raylib.WindowShouldClose())
            {
                Update();
                Draw();
            }
            Raylib.CloseWindow();
        } 

    }
}
using System;
using System.Collections.Generic;

namespace Snake
{
    internal sealed class SnakeGame
    {
        private const int TickMilliseconds = 500;
        private const string Block = "■";

        private readonly ScreenSettings screenSettings;
        private readonly Random random;

        private int snakeLength;

        private bool isGameOver;

        private SnakeHead head;
        private Direction direction;

        private readonly List<(int X, int Y)> bodyPositions;

        private (int X, int Y) berryPosition;

        public SnakeGame(ScreenSettings screenSettings, Random randomGenerator)
        {
            this.screenSettings = screenSettings;
            random = randomGenerator;

            snakeLength = 5;
            isGameOver = false;

            head = new SnakeHead(
                x: screenSettings.Width / 2,
                y: screenSettings.Height / 2,
                color: ConsoleColor.Red);

            direction = Direction.Right;

            bodyXPositions = new List<int>();
            bodyYPositions = new List<int>();

            PlaceInitialBerryLikeOriginal();
        }

        public void Run()
        {
            while (true)
            {
                RenderFrame();

                if (IsHeadOnWall())
                {
                    isGameOver = true;
                }

                HandleBerryPickupAndRespawnLikeOriginal();
                DrawBodyAndCheckSelfCollision();

                if (isGameOver)
                    break;

                DrawHead();
                DrawBerry();

                WaitForInputAndUpdateDirection();

                AddHeadToBody();
                MoveHeadOneStep();

                TrimBodyToLength();
            }

            ShowGameOverMessage();
        }

        private void RenderFrame()
        {
            Console.Clear();
            DrawBorder();
        }

        private void DrawBorder()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            for (int x = 0; x < screenSettings.Width; x++)
            {
                WriteAt(x, 0, Block);
            }

            for (int x = 0; x < screenSettings.Width; x++)
            {
                WriteAt(x, screenSettings.Height - 1, Block);
            }

            for (int y = 0; y < screenSettings.Height; y++)
            {
                WriteAt(0, y, Block);
            }

            for (int y = 0; y < screenSettings.Height; y++)
            {
                WriteAt(screenSettings.Width - 1, y, Block);
            }
        }

        private bool IsHeadOnWall()
        {
            return head.X == screenSettings.Width - 1
                || head.X == 0
                || head.Y == screenSettings.Height - 1
                || head.Y == 0;
        }

        private void HandleBerryPickupAndRespawnLikeOriginal()
        {
            Console.ForegroundColor = ConsoleColor.Green;

            if (berryX == head.X && berryY == head.Y)
            {
                snakeLength++;
                berryX = random.Next(1, screenSettings.Width - 2);
                berryY = random.Next(1, screenSettings.Height - 2);
            }
        }

        private void DrawBodyAndCheckSelfCollision()
        {
            Console.ForegroundColor = ConsoleColor.Green;

            for (int i = 0; i < bodyPositions.Count; i++)
            {
                WriteAt(bodyPositions[i].X, bodyPositions[i].Y, Block);

                if (bodyPositions[i].X == head.X && bodyPositions[i].Y == head.Y)
                {
                    isGameOver = true;
                }
            }
        }

        private void DrawHead()
        {
            Console.ForegroundColor = head.Color;
            WriteAt(head.X, head.Y, Block);
        }

        private void DrawBerry()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            WriteAt(berryX, berryY, Block);
        }

        private void WaitForInputAndUpdateDirection()
        {
            var frameStart = DateTime.Now;
            bool directionChangedThisTick = false;

            while (true)
            {
                var now = DateTime.Now;
                if (now.Subtract(frameStart).TotalMilliseconds > TickMilliseconds)
                    break;

                if (!Console.KeyAvailable)
                    continue;

                var keyInfo = Console.ReadKey(intercept: true);
                var requested = DirectionFromKey(keyInfo.Key);

                if (requested == null)
                    continue;

                if (!directionChangedThisTick && DirectionRules.IsAllowedChange(direction, requested.Value))
                {
                    direction = requested.Value;
                    directionChangedThisTick = true;
                }
            }
        }

        private static Direction? DirectionFromKey(ConsoleKey key) =>
            key switch
            {
                ConsoleKey.UpArrow => Direction.Up,
                ConsoleKey.DownArrow => Direction.Down,
                ConsoleKey.LeftArrow => Direction.Left,
                ConsoleKey.RightArrow => Direction.Right,
                _ => null
            };

        private void AddHeadToBody()
        {
            bodyXPositions.Add(head.X);
            bodyYPositions.Add(head.Y);
        }

        private void MoveHeadOneStep()
        {
            switch (direction)
            {
                case Direction.Up:
                    head = head.WithY(head.Y - 1);
                    break;
                case Direction.Down:
                    head = head.WithY(head.Y + 1);
                    break;
                case Direction.Left:
                    head = head.WithX(head.X - 1);
                    break;
                case Direction.Right:
                    head = head.WithX(head.X + 1);
                    break;
            }
        }

        private void TrimBodyToLength()
        {
            if (bodyXPositions.Count > snakeLength)
            {
                bodyXPositions.RemoveAt(0);
                bodyYPositions.RemoveAt(0);
            }
        }

        private void PlaceInitialBerryLikeOriginal()
        {
            berryX = random.Next(0, screenSettings.Width);
            berryY = random.Next(0, screenSettings.Height);
        }

        private void ShowGameOverMessage()
        {
            Console.SetCursorPosition(screenSettings.Width / 5, screenSettings.Height / 2);
            Console.WriteLine("Game over, Score: " + snakeLength);
            Console.SetCursorPosition(screenSettings.Width / 5, screenSettings.Height / 2 + 1);
        }

        private static void WriteAt(int x, int y, string text)
        {
            Console.SetCursorPosition(x, y);
            Console.Write(text);
        }
    }
}

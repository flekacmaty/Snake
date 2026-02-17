using System;
using System.Collections.Generic;

namespace Snake
{
    internal static class Program
    {
        private static void Main()
        {
            Console.WindowHeight = 16;
            Console.WindowWidth = 32;

            var game = new SnakeGame(Console.WindowWidth, Console.WindowHeight, new Random());
            game.Run();
        }
    }

    internal sealed class SnakeGame
    {
        private const int TickMilliseconds = 500;
        private const string Block = "■";

        private readonly int screenWidth;
        private readonly int screenHeight;
        private readonly Random random;

        private int snakeLength;

        private bool isGameOver;

        private SnakeHead head;
        private Direction direction;

        private readonly List<int> bodyXPositions;
        private readonly List<int> bodyYPositions;

        private int berryX;
        private int berryY;

        public SnakeGame(int screenWidth, int screenHeight, Random random)
        {
            this.screenWidth = screenWidth;
            this.screenHeight = screenHeight;
            this.random = random;

            snakeLength = 5;
            isGameOver = false;

            head = new SnakeHead(
                x: screenWidth / 2,
                y: screenHeight / 2,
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

            for (int x = 0; x < screenWidth; x++)
            {
                WriteAt(x, 0, Block);
            }

            for (int x = 0; x < screenWidth; x++)
            {
                WriteAt(x, screenHeight - 1, Block);
            }

            for (int y = 0; y < screenHeight; y++)
            {
                WriteAt(0, y, Block);
            }

            for (int y = 0; y < screenHeight; y++)
            {
                WriteAt(screenWidth - 1, y, Block);
            }
        }

        private bool IsHeadOnWall()
        {
            return head.X == screenWidth - 1
                || head.X == 0
                || head.Y == screenHeight - 1
                || head.Y == 0;
        }

        private void HandleBerryPickupAndRespawnLikeOriginal()
        {
            Console.ForegroundColor = ConsoleColor.Green;

            if (berryX == head.X && berryY == head.Y)
            {
                snakeLength++;
                berryX = random.Next(1, screenWidth - 2);
                berryY = random.Next(1, screenHeight - 2);
            }
        }

        private void DrawBodyAndCheckSelfCollision()
        {
            Console.ForegroundColor = ConsoleColor.Green;

            for (int i = 0; i < bodyXPositions.Count; i++)
            {
                WriteAt(bodyXPositions[i], bodyYPositions[i], Block);

                if (bodyXPositions[i] == head.X && bodyYPositions[i] == head.Y)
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
            berryX = random.Next(0, screenWidth);
            berryY = random.Next(0, screenHeight);
        }

        private void ShowGameOverMessage()
        {
            Console.SetCursorPosition(screenWidth / 5, screenHeight / 2);
            Console.WriteLine("Game over, Score: " + snakeLength);
            Console.SetCursorPosition(screenWidth / 5, screenHeight / 2 + 1);
        }

        private static void WriteAt(int x, int y, string text)
        {
            Console.SetCursorPosition(x, y);
            Console.Write(text);
        }
    }

    internal static class DirectionRules
    {
        public static bool IsAllowedChange(Direction current, Direction requested)
        {
            return (current, requested) switch
            {
                (Direction.Up, Direction.Down) => false,
                (Direction.Down, Direction.Up) => false,
                (Direction.Left, Direction.Right) => false,
                (Direction.Right, Direction.Left) => false,
                _ => true
            };
        }
    }

    internal enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }

    internal readonly struct SnakeHead
    {
        public int X { get; }
        public int Y { get; }
        public ConsoleColor Color { get; }

        public SnakeHead(int x, int y, ConsoleColor color)
        {
            X = x;
            Y = y;
            Color = color;
        }

        public SnakeHead WithX(int x) => new SnakeHead(x, Y, Color);
        public SnakeHead WithY(int y) => new SnakeHead(X, y, Color);
    }
}

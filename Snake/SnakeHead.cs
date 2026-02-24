using System;

namespace Snake
{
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

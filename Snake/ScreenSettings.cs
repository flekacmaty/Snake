using System;

namespace Snake
{
    internal sealed class ScreenSettings
    {
        public int Width { get; }
        public int Height { get; }

        public ScreenSettings(int width, int height)
        {
            Width = width;
            Height = height;
            
            Console.WindowWidth = width;
            Console.WindowHeight = height;
        }
    }
}

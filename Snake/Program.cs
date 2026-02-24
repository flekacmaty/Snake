using System;

namespace Snake
{
    internal static class Program
    {
        private static void Main()
        {
            var screenSettings = new ScreenSettings(32, 16);
            var game = new SnakeGame(screenSettings, new Random());
            game.Run();
        }
    }
}

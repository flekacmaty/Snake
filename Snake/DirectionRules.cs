namespace Snake
{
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
}

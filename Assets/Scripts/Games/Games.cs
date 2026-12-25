namespace Bublinky
{
    /// <summary>All mini-games, registered under the ids the menu uses.</summary>
    public static class Games
    {
        public static void RegisterAll()
        {
            G.Register("bubbles", new Bubbles());
            G.Register("animals", new Animals());
            G.Register("feed", new Feed());
            G.Register("cars", new Cars());
            G.Register("peek", new Peek());
            G.Register("colors", new Colors());
            G.Register("xylo", new Xylo());
            G.Register("paint", new PaintGame());
            G.Register("memory", new Memory());
            G.Register("count", new Count());
            G.Register("shadows", new Shadows());
            G.Register("puzzle", new Puzzle());
            G.Register("wash", new Wash());
            G.Register("sortColors", new Sort("color"));
            G.Register("sortCats", new Sort("cat"));
            G.Register("cake", new Cake());
            G.Register("garden", new Garden());
            G.Register("dots", new Dots());
            G.Register("bath", new Bath());
            G.Register("snowman", new Snowman());
            G.Register("dress", new Dress());
            G.Register("doctor", new Doctor());
            G.Register("drawlearn", new DrawLearn());
            G.Register("ride", new Ride());
            G.Register("brandsSmall", new Brands(true));
            G.Register("phone", new Phone());
            G.Register("build", new Build());
            G.Register("bus", new Bus());
        }
    }
}

namespace MyFreshMushroom
{
    public sealed class ExplorationTarget
    {
        public string Id { get; }
        public MushroomData Mushroom { get; }
        public int Yield { get; }
        public string Hint { get; }

        public ExplorationTarget(string id, MushroomData mushroom, int quantity, string hint = null)
        {
            Id = id;
            Mushroom = mushroom;
            Yield = quantity;
            Hint = hint;
        }
    }
}

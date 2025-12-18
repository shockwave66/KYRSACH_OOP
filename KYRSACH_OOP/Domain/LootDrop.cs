namespace KYRSACH_OOP.Domain
{
    public class LootDrop
    {
        public Item Item { get; set; }
        public int Weight { get; set; }

        public LootDrop(Item item, int weight)
        {
            Item = item;
            Weight = weight;
        }
    }
}
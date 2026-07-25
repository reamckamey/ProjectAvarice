using System.Collections.Generic;

namespace ProjectAvarice
{
    internal class Player
    {
        public Room CurrentRoom { get; set; }

        public List<Item> Inventory = new List<Item>();
    }
}
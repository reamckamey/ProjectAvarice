using System.Collections.Generic;

namespace ProjectAvarice
{
    internal class Room
    {
        public string Name;

        public string Description;

        public Dictionary<Direction, Room> Exits = new();

        public List<Item> Items = new List<Item>();
    }
}

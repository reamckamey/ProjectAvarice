using System.Collections.Generic;

namespace ProjectAvarice
{
    internal class Room
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public Dictionary<Direction, Room> Exits { get; } = new();

        public List<Item> Items { get; } = new List<Item>();

        public Room( string name, string description)
        {
            Name = name;
            Description = description;
        }
    }
}

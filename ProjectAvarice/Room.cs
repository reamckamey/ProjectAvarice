using System.Collections.Generic;
using System.ComponentModel;

namespace ProjectAvarice
{
    internal class Room
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public Dictionary<Direction, Exit> Exits { get; } = new();

        public List<Item> Items { get; } = new List<Item>();

        public Room( string name, string description)
        {
            Name = name;
            Description = description;
        }

        public void Describe()
        {
            Console.WriteLine(Name);
            Console.WriteLine();
            Console.WriteLine(Description);

            foreach (Item item in Items)
            {
                if (!item.Hidden)
                {
                    Console.WriteLine($"There is a {item.Name} here.");
                }
            }
        }
    }
}

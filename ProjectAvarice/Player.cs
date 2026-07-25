using System.Collections.Generic;

namespace ProjectAvarice
{
    internal class Player
    {
        public Room CurrentRoom { get; set; }

        public List<Item> Inventory { get; } = new List<Item>();

        public Player(Room currentRoom, List<Item> inventory)
        {
            CurrentRoom = currentRoom;
            Inventory = inventory;
        }
    }
}
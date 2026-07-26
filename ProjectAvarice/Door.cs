using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectAvarice
{
    internal class Door
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsLocked { get; set; }
        public bool IsOpen { get; set; }
        public Item? Key { get; set; }
        public Door(string name, string description, bool? isLocked = false, bool? isOpen = false, Item? key = null)
        {
            Name = name;
            Description = description;
            IsLocked = isLocked ?? false;
            IsOpen = isOpen ?? false;
            Key = key;
        }   
        



























    }
}

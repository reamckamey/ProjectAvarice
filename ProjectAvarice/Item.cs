namespace ProjectAvarice
{
    internal class Item
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public bool Hidden { get; set; }
        public bool Takeable { get; set; }

        public Item(string name , string description, bool hidden = false, bool takeable=true)
        {
            Name = name;
            Description = description;
            Hidden = hidden;
            Takeable = takeable;
        }
    }
}


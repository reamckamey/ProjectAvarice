using ProjectAvarice;

internal class World
{
    public Room StartingRoom;

    public World()
    {
        CreateRooms();
        ConnectRooms();
        PlaceItems();

        StartingRoom = outsideFrontGate;
    }
    private Room courtyard;
    private Room greatHall;
    private Room study;
    private Room outsideFrontGate;
    private void CreateRooms()
    {
        courtyard = new Room
            ("Courtyard", 
            "You stand within the abandoned courtyard. A once well-groomed garden now reclaims the entire space.\n" +
             "A narrow path leads ahead, crudely cut for practical navigation through the overgrowth. A small glint of light catches your eye in the underbrush");

        greatHall = new Room
            ("Great Hall", 
            "A massive hall stretches before you. Immense columns frame the entrance and ancient tapestries adorn the walls. \n" +
            "A grand staircase rises in front of you curving on either side around a dark brick arch.");

        study = new Room
            ("Study", 
            "A warm, well lit study, shelves of dusty books and tomes. A large desk sits in the middle of the room with parchment and open books strewn about.\n" +
            "Between the shelves of books, trinkets and artifacts line the walls. All look to be older than the structure itself.");

        outsideFrontGate = new Room
            ("Outside Front Gate", 
            "You stand before the imposing gates of a dark castle. The walls consist of massive oily black stones. Atop the battlements sits a single crow staring silently at you.\n" +
            "Beyond the open portcullis, a winding path leads into an overgrown courtyard.");
    }
    private void ConnectRooms()
    {
        Door oakDoor = new Door("Oak Door", "A heavy oak door.", true, null, brassKey);
        outsideFrontGate.Exits[Direction.North] = new Exit(courtyard);
        courtyard.Exits[Direction.South] = new Exit(outsideFrontGate);
        courtyard.Exits[Direction.North] = new Exit(greatHall);
        greatHall.Exits[Direction.South] = new Exit(courtyard);  
        greatHall.Exits[Direction.East] = new Exit(study, oakDoor);
        study.Exits[Direction.West] = new Exit(greatHall, oakDoor);
    }
    private readonly Item brassKey = new Item(
        "Brass Key",
        "A small brass key. Once ornate but now showing signs of age, but it looks like it could still be used to open a lock.",
        hidden: true);
    private void PlaceItems()
    {
        Item brassKey = new Item("Brass Key", "A small brass key. Once ornate but now showing signs of age, but it looks like it could still be used to open a lock.", hidden: true);
        courtyard.Items.Add(brassKey);

        Item sword = new Item("Sword", "A sharp, well-crafted blade.", hidden: false);
        greatHall.Items.Add(sword);

        Item shield = new Item("Shield", "A sturdy wooden shield with a metal rim.", hidden: false);
        greatHall.Items.Add(shield);

        Item amulet = new Item("Amulet", "A mysterious amulet that seems to pulse with an inner light.", hidden: false);
        greatHall.Items.Add(amulet);
    }
}

using ProjectAvarice;

internal class World
{
    public Room StartingRoom;

    public World()
    {
        Room courtyard = new Room();

        courtyard.Name = "Courtyard";

        courtyard.Description =
            "You stand within the abandoned courtyard. A once well-groomed garden now reclaims the entire space.\n" +
            "A narrow path leads ahead, crudely cut for practical navigation through the overgrowth. A small glint of light catches your eye in the underbrush";

        Item brassKey = new Item();

        brassKey.Name = "Brass Key";

        brassKey.Description =
            "A small brass key. Once ornate but now showing signs of age, but it looks like it could still be used to open a lock.";
        
        brassKey.Hidden = true;

        courtyard.Items.Add(brassKey);

        Room greatHall = new Room();

        greatHall.Name = "Great Hall";

        greatHall.Description =
            "A massive hall stretches before you. Immense columns frame the entrance and ancient tapestries adorn the walls.\n" +
            "A grand staircase rises in front of you curving on either side around a dark brick arch.";


        Room study = new Room();

        study.Name = "Study";

        study.Description =
            "A warm, well lit study, shelves of dusty books and tomes. A large desk sits in the middle of the room with parchment and open books strewn about.\n" +
            "Between the shelves of books, trinkets and artifacts line the walls. All look to be older than the structure itself.";


        Room outsideFrontGate = new Room();

        outsideFrontGate.Name = "Outside Front Gate";

        outsideFrontGate.Description =
            "You stand before the imposing gates of a dark castle. The walls consist of massive oily black stones. Atop the battlements sits a single crow staring silently at you.\n" +
            "Beyond the open portcullis, a winding path leads into an overgrown courtyard.";


        outsideFrontGate.Exits[Direction.North] = courtyard;

        courtyard.Exits[Direction.South] = outsideFrontGate;

        courtyard.Exits[Direction.North] = greatHall;

        greatHall.Exits[Direction.South] = courtyard;

        greatHall.Exits[Direction.East] = study;

        study.Exits[Direction.West] = greatHall;


        StartingRoom = outsideFrontGate;
    }
}

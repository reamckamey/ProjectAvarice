namespace ProjectAvarice
{
    internal class Game
    {
        private World world;
        public string version = "0.1.0";
        private Player player { get; set; }

        private CommandProcessor commandProcessor;

        private Parser parser = new Parser();


        public Game()
        {
            world = new World();
            player = new Player(world.StartingRoom, new List<Item>());
            commandProcessor = new CommandProcessor(player);
        }
        
        public void Start()
        {
            Console.WriteLine("Project Avarice " + "| Version " + version);
            Console.WriteLine("---------------------------------");
            Console.WriteLine();
            commandProcessor.ProcessCommand(parser.Parse("look"));
            while (true)
            {
                Console.WriteLine();
                Console.Write("> ");
                string input = Console.ReadLine();

                ParsedCommand command = parser.Parse(input);

                commandProcessor.ProcessCommand(command);
            }
        }
    }
}
        
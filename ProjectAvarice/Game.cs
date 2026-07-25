namespace ProjectAvarice
{
    internal class Game
    {
        private World world;

        private Player player { get; set; }

        private CommandProcessor commandProcessor;

        private Parser parser = new Parser();


        public Game()
        {
            world = new World();
            player = new Player();
            player.CurrentRoom = world.StartingRoom;
            commandProcessor = new CommandProcessor(player);
        }
        
        public void Start()
        {
            Console.WriteLine("Project Avarice");
            Console.WriteLine("---------------");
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
        
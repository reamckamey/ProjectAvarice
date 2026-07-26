namespace ProjectAvarice
{
    internal class CommandProcessor
    {
        private Player player;

        public CommandProcessor(Player player)
        {
            this.player = player;
        }

        public void ProcessCommand(ParsedCommand command)
        {
            if (command.Verb == "look")
            {
                Console.WriteLine(player.CurrentRoom.Name);

                Console.WriteLine();

                Console.WriteLine(player.CurrentRoom.Description);

            }
            else if (command.Verb == "go")
            {
                Move(command.DirectObject);
            }

            else if (command.Verb == "quit" || command.Verb == "exit")
            {
                Console.WriteLine("Thanks for playing!");
                Environment.Exit(0);
            }

            else if (command.Verb == "search")
            {
                Search();
            }

            else if (command.Verb == "take")
            {
                string itemName = command.DirectObject;
                Take(itemName);
            }

            else if (command.Verb == "inventory")
            {
                ShowInventory();
            }

            else if (command.Verb == "examine")
            {
                string itemName = command.DirectObject;
                Examine(itemName);
            }

            else if (command.Verb == "no direction")
            {
                Console.WriteLine("You must specify a direction to go.");
            }

            else
            {
                Console.WriteLine("I don't understand that command.");
            }
        }
        private void Move(string directionText)
        {
            if (!Enum.TryParse(directionText, true, out Direction direction))
            {
                Console.WriteLine("You cannot go that way.");
                return;
            }

            if (player.CurrentRoom.Exits.TryGetValue(direction, out Room destination))
            {
                player.CurrentRoom = destination;

                Console.WriteLine(player.CurrentRoom.Name);
                Console.WriteLine();
                Console.WriteLine(player.CurrentRoom.Description);
            }
            else
            {
                Console.WriteLine("You cannot go that way.");
            }
        }

        private void Search()
        {
            bool foundSomething = false;
            foreach (Item item in player.CurrentRoom.Items)
            {
                if (item.Hidden)
                {
                    item.Hidden = false;
                    Console.WriteLine($"There is a {item.Name} here.");
                    foundSomething = true;
                }
            }
            if (!foundSomething)
            {
                Console.WriteLine("You search the area but find nothing of interest.");
            }
        }

        private void Take(string itemName)
        {
            Item itemToTake = null;

            foreach (Item item in player.CurrentRoom.Items)
            {
                if (!item.Hidden && item.Name.ToLower().Contains(itemName))
                {
                    itemToTake = item;
                    break;
                }
            }

            if (itemToTake != null)
            {
                player.Inventory.Add(itemToTake);
                player.CurrentRoom.Items.Remove(itemToTake);
                Console.WriteLine("You take the " + itemToTake.Name + ".");
            }
            else
            {
                Console.WriteLine("There is no " + itemName + " here.");
            }
            
        }

        private void ShowInventory()
        {
            if (player.Inventory.Count == 0)
            {
                Console.WriteLine("You don't have anything in your inventory.");
                return;
            }

            Console.WriteLine("You are carrying:");

            foreach (Item item in player.Inventory)
            {
                Console.WriteLine("- " + item.Name);
            }
        }

        private void Examine(string itemName)
        {
            foreach (Item item in player.Inventory)
            {
                if (item.Name.ToLower().Contains(itemName))
                {
                    Console.WriteLine(item.Description);
                    return;
                }
            }
            Console.WriteLine("You don't have a " + itemName);
        }
    }
}
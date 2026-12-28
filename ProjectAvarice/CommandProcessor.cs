using System.Runtime.CompilerServices;

namespace ProjectAvarice
{
    internal class CommandProcessor
    {
        private Player player;

        public CommandProcessor(Player player)
        {
            this.player = player;
        }
        private Item? FindInventoryItem(string itemName)
        {
            foreach (Item item in player.Inventory)
            {
                if (!item.Hidden && item.Name.ToLower().Contains(itemName))
                {
                    return item;
                }
            }
            return null;
        }

        private Item? FindRoomItem(string itemName)
        {
            foreach (Item item in player.CurrentRoom.Items)
            {
                if (!item.Hidden && item.Name.ToLower().Contains(itemName))
                {
                    return item;
                }
            }
            return null;
        }
        public void ProcessCommand(ParsedCommand command)
        {

            if (command.Verb == "look")
            {
                player.CurrentRoom.Describe();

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
            else if (command.Verb == "help")
            {
                Console.WriteLine("Available commands:");
                Console.WriteLine("- look: Look around the room.");
                Console.WriteLine("- go [direction]: Move in a direction (north, south, east, west).");
                Console.WriteLine("- search: Search the room for hidden items.");
                Console.WriteLine("- take [item]: Take an item from the room.");
                Console.WriteLine("- inventory: Show your current inventory.");
                Console.WriteLine("- examine [item]: Examine an item in your inventory.");
                Console.WriteLine("- unlock [door] with [key]: Unlock a door.");
                Console.WriteLine("- open [door] (with [key]): Open a door.");
                Console.WriteLine("- close [door]: Close a door.");
                Console.WriteLine("- quit or exit: Exit the game.");
            }

            else if (command.Verb == "drop")
            {
                string itemName = command.DirectObject;
                Drop(itemName);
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

            else if (command.Verb == "unlock")
            {
                UnlockDoor(command.DirectObject, command.IndirectObject);
            }
            else if (command.Verb == "open")
            {
                OpenDoor(command.DirectObject, command.IndirectObject);
            }
            else if (command.Verb == "close")
            {
                CloseDoor(command.DirectObject);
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

            if (player.CurrentRoom.Exits.TryGetValue(direction, out Exit exit))
            {

                if (exit.Door != null)
                {
                    if (exit.Door.IsLocked)
                    {
                        Console.WriteLine("The door is locked.");
                        return;
                    }

                    if (!exit.Door.IsOpen)
                    {
                        Console.WriteLine("The door is closed.");
                        return;
                    }
                }
                player.CurrentRoom = exit.Destination;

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

            Item itemToTake = FindRoomItem(itemName);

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

        private void Drop(string itemName)
        {

            Item itemToDrop = FindInventoryItem(itemName);

            if (itemToDrop != null)
            {
                player.Inventory.Remove(itemToDrop);
                player.CurrentRoom.Items.Add(itemToDrop);
                Console.WriteLine("You drop the " + itemToDrop.Name + ".");
            }
            else
            {
                Console.WriteLine("You don't have a " + itemName + " in your inventory.");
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
            Item? item = FindInventoryItem(itemName);

            if (item != null)
            {
                Console.WriteLine(item.Description);
            }
            else
            {
                Console.WriteLine("You don't have a " + itemName + ".");
            }
        }

        private void UnlockDoor(string doorName, string keyName)
        {
            Door? door = FindDoor(doorName);
            if (door == null)
            {
                Console.WriteLine("There is no " + doorName + " here.");
                return;
            }

            Item? key = FindDoorKey(door, keyName);
            if (key == null)
            {
                Console.WriteLine("You don't have the right key to unlock the " + door.Name + ".");
                return;
            }

            if (!door.IsLocked)
            {
                Console.WriteLine("The " + door.Name + " is already unlocked.");
                return;
            }

            door.IsLocked = false;
            Console.WriteLine("You unlock the " + door.Name + " with the " + key.Name + ".");
        }

        private void OpenDoor(string doorName, string? keyName)
        {
            Door? door = FindDoor(doorName);
            if (door == null)
            {
                Console.WriteLine("There is no " + doorName + " here.");
                return;
            }

            if (door.IsOpen)
            {
                Console.WriteLine("The " + door.Name + " is already open.");
                return;
            }

            if (door.IsLocked)
            {
                if (string.IsNullOrWhiteSpace(keyName))
                {
                    Console.WriteLine("The " + door.Name + " is locked.");
                    return;
                }

                Item? key = FindDoorKey(door, keyName);
                if (key == null)
                {
                    Console.WriteLine("You don't have the right key to unlock the " + door.Name + ".");
                    return;
                }

                door.IsLocked = false;
                Console.WriteLine("You unlock the " + door.Name + " with the " + key.Name + ".");
            }

            door.IsOpen = true;
            Console.WriteLine("You open the " + door.Name + ".");
        }

        private void CloseDoor(string doorName)
        {
            Door? door = FindDoor(doorName);
            if (door == null)
            {
                Console.WriteLine("There is no " + doorName + " here.");
                return;
            }

            if (!door.IsOpen)
            {
                Console.WriteLine("The " + door.Name + " is already closed.");
                return;
            }

            door.IsOpen = false;
            Console.WriteLine("You close the " + door.Name + ".");
        }

        private Door? FindDoor(string doorName)
        {
            if (string.IsNullOrWhiteSpace(doorName))
            {
                return null;
            }

            foreach (Exit exit in player.CurrentRoom.Exits.Values)
            {
                if (exit.Door != null && exit.Door.Name.Contains(doorName, StringComparison.OrdinalIgnoreCase))
                {
                    return exit.Door;
                }
            }

            return null;
        }

        private Item? FindDoorKey(Door door, string? keyName)
        {
            if (string.IsNullOrWhiteSpace(keyName) || door.Key == null)
            {
                return null;
            }

            Item? key = FindInventoryItem(keyName);
            return key != null && key.Name.Equals(door.Key.Name, StringComparison.OrdinalIgnoreCase)
                ? key
                : null;
        }
    }
}

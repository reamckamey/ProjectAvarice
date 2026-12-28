namespace ProjectAvarice
{
    internal class ParserTester
    {
        private readonly Parser parser = new Parser();
        private int passedCount;
        private int failedCount;

        public void Run()
        {
            passedCount = 0;
            failedCount = 0;

            // Movement and direction shortcuts
            Test("north", "go", "north");
            Test("n", "go", "north");
            Test("south", "go", "south");
            Test("s", "go", "south");
            Test("east", "go", "east");
            Test("e", "go", "east");
            Test("west", "go", "west");
            Test("w", "go", "west");
            Test("up", "go", "up");
            Test("u", "go", "up");
            Test("down", "go", "down");
            Test("d", "go", "down");

            Test("go north", "go", "north");
            Test("walk north", "go", "north");
            Test("move east", "go", "east");
            Test("run south", "go", "south");
            Test("go", "no direction", null);

            // Taking items and inventory aliases
            Test("grab key", "take", "key");
            Test("take key", "take", "key");
            Test("collect brass key", "take", "brass key");
            Test("get brass key", "take", "brass key");
            Test("take the brass key", "take", "brass key");
            Test("drop brass key", "drop", "brass key");

            Test("inventory", "inventory", null);
            Test("i", "inventory", null);
            Test("inv", "inventory", null);

            // Looking and examining
            Test("look", "look", null);
            Test("l", "look", null);
            Test("look around", "look", null);
            Test("look at painting", "examine", "painting");
            Test("look inside chest", "examine", "chest");
            Test("inspect book", "examine", "book");
            Test("check book", "examine", "book");
            Test("examine the brass key", "examine", "brass key");

            // Searching
            Test("search", "search", null);

            // Door commands and key phrases
            Test(
                "unlock oak door with brass key",
                "unlock",
                "oak door",
                "with",
                "brass key");

            Test(
                "open the oak door with the brass key",
                "open",
                "oak door",
                "with",
                "brass key");

            Test("open oak door", "open", "oak door");
            Test("close the oak door", "close", "oak door");

            // Multi-object commands
            Test("give coin to wizard", "give", "coin", "to", "wizard");
            Test("put sword in chest", "put", "sword", "in", "chest");
            Test("kill goblin with sword", "kill", "goblin", "with", "sword");

            // Input normalization
            Test("Take    Key", "take", "key");
            Test("  TAKE key  ", "take", "key");
            Test("", "", null);
            Test("   ", "", null);

            Console.WriteLine();
            Console.WriteLine(
                $"Parser tests: {passedCount} passed, {failedCount} failed.");
        }

        private void Test(
            string input,
            string expectedVerb,
            string? expectedDirectObject,
            string? expectedPreposition = null,
            string? expectedIndirectObject = null)
        {
            ParsedCommand command = parser.Parse(input);

            bool passed =
                command.Verb == expectedVerb &&
                command.DirectObject == expectedDirectObject &&
                command.Preposition == expectedPreposition &&
                command.IndirectObject == expectedIndirectObject;

            if (passed)
            {
                passedCount++;
                Console.WriteLine($"PASS: {DisplayInput(input)}");
                return;
            }

            failedCount++;
            Console.WriteLine($"FAIL: {DisplayInput(input)}");
            Console.WriteLine(
                $"  Expected: verb={DisplayValue(expectedVerb)}, " +
                $"direct={DisplayValue(expectedDirectObject)}, " +
                $"prep={DisplayValue(expectedPreposition)}, " +
                $"indirect={DisplayValue(expectedIndirectObject)}");
            Console.WriteLine(
                $"  Actual:   verb={DisplayValue(command.Verb)}, " +
                $"direct={DisplayValue(command.DirectObject)}, " +
                $"prep={DisplayValue(command.Preposition)}, " +
                $"indirect={DisplayValue(command.IndirectObject)}");
        }

        private static string DisplayInput(string input)
        {
            return string.IsNullOrWhiteSpace(input) ? "<empty input>" : input;
        }

        private static string DisplayValue(string? value)
        {
            return value ?? "<null>";
        }
    }
}
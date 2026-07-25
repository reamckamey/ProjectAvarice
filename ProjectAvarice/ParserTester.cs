namespace ProjectAvarice
{
    internal class ParserTester
    {
        private Parser parser = new Parser();

        public void Run()
        {
            Test("north", "go", "north");
            Test("n", "go", "north");
            Test("go north", "go", "north");
            Test("walk north", "go", "north");

            Test("grab key", "take", "key");
            Test("take key", "take", "key");

            Test("inspect book", "examine", "book");
            Test("check book", "examine", "book");

            Test("inventory", "inventory", null);
            Test("i", "inventory", null);

            Test("look", "look", null);
            Test("l", "look", null);

            Test("Take    Key", "take", "key");
            Test("  TAKE key  ", "take", "key");
            Test("take the key", "take", "key");
            Test("grab the key", "take", "key");
            Test("inspect the ancient book", "examine", "ancient book");
        }

        private void Test(string input, string expectedVerb, string expectedObject)
        {
            ParsedCommand command = parser.Parse(input);

            bool passed =
                command.Verb == expectedVerb &&
                command.DirectObject == expectedObject;

            if (passed)
            {
                Console.WriteLine($"PASS : {input}");
            }
            else
            {
                Console.WriteLine($"FAIL : {input}");
                Console.WriteLine($"Expected:");
                Console.WriteLine($"  Verb   = {expectedVerb ?? "<null>"}");
                Console.WriteLine($"  Object = {expectedObject ?? "<null>"}");

                Console.WriteLine($"Actual:");
                Console.WriteLine($"  Verb   = {command.Verb ?? "<null>"}");
                Console.WriteLine($"  Object = {command.DirectObject ?? "<null>"}");
            }
        }
    }
}
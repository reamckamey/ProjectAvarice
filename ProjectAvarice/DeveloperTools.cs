using System;

namespace ProjectAvarice
{
    internal static class DeveloperTools
    {
        public static bool Run(string projectFolder)
        {
            Console.Clear();

            Console.WriteLine("=== Developer Tools ===");
            Console.WriteLine();
            Console.WriteLine("1. Play Game");
            Console.WriteLine("2. Dump Project");
            Console.WriteLine("3. Parser Tester");
            Console.WriteLine();
            Console.Write("Select an option: ");

            string? input = Console.ReadLine();

            ParserTester tester = new ParserTester();
            switch (input)
            {
                case "2":
                    ProjectDumper.Dump(projectFolder);
                    return true;

                case "3":
                    tester.Run();
                    return true;
            }

            return false;
        }
    }
}
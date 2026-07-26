using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace ProjectAvarice
{
    internal class ProjectDumper
    {
        public static void Dump(string projectFolder)
        {

            Console.WriteLine($"Searching: {projectFolder}");

            var files = Directory.GetFiles(
                    projectFolder,
                    "*.cs",
                    SearchOption.AllDirectories)
                .Where(f => !f.Contains(@"\bin\") && !f.Contains(@"\obj\"))
                .OrderBy(f => f);

            string outputPath = Path.Combine(projectFolder, "ProjectDump.txt");

            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                // =====================================================
                // PROJECT METADATA
                // =====================================================

                writer.WriteLine("PROJECT Avarice");
                writer.WriteLine("Version 0.1.0");
                writer.WriteLine("============================================================");
                writer.WriteLine();

                writer.WriteLine("Developer Snapshot");
                writer.WriteLine("------------------");
                writer.WriteLine("Purpose:");
                writer.WriteLine("Project Avarice is a long-term C# text adventure engine");
                writer.WriteLine("built from scratch as a software engineering learning");
                writer.WriteLine("project. The goal is to learn clean architecture, object-");
                writer.WriteLine("oriented programming, parser design, and engine development.");
                writer.WriteLine();

                writer.WriteLine("Design Philosophy:");
                writer.WriteLine("- Prioritize clean architecture over quick solutions.");
                writer.WriteLine("- Prefer extensibility over hard-coded logic.");
                writer.WriteLine("- Learn professional software engineering practices.");
                writer.WriteLine("- Treat this as an engine first, game second.");
                writer.WriteLine();

                writer.WriteLine("Current Architecture");
                writer.WriteLine("--------------------");
                writer.WriteLine("Game");
                writer.WriteLine(" ├── World");
                writer.WriteLine(" ├── Player");
                writer.WriteLine(" ├── Parser");
                writer.WriteLine(" │     ├── VerbDictionary");
                writer.WriteLine(" │     └── DirectionDictionary");
                writer.WriteLine(" └── CommandProcessor");
                writer.WriteLine();

                writer.WriteLine("Current Features");
                writer.WriteLine("----------------");
                writer.WriteLine("- Multi-room navigation");
                writer.WriteLine("- Direction parser");
                writer.WriteLine("- Verb normalization");
                writer.WriteLine("- Hidden items");
                writer.WriteLine("- Inventory");
                writer.WriteLine("- Item examination");
                writer.WriteLine("- Parser regression tests");
                writer.WriteLine("- Project dump utility");
                writer.WriteLine();

                writer.WriteLine("Current Coding Standards");
                writer.WriteLine("------------------------");
                writer.WriteLine("- Responsibilities stay inside the proper class.");
                writer.WriteLine("- Avoid giant switch statements when scalable alternatives exist.");
                writer.WriteLine("- Prefer dictionaries over repetitive branching.");
                writer.WriteLine("- Every parser improvement should keep previous tests passing.");
                writer.WriteLine("- Focus on readability over clever code.");
                writer.WriteLine();

                writer.WriteLine("Known Future Goals");
                writer.WriteLine("------------------");
                writer.WriteLine("- Convert public fields to C# properties.");
                writer.WriteLine("- Add constructors to major classes.");
                writer.WriteLine("- Make ParsedCommand immutable.");
                writer.WriteLine("- Introduce richer Item behaviors.");
                writer.WriteLine("- Add doors, locks, containers, NPCs and conversations.");
                writer.WriteLine("- Support multi-word parser phrases.");
                writer.WriteLine("- Eventually separate commands into their own classes.");
                writer.WriteLine("- Idea of splitting game world into light and dark segments across time.");
                writer.WriteLine("like a well kept castle and an old decrepid castle.");
                writer.WriteLine();

                writer.WriteLine("Project Statistics");
                writer.WriteLine("------------------");
                writer.WriteLine($"Generated : {DateTime.Now}");
                writer.WriteLine($"C# Files  : {files.Count()}");

                int totalLines = files.Sum(f => File.ReadAllLines(f).Length);
                writer.WriteLine($"Lines     : {totalLines}");

                writer.WriteLine();

                writer.WriteLine("============================================================");
                writer.WriteLine("SOURCE CODE");
                writer.WriteLine("============================================================");
                writer.WriteLine();

                foreach (var file in files)
                {
                    Console.WriteLine($"Writing {Path.GetFileName(file)}");

                    writer.WriteLine(new string('=', 80));
                    writer.WriteLine(Path.GetFileName(file));
                    writer.WriteLine(new string('=', 80));
                    writer.WriteLine();

                    writer.WriteLine(File.ReadAllText(file));

                    writer.WriteLine();
                    writer.WriteLine();
                }
            }

            Console.WriteLine();
            Console.WriteLine("Project dumped to:");
            Console.WriteLine(outputPath);

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = outputPath,
                UseShellExecute = true
            });

            Console.WriteLine($"Found {files.Count()} C# files.");
        }
    }
}
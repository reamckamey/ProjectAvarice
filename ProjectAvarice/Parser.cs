using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Text;
using System.Linq;

namespace ProjectAvarice
{
    internal class Parser
    {
        private VerbDictionary verbDictionary = new VerbDictionary();

        private DirectionDict directionDict = new DirectionDict();
        public ParsedCommand Parse(string input)
        {
            input = NormalizeInput(input);

            string[] words = Tokenize(input);

            words = RemoveArticles(words);

            words = NormalizeWords(words);

            return BuildCommand(words);
        }

        private string NormalizeInput(string input)
        {
            return (input ?? "").Trim().ToLower();
        }

        private string[] Tokenize(string input)
        {
            return input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        }

        private string[] RemoveArticles(string[] words)
        {
            return words.Where(w => w != "the" && w != "a" && w != "an").ToArray();
        }

        private string[] NormalizeWords(string[] words)
        {
            for (int i = 0; i < words.Length; i++)
            {
                words[i] = verbDictionary.Normalize(words[i]);

                words[i] = directionDict.Normalize(words[i]);

                //switch (words[i])
                //{
                //    case "n":
                //        words[i] = "north";
                //        break;

                //    case "s":
                //        words[i] = "south";
                //        break;

                //    case "e":
                //        words[i] = "east";
                //        break;

                //    case "w":
                //        words[i] = "west";
                //        break;

                //    case "l":
                //        words[i] = "look";
                //        break;

                //    case "i":
                //    case "inv":
                //        words[i] = "inventory";
                //        break;

                //    case "x":
                //    case "inspect":
                //    case "check":
                //        words[i] = "examine";
                //        break;

                //    case "grab":
                //    case "pickup":
                //    case "snatch":
                //    case "collect":
                //    case "acquire":
                //    case "obtain":
                //        words[i] = "take";
                //        break;

                //    case "walk":
                //    case "run":
                //        words[i] = "go";
                //        break;
                //}
            }

            return words;
        }

        private ParsedCommand BuildCommand(string[] words)
        {
            ParsedCommand command = new ParsedCommand();

            //console.writeline("-----");
            //console.writeline(string.join(", ", words));
            //console.writeline($"words: [{string.join("] [", words)}]");

            if (words.Length == 1)
            {
                switch (words[0])
                {
                    case "north":
                    case "south":
                    case "east":
                    case "west":
                    case "up":
                    case "down":
                        command.Verb = "go";
                        command.DirectObject = words[0];
                        return command;
                }
            }

            if (words.Length > 0)
                command.Verb = words[0];

            if (words.Length > 1)
                command.DirectObject = string.Join(" ", words.Skip(1));

            return command; 
        }
    }

}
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

            string[] tokens = Tokenize(input);

            tokens = RemoveArticles(tokens);

            tokens = NormalizeWords(tokens);

            return BuildCommand(tokens);
        }

        private string NormalizeInput(string input)
        {
            return (input ?? "").Trim().ToLower();
        }

        private string[] Tokenize(string input)
        {
            return input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        }

        private string[] RemoveArticles(string[] tokens)
        {
            return tokens.Where(w => w != "the" && w != "a" && w != "an").ToArray();
        }

        private string[] NormalizeWords(string[] tokens)
        {
            for (int i = 0; i < tokens.Length; i++)
            {
                tokens[i] = verbDictionary.Normalize(tokens[i]);

                tokens[i] = directionDict.Normalize(tokens[i]);
            }

            return tokens;
        }

        private ParsedCommand BuildCommand(string[] tokens)
        {
            if (tokens.Length == 0)
                return new ParsedCommand("", null);

            if (tokens.Length == 1)
            {
                switch (tokens[0])
                {
                    case "north":
                    case "south":
                    case "east":
                    case "west":
                    case "up":
                    case "down":
                        return new ParsedCommand("go", tokens[0]);
                }
            }

            return new ParsedCommand(
                tokens[0],
                tokens.Length > 1
                    ? string.Join(" ", tokens.Skip(1))
                    : null);
        }
    }

}
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Text;
using System.Linq;
using System.Runtime.CompilerServices;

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

            tokens = NormalizeVerbPhrase(tokens);

            //tokens = SplitAroundPrep(tokens);

            return BuildCommand(tokens);
        }

        private int FindPrepositionIndex(string[] tokens)
        {
            string[] prep = { "with", "to", "from", "at", "in", "into", "inside", "on", "onto", "under", "behind", "through" };
            for (int i = 1; i < tokens.Length; i++)
            {
                if (prep.Contains(tokens[i]))
                {
                    return i;
                }
            }
            return -1;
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
        private string[] NormalizeVerbPhrase(string[] tokens)
        {
            if (tokens.Length < 2)
                return tokens;

            string verbPhrase = $"{tokens[0]} {tokens[1]}";

            if (verbDictionary.VerbPhraseSynonyms.TryGetValue(verbPhrase, out string normalizedVerb))
            {
                return new[] { normalizedVerb }
                    .Concat(tokens.Skip(2))
                    .ToArray();
            }

            return tokens;
        }
        private ParsedCommand BuildCommand(string[] tokens)
        {

            if (tokens.Length == 0)
                return new ParsedCommand("", null, null, null);

            int prepIndex = FindPrepositionIndex(tokens);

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
                        return new ParsedCommand("go", tokens[0], null, null);

                    case "go":
                        return new ParsedCommand("no direction", null, null, null);
                }
            }

            if (prepIndex != -1)
            {
                string verb = tokens[0];
                string directObject = string.Join(" ", tokens.Skip(1).Take(prepIndex - 1));
                string preposition = tokens[prepIndex];
                string indirectObject = string.Join(" ", tokens.Skip(prepIndex + 1));

                return new ParsedCommand(verb, directObject, preposition, indirectObject);
            }

            return new ParsedCommand(tokens[0], tokens.Length > 1 ? string.Join(" ", tokens.Skip(1)) : null, null, null);

        }
    }
}



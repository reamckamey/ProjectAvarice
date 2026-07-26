using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectAvarice
{
    internal class VerbDictionary
    {
        private readonly Dictionary<string, string> verbSynonyms = new()
        {
            { "l", "look" },
            { "go", "go" },
            { "move", "go" },
            { "walk", "go" },
            { "run", "go" },
            { "quit", "quit" },
            { "q", "quit" },
            { "exit", "quit" },
            { "ex", "quit" },
            { "search", "search" },
            { "take", "take" },
            { "collect", "take" },
            { "grab", "take" },
            { "get", "take" },
            { "pickup", "take" },
            { "inventory", "inventory" },
            { "examine", "examine" },
            { "inspect", "examine" },
            { "check", "examine" },
            {"i", "inventory"  },
            {"inv", "inventory" },
            {"x", "examine" },
        };

        public readonly Dictionary<string, string> VerbPhraseSynonyms = new()
        {
            { "look at", "examine" },
            { "look around", "look" },
            { "look in", "examine" },
            { "look under", "examine" },
            { "look behind", "examine" },
            { "look through", "examine" },
            { "look inside", "examine" },
            { "search through", "examine " }
        };

        public string Normalize(string word)
        {
            if (verbSynonyms.TryGetValue(word, out string normalizedWord))
            {
                return normalizedWord;
            }

            return word;
        }
    }
}
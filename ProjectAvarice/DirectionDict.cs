using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectAvarice
{
    internal class DirectionDict
    {
        private readonly Dictionary<string, string> directionSynonyms = new()
        {
        { "n", "north" },
        { "s", "south" },
        { "e", "east" },
        { "w", "west" },
        { "u", "up" },
        { "d", "down" }
        };
        public string Normalize(string word)
        {
            if (directionSynonyms.TryGetValue(word, out string normalizedWord))
            {
                return normalizedWord;
            }

            return word;
        }
    }
}
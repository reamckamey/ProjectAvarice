using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectAvarice
{
    internal class ParsedCommand
    {
        public string Verb { get; }
        public string DirectObject { get; }
        public string Preposition { get; }
        public string IndirectObject { get; }
       
        public ParsedCommand(string verb, string? directObject, string? preposition, string? indirectObject)
        {
            Verb = verb;
            DirectObject = directObject;
            IndirectObject = indirectObject;
            Preposition = preposition;
        }
    }
}

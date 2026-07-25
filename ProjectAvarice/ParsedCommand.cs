using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectAvarice
{
    internal class ParsedCommand
    {
        public string Verb { get; }
        public string DirectObject { get; }

        public ParsedCommand(string verb, string directObject)
        {
            Verb = verb;
            DirectObject = directObject;
        }
    }
}

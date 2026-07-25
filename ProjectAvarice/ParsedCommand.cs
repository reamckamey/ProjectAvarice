using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectAvarice
{
    internal class ParsedCommand
    {
        public string Verb { get; set; }
        public string DirectObject { get; set; }

        public ParsedCommand(string verb, string directObject)
        {
            Verb = verb;
            DirectObject = directObject;
        }
    }
}

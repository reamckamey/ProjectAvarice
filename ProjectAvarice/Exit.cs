using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectAvarice
{
    internal class Exit
    {

        public Room Destination { get; }
        public Door? Door { get; }
        public Exit(Room destination, Door? door = null)
        {
            Destination = destination;
            Door = door;
        }

    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace EscapeRoom
{
    public class Tuer
    {
        public int X { get; private set; }
        public int Y { get; private set; }
        public bool IstOffen { get; set; }

        public Tuer(int x, int y)
        {
            X = x;
            Y = y;
            IstOffen = false;
        }
    }
}

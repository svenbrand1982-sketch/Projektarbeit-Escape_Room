using System;
using System.Collections.Generic;
using System.Text;

namespace EscapeRoom
{
    public class Spieler
    {
        public string Name { get; private set; }
        public Inventar SpielerInventar { get; private set; }
        public int X { get; set; }
        public int Y { get; set; }

        public Spieler(string name, int startX, int startY)
        {
            Name = name;
            X = startX;
            Y = startY;
            SpielerInventar = new Inventar();
        }
    }
}

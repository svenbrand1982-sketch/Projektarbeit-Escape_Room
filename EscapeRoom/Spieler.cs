using System;

namespace EscapeRoom
{
    public class Spieler
    {
        public string Name { get; set; }
        public int Lebenspunkte { get; set; }
        public int XPosition { get; set; }
        public int YPosition { get; set; }
        public Inventar SpielInventar { get; set; }

        public Spieler(string name)
        {
            Name = name;
            Lebenspunkte = 100; // Startet mit 100 HP
            XPosition = 1;
            YPosition = 1;
            SpielInventar = new Inventar();
        }

        public void Bewegen(int dx, int dy)
        {
            XPosition += dx;
            YPosition += dy;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;

namespace EscapeRoom
{
    public class Raum
    {
        public string Name { get; private set; }
        public int Breite { get; private set; }
        public int Hoehe { get; private set; }
        public Tuer RaumTuer { get; private set; }
        public List<Moebelstueck> Moebel { get; private set; }

        public Raum(string name, int breite, int hoehe, Tuer tuer)
        {
            Name = name;
            Breite = breite;
            Hoehe = hoehe;
            RaumTuer = tuer;
            Moebel = new List<Moebelstueck>();
        }

        public int GesammelteRaetselImRaum()
        {
            int summe = 0;
            foreach (var m in Moebel)
            {
                summe += m.GeloesteRaetselAnzahl();
            }
            return summe;
        }
    }
}

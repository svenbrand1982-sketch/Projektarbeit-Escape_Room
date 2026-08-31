using System;
using System.Collections.Generic;
using System.Text;

namespace EscapeRoom
{
    public class Moebelstueck
    {
        public char Symbol { get; private set; }
        public string Name { get; private set; }
        public int X { get; private set; }
        public int Y { get; private set; }
        public Gegenstand Inhalt { get; set; }
        public List<Raetsel> RaetselListe { get; private set; }

        public Moebelstueck(char symbol, string name, int x, int y, Gegenstand inhalt, List<Raetsel> raetselListe = null)
        {
            Symbol = symbol;
            Name = name;
            X = x;
            Y = y;
            Inhalt = inhalt;
            RaetselListe = raetselListe ?? new List<Raetsel>();
        }

        public int GeloesteRaetselAnzahl()
        {
            int count = 0;
            foreach (var r in RaetselListe)
            {
                if (r.IstGeloest) count++;
            }
            return count;
        }
    }
}

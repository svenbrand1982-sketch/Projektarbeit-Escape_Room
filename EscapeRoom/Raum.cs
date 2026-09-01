using System.Collections.Generic;

namespace EscapeRoom
{
    public class Raum // Repräsentiert einen Spielraum
    {
        public string Name { get; set; }
        public string Beschreibung { get; set; }
        public int Breite { get; set; }
        public int Hoehe { get; set; }
        public List<Moebelstueck> MoebelListe { get; set; } // Aggregation

        public Raum(string name, string beschreibung, int breite = 6, int hoehe = 6)
        {
            Name = name;
            Beschreibung = beschreibung;
            Breite = breite;
            Hoehe = hoehe;
            MoebelListe = new List<Moebelstueck>();
        }

        public Moebelstueck HoleMoebelAnPosition(int x, int y)
        {
            return MoebelListe.Find(m => m.XPosition == x && m.YPosition == y);
        }

        // Prüft, ob alle Rätsel im Raum gelöst wurden
        public bool AlleRaetselGeloest()
        {
            foreach (var moebel in MoebelListe)
            {
                if (moebel.EnthaltenesRaetsel != null && !moebel.EnthaltenesRaetsel.IstGeloest)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;

namespace EscapeRoom
{
    public class Raum
    {
        public string Name { get; set; }
        public string Beschreibung { get; set; }
        public List<Moebelstueck> MoebelListe { get; set; }

        public Raum(string name, string beschreibung)
        {
            Name = name;
            Beschreibung = beschreibung;
            MoebelListe = new List<Moebelstueck>();
        }

        // Prüft, ob alle Rätsel in diesem Raum gelöst sind
        public bool AlleRaetselGeloest()
        {
            foreach (var moebel in MoebelListe)
            {
                if (moebel.EnthaltenesRaetsel != null && !moebel.EnthaltenesRaetsel.IstGeloest)
                {
                    return false; // Mindestens ein Rätsel ist noch ungelöst!
                }
            }
            return true; // Alle Rätsel im Raum sind gelöst!
        }
    }
}
using System.Collections.Generic; // Importiert generische Listen aus dem Framework.

namespace EscapeRoom
{
    public class Raum // Repräsentiert einen Spielraum
    {
        public string Name { get; set; } // Name des Raumes.
        public string Beschreibung { get; set; } // Raumbeschreibung.
        public int Breite { get; set; } // Spaltenanzahl des Raumes.
        public int Hoehe { get; set; }  // Zeilenanzahl des Raumes.
        public List<Moebelstueck> MoebelListe { get; set; } //[BEZIEHUNG: Aggregation / 1:n] Ein Raum enthält viele

        public Raum(string name, string beschreibung, int breite = 6, int hoehe = 6) // Konstruktor mit Standardmaße
        {
            Name = name;                    // Weist Raumname zu.
            Beschreibung = beschreibung;    // Weist Raumbeschreibung zu.
            Breite = breite;                // Weist Raumbreite zu.
            Hoehe = hoehe;                  // Weist Raumhöhe zu.
            MoebelListe = new List<Moebelstueck>(); // Initialisiert die Liste zur Aufnahme von Möbelstücken.
        }

        public Moebelstueck HoleMoebelAnPosition(int x, int y) // Sucht ein Möbelstück anhand der Koordinaten.
        {
            // Gibt das Möbelstück zurück, dessen Koordinaten übereinstimmen (oder null)
            return MoebelListe.Find(m => m.XPosition == x && m.YPosition == y); 
        }

        // Prüft, ob alle Rätsel im Raum gelöst wurden
        public bool AlleRaetselGeloest() // Prüft, ob sämtliche Rätsel im Raum gelöst worden sind
        {
            foreach (var moebel in MoebelListe)
            {   // Wenn ein Möbelstück ein Rätsel hat und dieses NOCH NICHT gelöst ist...
                if (moebel.EnthaltenesRaetsel != null && !moebel.EnthaltenesRaetsel.IstGeloest)
                {
                    return false;  // ...sind nicht alle Rätsel gelöst
                }
            }
            return true; // Alle vorhandenen Rätsel sind gelöst
        }
    }
}

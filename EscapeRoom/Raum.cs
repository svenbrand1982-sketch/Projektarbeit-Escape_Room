using System.Collections.Generic; // Importiert List-Funktionalität

namespace EscapeRoom // Namensbereich des Projekts
{
    public class Raum // Klasse zur Darstellung eines Spielraums
    {
        public string Name { get; private set; } // Name des Raums
        public string Beschreibung { get; private set; } // Beschreibung der Raumaufgabe
        public int Breite { get; private set; } // Breite des Raums (Standard: 6)
        public int Hoehe { get; private set; } // Höhe des Raums (Standard: 6)

        public List<Moebelstueck> MoebelListe { get; private set; } // Aggregation: Ein Raum enthält mehrere Möbelstücke

        // Konstruktor zur Erstellung eines Raums
        public Raum(string name, string beschreibung, int breite = 6, int hoehe = 6)
        {
            Name = name; // Setzt den Raum-Namen
            Beschreibung = beschreibung; // Setzt die Beschreibung
            Breite = breite; // Setzt die Spielfeldbreite
            Hoehe = hoehe; // Setzt die Spielfeldhöhe
            MoebelListe = new List<Moebelstueck>(); // Initialisiert die Möbel-Liste
        }

        // Suche nach einem Möbelstück an einer bestimmten Koordinate
        public Moebelstueck HoleMoebelAnPosition(int x, int y)
        {
            // Gibt das Möbelstück zurück, dessen Position mit den übergebenen Koordinaten übereinstimmt
            return MoebelListe.Find(m => m.XPosition == x && m.YPosition == y);
        }
    }
}
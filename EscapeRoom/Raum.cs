using System.Collections.Generic; // Importiert List-Klassen

namespace EscapeRoom // Namensbereich des Projekts
{ // Öffnet den Namensbereich
    public class Raum // Repräsentiert den Spielraum inklusive Spielfeld und Objekten
    { // Öffnet die Klasse Raum
        public string Name { get; private set; } // Name des Raums
        public string Beschreibung { get; private set; } // Beschreibungstext
        public int Breite { get; private set; } = 6; // Breite des Raums (Spalten)
        public int Hoehe { get; private set; } = 6; // Höhe des Raums (Zeilen)
        public List<Moebelstueck> Moebel { get; private set; } // Liste aller Möbelstücke
        public int AktuelleRaetselStufe { get; set; } = 1; // Fortschritt: Welches Rätsel ist gerade an der Reihe (1-5)

        // Konstruktor initialisiert Möbel und Raumgrenzen
        public Raum(string name, string beschreibung) // Erstellt ein Raum-Objekt
        { // Öffnet den Konstruktor
            Name = name; // Setzt den Raumnamen
            Beschreibung = beschreibung; // Setzt die Raumbeschreibung
            Moebel = new List<Moebelstueck>(); // Erzeugt eine leere Möbel-Liste
        } // Schließt den Konstruktor

        // Findet ein Möbelstück an einer konkreten Position
        public Moebelstueck HoleMoebelAnPosition(int x, int y) // Liefert das Möbelstück an (x,y) zurück
        { // Öffnet die Methode HoleMoebelAnPosition
            return Moebel.Find(m => m.X == x && m.Y == y); // Sucht in der Liste nach den Koordinaten
        } // Schließt die Methode HoleMoebelAnPosition
    } // Schließt die Klasse Raum
} // Schließt den Namensbereich

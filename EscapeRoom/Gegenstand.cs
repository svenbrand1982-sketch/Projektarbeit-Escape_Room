using System; // Importiert System-Grundfunktionen

namespace EscapeRoom // Namensbereich des Projekts
{ // Öffnet den Namensbereich
    public class Gegenstand // Repräsentiert ein Item im Spiel
    { // Öffnet die Klasse Gegenstand
        public string Name { get; private set; } // Name des Gegenstands
        public string Beschreibung { get; private set; } // Beschreibung des Gegenstands
        public bool IstWichtigFuerRaetsel { get; private set; } // Gibt an, ob der Gegenstand zum Lösen eines Rätsels zwingend benötigt wird

        // Konstruktor zum Erstellen eines Gegenstands
        public Gegenstand(string name, string beschreibung, bool istWichtigFuerRaetsel) // Erstellt ein Gegenstands-Objekt
        { // Öffnet den Konstruktor
            Name = name; // Setzt den Namen
            Beschreibung = beschreibung; // Setzt die Beschreibung
            IstWichtigFuerRaetsel = istWichtigFuerRaetsel; // Speichert, ob das Item ein Schlüssel-Gegenstand ist
        } // Schließt den Konstruktor
    } // Schließt die Klasse Gegenstand
} // Schließt den Namensbereich

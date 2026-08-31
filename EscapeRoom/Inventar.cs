using System.Collections.Generic; // Importiert List-Strukturen

namespace EscapeRoom // Namensbereich des Projekts
{ // Öffnet den Namensbereich
    public class Inventar // Verwaltet die gesammelten Gegenstände des Spielers
    { // Öffnet die Klasse Inventar
        public List<Gegenstand> Gegenstaende { get; private set; } // Liste aller enthaltenen Gegenstände

        public Inventar() // Konstruktor initialisiert die Liste
        { // Öffnet den Konstruktor
            Gegenstaende = new List<Gegenstand>(); // Erstellt eine leere Liste
        } // Schließt den Konstruktor

        public void Hinzufuegen(Gegenstand item) // Fügt einen Gegenstand hinzu
        { // Öffnet die Methode Hinzufuegen
            Gegenstaende.Add(item); // Speichert das Item in der Liste
        } // Schließt die Methode Hinzufuegen

        public bool Enthaelt(string gegenstandName) // Prüft, ob ein bestimmtes Item im Inventar liegt
        { // Öffnet die Methode Enthaelt
            return Gegenstaende.Exists(g => g.Name.Equals(gegenstandName, System.StringComparison.OrdinalIgnoreCase)); // Prüft ignoriert Groß-/Kleinschreibung
        } // Schließt die Methode Enthaelt
    } // Schließt die Klasse Inventar
} // Schließt den Namensbereich
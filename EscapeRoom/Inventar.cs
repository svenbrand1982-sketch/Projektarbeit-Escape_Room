using System; // Importiert grundlegende System-Funktionen
using System.Collections.Generic; // Importiert generische Sammlungen wie List

namespace EscapeRoom // Namensbereich des Projekts
{
    public class Inventar // Klasse zur Verwaltung des Spielerinventars (Beziehung 1:n zu Gegenstand)
    {
        public List<Gegenstand> GegenstandsListe { get; private set; } // Liste zur Speicherung der Gegenstände

        // Konstruktor zum Initialisieren des Inventars
        public Inventar()
        {
            GegenstandsListe = new List<Gegenstand>(); // Erstellt eine neue leere Liste für Gegenstände
        }

        // Methode zum Hinzufügen eines Gegenstands ins Inventar
        public void Hinzufuegen(Gegenstand gegenstand)
        {
            if (gegenstand != null) // Prüft, ob der übergebene Gegenstand vorhanden (nicht null) ist
            {
                GegenstandsListe.Add(gegenstand); // Fügt den Gegenstand der Liste hinzu
            }
        }

        // Methode zur Überprüfung, ob ein bestimmter Gegenstand vorhanden ist
        public bool Enthaelt(string gegenstandName)
        {
            // Durchsucht die Liste nach einem Gegenstand mit dem passenden Namen
            return GegenstandsListe.Exists(g => g.Name.Equals(gegenstandName, StringComparison.OrdinalIgnoreCase));
        }
    }
}
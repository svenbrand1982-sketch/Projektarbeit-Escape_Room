using System;
using System.Collections.Generic; // Benötigt für die Verwendung von List<T>

namespace EscapeRoom
{
    public class Inventar // Verwaltet die Gegenstände des Spielers
    {
        // BEZIEHUNG: Aggregation ("hat-viele")
        // Ein Inventar enthält eine Liste von 'Gegenstand'-Objekten. 
        // Gegenstände können auch ohne das Inventar existieren.
        public List<Gegenstand> GegenstandsListe { get; set; }

        // Konstruktor: Erstellt die leere Liste für Gegenstände
        public Inventar()
        {
            GegenstandsListe = new List<Gegenstand>();
        }

        // Fügt einen Gegenstand zur Liste hinzu, sofern dieser nicht null ist
        public void Hinzufuegen(Gegenstand item)
        {
            if (item != null)
            {
                GegenstandsListe.Add(item);
            }
        }
        // Prüft, ob ein Gegenstand mit einem bestimmten Namen im Inventar existiert
        public bool Enthaelt(string name)
        {   // Durchsucht die Liste ohne Berücksichtigung von Groß-/Kleinschreibung
            return GegenstandsListe.Exists(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
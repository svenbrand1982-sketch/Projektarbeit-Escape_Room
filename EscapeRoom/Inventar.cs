using System;
using System.Collections.Generic;

namespace EscapeRoom
{
    public class Inventar // Verwaltet die Gegenstände des Spielers
    {
        public List<Gegenstand> GegenstandsListe { get; set; }

        public Inventar()
        {
            GegenstandsListe = new List<Gegenstand>();
        }

        public void Hinzufuegen(Gegenstand item)
        {
            if (item != null)
            {
                GegenstandsListe.Add(item);
            }
        }

        public bool Enthaelt(string name)
        {
            return GegenstandsListe.Exists(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
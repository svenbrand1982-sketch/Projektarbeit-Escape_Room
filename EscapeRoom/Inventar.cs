using System;
using System.Collections.Generic;

namespace EscapeRoom
{
    public class Inventar
    {
        public List<Gegenstand> GegenstandsListe { get; set; }

        public Inventar()
        {
            GegenstandsListe = new List<Gegenstand>();
        }

        public void Hinzufuegen(Gegenstand item)
        {
            GegenstandsListe.Add(item);
            Console.WriteLine($"[Inventar] {item.Name} wurde hinzugefügt.");
        }

        public bool Enthaelat(string name)
        {
            return GegenstandsListe.Exists(g => g.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
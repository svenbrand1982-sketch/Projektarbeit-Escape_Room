using System;
using System.Collections.Generic;
using System.Text;

namespace EscapeRoom
{
    public class Inventar
    {
        private List<Gegenstand> gegenstaende = new List<Gegenstand>();

        public void Hinzufuegen(Gegenstand gegenstand)
        {
            gegenstaende.Add(gegenstand);
        }

        public void Anzeigen()
        {
            Console.Clear();
            Console.WriteLine("=== DEIN INVENTAR ===");
            if (gegenstaende.Count == 0)
            {
                Console.WriteLine("Das Inventar ist leer.");
            }
            else
            {
                foreach (var g in gegenstaende)
                {
                    Console.WriteLine($"- {g.Name}: {g.Beschreibung}");
                }
            }
            Console.WriteLine("\nDrücke eine beliebige Taste zum Fortfahren...");
            Console.ReadKey(true);
        }
    }
}

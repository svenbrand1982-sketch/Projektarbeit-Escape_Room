using System;

namespace EscapeRoom
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ESCAPE ROOM SPIEL ===");
            Console.Write("Gib deinen Spielernamen ein: ");
            string name = Console.ReadLine();

            Spielsteuerung spiel = new Spielsteuerung(name);

            bool laeuft = true;
            while (laeuft)
            {
                Console.WriteLine("\n--------------------------------------------------");
                Console.WriteLine($"Raum: {spiel.AktuellerRaum.Name} | LP: {spiel.AktuellerSpieler.Lebenspunkte}/100");
                Console.WriteLine("Vorhandene Möbelstücke:");

                for (int i = 0; i < spiel.AktuellerRaum.MoebelListe.Count; i++)
                {
                    var m = spiel.AktuellerRaum.MoebelListe[i];
                    string status = (m.EnthaltenesRaetsel != null && m.EnthaltenesRaetsel.IstGeloest) ? "[Gelöst]" : "[Offen]";
                    Console.WriteLine($"  {i + 1}. {m.Name} {status}");
                }

                Console.WriteLine("\nAktionen:");
                Console.WriteLine("  1-X: Möbelstück untersuchen / Rätsel lösen");
                Console.WriteLine("  N  : In den nächsten Raum gehen (Tür)");
                Console.WriteLine("  Q  : Spiel beenden");
                Console.Write("Auswahl: ");

                string eingabe = Console.ReadLine().Trim().ToUpper();

                if (eingabe == "Q")
                {
                    laeuft = false;
                }
                else if (eingabe == "N")
                {
                    spiel.NaechsterRaum();
                }
                else if (int.TryParse(eingabe, out int auswahl) && auswahl >= 1 && auswahl <= spiel.AktuellerRaum.MoebelListe.Count)
                {
                    var gewaehltesMoebel = spiel.AktuellerRaum.MoebelListe[auswahl - 1];
                    spiel.InteragiereMitMoebel(gewaehltesMoebel);
                }
                else
                {
                    Console.WriteLine("Ungültige Eingabe!");
                }
            }
        }
    }
}
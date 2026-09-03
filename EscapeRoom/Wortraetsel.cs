using System;

namespace EscapeRoom
{
    public class Wortraetsel : Raetsel // Erbt von der abstrakten Basisklasse Raetsel
    {
        public string LoesungsWort { get; set; } // Das gesuchte Lösungswort

        public Wortraetsel(string frage, string loesungsWort, int schadenBeiFalsch, string strafText)
            : base(frage, schadenBeiFalsch, strafText)
        {
            LoesungsWort = loesungsWort;
        }

        // Überschreibt die Methode (Polymorphie)
        public override bool PruefeAntwort(string eingabe)
        {
            // Vergleicht den Text ohne Berücksichtigung von Groß-/Kleinschreibung
            return eingabe.Trim().Equals(LoesungsWort, StringComparison.OrdinalIgnoreCase);
        }
    }
}
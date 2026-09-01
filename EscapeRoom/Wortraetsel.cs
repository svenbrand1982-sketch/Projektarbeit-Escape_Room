using System;

namespace EscapeRoom
{
    public class Wortraetsel : Raetsel
    {
        public string LoesungsWort { get; set; }

        public Wortraetsel(string frage, string loesungsWort, int schadenBeiFalsch, string strafText)
            : base(frage, schadenBeiFalsch, strafText)
        {
            LoesungsWort = loesungsWort;
        }

        public override bool PruefeAntwort(string eingabe)
        {
            // Vergleicht ohne Rücksicht auf Groß-/Kleinschreibung
            return eingabe.Trim().Equals(LoesungsWort, StringComparison.OrdinalIgnoreCase);
        }
    }
}
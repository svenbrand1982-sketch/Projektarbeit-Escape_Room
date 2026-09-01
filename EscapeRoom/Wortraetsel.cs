// Datei: Wortraetsel.cs
using System;

namespace EscapeRoom
{
    // Erbt von Raetsel
    public class Wortraetsel : Raetsel
    {
        public string LoesungsWort { get; set; }

        public Wortraetsel(string frage, string loesungsWort, int schadenBeiFalsch, string strafText)
            : base(frage, schadenBeiFalsch, strafText)
        {
            LoesungsWort = loesungsWort;
        }

        // Überschreibt die Methode der Basisklasse
        public override bool PruefeAntwort(string eingabe)
        {
            // Ignoriert Leerzeichen am Rand und Groß-/Kleinschreibung
            return eingabe.Trim().ToLower() == LoesungsWort.ToLower();
        }
    }
}
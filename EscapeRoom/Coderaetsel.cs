// Datei: Coderaetsel.cs
using System;

namespace EscapeRoom
{
    // Erbt von Raetsel
    public class Coderaetsel : Raetsel
    {
        public string LoesungsCode { get; set; }

        public Coderaetsel(string frage, string loesungsCode, int schadenBeiFalsch, string strafText)
            : base(frage, schadenBeiFalsch, strafText)
        {
            LoesungsCode = loesungsCode;
        }

        // Überschreibt die Methode der Basisklasse
        public override bool PruefeAntwort(string eingabe)
        {
            // Bei Codes (z.B. "1-A-3-B") wollen wir exakte Übereinstimmung
            return eingabe.Trim() == LoesungsCode;
        }
    }
}
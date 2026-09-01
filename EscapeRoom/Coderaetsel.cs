using System;

namespace EscapeRoom
{
    public class Coderaetsel : Raetsel
    {
        public string LoesungsCode { get; set; }

        public Coderaetsel(string frage, string loesungsCode, int schadenBeiFalsch, string strafText)
            : base(frage, schadenBeiFalsch, strafText)
        {
            LoesungsCode = loesungsCode;
        }

        public override bool PruefeAntwort(string eingabe)
        {
            // Bei Codes genauer String-Vergleich
            return eingabe.Trim() == LoesungsCode;
        }
    }
}
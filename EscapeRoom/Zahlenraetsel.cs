using System;

namespace EscapeRoom
{
    public class Zahlenraetsel : Raetsel
    {
        public int LoesungsZahl { get; set; }

        public Zahlenraetsel(string frage, int loesungsZahl, int schadenBeiFalsch, string strafText)
            : base(frage, schadenBeiFalsch, strafText)
        {
            LoesungsZahl = loesungsZahl;
        }

        public override bool PruefeAntwort(string eingabe)
        {
            if (int.TryParse(eingabe.Trim(), out int eingabeZahl))
            {
                return eingabeZahl == LoesungsZahl;
            }
            return false;
        }
    }
}
using System;

namespace EscapeRoom
{
    public class Zahlenraetsel : Raetsel // Erbt von der Basisklasse Raetsel
    {
        public int LoesungsZahl { get; set; } // Die gesuchte Zahl

        public Zahlenraetsel(string frage, int loesungsZahl, int schadenBeiFalsch, string strafText)
            : base(frage, schadenBeiFalsch, strafText)
        {
            LoesungsZahl = loesungsZahl;
        }

        // Überschreibt die Methode (Polymorphie)
        public override bool PruefeAntwort(string eingabe)
        {
            // Konvertiert die Eingabe in eine Zahl und prüft sie
            if (int.TryParse(eingabe.Trim(), out int eingabeZahl))
            {
                return eingabeZahl == LoesungsZahl;
            }
            return false;
        }
    }
}
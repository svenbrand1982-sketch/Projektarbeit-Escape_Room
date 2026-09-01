// Datei: Zahlenraetsel.cs
using System;

namespace EscapeRoom
{
    // Erbt von Raetsel
    public class Zahlenraetsel : Raetsel
    {
        public int LoesungsZahl { get; set; }

        public Zahlenraetsel(string frage, int loesungsZahl, int schadenBeiFalsch, string strafText)
            : base(frage, schadenBeiFalsch, strafText)
        {
            LoesungsZahl = loesungsZahl;
        }

        // Überschreibt die Methode der Basisklasse
        public override bool PruefeAntwort(string eingabe)
        {
            // Versucht die Texteingabe in eine ganze Zahl umzuwandeln
            if (int.TryParse(eingabe.Trim(), out int eingabeZahl))
            {
                return eingabeZahl == LoesungsZahl;
            }
            return false; // Eingabe war keine gültige Zahl oder falsch
        }
    }
}
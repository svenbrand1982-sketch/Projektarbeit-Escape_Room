using System;

namespace EscapeRoom
{
    public class Zahlenraetsel : Raetsel // Erbt von der Basisklasse Raetsel
    {
        public int LoesungsZahl { get; set; } 

        public Zahlenraetsel(string frage, int loesungsZahl, int schadenBeiFalsch, string strafText) // loesungszahl wird nicht geerbt 
            : base(frage, schadenBeiFalsch, strafText)  // diese Parameter werden von der Klasse Raetsel geerbt
        {
            LoesungsZahl = loesungsZahl;   
        }

        // Überschreibt die Methode (Polymorphie) mit "override" durch die abstrakte Klasse Raetsel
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
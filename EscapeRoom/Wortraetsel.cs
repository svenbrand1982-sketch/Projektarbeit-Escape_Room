using System;

namespace EscapeRoom
{
    public class Wortraetsel : Raetsel // Erbt von der abstrakten Basisklasse Raetsel
    {
        public string LoesungsWort { get; set; } // Das gesuchte Lösungswort

        public Wortraetsel(string frage, string loesungsWort, int schadenBeiFalsch, string strafText) // loesungswort wid direkt von der Property an den Konstruktor
                                                                                                      // übergeben
            : base(frage, schadenBeiFalsch, strafText)  // Über die Basisklasse werden frage,
                                                        // schadenBeiFalsch, strafText übergeben 
                                                        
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
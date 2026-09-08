using System; // Importiert System-Standardbibliothek für StringComparison.

namespace EscapeRoom
{
    public class Wortraetsel : Raetsel // Erbt von der abstrakten Basisklasse Raetsel
                                       // [BEZIEHUNG: Vererbung / "ist-ein"] Subklasse erbt von der abstrakten Klasse Raetsel.
    {
        public string LoesungsWort { get; set; } // Das gesuchte Lösungswort

        public Wortraetsel(string frage, string loesungsWort, int schadenBeiFalsch, string strafText) // loesungswort wid direkt von der Property an den Konstruktor
                                                                                                      // übergeben
            : base(frage, schadenBeiFalsch, strafText)    // [BEZIEHUNG: Konstruktorweiterleitung] Reicht Werte an den Basis-Konstruktor von Raetsel weiter.
                                                          // Über die Basisklasse werden frage, schadenBeiFalsch, strafText übergeben 

        {
            LoesungsWort = loesungsWort;                 // Speichert das Lösungswort im Objekt.
        }

        // Überschreibt die Methode (Polymorphie)
        public override bool PruefeAntwort(string eingabe)  // [BEZIEHUNG: Polymorphie] Überschreibt die
                                                            // abstrakte Methode der Basisklasse Raetsel.
        {
             // Vergleicht den Text ohne Berücksichtigung von Groß-/Kleinschreibung
            return eingabe.Trim().Equals(LoesungsWort, StringComparison.OrdinalIgnoreCase);// Prüft Wort-Übereinstimmung ohne Case-Sensitivity.
        }
    }
}

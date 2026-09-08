namespace EscapeRoom
{
    public class Coderaetsel : Raetsel // Erbt von der Basisklasse Raetsel
                                       // BEZIEHUNG: Spezialisierung / Vererbung ("ist-ein")
                                       // Coderaetsel ERBT von der abstrakten Basisklasse Raetsel
    {
        public string LoesungsCode { get; set; } // Speichert den exakten Code als String

        // Konstruktor reicht Parameter über 'base(...)' an den Konstruktor von 'Raetsel' weiter
        public Coderaetsel(string frage, string loesungsCode, int schadenBeiFalsch, string strafText)
            : base(frage, schadenBeiFalsch, strafText)
        {
            LoesungsCode = loesungsCode; // Speichert den spezifischen Lösungscode
        }

        // Überschreibt die Methode (Polymorphie)
        // BEZIEHUNG: Überschreibung (Polymorphie)
        // Implementiert die abstrakte Methode 'PruefeAntwort' für exakte String-Vergleiche
        public override bool PruefeAntwort(string eingabe)
        {
            // Entfernt Leerzeichen am Anfang/Ende und prüft exakte Übereinstimmung // Exakter String-Vergleich für Codes
            return eingabe.Trim() == LoesungsCode;
        }
    }
}

namespace EscapeRoom
{
    public class Coderaetsel : Raetsel // Erbt von der Basisklasse Raetsel
    {
        public string LoesungsCode { get; set; } // Der exakte Code

        public Coderaetsel(string frage, string loesungsCode, int schadenBeiFalsch, string strafText)
            : base(frage, schadenBeiFalsch, strafText)
        {
            LoesungsCode = loesungsCode;
        }

        // Überschreibt die Methode (Polymorphie)
        public override bool PruefeAntwort(string eingabe)
        {
            // Exakter String-Vergleich für Codes
            return eingabe.Trim() == LoesungsCode;
        }
    }
}
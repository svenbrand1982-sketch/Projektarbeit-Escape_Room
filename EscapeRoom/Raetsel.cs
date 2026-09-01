namespace EscapeRoom // Namensbereich des Projekts
{
    public abstract class Raetsel // Abstrakte Basisklasse für alle Rätseltypen (Vererbung)
    {
        public string Frage { get; set; } // Die Rätselfrage
        public bool IstGeloest { get; set; } // Status, ob das Rätsel gelöst wurde
        public int SchadenBeiFalsch { get; set; } // Schaden bei falscher Antwort
        public string StrafText { get; set; } // Beschreibung der Bestrafung

        // Konstruktor der Basisklasse
        public Raetsel(string frage, int schadenBeiFalsch, string strafText)
        {
            Frage = frage;
            SchadenBeiFalsch = schadenBeiFalsch;
            StrafText = strafText;
            IstGeloest = false;
        }

        // Abstrakte Methode für Polymorphie: Jede Unterklasse implementiert ihre eigene Prüflogik
        public abstract bool PruefeAntwort(string eingabe);
    }
}
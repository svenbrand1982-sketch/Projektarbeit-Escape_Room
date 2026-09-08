namespace EscapeRoom // Namensbereich des Projekts
{
    public abstract class Raetsel // Abstrakte Basisklasse für alle Rätseltypen (Vererbung)
                                  // BEZIEHUNG: Abstrakte Basisklasse
                                  // Vererbungshierarchie: Raetsel -> Wortraetsel, Zahlenraetsel, Coderaetsel
    {
        public string Frage { get; set; } // Die Rätselfrage, die dem Spieler gestellt wird
        public bool IstGeloest { get; set; } // Zustand: true, wenn das Rätsel bereits gelöst wurde
        public int SchadenBeiFalsch { get; set; } // Abzuziehende Lebenspunkte bei falscher Antwort
        public string StrafText { get; set; } // Textmeldung, die bei falscher Antwort erscheint

        // Konstruktor der abstrakten Basisklasse
        public Raetsel(string frage, int schadenBeiFalsch, string strafText)
        {
            Frage = frage;
            SchadenBeiFalsch = schadenBeiFalsch;
            StrafText = strafText;
            IstGeloest = false; // Initial ist jedes Rätsel ungelöst
        }

        // BEZIEHUNG: Polymorphie (Vielgestaltigkeit)
        // Abstrakte Methode: Muss von allen abgeleiteten Klassen individuell überschrieben werden
        // Abstrakte Methode für Polymorphie: Jede Unterklasse implementiert ihre eigene Prüflogik
        public abstract bool PruefeAntwort(string eingabe);
    }
}


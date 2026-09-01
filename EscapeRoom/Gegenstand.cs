namespace EscapeRoom // Namensbereich des Projekts
{
    public class Gegenstand // Klasse zur Repräsentation eines Gegenstands im Spiel
    {
        public string Name { get; private set; } // Eigenschaft für den Namen des Gegenstands (Kapselung)
        public string Beschreibung { get; private set; } // Eigenschaft für die Beschreibung des Gegenstands

        // Konstruktor zum Erstellen eines neuen Gegenstands
        public Gegenstand(string name, string beschreibung)
        {
            Name = name; // Weist den übergebenen Namen der Eigenschaft zu
            Beschreibung = beschreibung; // Weist die übergebene Beschreibung der Eigenschaft zu
        }
    }
}

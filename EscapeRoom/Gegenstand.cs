namespace EscapeRoom
{
    public class Gegenstand // Klasse für aufsammelbare Items //// Repräsentiert ein Aufsammelbares Item im Spiel
    {
        public string Name { get; set; } // Name des Gegenstands (z.B. "Buch") 
        public string Beschreibung { get; set; } // Detailbeschreibung des Gegenstands 

        // Konstruktor zur Initialisierung eines neuen Gegenstand-Objekts
        public Gegenstand(string name, string beschreibung)
        {
            Name = name; // Weist den Namen zu
            Beschreibung = beschreibung; // Weist die Beschreibung zu
        }
    }
}


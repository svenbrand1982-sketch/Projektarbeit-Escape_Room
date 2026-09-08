namespace EscapeRoom
{
    public class Moebelstueck // Repräsentiert ein interaktives Objekt auf dem Spielfeld
    {
        public string Name { get; set; }    // Name des Möbelstücks (z.B. "Schreibtisch")
        public string Beschreibung { get; set; }  // Beschreibungstext beim Untersuchen
        public string Symbol { get; set; } // Emoji-Visualisierung für das Spielfeld
        public int XPosition { get; set; } // X-Koordinate auf dem Raum-Gitter
        public int YPosition { get; set; } // Y-Koordinate auf dem Raum-Gitter


        public Gegenstand EnthaltenesItem { get; set; } // Assoziation
        public Raetsel EnthaltenesRaetsel { get; set; } // Assoziation zum Rätsel

        // Konstruktor der Klasse "Moebelstueck", der beim Erstellen eines neuen Objekts aufgerufen wird.
        // Er erwartet 5 Parameter als Eingabe: Name, Beschreibung, Symbol (Emoji) und die X/Y-Koordinaten.
        public Moebelstueck(string name, string beschreibung, string symbol, int x, int y)
        {
            // Weist der Property "Name" des Objekts den übergebenen Wert "name" zu.
            Name = name;

            // Weist der Property "Beschreibung" den übergebenen Wert "beschreibung" zu.
            Beschreibung = beschreibung;

            // Weist der Property "Symbol" das übergebene Emoji oder Zeichen zu.
            Symbol = symbol;

            // Speichert die X-Koordinate auf dem Spielfeld in der Eigenschaft "XPosition".
            XPosition = x;

            // Speichert die Y-Koordinate auf dem Spielfeld in der Eigenschaft "YPosition".
            YPosition = y;
        }
    }
}

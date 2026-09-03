namespace EscapeRoom
{
    public class Moebelstueck // Interaktives Element im Raum
    {
        public string Name { get; set; }
        public string Beschreibung { get; set; }
        public string Symbol { get; set; } // Emoji für das Spielfeld
        public int XPosition { get; set; }
        public int YPosition { get; set; }


        public Gegenstand EnthaltenesItem { get; set; } // Assoziation
        public Raetsel EnthaltenesRaetsel { get; set; } // Assoziation zum Rätsel

        // Konstruktor der Klasse "Moebelstueck", der beim Erstellen eines neuen Objekts aufgerufen wird.
        // Er erwartet 5 Parameter als Eingabe: Name, Beschreibung, Symbol (Emoji) und die X/Y-Koordinaten.
        public Moebelstueck(string name, string beschreibung, string symbol, int x, int y)
        {
            // Weist dem Property "Name" des Objekts den übergebenen Wert "name" zu.
            Name = name;

            // Weist dem Property "Beschreibung" den übergebenen Wert "beschreibung" zu.
            Beschreibung = beschreibung;

            // Weist dem Property "Symbol" das übergebene Emoji oder Zeichen zu.
            Symbol = symbol;

            // Speichert die X-Koordinate auf dem Spielfeld in der Eigenschaft "XPosition".
            XPosition = x;

            // Speichert die Y-Koordinate auf dem Spielfeld in der Eigenschaft "YPosition".
            YPosition = y;
        }
    }
}
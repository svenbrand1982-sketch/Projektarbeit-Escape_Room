namespace EscapeRoom // Namensbereich des Projekts
{
    public class Moebelstueck // Klasse für interaktive Objekte im Raum
    {
        public string Name { get; private set; } // Name des Möbelstücks
        public string Symbol { get; private set; } // Anzeigesymbol (Emoji/Text) auf dem Spielfeld
        public int XPosition { get; private set; } // X-Koordinate im Raum
        public int YPosition { get; private set; } // Y-Koordinate im Raum
        public Gegenstand EnthaltenesItem { get; set; } // Optionaler Gegenstand, der im Möbelstück liegt

        public Raetsel EnthaltenesRaetsel { get; set; } // Schnittstelle zum Mitschüler: Das dazugehörige Rätsel

        // Konstruktor zur Erstellung eines Möbelstücks
        public Moebelstueck(string name, string symbol, int x, int y, Gegenstand item = null, Raetsel raetsel = null)
        {
            Name = name; // Setzt den Namen
            Symbol = symbol; // Setzt das Anzeigesymbol
            XPosition = x; // Setzt die X-Position
            YPosition = y; // Setzt die Y-Position
            EnthaltenesItem = item; // Speichert das optionale Item
            EnthaltenesRaetsel = raetsel; // Speichert das optionale Rätsel
        }
    }
}
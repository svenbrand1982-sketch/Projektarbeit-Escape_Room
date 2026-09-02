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

        public Moebelstueck(string name, string beschreibung, string symbol, int x, int y) // Konsturktor + erwartete Parameter
        {
            Name = name;
            Beschreibung = beschreibung;
            Symbol = symbol;
            XPosition = x;
            YPosition = y;
        }
    }
}
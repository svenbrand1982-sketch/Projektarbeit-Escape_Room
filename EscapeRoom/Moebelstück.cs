namespace EscapeRoom
{
    public class Moebelstueck
    {
        public string Name { get; set; }
        public string Beschreibung { get; set; }
        public char Symbol { get; set; }
        public int XPosition { get; set; }
        public int YPosition { get; set; }

        public Gegenstand EnthaltenesItem { get; set; }
        public Raetsel EnthaltenesRaetsel { get; set; }

        public Moebelstueck(string name, string beschreibung, char symbol, int x, int y)
        {
            Name = name;
            Beschreibung = beschreibung;
            Symbol = symbol;
            XPosition = x;
            YPosition = y;
        }
    }
}
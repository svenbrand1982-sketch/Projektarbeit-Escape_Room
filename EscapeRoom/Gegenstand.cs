namespace EscapeRoom
{
    public class Gegenstand // Klasse für aufsammelbare Items
    {
        public string Name { get; set; }
        public string Beschreibung { get; set; }

        public Gegenstand(string name, string beschreibung)
        {
            Name = name;
            Beschreibung = beschreibung;
        }
    }
}
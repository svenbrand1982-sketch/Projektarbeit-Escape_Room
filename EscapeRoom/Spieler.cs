namespace EscapeRoom
{
    public class Spieler // Repräsentiert den Spieler
    {
        public string Name { get; set; }
        public int Lebenspunkte { get; set; } // Aktuelle HP (Start: 100)
        public int XPosition { get; set; }
        public int YPosition { get; set; }
        public Inventar SpielInventar { get; set; } // 1:1 Beziehung zum Inventar

        public Spieler(string name)
        {
            Name = name;
            Lebenspunkte = 100;
            XPosition = 1;
            YPosition = 1;
            SpielInventar = new Inventar();
        }

        public void Bewegen(int dx, int dy, int breite, int hoehe)
        {
            int zielX = XPosition + dx;
            int zielY = YPosition + dy;

            // Prüft, ob die Bewegung innerhalb des Raumes liegt
            if (zielX >= 0 && zielX < breite && zielY >= 0 && zielY < hoehe)
            {
                XPosition = zielX;
                YPosition = zielY;
            }
        }
    }
}
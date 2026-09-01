namespace EscapeRoom // Namensbereich des Projekts
{
    public class Spieler // Klasse zur Repräsentation des Spielers
    {
        public string Name { get; private set; } // Name des Spielers (Kapselung)
        public int XPosition { get; private set; } // X-Koordinate des Spielers auf der Karte
        public int YPosition { get; private set; } // Y-Koordinate des Spielers auf der Karte

        public Inventar SpielInventar { get; private set; } // 1:1-Beziehung: Jeder Spieler besitzt ein Inventar

        // Konstruktor für die Initialisierung des Spielers
        public Spieler(string name, int startX, int startY)
        {
            Name = name; // Setzt den Namen des Spielers
            XPosition = startX; // Setzt die Start-X-Koordinate
            YPosition = startY; // Setzt die Start-Y-Koordinate
            SpielInventar = new Inventar(); // Erzeugt ein neues Inventar für den Spieler
        }

        // Methode zum Neusetzen der Spielerposition (z. B. beim Raumwechsel)
        public void PositionSetzen(int neuesX, int neuesY)
        {
            XPosition = neuesX; // Aktualisiert die X-Position
            YPosition = neuesY; // Aktualisiert die Y-Position
        }

        // Methode zur Bewegung des Spielers innerhalb des Spielfelds
        public void Bewegen(int deltaX, int deltaY, int raumBreite, int raumHoehe)
        {
            int zielX = XPosition + deltaX; // Berechnet die potenzielle neue X-Position
            int zielY = YPosition + deltaY; // Berechnet die potenzielle neue Y-Position

            // Prüft, ob die Zielposition innerhalb der Raumgrenzen liegt
            if (zielX >= 0 && zielX < raumBreite && zielY >= 0 && zielY < raumHoehe)
            {
                XPosition = zielX; // Übernimmt die neue X-Position
                YPosition = zielY; // Übernimmt die neue Y-Position
            }
        }
    }
}
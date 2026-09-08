namespace EscapeRoom
{
    public class Spieler // Repräsentiert den Spieler
    {
        public string Name { get; set; } // Der Name des Spielers.
        public int Lebenspunkte { get; set; } // Aktuelle HP (Start: 100)
        public int XPosition { get; set; } // Aktuelle X-Koordinate des Spielers.
        public int YPosition { get; set; } // Aktuelle Y-Koordinate des Spielers.
        public Inventar SpielInventar { get; set; } // 1:1 Beziehung zum Inventar [BEZIEHUNG: Komposition] 

        public Spieler(string name) // Konstruktor der Spielerklasse.
        {
            Name = name; // Weist den Namen zu.
            Lebenspunkte = 100; // Setzt die HP zu Beginn auf 100.
            XPosition = 1;      // Setzt die Start-X-Koordinate auf 1.
            YPosition = 1;      // Setzt die Start-Y-Koordinate auf 1.
            SpielInventar = new Inventar(); // [BEZIEHUNG: Komposition] Erzeugt die Lebensdauer-gebundene Inventar-I
        }

        public void Bewegen(int dx, int dy, int breite, int hoehe) // Passt die Koordinaten unter Einhaltung der Grenzen
        {
            int zielX = XPosition + dx; // Errechnet die Ziel-X-Koordinate.
            int zielY = YPosition + dy; // Errechnet die Ziel-Y-Koordinate.

            // Prüft, ob die Bewegung innerhalb des Raumes liegt
            if (zielX >= 0 && zielX < breite && zielY >= 0 && zielY < hoehe) // Prüft die Grenzen der Map.
            {
                XPosition = zielX; // Aktualisiert die X-Position.
                YPosition = zielY; // Aktualisiert die Y-Position.
            }
        }
    }
}
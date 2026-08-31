namespace EscapeRoom // Namensbereich des Projekts
{ // Öffnet den Namensbereich
    public class Spieler // Repräsentiert die Spielfigur
    { // Öffnet die Klasse Spieler
        public string Name { get; private set; } // Name des Spielers
        public int X { get; set; } // X-Position im Raum
        public int Y { get; set; } // Y-Position im Raum
        public Inventar SpielerInventar { get; private set; } // Das persönliche Inventar

        // Konstruktor für den Spieler
        public Spieler(string name, int startX, int startY) // Erstellt das Spieler-Objekt
        { // Öffnet den Konstruktor
            Name = name; // Setzt den Namen
            X = startX; // Setzt die Start-X-Koordinate
            Y = startY; // Setzt die Start-Y-Koordinate
            SpielerInventar = new Inventar(); // Erzeugt ein leeres Inventar
        } // Schließt den Konstruktor

        // Bewegungs-Methode für den Spieler
        public void Bewegen(int dx, int dy, int maxBreite, int maxHoehe) // Verändert die Position innerhalb der Grenzen
        { // Öffnet die Methode Bewegen
            int neueX = X + dx; // Berechnet neue X-Koordinate
            int neueY = Y + dy; // Berechnet neue Y-Koordinate

            // Prüft Spielfeldränder
            if (neueX >= 0 && neueX < maxBreite && neueY >= 0 && neueY < maxHoehe) // Stellt sicher, dass der Spieler im Raum bleibt
            { // Öffnet den Gültigkeits-Zweig
                X = neueX; // Zuweisung X
                Y = neueY; // Zuweisung Y
            } // Schließt den Gültigkeits-Zweig
        } // Schließt die Methode Bewegen
    } // Schließt die Klasse Spieler
} // Schließt den Namensbereich

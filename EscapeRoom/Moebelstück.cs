namespace EscapeRoom // Namensbereich des Projekts
{ // Öffnet den Namensbereich
    public class Moebelstueck // Repräsentiert ein Möbelstück auf dem Spielfeld
    { // Öffnet die Klasse Moebelstueck
        public string Name { get; private set; } // Name des Möbelstücks
        public string Emoji { get; private set; } // Symbolische Darstellung auf der Karte (z. B. 🗄️)
        public int X { get; private set; } // X-Koordinate auf dem Feld
        public int Y { get; private set; } // Y-Koordinate auf dem Feld
        public Gegenstand EnthaltenesItem { get; set; } // Gegenstand, der im Möbelstück versteckt ist
        public Raetsel EnthaltenesRaetsel { get; set; } // Rätsel, das an diesem Möbelstück gelöst werden muss

        // Konstruktor für ein Möbelstück
        public Moebelstueck(string name, string emoji, int x, int y, Gegenstand item = null, Raetsel raetsel = null) // Erstellt ein Möbelstück
        { // Öffnet den Konstruktor
            Name = name; // Setzt den Namen
            Emoji = emoji; // Setzt das Emoji
            X = x; // Setzt die X-Position
            Y = y; // Setzt die Y-Position
            EnthaltenesItem = item; // Speichert das optionale Item
            EnthaltenesRaetsel = raetsel; // Speichert das optionale Rätsel
        } // Schließt den Konstruktor
    } // Schließt die Klasse Moebelstueck
} // Schließt den Namensbereich
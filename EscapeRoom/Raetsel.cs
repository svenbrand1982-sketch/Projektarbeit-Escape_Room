namespace EscapeRoom // Namensbereich des Projekts
{ // Öffnet den Namensbereich
    public class Raetsel // Repräsentiert ein Rätsel im Raum
    { // Öffnet die Klasse Raetsel
        public int Stufe { get; private set; } // Nummer des Rätsels (1 bis 5)
        public string Frage { get; private set; } // Die Rätselfrage
        public string Antwort { get; private set; } // Die korrekte Lösung
        public string BenoetigterGegenstand { get; private set; } // Gegenstand, der im Inventar sein muss (falls nötig)
        public bool IstGeloest { get; set; } // Status, ob das Rätsel bereits gelöst wurde

        // Konstruktor für ein Rätsel
        public Raetsel(int stufe, string frage, string antwort, string benoetigterGegenstand = null) // Erstellt ein Rätsel-Objekt
        { // Öffnet den Konstruktor
            Stufe = stufe; // Setzt die Stufe (1-5)
            Frage = frage; // Setzt die Frage/Aufgabe
            Antwort = antwort; // Setzt die Musterlösung
            BenoetigterGegenstand = benoetigterGegenstand; // Speichert den benötigten Gegenstand (kann null sein)
            IstGeloest = false; // Startet ungelöst
        } // Schließt den Konstruktor
    } // Schließt die Klasse Raetsel
} // Schließt den Namensbereich

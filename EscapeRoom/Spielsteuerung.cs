using System.Collections.Generic; // Importiert List-Funktionalität

namespace EscapeRoom // Namensbereich des Projekts
{
    public class Spielsteuerung // Verwaltung der Räume und des Spielablaufs
    {
        private List<Raum> raeumeListe; // Speichert die 3 Räume des Spiels
        public int AktuellerRaumIndex { get; private set; } // Index des derzeit aktiven Raums

        // Eigenschaft gibt den aktuell aktiven Raum zurück
        public Raum AktuellerRaum => raeumeListe[AktuellerRaumIndex];

        // Prüft, ob alle Räume erfolgreich absolviert wurden
        public bool AlleRaeumeGeloest => AktuellerRaumIndex >= raeumeListe.Count;

        // Konstruktor zum Starten der Spielsteuerung
        public Spielsteuerung()
        {
            raeumeListe = new List<Raum>(); // Initialisiert die Raumliste
            AktuellerRaumIndex = 0; // Startet beim ersten Raum (Index 0)
            InitialisiereDreiRaeume(); // Erstellt die 3 Räume
        }

        // Methode zum Erstellen der 3 geforderten Räume
        private void InitialisiereDreiRaeume()
        {
            // --- RAUM 1 ---
            Raum raum1 = new Raum("1. Bibliothek", "Finde den Schlüssel zur Speisekammer."); // Erstellt Raum 1
            raum1.MoebelListe.Add(new Moebelstueck("Bücherregal", "📚", 2, 1, new Gegenstand("Lupe", "Eine vergrößernde Sehhilfe."))); // Platziert Bücherregal mit Lupe
            raum1.MoebelListe.Add(new Moebelstueck("Holztür", "🚪", 5, 5)); // Platziert die Ausgangstür
            raeumeListe.Add(raum1); // Fügt Raum 1 der Liste hinzu

            // --- RAUM 2 ---
            Raum raum2 = new Raum("2. Geheimlabor", "Untersuche die Reagenzgläser."); // Erstellt Raum 2
            raum2.MoebelListe.Add(new Moebelstueck("Schreibtisch", "🛏️", 1, 3, new Gegenstand("Schlüsselkarte", "Elektronischer Zugang."))); // Platziert Schreibtisch
            raum2.MoebelListe.Add(new Moebelstueck("Stahltür", "🚪", 5, 5)); // Platziert die Tür von Raum 2
            raeumeListe.Add(raum2); // Fügt Raum 2 der Liste hinzu

            // --- RAUM 3 ---
            Raum raum3 = new Raum("3. Haupttresor", "Der letzte Raum vor der Freiheit!"); // Erstellt Raum 3
            raum3.MoebelListe.Add(new Moebelstueck("Tresor", "🔒", 3, 3)); // Platziert den Tresor
            raum3.MoebelListe.Add(new Moebelstueck("Ausgangstür", "🚪", 5, 5)); // Platziert die finale Tür
            raeumeListe.Add(raum3); // Fügt Raum 3 der Liste hinzu
        }

        // Schaltet auf den nächsten Raum um
        public bool NaechsterRaum(Spieler spieler)
        {
            AktuellerRaumIndex++; // Erhöht den Raum-Index um 1
            if (!AlleRaeumeGeloest) // Wenn noch ein Raum verfügbar ist
            {
                spieler.PositionSetzen(0, 0); // Platziert den Spieler wieder oben links (0,0)
                return true; // Raumwechsel war erfolgreich
            }
            return false; // Alle Räume wurden durchgespielt
        }
    }
}
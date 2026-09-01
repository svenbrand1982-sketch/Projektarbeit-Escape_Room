using System; // Importiert System-Grundfunktionen wie Console
using Spectre.Console; // Importiert Spectre.Console für erweiterte Konsolenausgaben

namespace EscapeRoom // Namensbereich des Projekts
{
    internal class Program // Hauptklasse des Konsolenprogramms
    {
        static void Main(string[] args) // Haupteinstiegspunkt der Anwendung
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // Setzt die Zeichenkodierung auf UTF-8 für Emojis

            Spieler spieler = new Spieler("Detektiv", 0, 0); // Erstellt den Spieler an Startposition (0,0)
            Spielsteuerung spielsteuerung = new Spielsteuerung(); // Initialisiert die Spielsteuerung mit den 3 Räumen

            bool spielLaeuft = true; // Steuerungsvariable für die Hauptspielschleife

            while (spielLaeuft && !spielsteuerung.AlleRaeumeGeloest) // Hauptschleife läuft, solange das Spiel aktiv ist und Räume existieren
            {
                Raum aktuellerRaum = spielsteuerung.AktuellerRaum; // Holt den aktuell aktiven Raum aus der Spielsteuerung

                Benutzeroberflaeche.ZeichneKopfzeile(aktuellerRaum.Name, spielsteuerung.AktuellerRaumIndex + 1); // Zeichnet den Raumheader
                Benutzeroberflaeche.ZeichneSpielfeld(aktuellerRaum, spieler); // Zeichnet das 2D-Spielfeld des aktiven Raums
                Benutzeroberflaeche.ZeigeInventar(spieler.SpielInventar); // Zeigt das aktuelle Inventar des Spielers an

                Moebelstueck aktuellesMoebel = aktuellerRaum.HoleMoebelAnPosition(spieler.XPosition, spieler.YPosition); // Prüft, ob der Spieler auf einem Möbelstück steht

                if (aktuellesMoebel != null) // Steht der Spieler vor/auf einem Möbelstück?
                {
                    Benutzeroberflaeche.ZeigeNachricht($"Du stehst vor: {aktuellesMoebel.Symbol} {aktuellesMoebel.Name}", "bold yellow"); // Zeigt Interaktionshinweis
                }

                Benutzeroberflaeche.ZeigeNachricht("\n[bold]Steuerung:[/] [yellow]W, A, S, D[/] Bewegen | [yellow]E[/] Interagieren | [red]Q[/] Beenden", "white"); // Zeigt die Steuerungstasten

                ConsoleKeyInfo tastenEingabe = Console.ReadKey(true); // Liest den Tastendruck des Benutzers ein

                switch (tastenEingabe.Key) // Wertet die gedrückte Taste aus
                {
                    case ConsoleKey.W: // Bewegung nach oben
                    case ConsoleKey.UpArrow:
                        spieler.Bewegen(0, -1, aktuellerRaum.Breite, aktuellerRaum.Hoehe); // Bewegt den Spieler 1 Feld nach oben
                        break;

                    case ConsoleKey.S: // Bewegung nach unten
                    case ConsoleKey.DownArrow:
                        spieler.Bewegen(0, 1, aktuellerRaum.Breite, aktuellerRaum.Hoehe); // Bewegt den Spieler 1 Feld nach unten
                        break;

                    case ConsoleKey.A: // Bewegung nach links
                    case ConsoleKey.LeftArrow:
                        spieler.Bewegen(-1, 0, aktuellerRaum.Breite, aktuellerRaum.Hoehe); // Bewegt den Spieler 1 Feld nach links
                        break;

                    case ConsoleKey.D: // Bewegung nach rechts
                    case ConsoleKey.RightArrow:
                        spieler.Bewegen(1, 0, aktuellerRaum.Breite, aktuellerRaum.Hoehe); // Bewegt den Spieler 1 Feld nach rechts
                        break;

                    case ConsoleKey.E: // Aktionstaste zum Interagieren
                        if (aktuellesMoebel != null) // Ist an dieser Position ein Möbelstück?
                        {
                            VerarbeiteInteraktion(aktuellesMoebel, spieler, spielsteuerung, ref spielLaeuft); // Führt die Interaktion aus
                        }
                        else // Kein Möbelstück an der aktuellen Position
                        {
                            Benutzeroberflaeche.ZeigeNachricht("Hier ist nichts zum Untersuchen.", "grey"); // Ausgabetext bei leerem Feld
                            Benutzeroberflaeche.WarteAufTastendruck(); // Pausiert kurz für den Spieler
                        }
                        break;

                    case ConsoleKey.Q: // Taste zum Beenden des Spiels
                        spielLaeuft = false; // Bricht die Spielschleife ab
                        break;
                }
            }

            if (spielsteuerung.AlleRaeumeGeloest) // Wurden alle 3 Räume erfolgreich absolviert?
            {
                AnsiConsole.Clear(); // Leert die Konsole
                Benutzeroberflaeche.ZeigeNachricht("🎉 GLÜCKWUNSCH! Du hast alle 3 Räume gemeistert und bist entkommen! 🎉", "bold green"); // Gewinn-Ausgabe
            }
            else // Das Spiel wurde vom Spieler abgebrochen
            {
                Benutzeroberflaeche.ZeigeNachricht("Spiel beendet. Auf Wiedersehen!", "yellow"); // Abschieds-Ausgabe
            }
        }

        // Hilfsmethode zur Interaktion mit Möbelstücken
        private static void VerarbeiteInteraktion(Moebelstueck moebel, Spieler spieler, Spielsteuerung spielsteuerung, ref bool spielLaeuft)
        {
            AnsiConsole.Clear(); // Leert die Konsole für die Detailansicht
            Benutzeroberflaeche.ZeigeNachricht($"=== UNTERSUCHE: {moebel.Symbol} {moebel.Name} ===", "bold yellow"); // Interaktions-Header

            if (moebel.EnthaltenesItem != null) // Liegt ein Gegenstand im Möbelstück?
            {
                spieler.SpielInventar.Hinzufuegen(moebel.EnthaltenesItem); // Fügt den Gegenstand dem Spielerinventar hinzu
                Benutzeroberflaeche.ZeigeNachricht($"[bold green]Gegenstand gefunden![/] Du erhältst: '{moebel.EnthaltenesItem.Name}' ({moebel.EnthaltenesItem.Beschreibung})", "green"); // Erfolgsmeldung
                moebel.EnthaltenesItem = null; // Entfernt das Item aus dem Möbelstück, damit es nicht mehrfach aufgesammelt wird
            }

            if (moebel.EnthaltenesRaetsel != null) // Ist ein Rätsel an diesem Möbelstück hinterlegt?
            {
                // Schnittstelle: Hier wird die Rätsellogik deines Mitschülers ausgeführt
                Benutzeroberflaeche.ZeigeNachricht("Hier wartet ein Rätsel auf dich!", "cyan");
            }

            if (moebel.Name.Contains("Tür") || moebel.Name.Contains("tür")) // Handelt es sich um die Ausgangstür zum nächsten Raum?
            {
                Benutzeroberflaeche.ZeigeNachricht("Du öffnest die Tür zum nächsten Raum...", "bold green"); // Übergangsmeldung
                Benutzeroberflaeche.WarteAufTastendruck(); // Pausiert kurz

                bool neuerRaumGeladen = spielsteuerung.NaechsterRaum(spieler); // Schaltet in der Spielsteuerung auf den nächsten Raum um

                if (!neuerRaumGeladen) // Gab es keinen weiteren Raum mehr?
                {
                    spielLaeuft = false; // Spiel beendet, alle 3 Räume geschafft
                }
                return; // Beendet die Interaktion vorzeitig für den sauberen Raumwechsel
            }

            Benutzeroberflaeche.WarteAufTastendruck(); // Wartet auf Tastendruck vor der Rückkehr zum Spielfeld
        }
    }
}
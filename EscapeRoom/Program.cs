using System;
using Spectre.Console;

namespace EscapeRoom 
{                      
                       
    internal class Program // Haupt-Einstiegspunkt des Programms
    {
        static void Main(string[] args) // Hauptmethode, die beim Start aufgerufen wird
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // Erlaubt die korrekte Ausgabe
                                                                // von Emojis und UTF8-Zeichen in der Konsole

            // Startabfrage über Spectre.Console
            string spielerName = AnsiConsole.Ask<string>("[bold yellow]Gib deinen Spielernamen ein:[/] "); // Fragt den Spielernamen über Spectre.Console ab
            Spielsteuerung spielsteuerung = new Spielsteuerung(spielerName); // BEZIEHUNG: Instanziierung der Spielsteuerung (zentraler Manager)

            bool spielLaeuft = true; // Steuerungsvariable für die Hauptschleife

            while (spielLaeuft && !spielsteuerung.AlleRaeumeGeloest) // Hauptspielschleife: Läuft solange das Spiel aktiv ist und noch Räume offen sind 
            {
                Raum aktuellerRaum = spielsteuerung.AktuellerRaum; // Holt den derzeit aktiven Raum
                Spieler spieler = spielsteuerung.AktuellerSpieler; // Holt das Spieler-Objekt

                // UI zeichnen
                // Zeichnet die obere Kopfzeile mit Raumname, aktueller Raumnummer, Spieler-HP und Spielername
                Benutzeroberflaeche.ZeichneKopfzeile(aktuellerRaum.Name, spielsteuerung.AktuellerRaumIndex + 1, spieler.Lebenspunkte, spieler.Name);
                // Zeichnet das 2D-Raster des aktuellen Raums inklusive Spielerfigur und Möbelstücken
                Benutzeroberflaeche.ZeichneSpielfeld(aktuellerRaum, spieler);
                // Zeigt die Tabelle mit allen Gegenständen an, die sich aktuell im Inventar des Spielers befinden
                Benutzeroberflaeche.ZeigeInventar(spieler.SpielInventar);
                // Prüft, ob der Spieler auf einem Möbelstück steht
                Moebelstueck aktuellesMoebel = aktuellerRaum.HoleMoebelAnPosition(spieler.XPosition, spieler.YPosition);

                if (aktuellesMoebel != null)// Falls ein Möbelstück an dieser Position steht
                {
                    // Zeigt eine cyanfarbene Textnachricht an, wenn der Spieler direkt auf einem Feld mit einem Möbelstück steht
                    Benutzeroberflaeche.ZeigeNachricht($"Du stehst vor: {aktuellesMoebel.Symbol} {aktuellesMoebel.Name} - {aktuellesMoebel.Beschreibung}", "bold cyan");
                }
                // Zeigt Steuerungshinweise an
                Benutzeroberflaeche.ZeigeNachricht("\nSteuerung: [yellow]W, A, S, D[/] Bewegen | [yellow]E[/] Interagieren | [red]Q[/] Beenden", "white");

                ConsoleKeyInfo tastenEingabe = Console.ReadKey(true); // Liest die gedrückte Taste ohne Anzeige ein

                switch (tastenEingabe.Key) // Verarbeitet die gedrückte Taste
                {
                    case ConsoleKey.W:// Bewegung nach oben
                    case ConsoleKey.UpArrow:
                        spieler.Bewegen(0, -1, aktuellerRaum.Breite, aktuellerRaum.Hoehe); // Verändert Y-Position um -1
                        break;
                    case ConsoleKey.S:// Bewegung nach unten
                    case ConsoleKey.DownArrow:
                        spieler.Bewegen(0, 1, aktuellerRaum.Breite, aktuellerRaum.Hoehe); // Verändert Y-Position um +1
                        break;
                    case ConsoleKey.A:// Bewegung nach links
                    case ConsoleKey.LeftArrow:
                        spieler.Bewegen(-1, 0, aktuellerRaum.Breite, aktuellerRaum.Hoehe);// Verändert X-Position um -1
                        break;
                    case ConsoleKey.D:// Bewegung nach rechts
                    case ConsoleKey.RightArrow:
                        spieler.Bewegen(1, 0, aktuellerRaum.Breite, aktuellerRaum.Hoehe); // Verändert X-Position um +1
                        break;
                    case ConsoleKey.E:// Interagieren mit dem aktuellen Feld
                        if (aktuellesMoebel != null)// Falls ein Möbelstück vorhanden ist
                        {
                            VerarbeiteInteraktion(aktuellesMoebel, spieler, spielsteuerung, ref spielLaeuft);// Startet Interaktion
                        }
                        else
                        {
                            Benutzeroberflaeche.ZeigeNachricht("Hier ist nichts zum Untersuchen.", "grey");// Hinweis bei leerem Feld
                            Benutzeroberflaeche.WarteAufTastendruck(); // Hält den Programmablauf an und wartet auf
                                                                       // eine Tasteneingabe des Spielers, bevor der Bildschirm aktualisiert wird
                        }
                        break; 
                    case ConsoleKey.Q:// Spiel beenden
                        spielLaeuft = false; // Bricht die Hauptschleife ab
                        break;
                }
            }

            AnsiConsole.Clear();// Leert den Bildschirm nach Ende der Hauptschleife
            if (spielsteuerung.AlleRaeumeGeloest)// Prüft, ob das Spiel gewonnen wurde
            {
                AnsiConsole.Write(new FigletText("Gewonnen!").Color(Color.Green));// Zeigt Gewinner-Schriftzug an
                Benutzeroberflaeche.ZeigeNachricht("Du hast alle Räume erfolgreich gemeistert und bist entkommen!", "bold green");
            }
            else
            {
                Benutzeroberflaeche.ZeigeNachricht("Spiel beendet.", "yellow");// Nachbeendigungstext bei manuellem Beenden
            }
        }

        // Interaktions- und Rätsellogik mit Schadensabzug
        // Verarbeitet Logik für Interaktionen mit Möbeln, Rätseln und Türen
        private static void VerarbeiteInteraktion(Moebelstueck moebel, Spieler spieler, Spielsteuerung spielsteuerung, ref bool spielLaeuft)
        {
            AnsiConsole.Clear();// Leert den Bildschirm für den Interaktions-Dialog
            // Gibt eine gelb hervorgehobene Überschrift auf der Konsole aus, die anzeigt, welches Möbelstück gerade untersucht wird
            Benutzeroberflaeche.ZeigeNachricht($"=== UNTERSUCHE: {moebel.Symbol} {moebel.Name} ===", "bold yellow");

            if (moebel.Name.Contains("Tuer") || moebel.Name.Contains("Ausgang")) // Prüft, ob das Möbelstück eine Tür ist
            {
                if (spielsteuerung.AktuellerRaum.AlleRaetselGeloest()) // Tür lässt sich nur öffnen, wenn Raumrätsel gelöst sind
                {
                    Benutzeroberflaeche.ZeigeNachricht("Alle Rätsel gelöst! Du öffnest die Tür...", "bold green");
                    Benutzeroberflaeche.WarteAufTastendruck(); // Pausiert die Ausführung und wartet auf einen beliebigen
                                                               // Tastendruck des Benutzers, bevor es im Code weitergeht
                    bool naechsterRaumErfolgreich = spielsteuerung.GeheZuNaechstemRaum();// Raum wechseln
                    if (!naechsterRaumErfolgreich && spielsteuerung.AlleRaeumeGeloest)// Falls es keinen nächsten Raum mehr
                                                                                      // gibt -> Spiel vorbei !!!
                    {
                        spielLaeuft = false;
                    }
                }
                else
                {   // Gibt eine rote Warnmeldung aus, dass die Tür verschlossen ist und zuerst alle Rätsel gelöst werden müssen
                    Benutzeroberflaeche.ZeigeNachricht("Die Tür ist verschlossen! Du musst erst alle Rätsel in diesem Raum lösen.", "red");
                    // Pausiert den Programmablauf und wartet auf einen Tastendruck des Spielers, damit der Hinweistext gelesen werden kann
                    Benutzeroberflaeche.WarteAufTastendruck();
                }
                return;// Beendet die Interaktionsmethode für Türen
            }

            if (moebel.EnthaltenesRaetsel != null) // Falls ein Rätsel im Möbelstück enthalten ist
            {
                if (moebel.EnthaltenesRaetsel.IstGeloest)// Falls Rätsel bereits gelöst ist
                {
                    Benutzeroberflaeche.ZeigeNachricht("Dieses Rätsel wurde bereits gelöst.", "grey");
                }
                else
                {   // Gibt die Frage aus
                    AnsiConsole.MarkupLine($"\n[bold cyan]Rätsel:[/]{Markup.Escape(moebel.EnthaltenesRaetsel.Frage)}");
                    string eingabe = Benutzeroberflaeche.LeseEingabe("Deine Antwort");// Liest Spieler-Antwort ein

                    // POLYMORPHIE: Ruft die spezifische 'PruefeAntwort'-Methode des jeweiligen Rätseltyps auf
                    if (moebel.EnthaltenesRaetsel.PruefeAntwort(eingabe))
                    {
                        Benutzeroberflaeche.ZeigeNachricht("RICHTIG! Das Rätsel ist gelöst.", "bold green");
                        moebel.EnthaltenesRaetsel.IstGeloest = true;// Markiert das Rätsel als gelöst

                        if (moebel.EnthaltenesItem != null)// Übergibt Belohnungs-Item falls vorhanden
                        {
                            spieler.SpielInventar.Hinzufuegen(moebel.EnthaltenesItem);// Item ins Inventar legen
                            Benutzeroberflaeche.ZeigeNachricht($"Gegenstand erhalten: {moebel.EnthaltenesItem.Name} - {moebel.EnthaltenesItem.Beschreibung}", "green");
                            moebel.EnthaltenesItem = null; // Entfernt das Item aus dem Möbelstück
                        }
                    }
                    else // Falsche Antwort
                    {
                        Benutzeroberflaeche.ZeigeNachricht("FALSCH!", "bold red");
                        Benutzeroberflaeche.ZeigeNachricht(moebel.EnthaltenesRaetsel.StrafText, "red");// Strafftext ausgeben

                        // Lebenspunkte abziehen
                        spieler.Lebenspunkte -= moebel.EnthaltenesRaetsel.SchadenBeiFalsch;// Zieht Schadenspunkte vom Spieler ab
                        Benutzeroberflaeche.ZeigeNachricht($"Schaden erlitten: -{moebel.EnthaltenesRaetsel.SchadenBeiFalsch} LP | Verbleibend: {spieler.Lebenspunkte} LP", "yellow");

                        // WICHTIG: Hier anhalten, damit der Spieler den Text lesen kann!
                        Benutzeroberflaeche.ZeigeNachricht("\nDrücke eine Taste, um fortzufahren...", "yellow");
                        Benutzeroberflaeche.WarteAufTastendruck();

                        if (spieler.Lebenspunkte <= 0) // Game Over Logik - Spieler sinkt mit seinen Lebenspunkten
                                                       // auf null oder darunter
                        {
                            AnsiConsole.Clear();
                            AnsiConsole.Write(new FigletText("Game Over").Color(Color.Red));// Erstellt und zeichnet einen großen
                                                                                            // ASCII-Text "Game Over" in roter Schrift
                            // Gibt eine fettgedruckte, rote Nachricht aus, dass der Spieler verloren hat
                            Benutzeroberflaeche.ZeigeNachricht("Du bist deinen Verletzungen erlegen...", "bold red");
                            // Pausiert den Programmablauf und wartet auf eine Tasteneingabe des Spielers
                            Benutzeroberflaeche.WarteAufTastendruck();
                            // Beendet die Konsolenanwendung sofort mit dem Exit-Code 0 (normales Beenden)
                            Environment.Exit(0);
                        }
                    }
                }
            }
            else// Wird ausgeführt, wenn das Möbelstück weder eine Tür noch ein Rätsel enthält
            {   // Gibt eine graue Meldung aus, dass sich an diesem Objekt kein Rätsel befindet
                Benutzeroberflaeche.ZeigeNachricht("Hier gibt es kein Rätsel.", "grey");
                // Prüft, ob in diesem Möbelstück ein Gegenstand versteckt ist
                if (moebel.EnthaltenesItem != null)
                {   // Fügt den gefundenen Gegenstand dem Inventar des Spielers hinzu
                    spieler.SpielInventar.Hinzufuegen(moebel.EnthaltenesItem);
                    // Gibt eine grüne Bestätigungsmeldung mit dem Namen des Gegenstands aus
                    Benutzeroberflaeche.ZeigeNachricht($"Gegenstand gefunden: {moebel.EnthaltenesItem.Name}", "green");
                    // Entfernt den Gegenstand aus dem Möbelstück, damit er nicht erneut aufgesammelt werden kann
                    moebel.EnthaltenesItem = null;
                }
            }
            // Wartet auf einen Tastendruck des Spielers, bevor der Bildschirm wieder zum Hauptfeld aktualisiert wird
            Benutzeroberflaeche.WarteAufTastendruck();
        }
    }
}
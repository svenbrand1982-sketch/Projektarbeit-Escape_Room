using System; // Importiert Standard-Systemfunktionen
using Spectre.Console; // Importiert Spectre-Funktionen für Tastensteuerung

namespace EscapeRoom // Namensbereich des Projekts //TEST JENS
{ // Öffnet den Namensbereich
    internal class Program // Hauptklasse des Spiels
    { // Öffnet die Klasse Program
        static void Main(string[] args) // Einstiegspunkt des Programms
        { // Öffnet die Main-Methode
            Console.OutputEncoding = System.Text.Encoding.UTF8; // Aktiviert UTF8-Unterstützung für Emojis in der Windows-Konsole

            // INITIALISIERUNG DES SPIELS
            Spieler spieler = new Spieler("Detektiv", 0, 0); // Erstellt Spieler an Pos (0,0)
            Raum raum = ErstelleEscapeRoom(); // Baut den Raum mit Möbeln, Items und Rätseln auf

            bool spielLaeuft = true; // Hauptschleifen-Steuerflag

            while (spielLaeuft) // Hauptspielschleife
            { // Öffnet die Spielschleife
                Oberflaeche.ZeichneHeader(); // Zeichnet Titelbanner
                Oberflaeche.ZeichneSpielfeld(raum, spieler); // Zeichnet 2D-Emoji-Karte
                Oberflaeche.ZeigeInventar(spieler); // Zeigt Inventartabelle an

                // Prüft, ob der Spieler auf einem Möbelstück steht
                Moebelstueck aktuellesMoebel = raum.HoleMoebelAnPosition(spieler.X, spieler.Y); // Liest Feld unter Spieler aus
                if (aktuellesMoebel != null) // Falls ein Möbelstück am Platz steht
                { // Öffnet Steht-auf-Möbel-Zweig
                    Oberflaeche.ZeigeNachricht($"Du stehst vor: {aktuellesMoebel.Emoji} {aktuellesMoebel.Name}", "bold yellow"); // Interaktionshinweis
                } // Schließt Steht-auf-Möbel-Zweig

                // STEUERUNGS-HINWEIS UND EINGABE
                Oberflaeche.ZeigeNachricht("\n[bold]Steuerung:[/] Nutzen Sie [yellow]W, A, S, D[/] (oder Pfeiltasten) zum Bewegen | [yellow]E[/] Interagieren/Untersuchen | [red]Q[/] Beenden", "white"); // Steuerungsanleitung
                ConsoleKeyInfo keyInfo = Console.ReadKey(true); // Liest Tastendruck ohne Zeichenanzeige ein

                switch (keyInfo.Key) // Verarbeitet die gedrückte Taste
                { // Öffnet Switch-Block
                    case ConsoleKey.W: // Nach oben bewegen
                    case ConsoleKey.UpArrow: // Pfeil nach oben
                        spieler.Bewegen(0, -1, raum.Breite, raum.Hoehe); // Koordinate Y verringern
                        break; // Ende Fall

                    case ConsoleKey.S: // Nach unten bewegen
                    case ConsoleKey.DownArrow: // Pfeil nach unten
                        spieler.Bewegen(0, 1, raum.Breite, raum.Hoehe); // Koordinate Y erhöhen
                        break; // Ende Fall

                    case ConsoleKey.A: // Nach links bewegen
                    case ConsoleKey.LeftArrow: // Pfeil nach links
                        spieler.Bewegen(-1, 0, raum.Breite, raum.Hoehe); // Koordinate X verringern
                        break; // Ende Fall

                    case ConsoleKey.D: // Nach rechts bewegen
                    case ConsoleKey.RightArrow: // Pfeil nach rechts
                        spieler.Bewegen(1, 0, raum.Breite, raum.Hoehe); // Koordinate X erhöhen
                        break; // Ende Fall

                    case ConsoleKey.E: // Aktionstaste: Möbelstück untersuchen / Rätsel angehen
                        if (aktuellesMoebel != null) // Wenn an Möbelstück interagiert wird
                        { // Öffnet Möbel-Interaktionszweig
                            VerarbeiteMoebelInteraktion(aktuellesMoebel, spieler, raum, ref spielLaeuft); // Führt Such- und Rätsellogik aus
                        } // Schließt Möbel-Interaktionszweig
                        else // Wenn auf leerem Feld interagiert wird
                        { // Öffnet Leeres-Feld-Zweig
                            Oberflaeche.ZeigeNachricht("Hier ist nichts zum Untersuchen.", "grey"); // Hinweis
                        } // Schließt Leeres-Feld-Zweig
                        WarteAufTastendruck(); // Kurze Pause vor Bildaufbau
                        break; // Ende Fall

                    case ConsoleKey.Q: // Spiel manuell beenden
                        spielLaeuft = false; // Schleife abbrechen
                        break; // Ende Fall
                } // Schließt Switch-Block
            } // Schließt Spielschleife

            Oberflaeche.ZeigeNachricht("Vielen Dank fürs Spielen!", "yellow"); // Verabschiedung
        } // Schließt Main-Methode

        // Logik zur Interaktion mit einem Möbelstück
        private static void VerarbeiteMoebelInteraktion(Moebelstueck moebel, Spieler spieler, Raum raum, ref bool spielLaeuft) // Steuert Fund von Items & Rätsel
        { // Öffnet Methode VerarbeiteMoebelInteraktion
            AnsiConsole.Clear(); // Bildschirm säubern für Fokus auf Interaktion
            Oberflaeche.ZeigeNachricht($"=== UNTERSUCHE: {moebel.Emoji} {moebel.Name} ===", "bold yellow"); // Titelanzeige

            // 1. GESTAND GEFUNDEN LOGIK
            if (moebel.EnthaltenesItem != null) // Wenn noch ein Item versteckt ist
            { // Öffnet Item-Fundzweig
                spieler.SpielerInventar.Hinzufuegen(moebel.EnthaltenesItem); // Item im Spielerinventar ablegen
                Oberflaeche.ZeigeNachricht($"[bold green]Gegenstand gefunden![/] Du erhältst: '{moebel.EnthaltenesItem.Name}' ({moebel.EnthaltenesItem.Beschreibung})", "green"); // Erfolgsmeldung
                moebel.EnthaltenesItem = null; // Item aus Möbelstück entfernen (kann nur 1x gesammelt werden)
            } // Schließt Item-Fundzweig

            // 2. RÄTSEL LOGIK (5 RÄTSEL AUFEINANDER FOLGEND)
            if (moebel.EnthaltenesRaetsel != null) // Wenn am Möbel ein Rätsel hängt
            { // Öffnet Rätsel-Zweig
                Raetsel raetsel = moebel.EnthaltenesRaetsel; // Referenz speichern

                if (raetsel.IstGeloest) // Wenn dieses Rätsel bereits gelöst wurde
                { // Öffnet Geloest-Zweig
                    Oberflaeche.ZeigeNachricht("Dieses Rätsel hast du bereits erfolgreich gelöst!", "grey"); // Hinweis
                    return; // Beendet Interaktion
                } // Schließt Geloest-Zweig

                // Prüft Reichenfolge-Abhängigkeit (Reihenfolge 1 -> 2 -> 3 -> 4 -> 5)
                if (raetsel.Stufe > raum.AktuelleRaetselStufe) // Wenn frühere Rätsel fehlen
                { // Öffnet Reihenfolge-Sperr-Zweig
                    Oberflaeche.ZeigeNachricht($"Dieses Rätsel ist noch gesperrt! Du musst erst Rätsel Stufe {raum.AktuelleRaetselStufe} finden und lösen.", "red"); // Hinweis auf fehlenden Fortschritt
                    return; // Abbrechen
                } // Schließt Reihenfolge-Sperr-Zweig

                // PrüftItem-Abhängigkeit (Mindestens jeder 2. Gegenstand wird zum Lösen benötigt)
                if (!string.IsNullOrEmpty(raetsel.BenoetigterGegenstand) && !spieler.SpielerInventar.Enthaelt(raetsel.BenoetigterGegenstand)) // Item fehlt im Inventar
                { // Öffnet Item-Fehlt-Zweig
                    Oberflaeche.ZeigeNachricht($"[red]Fehlender Gegenstand![/] Um dieses Rätsel anzugehen, benötigst du erst den Gegenstand: '[yellow]{raetsel.BenoetigterGegenstand}[/]'. Suche weiter in den anderen Möbeln!", "red"); // Hinweis welches Item fehlt
                    return; // Abbrechen
                } // Schließt Item-Fehlt-Zweig

                // RÄTSEL ABFRAGEN UND LÖSEN
                Oberflaeche.ZeigeNachricht($"\n[bold yellow]Rätsel Stufe {raetsel.Stufe}:[/] {raetsel.Frage}", "white"); // Stellt die Frage
                string eingabe = Oberflaeche.LeseEingabe("Deine Antwort:"); // Nimmt Eingabe entgegen

                if (eingabe.Trim().Equals(raetsel.Antwort, StringComparison.OrdinalIgnoreCase)) // Prüft die Lösung
                { // Öffnet Richtig-Zweig
                    raetsel.IstGeloest = true; // Markiert Rätsel als gelöst
                    raum.AktuelleRaetselStufe++; // Schaltet nächste Stufe (1-5) frei
                    Oberflaeche.ZeigeNachricht("[bold green]Richtig! Das Rätsel ist gelöst.[/]", "green"); // Erfolgsmeldung

                    // Wenn Rätsel Stufe 5 (das finale Rätsel an der Tür) gelöst wurde
                    if (raetsel.Stufe == 5) // Tür-Rätsel geknackt
                    { // Öffnet Finale-Zweig
                        Oberflaeche.ZeigeNachricht("\n🎉 [bold green]DIE TÜR ÖFFNET SICH! Du hast alle 5 Rätsel geknackt und den Raum erfolgreich verlassen![/] 🎉", "bold green"); // Siegtext
                        spielLaeuft = false; // Spiel beendet
                    } // Schließt Finale-Zweig
                } // Schließt Richtig-Zweig
                else // Falsche Antwort
                { // Öffnet Falsch-Zweig
                    Oberflaeche.ZeigeNachricht("[red]Falsche Antwort! Versuche es erneut oder suche nach weiteren Hinweisen.[/]", "red"); // Fehlertext
                } // Schließt Falsch-Zweig
            } // Schließt Rätsel-Zweig
        } // Schließt Methode VerarbeiteMoebelInteraktion

        // Erstellt das Gesamtszenario mit Raum, Emoji-Möbeln, Gegenständen und 5 Rätseln
        private static Raum ErstelleEscapeRoom() // Generiert das Level
        { // Öffnet Methode ErstelleEscapeRoom
            Raum raum = new Raum("Geheimlabor", "Finde alle Gegenstände und löse die 5 aufeinander folgenden Rätsel!"); // Raumobjekt

            // ERSTELLUNG DER GEGENSTÄNDE (Jeder 2. ist essenzieller Schlüsselgegenstand)
            Gegenstand lupe = new Gegenstand("Lupe", "Hilft beim Lesen winziger Zahlen.", true); // Schlüsselitem 1 (für Rätsel 1)
            Gegenstand altPapier = new Gegenstand("Altpapier", "Nutzlose alte Quittungen.", false); // Deko-Item
            Gegenstand uvLampe = new Gegenstand("UV-Taschenlampe", "Macht unsichtbare Tinte sichtbar.", true); // Schlüsselitem 2 (für Rätsel 3)
            Gegenstand alteMuenze = new Gegenstand("Alte Münze", "Eine verrostete Münze ohne Wert.", false); // Deko-Item
            Gegenstand hauptSchluessel = new Gegenstand("Hauptschlüssel", "Ein schwerer Eichenschlüssel für die Ausgangstür.", true); // Schlüsselitem 3 (für Rätsel 5)

            // ERSTELLUNG DER 5 AUFEINANDER FOLGENDEN RÄTSEL
            // Rätsel 1 (Benötigt Lupe)
            Raetsel r1 = new Raetsel(1, "Du benutzt die Lupe und siehst ganz klein am rand die Zahl 42. Und die Worte : SESAM OEFFNE DICH)", "42", "Lupe"); // Stufe 1
            // Rätsel 2 (Reines Logikrätsel)
            Raetsel r2 = new Raetsel(2, "Wie viele Ecken hat ein Würfel?", "8"); // Stufe 2
            // Rätsel 3 (Benötigt UV-Taschenlampe)
            Raetsel r3 = new Raetsel(3, "Du benutzt die UV Lampe und siehst das Wort: FREIHEIT", "FREIHEIT", "UV-Taschenlampe"); // Stufe 3
            // Rätsel 4 (Reines Worträtsel)
            Raetsel r4 = new Raetsel(4, "Was hat ein Herz, das nicht schlägt?", "Kartenhaus"); // Stufe 4
            // Rätsel 5 (Tür-Rätsel: Benötigt Hauptschlüssel & Code)
            Raetsel r5 = new Raetsel(5, "Stecke den Hauptschlüssel ins Schloß und nenne das Passwort der Tür!", "SESAM OEFFNE DICH", "Hauptschlüssel"); // Stufe 5

            // MÖBELSTÜCKE AUF DEM SPIELFELD PLATZIEREN (mit Emojis)
            raum.Moebel.Add(new Moebelstueck("Schreibtisch", "🛏️", 1, 1, item: lupe)); // Enthält Lupe
            raum.Moebel.Add(new Moebelstueck("Bücherregal", "📚", 4, 1, item: altPapier, raetsel: r1)); // Enthält Rätsel 1 & Altpapier
            raum.Moebel.Add(new Moebelstueck("Wandschrank", "🗄️", 1, 4, item: uvLampe, raetsel: r2)); // Enthält Rätsel 2 & UV-Lampe
            raum.Moebel.Add(new Moebelstueck("Gemälde", "🖼️", 4, 4, item: alteMuenze, raetsel: r3)); // Enthält Rätsel 3 & Münze
            raum.Moebel.Add(new Moebelstueck("Safe", "🔒", 2, 2, item: hauptSchluessel, raetsel: r4)); // Enthält Rätsel 4 & Hauptschlüssel
            raum.Moebel.Add(new Moebelstueck("Ausgangstür", "🚪", 5, 5, raetsel: r5)); // Finale Tür mit Rätsel 5

            return raum; // Liefert konfigurierten Raum zurück
        } // Schließt Methode ErstelleEscapeRoom

        // Pausiert den Ablauf für Tastendruck
        private static void WarteAufTastendruck() // Hilfsmethode
        { // Öffnet Methode WarteAufTastendruck
            Oberflaeche.ZeigeNachricht("\n[grey]Drücke eine beliebige Taste zum Fortfahren...[/]", "grey"); // Hinweis
            Console.ReadKey(true); // Wartet auf Taste
        } // Schließt Methode WarteAufTastendruck
    } // Schließt Klasse Program
} // Schließt Namensbereich
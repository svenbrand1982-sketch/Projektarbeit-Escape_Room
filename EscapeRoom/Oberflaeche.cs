using System; // Importiert Basis-Systemfunktionen
using Spectre.Console; // Importiert Spectre.Console für visuelle Elemente

namespace EscapeRoom // Namensbereich des Projekts
{ // Öffnet den Namensbereich
    public static class Oberflaeche // UI-Zentralklasse für Ausgaben & Eingaben
    { // Öffnet die Klasse Oberflaeche

        // Zeichnet das Banner ganz oben
        public static void ZeichneHeader()
        {
            AnsiConsole.Clear();

            var figlet = new FigletText("Escape Room").Color(Color.Red);
            var rule = new Rule("[yellow]Finde die 5 Hinweise und öffne die Tür![/]");
            rule.LeftJustified();

            AnsiConsole.Write(figlet);
            AnsiConsole.Write(rule);
            AnsiConsole.WriteLine();
        }

        // Zeichnet das 2D-Spielfeld mit Emojis für Möbel und Spielfigur
        public static void ZeichneSpielfeld(Raum raum, Spieler spieler) // Rendert den Raum als interaktives Feld
        { // Öffnet die Methode ZeichneSpielfeld
            var tabelle = new Table().NoBorder(); // Erstellt eine unsichtbare Tabelle für die Map

            for (int x = 0; x < raum.Breite; x++) // Schleife über die Spalten
            { // Öffnet Spalten-Schleife
                tabelle.AddColumn(new TableColumn("").Centered()); // Fügt zentrierte Spalten hinzu
            } // Schließt Spalten-Schleife

            for (int y = 0; y < raum.Hoehe; y++) // Schleife über die Zeilen
            { // Öffnet Zeilen-Schleife
                string[] zeile = new string[raum.Breite]; // Array für die Symbole einer Zeile
                for (int x = 0; x < raum.Breite; x++) // Iteriert durch jedes Feld in der Zeile
                { // Öffnet Feld-Schleife
                    if (spieler.X == x && spieler.Y == y) // Wenn die Spielfigur hier steht
                    { // Öffnet Figur-Zweig
                        zeile[x] = "[bold green]🧙[/]"; // Figur als Magier-Emoji
                    } // Schließt Figur-Zweig
                    else // Wenn keine Spielfigur hier steht
                    { // Öffnet sonst-Zweig
                        Moebelstueck moebel = raum.HoleMoebelAnPosition(x, y); // Holt eventuelles Möbelstück
                        if (moebel != null) // Falls ein Möbelstück existiert
                        { // Öffnet Möbel-Zweig
                            zeile[x] = moebel.Emoji; // Emoji des Möbelstücks setzen
                        } // Schließt Möbel-Zweig
                        else // Leeres Feld
                        { // Öffnet Leeres-Feld-Zweig
                            zeile[x] = "[grey]⬛[/]"; // Schwarzes Quadrat als Fußboden
                        } // Schließt Leeres-Feld-Zweig
                    } // Schließt sonst-Zweig
                } // Schließt Feld-Schleife
                tabelle.AddRow(zeile); // Fügt die fertige Zeile in die Tabelle ein
            } // Schließt Zeilen-Schleife

            var panel = new Panel(tabelle) // Verpackt die Map in eine Box
            { // Öffnet Objektinitialisierer
                Header = new PanelHeader($"[bold yellow] {raum.Name} (Rätsel-Fortschritt: {raum.AktuelleRaetselStufe}/5) [/]"), // Raumüberschrift mit Fortschritt
                Border = BoxBorder.Rounded // Abgerundeter Rahmen
            }; // Schließt Objektinitialisierer

            AnsiConsole.Write(panel); // Gibt die Map aus
        } // Schließt die Methode ZeichneSpielfeld

        // Gibt das Spieler-Inventar als strukturierte Tabelle aus
        public static void ZeigeInventar(Spieler spieler) // Rendert die Gegenstände des Spielers
        { // Öffnet die Methode ZeigeInventar
            var tabelle = new Table().Border(TableBorder.Rounded); // Erstellt Tabelle mit Rahmen
            tabelle.AddColumn("[yellow]Gegenstand[/]"); // Spalte 1: Name
            tabelle.AddColumn("[blue]Beschreibung[/]"); // Spalte 2: Zweck/Beschreibung
            tabelle.AddColumn("[red]Wichtig?[/]"); // Spalte 3: Schlüsselitem?

            if (spieler.SpielerInventar.Gegenstaende.Count == 0) // Wenn Inventar leer ist
            { // Öffnet Leer-Zweig
                tabelle.AddRow("[italic grey]Leer[/]", "[italic grey]Keine Gegenstände[/]", "-"); // Platzhalterzeile
            } // Schließt Leer-Zweig
            else // Wenn Items vorhanden sind
            { // Öffnet Gegenstands-Zweig
                foreach (var g in spieler.SpielerInventar.Gegenstaende) // Schleife über alle Items
                { // Öffnet Foreach-Schleife
                    string wichtigText = g.IstWichtigFuerRaetsel ? "[green]Ja (Rätsel-Item)[/]" : "[grey]Nein (Deko)[/]"; // Farbkennzeichnung
                    tabelle.AddRow(g.Name, g.Beschreibung, wichtigText); // Zeile hinzufügen
                } // Schließt Foreach-Schleife
            } // Schließt Gegenstands-Zweig

            var panel = new Panel(tabelle) // Verpackt Inventar in ein Panel
            { // Öffnet Objektinitialisierer
                Header = new PanelHeader("[bold green] Inventar [/]"), // Grün gestalteter Header
                Border = BoxBorder.Square // Eckige Ränder
            }; // Schließt Objektinitialisierer

            AnsiConsole.Write(panel); // Ausgabe des Inventars
        } // Schließt die Methode ZeigeInventar

        // Hilfsmethode zur Farbausgabe von Textnachrichten
        public static void ZeigeNachricht(string text, string farbe = "white") // Rendert Text im gewählten Farbton
        { // Öffnet die Methode ZeigeNachricht
            AnsiConsole.MarkupLine($"[{farbe}]{text}[/]"); // Gibt Text formatiert aus
        } // Schließt die Methode ZeigeNachricht

        // Liest eine Texteingabe für Rätselantworten ein
        public static string LeseEingabe(string promptText) // Fragt Text ab
        { // Öffnet die Methode LeseEingabe
            return AnsiConsole.Ask<string>($"[bold yellow]{promptText}[/]"); // Verwendet Spectre-Ask Abfrage
        } // Schließt die Methode LeseEingabe
    } // Schließt die Klasse Oberflaeche
} // Schließt den Namensbereich
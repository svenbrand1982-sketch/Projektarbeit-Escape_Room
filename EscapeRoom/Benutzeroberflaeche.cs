using System; // Importiert grundlegende System-Funktionen
using Spectre.Console; // Importiert Spectre.Console für Konsolenausgaben

namespace EscapeRoom // Namensbereich des Projekts
{
    public static class Benutzeroberflaeche // Statische Klasse zur Handhabung der Visualisierung
    {
        // Zeichnet den oberen Titelbereich
        public static void ZeichneKopfzeile(string raumName, int raumNummer)
        {
            AnsiConsole.Clear(); // Leert die Konsolenanzeige
            var titelText = new FigletText("Escape Room").Color(Color.Red); // Erzeugt großen ASCII-Titel in Rot
            var untertitel = new Rule($"[yellow]Raum {raumNummer}: {raumName}[/]"); // Erstellt Trennlinie mit Raum-Info
            untertitel.LeftJustified(); // Richtet die Trennlinie linksbündig aus

            AnsiConsole.Write(titelText); // Gibt den ASCII-Titel aus
            AnsiConsole.Write(untertitel); // Gibt die Trennlinie aus
            AnsiConsole.WriteLine(); // Schreibt eine Leerzeile
        }

        // Zeichnet das 2D-Spielfeld
        public static void ZeichneSpielfeld(Raum raum, Spieler spieler)
        {
            var tabelle = new Table().NoBorder(); // Erstellt eine rahmenlose Tabelle für das Spielfeld

            for (int x = 0; x < raum.Breite; x++) // Schleife für die Spaltenbreite
            {
                tabelle.AddColumn(new TableColumn("").Centered()); // Fügt zentrierte Spalten hinzu
            }

            for (int y = 0; y < raum.Hoehe; y++) // Schleife für die Zeilenhöhe
            {
                string[] zeile = new string[raum.Breite]; // Array für die Symbole der aktuellen Zeile
                for (int x = 0; x < raum.Breite; x++) // Schleife für die Positionen in der Zeile
                {
                    if (spieler.XPosition == x && spieler.YPosition == y) // Steht der Spieler an dieser Position?
                    {
                        zeile[x] = "[bold green]🧙[/]"; // Zeichnet die Spielerfigur
                    }
                    else // Falls kein Spieler an dieser Position steht
                    {
                        Moebelstueck moebel = raum.HoleMoebelAnPosition(x, y); // Prüft auf Möbelstück
                        zeile[x] = moebel != null ? moebel.Symbol : "[grey]⬛[/]"; // Zeigt Möbel-Symbol oder leeres Feld
                    }
                }
                tabelle.AddRow(zeile); // Fügt die gefüllte Zeile der Spielfeld-Tabelle hinzu
            }

            var raumPanel = new Panel(tabelle) // Packt das Spielfeld in ein optisches Panel
            {
                Header = new PanelHeader($"[bold yellow] {raum.Name} [/]"), // Setzt die Überschrift des Panels
                Border = BoxBorder.Rounded // Verleiht dem Panel abgerundete Ecken
            };

            AnsiConsole.Write(raumPanel); // Gibt das fertige Spielfeld aus
        }

        // Stellt das Spieler-Inventar dar
        public static void ZeigeInventar(Inventar inventar)
        {
            var tabelle = new Table().Border(TableBorder.Rounded); // Erstellt Tabelle mit abgerundetem Rahmen
            tabelle.AddColumn("[yellow]Gegenstand[/]"); // Erstellt Spalte für den Namen
            tabelle.AddColumn("[blue]Beschreibung[/]"); // Erstellt Spalte für die Beschreibung

            if (inventar.GegenstandsListe.Count == 0) // Ist das Inventar leer?
            {
                tabelle.AddRow("[italic grey]Leer[/]", "[italic grey]Keine Gegenstände vorhanden[/]"); // Hinweistext bei leerem Inventar
            }
            else // Falls Gegenstände vorhanden sind
            {
                foreach (var gegenstand in inventar.GegenstandsListe) // Iteriert durch alle Inventar-Gegenstände
                {
                    tabelle.AddRow(gegenstand.Name, gegenstand.Beschreibung); // Fügt Gegenstand als Tabellenzeile hinzu
                }
            }

            var inventarPanel = new Panel(tabelle) // Verpackt die Inventar-Tabelle in ein Panel
            {
                Header = new PanelHeader("[bold green] Inventar [/]"), // Titel des Inventar-Panels
                Border = BoxBorder.Square // Eckiger Rahmen für das Inventar
            };

            AnsiConsole.Write(inventarPanel); // Gibt das Inventar aus
        }

        // Hilfsmethode zur formatierten Textausgabe
        public static void ZeigeNachricht(string text, string farbe = "white")
        {
            AnsiConsole.MarkupLine($"[{farbe}]{text}[/]"); // Gibt farbigen Markup-Text in der Konsole aus
        }

        // Liest Texteingaben des Spielers ein
        public static string LeseEingabe(string aufforderung)
        {
            return AnsiConsole.Ask<string>($"[bold yellow]{aufforderung}[/]"); // Fragt nach einer Eingabe
        }

        // Pausiert den Ablauf, bis eine Taste gedrückt wird
        public static void WarteAufTastendruck()
        {
            AnsiConsole.MarkupLine("\n[grey]Drücke eine beliebige Taste zum Fortfahren...[/]"); // Hinweistext
            Console.ReadKey(true); // Wartet auf einen Tastendruck, ohne das Zeichen anzuzeigen
        }
    }
}
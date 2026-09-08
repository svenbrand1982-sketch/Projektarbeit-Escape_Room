using System;
using Spectre.Console; // Importiert die Spectre.Console-Bibliothek für erweiterte Konsolen-Grafiken

namespace EscapeRoom
{
    // Statische Klasse: Kann nicht instanziiert werden, dient als reine Hilfsklasse für die UI-Ausgabe
    public static class Benutzeroberflaeche // Statische Klasse für Konsolen-Grafik mit Spectre.Console
    {
        // Zeichnet den oberen Bereich (Header) des Bildschirms mit Raumname, Spielername und Lebenspunkten
        public static void ZeichneKopfzeile(string raumName, int raumNummer, int lebenspunkte,string spielerName)
        {
            AnsiConsole.Clear();// Leert den aktuellen Konsoleninhalt
            // Erstellt einen großen 3D-ASCII-Textzug "Escape Room" in roter Farbe
            var titelText = new FigletText("Escape Room ").Color(Color.Red);
            AnsiConsole.Write(titelText); // Gibt den ASCII-Text auf der Konsole aus

            var grid = new Grid(); // Erstellt ein Grid-Layout für eine strukturierte Nebeneinander-Darstellung
            grid.AddColumn(); // Fügt Spalte 1 hinzu (für Raum-Info)
            grid.AddColumn(); // Fügt Spalte 2 hinzu (für Spieler-Info)
            grid.AddColumn(); // Fügt Spalte 3 hinzu (für Lebenspunkte)
            // Fügt eine Zeile mit den formatierten Informationen in die drei Spalten ein
            grid.AddRow($"[yellow]Raum {raumNummer}: {raumName}[/]",
                        $"[bold green]🧙 Spieler: {spielerName}[/]",
                        $"[bold red]❤️ Lebenspunkte: {lebenspunkte}/100[/]");

            var panel = new Panel(grid) // Erstellt einen abgerundeten Rahmen (Panel) um das Grid-Layout
            {
                Border = BoxBorder.Rounded, // Abgerundete Ecken für den Rahmen
                Padding = new Padding(1, 1) // Innenabstand von 1 Zeichen nach allen Seiten
            };
            AnsiConsole.Write(panel); // Rendert das fertige Panel auf der Konsole
        }
        // BEZIEHUNG: Abhängigkeit / Assoziation zu 'Raum' und 'Spieler' (werden als Parameter übergeben)
        // Zeichnet die Raum-Matrix inklusive Objekten und Spielerposition
        public static void ZeichneSpielfeld(Raum raum, Spieler spieler)
        {
            var tabelle = new Table().Border(TableBorder.None); // Erstellt eine unsichtbare Tabelle für das Gitternetz

            for (int x = 0; x < raum.Breite; x++) // Erstellt dynamisch so viele Spalten, wie der Raum breit ist
            {
                tabelle.AddColumn(new TableColumn("--------").Centered()); // Zentrierte Spalte als Platzhalter
            }
            
            for (int y = 0; y < raum.Hoehe; y++) // Iteriert durch jede Zeile (Y-Achse) des Spielfelds
            {
                string[] zeile = new string[raum.Breite]; // Array für die Symbole einer einzelnen Zeile
                for (int x = 0; x < raum.Breite; x++)    // Iteriert durch jede Spalte (X-Achse) der aktuellen Zeile
                {
                    if (spieler.XPosition == x && spieler.YPosition == y)// Prüft, ob sich der Spieler an genau dieser Koordinate befindet
                    {
                        zeile[x] = "[bold green]🧙[/]"; // Zeichnet das Spieler-Emoji
                    }
                    else
                    {
                        Moebelstueck moebel = raum.HoleMoebelAnPosition(x, y);// Prüft, ob an dieser Koordinate ein Möbelstück steht
                        if (moebel != null)
                        {
                            zeile[x] = moebel.Symbol; // Zeichnet das Symbol des Möbelstücks
                        }
                        else
                        {
                            zeile[x] = "[grey]⬛[/]"; // Zeichnet ein leeres, graues Feld
                        }
                    }
                }
                tabelle.AddRow(zeile); // Fügt die fertig aufgebaute Zeile der Tabelle hinzu
            }

            var raumPanel = new Panel(tabelle) // Erstellt einen Rahmen um das Spielfeld mit der Überschrift "Spielfeld"
            {
                Header = new PanelHeader("[bold yellow] Spielfeld [/]"),
                Border = BoxBorder.Rounded
            };

            AnsiConsole.Write(raumPanel); // Gibt das Spielfeld auf der Konsole aus
        }

        // BEZIEHUNG: Abhängigkeit zu 'Inventar' (wird als Parameter übergeben)
        // Zeigt die vom Spieler aufgesammelten Gegenstände in einer Tabelle an
        public static void ZeigeInventar(Inventar inventar)
        {
            var tabelle = new Table().Border(TableBorder.Square); // Erstellt eine eckige Tabelle
            tabelle.AddColumn("[yellow]Gegenstand[/]");           // Spalte 1: Name
            tabelle.AddColumn("[blue]Beschreibung[/]");           // Spalte 2: Detailtext

            if (inventar.GegenstandsListe.Count == 0)             // Falls das Inventar keine Einträge enthält
            {
                tabelle.AddRow("[italic grey]Leer[/]", "[italic grey]Keine Gegenstände[/]");
            }
            else
            {
                foreach (var item in inventar.GegenstandsListe) // Iteriert durch alle Gegenstände und fügt sie als Zeile hinzu
                {
                    tabelle.AddRow(item.Name, item.Beschreibung);
                }
            }

            var panel = new Panel(tabelle)                      // Erstellt ein Panel um die Inventar-Tabelle
            {
                Header = new PanelHeader("[bold green] Inventar [/]"),
                Border = BoxBorder.Rounded
            };
            AnsiConsole.Write(panel);  // Gibt das Inventar aus
        }
        // Gibt eine formatierte Textnachricht mit Spectre.Console-Markup aus
        public static void ZeigeNachricht(string text, string farbe = "white") 
        {
            AnsiConsole.MarkupLine($"[{farbe}]{text}[/]");// Rendert den Text in der angegebenen Farbe
        }
        // Liest eine Texteingabe des Benutzers mit einer bunten Aufforderung ein
        public static string LeseEingabe(string aufforderung)
        {
            return AnsiConsole.Ask<string>($"[bold yellow]{aufforderung}[/]"); // Gibt die Eingabe als String zurück
        }
        // Pausiert den Ablauf, bis der Benutzer eine beliebige Taste drückt
        public static void WarteAufTastendruck()
        {
            AnsiConsole.MarkupLine("\n[grey]Drücke eine beliebige Taste zum Fortfahren...[/]");
            Console.ReadKey(true);// Liest Tastenanschlag ein, ohne ihn anzuzeigen
        }
    }
}


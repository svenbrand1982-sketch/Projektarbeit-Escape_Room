using System;
using Spectre.Console;

namespace EscapeRoom
{
    public static class Benutzeroberflaeche // Statische Klasse für Konsolen-Grafik mit Spectre.Console
    {
        public static void ZeichneKopfzeile(string raumName, int raumNummer, int lebenspunkte,string spielerName)
        {
            AnsiConsole.Clear();
            var titelText = new FigletText("Escape Room ").Color(Color.Red);
            AnsiConsole.Write(titelText);

            var grid = new Grid();
            grid.AddColumn(); 
            grid.AddColumn();
            grid.AddColumn(); 
            grid.AddRow($"[yellow]Raum {raumNummer}: {raumName}[/]",
                        $"[bold green]🧙 Spieler: {spielerName}[/]",
                        $"[bold red]❤️ Lebenspunkte: {lebenspunkte}/100[/]");

            var panel = new Panel(grid)
            {
                Border = BoxBorder.Rounded,
                Padding = new Padding(1, 1)
            };
            AnsiConsole.Write(panel);
        }

        public static void ZeichneSpielfeld(Raum raum, Spieler spieler)
        {
            var tabelle = new Table().Border(TableBorder.None);

            for (int x = 0; x < raum.Breite; x++)
            {
                tabelle.AddColumn(new TableColumn("--------").Centered());
            }

            for (int y = 0; y < raum.Hoehe; y++)
            {
                string[] zeile = new string[raum.Breite];
                for (int x = 0; x < raum.Breite; x++)
                {
                    if (spieler.XPosition == x && spieler.YPosition == y)
                    {
                        zeile[x] = "[bold green]🧙[/]";
                    }
                    else
                    {
                        Moebelstueck moebel = raum.HoleMoebelAnPosition(x, y);
                        if (moebel != null)
                        {
                            zeile[x] = moebel.Symbol;
                        }
                        else
                        {
                            zeile[x] = "[grey]⬛[/]";
                        }
                    }
                }
                tabelle.AddRow(zeile);
            }

            var raumPanel = new Panel(tabelle)
            {
                Header = new PanelHeader("[bold yellow] Spielfeld [/]"),
                Border = BoxBorder.Rounded
            };

            AnsiConsole.Write(raumPanel);
        }

        public static void ZeigeInventar(Inventar inventar)
        {
            var tabelle = new Table().Border(TableBorder.Square);
            tabelle.AddColumn("[yellow]Gegenstand[/]");
            tabelle.AddColumn("[blue]Beschreibung[/]");

            if (inventar.GegenstandsListe.Count == 0)
            {
                tabelle.AddRow("[italic grey]Leer[/]", "[italic grey]Keine Gegenstände[/]");
            }
            else
            {
                foreach (var item in inventar.GegenstandsListe)
                {
                    tabelle.AddRow(item.Name, item.Beschreibung);
                }
            }

            var panel = new Panel(tabelle)
            {
                Header = new PanelHeader("[bold green] Inventar [/]"),
                Border = BoxBorder.Rounded
            };
            AnsiConsole.Write(panel);
        }

        public static void ZeigeNachricht(string text, string farbe = "white")
        {
            AnsiConsole.MarkupLine($"[{farbe}]{text}[/]");
        }

        public static string LeseEingabe(string aufforderung)
        {
            return AnsiConsole.Ask<string>($"[bold yellow]{aufforderung}[/]");
        }

        public static void WarteAufTastendruck()
        {
            AnsiConsole.MarkupLine("\n[grey]Drücke eine beliebige Taste zum Fortfahren...[/]");
            Console.ReadKey(true);
        }
    }
}
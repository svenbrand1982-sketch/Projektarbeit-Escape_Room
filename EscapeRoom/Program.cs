using System;
using Spectre.Console;

namespace EscapeRoom // Kommentare zurück
{                      
                       
    internal class Program 
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Startabfrage über Spectre.Console
            string spielerName = AnsiConsole.Ask<string>("[bold yellow]Gib deinen Spielernamen ein:[/] ");
            Spielsteuerung spielsteuerung = new Spielsteuerung(spielerName);

            bool spielLaeuft = true;

            while (spielLaeuft && !spielsteuerung.AlleRaeumeGeloest)
            {
                Raum aktuellerRaum = spielsteuerung.AktuellerRaum;
                Spieler spieler = spielsteuerung.AktuellerSpieler;

                // UI zeichnen
                Benutzeroberflaeche.ZeichneKopfzeile(aktuellerRaum.Name, spielsteuerung.AktuellerRaumIndex + 1, spieler.Lebenspunkte, spieler.Name);
                Benutzeroberflaeche.ZeichneSpielfeld(aktuellerRaum, spieler);
                Benutzeroberflaeche.ZeigeInventar(spieler.SpielInventar);

                Moebelstueck aktuellesMoebel = aktuellerRaum.HoleMoebelAnPosition(spieler.XPosition, spieler.YPosition);
                if (aktuellesMoebel != null)
                {
                    Benutzeroberflaeche.ZeigeNachricht($"Du stehst vor: {aktuellesMoebel.Symbol} {aktuellesMoebel.Name} - {aktuellesMoebel.Beschreibung}", "bold cyan");
                }

                Benutzeroberflaeche.ZeigeNachricht("\nSteuerung: [yellow]W, A, S, D[/] Bewegen | [yellow]E[/] Interagieren | [red]Q[/] Beenden", "white");

                ConsoleKeyInfo tastenEingabe = Console.ReadKey(true);

                switch (tastenEingabe.Key)
                {
                    case ConsoleKey.W:
                    case ConsoleKey.UpArrow:
                        spieler.Bewegen(0, -1, aktuellerRaum.Breite, aktuellerRaum.Hoehe);
                        break;
                    case ConsoleKey.S:
                    case ConsoleKey.DownArrow:
                        spieler.Bewegen(0, 1, aktuellerRaum.Breite, aktuellerRaum.Hoehe);
                        break;
                    case ConsoleKey.A:
                    case ConsoleKey.LeftArrow:
                        spieler.Bewegen(-1, 0, aktuellerRaum.Breite, aktuellerRaum.Hoehe);
                        break;
                    case ConsoleKey.D:
                    case ConsoleKey.RightArrow:
                        spieler.Bewegen(1, 0, aktuellerRaum.Breite, aktuellerRaum.Hoehe);
                        break;
                    case ConsoleKey.E:
                        if (aktuellesMoebel != null)
                        {
                            VerarbeiteInteraktion(aktuellesMoebel, spieler, spielsteuerung, ref spielLaeuft);
                        }
                        else
                        {
                            Benutzeroberflaeche.ZeigeNachricht("Hier ist nichts zum Untersuchen.", "grey");
                            Benutzeroberflaeche.WarteAufTastendruck();
                        }
                        break;
                    case ConsoleKey.Q:
                        spielLaeuft = false;
                        break;
                }
            }

            AnsiConsole.Clear();
            if (spielsteuerung.AlleRaeumeGeloest)
            {
                AnsiConsole.Write(new FigletText("Gewonnen!").Color(Color.Green));
                Benutzeroberflaeche.ZeigeNachricht("Du hast alle Räume erfolgreich gemeistert und bist entkommen!", "bold green");
            }
            else
            {
                Benutzeroberflaeche.ZeigeNachricht("Spiel beendet.", "yellow");
            }
        }

        // Interaktions- und Rätsellogik mit Schadensabzug
        private static void VerarbeiteInteraktion(Moebelstueck moebel, Spieler spieler, Spielsteuerung spielsteuerung, ref bool spielLaeuft)
        {
            AnsiConsole.Clear();
            Benutzeroberflaeche.ZeigeNachricht($"=== UNTERSUCHE: {moebel.Symbol} {moebel.Name} ===", "bold yellow");

            if (moebel.Name.Contains("Tuer") || moebel.Name.Contains("Ausgang"))
            {
                if (spielsteuerung.AktuellerRaum.AlleRaetselGeloest())
                {
                    Benutzeroberflaeche.ZeigeNachricht("Alle Rätsel gelöst! Du öffnest die Tür...", "bold green");
                    Benutzeroberflaeche.WarteAufTastendruck();
                    bool naechsterRaumErfolgreich = spielsteuerung.GeheZuNaechstemRaum();
                    if (!naechsterRaumErfolgreich && spielsteuerung.AlleRaeumeGeloest)
                    {
                        spielLaeuft = false;
                    }
                }
                else
                {
                    Benutzeroberflaeche.ZeigeNachricht("Die Tür ist verschlossen! Du musst erst alle Rätsel in diesem Raum lösen.", "red");
                    Benutzeroberflaeche.WarteAufTastendruck();
                }
                return;
            }

            if (moebel.EnthaltenesRaetsel != null)
            {
                if (moebel.EnthaltenesRaetsel.IstGeloest)
                {
                    Benutzeroberflaeche.ZeigeNachricht("Dieses Rätsel wurde bereits gelöst.", "grey");
                }
                else
                {
                    AnsiConsole.MarkupLine($"\n[bold cyan]Rätsel:[/]{Markup.Escape(moebel.EnthaltenesRaetsel.Frage)}");
                    string eingabe = Benutzeroberflaeche.LeseEingabe("Deine Antwort");

                    // Polymorpher Aufruf von PruefeAntwort
                    if (moebel.EnthaltenesRaetsel.PruefeAntwort(eingabe))
                    {
                        Benutzeroberflaeche.ZeigeNachricht("RICHTIG! Das Rätsel ist gelöst.", "bold green");
                        moebel.EnthaltenesRaetsel.IstGeloest = true;

                        if (moebel.EnthaltenesItem != null)
                        {
                            spieler.SpielInventar.Hinzufuegen(moebel.EnthaltenesItem);
                            Benutzeroberflaeche.ZeigeNachricht($"Gegenstand erhalten: {moebel.EnthaltenesItem.Name} - {moebel.EnthaltenesItem.Beschreibung}", "green");
                            moebel.EnthaltenesItem = null;
                        }
                    }
                    else
                    {
                        Benutzeroberflaeche.ZeigeNachricht("FALSCH!", "bold red");
                        Benutzeroberflaeche.ZeigeNachricht(moebel.EnthaltenesRaetsel.StrafText, "red");

                        // Lebenspunkte abziehen
                        spieler.Lebenspunkte -= moebel.EnthaltenesRaetsel.SchadenBeiFalsch;
                        Benutzeroberflaeche.ZeigeNachricht($"Schaden erlitten: -{moebel.EnthaltenesRaetsel.SchadenBeiFalsch} LP | Verbleibend: {spieler.Lebenspunkte} LP", "yellow");

                        // WICHTIG: Hier anhalten, damit der Spieler den Text lesen kann!
                        Benutzeroberflaeche.ZeigeNachricht("\nDrücke eine Taste, um fortzufahren...", "yellow");
                        Benutzeroberflaeche.WarteAufTastendruck();

                        if (spieler.Lebenspunkte <= 0)
                        {
                            AnsiConsole.Clear();
                            AnsiConsole.Write(new FigletText("Game Over").Color(Color.Red));
                            Benutzeroberflaeche.ZeigeNachricht("Du bist deinen Verletzungen erlegen...", "bold red");
                            Benutzeroberflaeche.WarteAufTastendruck();
                            Environment.Exit(0);
                        }
                    }
                }
            }
            else
            {
                Benutzeroberflaeche.ZeigeNachricht("Hier gibt es kein Rätsel.", "grey");
                if (moebel.EnthaltenesItem != null)
                {
                    spieler.SpielInventar.Hinzufuegen(moebel.EnthaltenesItem);
                    Benutzeroberflaeche.ZeigeNachricht($"Gegenstand gefunden: {moebel.EnthaltenesItem.Name}", "green");
                    moebel.EnthaltenesItem = null;
                }
            }

            Benutzeroberflaeche.WarteAufTastendruck();
        }
    }
}
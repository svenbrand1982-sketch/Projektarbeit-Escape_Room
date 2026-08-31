
using EscapeRoom;

class Program
{
    static List<Raum> raeume = new List<Raum>();       
    static int aktuellerRaumIndex = 0;
    static Spieler spieler;

    static void Main(string[] args)
    {
        Console.CursorVisible = false;
        Console.Title = "OOP Escape Room Simulation";

        InitialisiereSpiel();

        bool spielLaeuft = true;
        Console.Clear();

        while (spielLaeuft)
        {
            Raum aktRaum = raeume[aktuellerRaumIndex];
            Console.SetCursorPosition(0, 0);
            ZeichneRaum(aktRaum);

            ConsoleKeyInfo taste = Console.ReadKey(true);
            int neuX = spieler.X;
            int neuY = spieler.Y;

            switch (taste.Key)
            {
                case ConsoleKey.UpArrow: neuY--; break;
                case ConsoleKey.DownArrow: neuY++; break;
                case ConsoleKey.LeftArrow: neuX--; break;
                case ConsoleKey.RightArrow: neuX++; break;
                case ConsoleKey.E:
                    Interagiere(aktRaum);
                    Console.Clear();
                    break;
                case ConsoleKey.I:
                    spieler.SpielerInventar.Anzeigen();
                    Console.Clear();
                    break;
                case ConsoleKey.Escape:
                    spielLaeuft = false;
                    break;
            }

            if (neuX > 0 && neuX < aktRaum.Breite - 1 && neuY > 0 && neuY < aktRaum.Hoehe - 1)
            {
                bool istBelegt = false;
                foreach (var m in aktRaum.Moebel)
                {
                    if (neuX == m.X && neuY == m.Y)
                    {
                        istBelegt = true;
                        break;
                    }
                }

                if (!istBelegt)
                {
                    spieler.X = neuX;
                    spieler.Y = neuY;
                }
            }
        }

        Console.Clear();
        Console.WriteLine("Vielen Dank fürs Spielen!");
    }

    static void InitialisiereSpiel()
    {
        spieler = new Spieler("Held", 2, 2);

        // --- RAUM 1 ---
        List<Raetsel> r1 = new List<Raetsel>
        {
            new Zahlenraetsel("Raetsel 1: Geburtsjahr 1845 + 62 Jahre Alter. Todesjahr?", 1907),
            new Wortraetsel("Raetsel 2: Welches chemische Element hat das Symbol 'O'?", "Sauerstoff"),
            new MultipleChoiceRaetsel("Raetsel 3: Welche Sprache nutzen wir hier?", new List<string>{"Java", "C#", "Python", "C++"}, 1),
            new Zahlenraetsel("Raetsel 4: Nächste Zahl: 1, 1, 2, 3, 5, 8, ...?", 13),
            new Wortraetsel("Raetsel 5: Was hat Städte aber keine Häuser?", "Landkarte"),
            new MultipleChoiceRaetsel("Raetsel 6: Welches Konzept ist KEIN OOP-Grundpfeiler?", new List<string>{"Vererbung", "Polymorphie", "Strukturierung", "Kapselung"}, 2),
            new Zahlenraetsel("Raetsel 7: Wie viele Tage hat ein Schaltjahr?", 366),
            new Wortraetsel("Raetsel 8: Gegenteil von 'Dunkelheit'?", "Licht"),
            new MultipleChoiceRaetsel("Raetsel 9: Was ist der Standardwert von bool in C#?", new List<string>{"true", "false", "null", "0"}, 1),
            new Zahlenraetsel("Raetsel 10: Lösung der Gleichung 2x + 10 = 26?", 8)
        };

        Raum raum1 = new Raum("1. Die Bibliothek", 16, 10, new Tuer(15, 5));
        raum1.Moebel.Add(new Moebelstueck('R', "Haupt-Bücherregal", 4, 3, new Gegenstand("Uralter Wälzer", "Ein schweres Buch über OOP-Design."), r1));
        raum1.Moebel.Add(new Moebelstueck('R', "Zweites Regal", 8, 3, new Gegenstand("Staubige Schriftrolle", "Enthält mathematische Formeln.")));
        raum1.Moebel.Add(new Moebelstueck('X', "Schreibtisch", 4, 6, new Gegenstand("Verzierter Füller", "Eine goldene Schreibfeder.")));
        raum1.Moebel.Add(new Moebelstueck('C', "Holztruhe", 10, 6, new Gegenstand("Messingschlüssel", "Passt vielleicht zu einer Kiste.")));
        raum1.Moebel.Add(new Moebelstueck('X', "Lesepult", 12, 3, new Gegenstand("Lupe", "Hilft beim Lesen winziger Notizen.")));
        raum1.Moebel.Add(new Moebelstueck('C', "Geheimfach", 2, 7, new Gegenstand("Altes Tintenfass", "Mit schwarzer Tinte gefüllt.")));
        raum1.Moebel.Add(new Moebelstueck('R', "Kartenregal", 12, 7, new Gegenstand("Vergilbte Landkarte", "Zeigt alte Fluchtwege.")));
        raum1.Moebel.Add(new Moebelstueck('X', "Beistelltisch", 6, 7, new Gegenstand("Lesebrille", "Erhöht die Sehschärfe.")));
        raum1.Moebel.Add(new Moebelstueck('C', "Eisenkiste", 14, 2, new Gegenstand("Büchermarke", "Aus Silber gefertigt.")));
        raum1.Moebel.Add(new Moebelstueck('X', "Ablagetisch", 8, 8, new Gegenstand("Notizbuch", "Enthält Skizzen der Räume.")));

        // --- RAUM 2 ---
        List<Raetsel> r2 = new List<Raetsel>
        {
            new Wortraetsel("Raetsel 1: Welches Organ pumpt Blut durch den Körper?", "Herz"),
            new Zahlenraetsel("Raetsel 2: Wie viel ist 15 * 3 + 5?", 50),
            new MultipleChoiceRaetsel("Raetsel 3: Welcher Planet ist der Sonne am nächsten?", new List<string>{"Venus", "Erde", "Merkur", "Mars"}, 2),
            new Wortraetsel("Raetsel 4: Welcher Agregatzustand hat flüssiges Wasser unter 0 Grad?", "Eis"),
            new Zahlenraetsel("Raetsel 5: Wieviele Minuten hat eine Stunde?", 60),
            new MultipleChoiceRaetsel("Raetsel 6: Was bedeutet 'RAM' im PC?", new List<string>{"Read Access Memory", "Random Access Memory", "Real Action Mode"}, 1),
            new Wortraetsel("Raetsel 7: Welches Gas atmen wir hauptsächlich aus?", "Kohlendioxid"),
            new Zahlenraetsel("Raetsel 8: Wandle die Römische Zahl 'XIV' um.", 14),
            new MultipleChoiceRaetsel("Raetsel 9: Wie viele Bits hat ein Byte?", new List<string>{"4", "8", "16", "32"}, 1),
            new Wortraetsel("Raetsel 10: Was brennt ohne Feuer und leuchtet am Himmel?", "Sonne")
        };

        Raum raum2 = new Raum("2. Das Labor", 16, 10, new Tuer(15, 4));
        raum2.Moebel.Add(new Moebelstueck('R', "Chemikalienregal", 3, 2, new Gegenstand("Reagenzglas", "Gefüllt mit blauer Flüssigkeit."), r2));
        raum2.Moebel.Add(new Moebelstueck('R', "Probenregal", 7, 2, new Gegenstand("Mikroskop-Linse", "Eine optische Linse.")));
        raum2.Moebel.Add(new Moebelstueck('X', "Labor-Arbeitstisch", 3, 5, new Gegenstand("Bunsenbrenner", "Ein kleiner Gasbrenner.")));
        raum2.Moebel.Add(new Moebelstueck('C', "Gefahrengut-Truhe", 11, 2, new Gegenstand("Schutzbrille", "Kratzfeste Sicherheitsbrille.")));
        raum2.Moebel.Add(new Moebelstueck('X', "Seziertisch", 11, 5, new Gegenstand("Pinzette", "Präzisionswerkzeug aus Stahl.")));
        raum2.Moebel.Add(new Moebelstueck('C', "Stahl-Safe", 3, 8, new Gegenstand("Formelblatt", "Enthält chemische Gleichungen.")));
        raum2.Moebel.Add(new Moebelstueck('R', "Zweites Probenregal", 7, 8, new Gegenstand("Pipette", "Aus Glas gefertigt.")));
        raum2.Moebel.Add(new Moebelstueck('X', "Mess-Tisch", 11, 8, new Gegenstand("Geigerzähler", "Misst Strahlungswerte.")));
        raum2.Moebel.Add(new Moebelstueck('C', "Verbandskasten", 14, 7, new Gegenstand("Heiltrank", "Stärkt die Ausdauer.")));
        raum2.Moebel.Add(new Moebelstueck('X', "Computer-Tisch", 14, 2, new Gegenstand("USB-Stick", "Enthält verschlüsselte Daten.")));

        // --- RAUM 3 ---
        List<Raetsel> r3 = new List<Raetsel>
        {
            new Zahlenraetsel("Raetsel 1: Binärzahl 0101 als Dezimalzahl?", 5),
            new Wortraetsel("Raetsel 2: Hauptstadt von Deutschland?", "Berlin"),
            new MultipleChoiceRaetsel("Raetsel 3: Welches Schlüsselwort verhindert Vererbung in C#?", new List<string>{"static", "sealed", "private", "final"}, 1),
            new Zahlenraetsel("Raetsel 4: 5 Finger * 7 Tage = ?", 35),
            new Wortraetsel("Raetsel 5: Welches Symbol beendet eine Anweisung in C#?", "Semicolon"),
            new MultipleChoiceRaetsel("Raetsel 6: Welche Datenstruktur nutzt First-In-First-Out?", new List<string>{"Stack", "Queue", "List", "Array"}, 1),
            new Zahlenraetsel("Raetsel 7: Wie viele Ecken hat ein Oktagon?", 8),
            new Wortraetsel("Raetsel 8: Wie heißt der erste Buchstabe im griechischen Alphabet?", "Alpha"),
            new MultipleChoiceRaetsel("Raetsel 9: Was ist der Wert von 10 % 3?", new List<string>{"0", "1", "3", "3.33"}, 1),
            new Wortraetsel("Raetsel 10: Gib das Passwort ein, das an der Wand steht: 'Freiheit'", "Freiheit")
        };

        Raum raum3 = new Raum("3. Der Tresorraum", 16, 10, new Tuer(15, 5));
        raum3.Moebel.Add(new Moebelstueck('R', "Haupt-Archivregal", 5, 2, new Gegenstand("Goldbarren", "Ein schwerer, glänzender Barren."), r3));
        raum3.Moebel.Add(new Moebelstueck('R', "Aktenregal", 9, 2, new Gegenstand("Geheimakte", "Als streng vertraulich markiert.")));
        raum3.Moebel.Add(new Moebelstueck('X', "Zähltisch", 5, 5, new Gegenstand("Münzzähler", "Ein mechanisches Gerät.")));
        raum3.Moebel.Add(new Moebelstueck('C', "Haupt-Panzertruhe", 13, 2, new Gegenstand("Diamant", "Ein funkelschöner Edelstein.")));
        raum3.Moebel.Add(new Moebelstueck('X', "Überwachungstisch", 13, 5, new Gegenstand("Schlüsselkarte", "Zugangskarte der Sicherheitsstufe 5.")));
        raum3.Moebel.Add(new Moebelstueck('C', "Waffenschrank", 3, 8, new Gegenstand("Lasermessgerät", "Präzises Entfernungsmessgerät.")));
        raum3.Moebel.Add(new Moebelstueck('R', "Tresor-Schrank", 7, 8, new Gegenstand("Blaupause", "Der Bauplan des Gebäudes.")));
        raum3.Moebel.Add(new Moebelstueck('X', "Funktisch", 11, 8, new Gegenstand("Walkie-Talkie", "Sendet auf Notfallfrequenz.")));
        raum3.Moebel.Add(new Moebelstueck('C', "Silber-Kiste", 14, 8, new Gegenstand("Silberschlüssel", "Öffnet Geheimfächer.")));
        raum3.Moebel.Add(new Moebelstueck('X', "Sicherheitspult", 2, 3, new Gegenstand("Master-Passwort", "Gedruckter Notfall-Code.")));

        raeume.Add(raum1);
        raeume.Add(raum2);
        raeume.Add(raum3);
    }

    static void ZeichneRaum(Raum raum)
    {
        Console.WriteLine($"=== {raum.Name.ToUpper()} ===");
        for (int y = 0; y < raum.Hoehe; y++)
        {
            for (int x = 0; x < raum.Breite; x++)
            {
                if (y == 0 || y == raum.Hoehe - 1 || x == 0 || x == raum.Breite - 1)
                {
                    if (x == raum.RaumTuer.X && y == raum.RaumTuer.Y)
                        Console.Write(raum.RaumTuer.IstOffen ? " " : "T");
                    else
                        Console.Write("#");
                }
                else if (x == spieler.X && y == spieler.Y)

                {
                   // Console.OutputEncoding = System.Text.Encoding.UTF8; // Zeile wird für Emojicodierung benutzt
                    Console.Write("P"); // \u2620  P wurde durch Totenkopf ersetzt Code ---> "\u2620\uFE0F"
                }
                else
                {
                    bool moebelGezichnet = false;
                    foreach (var m in raum.Moebel)
                    {
                        if (x == m.X && y == m.Y)
                        {
                            Console.Write(m.Symbol);
                            moebelGezichnet = true;
                            break;
                        }
                    }

                    if (!moebelGezichnet)
                    {
                        Console.Write(" ");
                    }
                }
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nLegende: [P] Spieler | [R] Regal | [X] Tisch | [C] Truhe | [T] Tür");
        Console.WriteLine("Steuerung: [Pfeiltasten] Bewegen | [E] Interagieren | [I] Inventar | [ESC] Beenden");
        Console.WriteLine($"Gelöste Rätsel im Raum: {raum.GesammelteRaetselImRaum()} / 10 gelöst.");
    }

    static void Interagiere(Raum raum)
    {
        foreach (var m in raum.Moebel)
        {
            bool nebenMoebel = Math.Abs(spieler.X - m.X) <= 1 && Math.Abs(spieler.Y - m.Y) <= 1;
            if (nebenMoebel)
            {
                OeffneMoebelMenue(m);
                return;
            }
        }

        bool nebenTuer = Math.Abs(spieler.X - raum.RaumTuer.X) <= 1 && Math.Abs(spieler.Y - raum.RaumTuer.Y) <= 1;
        if (nebenTuer)
        {
            if (raum.GesammelteRaetselImRaum() < 10)
            {
                ZeigeMeldung("Die Tür ist verschlossen! Du musst erst alle 10 Rätsel an den Regalen lösen.");
            }
            else
            {
                raum.RaumTuer.IstOffen = true;
                if (aktuellerRaumIndex < raeume.Count - 1)
                {
                    aktuellerRaumIndex++;
                    spieler.X = 2;
                    spieler.Y = 2;
                    ZeigeMeldung("Glückwunsch! Die Tür öffnet sich. Du betrittst den nächsten Raum!");
                }
                else
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("=================================================");
                    Console.WriteLine(" DU HAST ALLE 3 RÄUME UND 30 RÄTSEL MEISTERHAFT GELÖST! ");
                    Console.WriteLine("       GEWONNEN! ESCAPE ROOM ERFOLGREICH BEENDET!       ");
                    Console.WriteLine("=================================================");
                    Console.ResetColor();
                    Console.WriteLine("\nDrücke eine Taste zum Beenden...");
                    Console.ReadKey(true);
                    Environment.Exit(0);
                }
            }
        }
    }

    static void OeffneMoebelMenue(Moebelstueck moebel)
    {
        bool imMenue = true;
        while (imMenue)
        {
            Console.Clear();
            Console.WriteLine($"=== UNTERSUCHE: {moebel.Name.ToUpper()} ===");

            if (moebel.Inhalt != null)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Du hast einen Gegenstand gefunden: {moebel.Inhalt.Name}!");
                Console.ResetColor();
                spieler.SpielerInventar.Hinzufuegen(moebel.Inhalt);
                moebel.Inhalt = null;
                Console.WriteLine("Gegenstand wurde deinem Inventar hinzugefügt.\n");
            }

            if (moebel.RaetselListe.Count > 0)
            {
                Console.WriteLine($"Gelöste Rätsel an diesem Möbel: {moebel.GeloesteRaetselAnzahl()} von {moebel.RaetselListe.Count}\n");

                for (int i = 0; i < moebel.RaetselListe.Count; i++)
                {
                    var r = moebel.RaetselListe[i];
                    string status = r.IstGeloest ? "[GELÖST]" : "[OFFEN]";
                    Console.WriteLine($"  {i + 1}. Rätsel {i + 1} {status}");
                }
                Console.WriteLine("\n  0. Möbelstück verlassen");

                Console.Write("\nWähle eine Option / Rätsel (0-10): ");
                string eingabe = Console.ReadLine()?.Trim();

                if (eingabe == "0")
                {
                    imMenue = false;
                }
                else if (int.TryParse(eingabe, out int auswahl) && auswahl >= 1 && auswahl <= moebel.RaetselListe.Count)
                {
                    Raetsel gewaehltesRaetsel = moebel.RaetselListe[auswahl - 1];

                    if (gewaehltesRaetsel.IstGeloest)
                    {
                        ZeigeMeldung("Dieses Rätsel hast du bereits gelöst!");
                    }
                    else
                    {
                        StarteRaetselDialog(gewaehltesRaetsel);
                    }
                }
                else
                {
                    ZeigeMeldung("Ungültige Auswahl!");
                }
            }
            else
            {
                Console.WriteLine("Hier gibt es keine weiteren Rätsel zu lösen.");
                Console.WriteLine("\nDrücke eine beliebige Taste zum Zurückkehren...");
                Console.ReadKey(true);
                imMenue = false;
            }
        }
    }

    static void StarteRaetselDialog(Raetsel raetsel)
    {
        Console.Clear();
        Console.WriteLine("=== RÄTSEL AUFGABE ===");
        raetsel.ZeigeRaetsel();

        Console.Write("\nDeine Antwort (oder 'abbrechen'): ");
        string antwort = Console.ReadLine()?.Trim();

        if (string.Equals(antwort, "abbrechen", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (raetsel.PruefeAntwort(antwort))
        {
            Console.ForegroundColor = ConsoleColor.Green;
            ZeigeMeldung("Richtig! Das Rätsel wurde erfolgreich gelöst.");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            ZeigeMeldung("Falsch! Versuche es noch einmal.");
            Console.ResetColor();
        }
    }

    static void ZeigeMeldung(string text)
    {
        Console.WriteLine($"\n{text}");
        Console.WriteLine("Drücke eine beliebige Taste zum Fortfahren...");
        Console.ReadKey(true);
    }
}
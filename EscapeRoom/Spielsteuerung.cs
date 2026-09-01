using System;
using System.Collections.Generic;

namespace EscapeRoom
{
    public class Spielsteuerung
    {
        private List<Raum> raeumeListe;
        public Raum AktuellerRaum { get; private set; }
        public int AktuellerRaumIndex { get; private set; }
        public Spieler AktuellerSpieler { get; private set; }

        public Spielsteuerung(string spielerName)
        {
            AktuellerSpieler = new Spieler(spielerName);
            raeumeListe = new List<Raum>();
            AktuellerRaumIndex = 0;

            InitialisiereRaeume();
            AktuellerRaum = raeumeListe[AktuellerRaumIndex];
        }

        private void InitialisiereRaeume()
        {
            // ==========================================
            // RAUM 1: Die dunkle Bibliothek
            // ==========================================
            Raum raum1 = new Raum("Die dunkle Bibliothek", "Ein alter Raum voller Staub und Büchern.");

            Moebelstueck schreibtisch = new Moebelstueck("Schreibtisch", "Ein schwerer Eichentisch.", 'S', 2, 2);
            // HIER RÄTSEL 1 ANPASSEN: (Frage, Lösungswort, Schaden, Straftext)
            schreibtisch.EnthaltenesRaetsel = new Wortraetsel(
                "Welche Farbe entsteht, wenn man Blau und Gelb mischt?",
                "Grün",
                25,
                "FALSCH! Eine versteckte Nadel sticht dich im Finger! (Arm tut weh)"
            );
            schreibtisch.EnthaltenesItem = new Gegenstand("Kupferschlüssel", "Ein kleiner alter Schlüssel.");
            raum1.MoebelListe.Add(schreibtisch);

            Moebelstueck bücherregal = new Moebelstueck("Bücherregal", "Ein hohes Regal voller Wälzer.", 'B', 4, 3);
            // HIER RÄTSEL 2 ANPASSEN: (Frage, Lösungszahl, Schaden, Straftext)
            bücherregal.EnthaltenesRaetsel = new Zahlenraetsel(
                "Wie viel ist 7 mal 8?",
                56,
                30,
                "FALSCH! Eine Buchfalle schnappt zu und zerquetscht deine Hand!"
            );
            raum1.MoebelListe.Add(bücherregal);

            raeumeListe.Add(raum1);

            // ==========================================
            // RAUM 2: Das Labor
            // ==========================================
            Raum raum2 = new Raum("Das Labor", "Überall stehen Reagenzgläser und flüssige Chemikalien.");

            Moebelstueck chemieschrank = new Moebelstueck("Chemieschrank", "Ein verschlossener Glasschrank.", 'C', 1, 3);
            // HIER RÄTSEL 3 ANPASSEN: (Frage, Lösungscode, Schaden, Straftext)
            chemieschrank.EnthaltenesRaetsel = new Coderaetsel(
                "Gib den 4-stelligen Sicherheitscode ein (Hinweis: 1234):",
                "1234",
                40,
                "FALSCH! Säure verspritzt aus dem Schrank und verbrennt deine Haut!"
            );
            raum2.MoebelListe.Add(chemieschrank);

            Moebelstueck seziertisch = new Moebelstueck("Seziertisch", "Ein kalter Metalltisch.", 'M', 3, 1);
            // HIER RÄTSEL 4 ANPASSEN:
            seziertisch.EnthaltenesRaetsel = new Wortraetsel(
                "Was hat Augen, kann aber nicht sehen?",
                "Kartoffel",
                50,
                "FALSCH! Ein Skalpell schnellt heraus und schlägt dir eine Wunde!"
            );
            raum2.MoebelListe.Add(seziertisch);

            raeumeListe.Add(raum2);

            // ==========================================
            // RAUM 3: Der Ausgangsraum
            // ==========================================
            Raum raum3 = new Raum("Der Kerker-Ausgang", "Vor dir befindet sich das massive Eisentor ins Freie.");

            Moebelstueck torsteuerung = new Moebelstueck("Tor-Konsole", "Das Bedienfeld für die große Tür.", 'K', 2, 4);
            // HIER RÄTSEL 5 ANPASSEN:
            torsteuerung.EnthaltenesRaetsel = new Coderaetsel(
                "Welches Wort schützt das Tor? (Tipp: FREIHEIT)",
                "FREIHEIT",
                100,
                "FALSCH! Sofortiger Fallbeil-Mechanismus! TOT!"
            );
            raum3.MoebelListe.Add(torsteuerung);

            Moebelstueck schatztruhe = new Moebelstueck("Schatztruhe", "Eine goldene Kiste am Rand.", 'T', 4, 1);
            // HIER RÄTSEL 6 ANPASSEN:
            schatztruhe.EnthaltenesRaetsel = new Zahlenraetsel(
                "Wie viele Räume musstest du durchqueren? (Zahl)",
                3,
                20,
                "FALSCH! Giftpfeile schießen aus der Truhe!"
            );
            raum3.MoebelListe.Add(schatztruhe);

            raeumeListe.Add(raum3);
        }

        public void InteragiereMitMoebel(Moebelstueck moebel)
        {
            Console.WriteLine();
            Console.WriteLine($"Du untersuchst: {moebel.Name}");
            Console.WriteLine(moebel.Beschreibung);

            if (moebel.EnthaltenesRaetsel != null)
            {
                if (moebel.EnthaltenesRaetsel.IstGeloest)
                {
                    Console.WriteLine("--> Dieses Rätsel hast du bereits gelöst.");
                }
                else
                {
                    // Rätsel wird bearbeitet
                    BearbeiteRaetsel(moebel.EnthaltenesRaetsel);

                    // Falls Belohnung existiert und Rätsel jetzt gelöst ist
                    if (moebel.EnthaltenesRaetsel.IstGeloest && moebel.EnthaltenesItem != null)
                    {
                        Console.WriteLine($"Du findest einen Gegenstand: {moebel.EnthaltenesItem.Name}!");
                        AktuellerSpieler.SpielInventar.Hinzufuegen(moebel.EnthaltenesItem);
                        moebel.EnthaltenesItem = null;
                    }
                }
            }
        }

        private void BearbeiteRaetsel(Raetsel raetsel)
        {
            Console.WriteLine("\n--- RÄTSEL ---");
            Console.WriteLine(raetsel.Frage);
            Console.Write("Deine Antwort: ");
            string eingabe = Console.ReadLine();

            // Polymorpher Aufruf von PruefeAntwort!
            if (raetsel.PruefeAntwort(eingabe))
            {
                Console.WriteLine(">>> RICHTIG! Das Rätsel ist gelöst. <<<\n");
                raetsel.IstGeloest = true;
            }
            else
            {
                Console.WriteLine("\n>>> FALSCH! <<<");
                Console.WriteLine(raetsel.StrafText);

                // Lebenspunkte abziehen
                AktuellerSpieler.Lebenspunkte -= raetsel.SchadenBeiFalsch;
                Console.WriteLine($"Verlorene LP: -{raetsel.SchadenBeiFalsch} | Verbleibende LP: {AktuellerSpieler.Lebenspunkte}/100\n");

                if (AktuellerSpieler.Lebenspunkte <= 0)
                {
                    Console.WriteLine("\n==========================================");
                    Console.WriteLine(" GAME OVER - Du bist deinen Verletzungen erlegen.");
                    Console.WriteLine("==========================================");
                    Environment.Exit(0); // Spiel beenden
                }
            }
        }

        public void NaechsterRaum()
        {
            // Prüfen, ob alle Rätsel im aktuellen Raum gelöst wurden
            if (!AktuellerRaum.AlleRaetselGeloest())
            {
                Console.WriteLine("\n[TÜR VERSCHLOSSEN] Du musst erst ALLE Rätsel in diesem Raum lösen, um weiterzukommen!");
                return;
            }

            if (AktuellerRaumIndex < raeumeListe.Count - 1)
            {
                AktuellerRaumIndex++;
                AktuellerRaum = raeumeListe[AktuellerRaumIndex];
                Console.WriteLine($"\n--> Du gehst durch die Tür in den nächsten Raum: {AktuellerRaum.Name}!");
            }
            else
            {
                Console.WriteLine("\n==================================================");
                Console.WriteLine(" HERZLICHEN GLÜCKWUNSCH! Du hast alle Rätsel gelöst");
                Console.WriteLine(" und bist erfolgreich aus dem Escape Room entkommen!");
                Console.WriteLine("==================================================");
                Environment.Exit(0);
            }
        }
    }
}
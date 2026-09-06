using System.Collections.Generic;

namespace EscapeRoom
{
    public class Spielsteuerung // Verwaltet den Raumwechsel und die Spielobjekte
    {
        private List<Raum> raeumeListe;
        public Raum AktuellerRaum => raeumeListe[AktuellerRaumIndex];
        public int AktuellerRaumIndex { get; private set; }
        public Spieler AktuellerSpieler { get; private set; }
        public bool AlleRaeumeGeloest => AktuellerRaumIndex >= raeumeListe.Count;

        public Spielsteuerung(string spielerName)
        {
            AktuellerSpieler = new Spieler(spielerName);
            raeumeListe = new List<Raum>();
            AktuellerRaumIndex = 0;
            InitialisiereRaeume();
        }

        private void InitialisiereRaeume()
        {
            // --- RAUM 1 ---
            Raum raum1 = new Raum("Raum 1 Bibliothek", "Finde die Hinweise und löse die Rätsel.");

            var schreibtisch = new Moebelstueck("Schreibtisch", "Ein alter Holztisch.", "🛏️", 2, 1);
            schreibtisch.EnthaltenesRaetsel = new Wortraetsel("Welche Farbe entsteht aus Blau und Gelb?", "Grün", 25, "Falsch! Giftiger Dorn sticht zu!");
            schreibtisch.EnthaltenesItem = new Gegenstand("Lupe", "Vergrößert winzige Details.");
            raum1.MoebelListe.Add(schreibtisch);

            var buecherregal = new Moebelstueck("Bücherregal", "Ein verstaubtes Regal.", "📚", 4, 3);
            buecherregal.EnthaltenesRaetsel = new Zahlenraetsel("Wie viel ist 5 mal 5?", 25, 30, "Falsch! Das Regal kippt auf deinen Arm!");
            raum1.MoebelListe.Add(buecherregal);

            var tuer1 = new Moebelstueck("Tuer", "Der Ausgang zu Raum 2.", "🚪", 5, 5);
            raum1.MoebelListe.Add(tuer1);

            raeumeListe.Add(raum1);

            // --- RAUM 2 ---
            Raum raum2 = new Raum("2. Geheimlabor", "Untersuche die Reagenzgläser und Konsolen.");

            var schrank = new Moebelstueck("Chemieschrank", "Ein Stahlschrank mit Glas.", "🗄️", 1, 3);
            schrank.EnthaltenesRaetsel = new Coderaetsel("Gib den 4-stelligen Code ein (1234):", "1234", 40, "Falsch! Säure spritzt auf deine Hand!");
            raum2.MoebelListe.Add(schrank);

            var tisch2 = new Moebelstueck("Labortisch", "Flüssigkeiten blubbern.", "🧪", 3, 3);
            tisch2.EnthaltenesRaetsel = new Wortraetsel("Welches Element hat das Kürzel O?", "Sauerstoff", 50, "Falsch! Eine Explosion verbrennt deine Haut!");
            raum2.MoebelListe.Add(tisch2);

            var tuer2 = new Moebelstueck("Tuer", "Der Ausgang zu Raum 3.", "🚪", 5, 5);
            raum2.MoebelListe.Add(tuer2);

            raeumeListe.Add(raum2);

            // --- RAUM 3 ---
            Raum raum3 = new Raum("3. Tresorraum", "Der letzte Raum vor der Freiheit.");

            var tresor = new Moebelstueck("Tresor", "Ein massiver Stahltresor.", "🔒", 3, 3);
            tresor.EnthaltenesRaetsel = new Coderaetsel("Nenne das Passwort (FREIHEIT):", "FREIHEIT", 100, "Falsch! Die Todesfalle schnappt zu!");
            raum3.MoebelListe.Add(tresor);

            var truhe = new Moebelstueck("Schatztruhe", "Eine alte Holzkiste.", "📦", 1, 1);
            truhe.EnthaltenesRaetsel = new Zahlenraetsel("Wie viele Räume hat das Spiel?", 3, 30, "Falsch! Giftpfeile treffen dich!");
            raum3.MoebelListe.Add(truhe);

            var tuer3 = new Moebelstueck("Ausgang", "Der Weg nach draußen.", "🚪", 5, 5);
            raum3.MoebelListe.Add(tuer3);

            raeumeListe.Add(raum3);
        }

        public bool GeheZuNaechstemRaum()
        {
            if (AktuellerRaum.AlleRaetselGeloest())
            {
                AktuellerRaumIndex++;
                if (!AlleRaeumeGeloest)
                {
                    AktuellerSpieler.XPosition = 0;
                    AktuellerSpieler.YPosition = 0;
                    return true;
                }
            }
            return false;
        }
    }
}
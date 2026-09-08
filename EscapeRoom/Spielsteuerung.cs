using System.Collections.Generic; // Importiert generische Sammlungen.

namespace EscapeRoom
{
    public class Spielsteuerung // Verwaltet den Raumwechsel und die Spielobjekte // Verwaltet den Raumwechsel und die Spielobjekte (Zentraler Controller)
    {
        private List<Raum> raeumeListe; // [BEZIEHUNG: Komposition / 1:n] Spielsteuerung verwaltet und erzeugt die Raum-Objekte.
        public Raum AktuellerRaum => raeumeListe[AktuellerRaumIndex];  // Expression-bodied Property zur
                                                                       // Bereitstellung des aktiven Raum-Objekts.
        public int AktuellerRaumIndex { get; private set; }            // Index des aktuellen Raums in der Liste.
        public Spieler AktuellerSpieler { get; private set; }          // [BEZIEHUNG: Komposition / 1:1] Spielsteuerung besitzt und erzeugt den Spieler.
        public bool AlleRaeumeGeloest => AktuellerRaumIndex >= raeumeListe.Count; // Prüft, ob das Spielende erreicht wurde.

        public Spielsteuerung(string spielerName)                   // Konstruktor der Spielsteuerung.
        {
            AktuellerSpieler = new Spieler(spielerName);            // [BEZIEHUNG: Komposition] Erzeugt die Spieler-Instanz.
            raeumeListe = new List<Raum>();                         // Initialisiert die Liste für alle Räume.
            AktuellerRaumIndex = 0;                                 // Setzt den Startraum auf den ersten Raum (Index 0).
            InitialisiereRaeume();                                  // Ruft den Aufbau aller Räume und deren Inhalte auf.
        }

        private void InitialisiereRaeume()                          // Baut Räume, Möbelstücke, Items und Rätsel auf.
        {
            // --- RAUM 1 ---
            Raum raum1 = new Raum("Raum 1 Bibliothek", "Finde die Hinweise und löse die Rätsel.");  // [BEZIEHUNG: Instanziierung]
                                                                                                    // Erzeugt ein Raum-Objekt

            var schreibtisch = new Moebelstueck("Schreibtisch", "Ein alter Holztisch.", "🛏️", 2, 1); // [BEZIEHUNG: Instanziierung] Erzeugt ein Moebelstueck.
            // [BEZIEHUNG: Polymorphe Zuweisung] Weist Unterklasse Wortraetsel der Raetsel-Eigenschaft zu.
            schreibtisch.EnthaltenesRaetsel = new Wortraetsel("In welcher Programmiersprache haben wir die Projekte entwickelt?", "C#", 100, "Falsch! Die Decke fällt dir auf den Kopf!");
            // [BEZIEHUNG: Assoziation] Knüpft einen Gegenstand an das Möbelstück.
            schreibtisch.EnthaltenesItem = new Gegenstand("Buch", "Binär zu Dezimal");
            // [BEZIEHUNG: Aggregation] Fügt Möbelstück der Raumliste hinzu.
            raum1.MoebelListe.Add(schreibtisch);
            var buecherregal = new Moebelstueck("Bücherregal", "Ein verstaubtes Regal.", "📚", 4, 3);// Erstellt Möbelstück Bücherregal.
            // [BEZIEHUNG: Polymorphe Zuweisung] Weist Zahlenraetsel zu.
            buecherregal.EnthaltenesRaetsel = new Zahlenraetsel("An den Ketten eines Gefangenen hängt ein Schloss mit einer Binärzahl: Das verstaubte Display zeigt 1010. Welcher Dezimalwert knackt das Schloss??", 10, 60, "Falsch! Das Regal kippt auf deinen Arm!");
            raum1.MoebelListe.Add(buecherregal);// [BEZIEHUNG: Aggregation] Fügt Bücherregal hinzu.

            var tuer1 = new Moebelstueck("Tuer", "Der Ausgang zu Raum 2.", "🚪", 5, 5);// Erstellt die Ausgangstür für Raum 1.
            raum1.MoebelListe.Add(tuer1); // [BEZIEHUNG: Aggregation] Fügt Tür hinzu.

            raeumeListe.Add(raum1); // [BEZIEHUNG: Komposition] Speichert den erzeugten Raum in der privaten Steuerungsliste.


            // --- RAUM 2 ---
            Raum raum2 = new Raum("2. Geheimlabor", "Untersuche die Reagenzgläser und Konsolen.");// Erstellt Raum 2.

            var schrank = new Moebelstueck("Chemieschrank", "Ein Stahlschrank mit Glas.", "🗄️", 1, 3);// Erstellt Chemieschrank.
            // [BEZIEHUNG: Polymorphe Zuweisung] Weist Coderaetsel zu.
            schrank.EnthaltenesRaetsel = new Coderaetsel("Auf einem Behälter steht: int x = 10; x += 5; Welchen Wert hat x ?", "15", 40, "Falsch! Säure spritzt auf deine Hand!");
            raum2.MoebelListe.Add(schrank);// Fügt Schrank Raum 2 hinzu. 

            var tisch2 = new Moebelstueck("Labortisch", "Flüssigkeiten blubbern.", "🧪", 3, 3); // Erstellt Labortisch.
            // [BEZIEHUNG: Polymorphe Zuweisung] Weist Wortraetsel zu.
            tisch2.EnthaltenesRaetsel = new Wortraetsel("Auf dem Labortisch steht ein Reagenzglasgestell. Der Code lautet: int[] reagenzlaeser = { 10, 20, 30, 40 }; Console.WriteLine(reagenzlaeser[2]); Welcher Wert wird ausgelesen?", "30", 50, "Falsch! Eine Explosion verbrennt deine Haut!");
            raum2.MoebelListe.Add(tisch2); // Fügt Tisch Raum 2 hinzu.

            var tuer2 = new Moebelstueck("Tuer", "Der Ausgang zu Raum 3.", "🚪", 5, 5);// Erstellt Tür für Raum 2.
            raum2.MoebelListe.Add(tuer2); // Fügt Tür Raum 2 hinzu.

            raeumeListe.Add(raum2); // Speichert Raum 2.

            // --- RAUM 3 ---
            Raum raum3 = new Raum("3. Tresorraum", "Der letzte Raum vor der Freiheit.");// Erstellt Raum 3.

            var tresor = new Moebelstueck("Tresor", "Ein massiver Stahltresor.", "🔒", 3, 3);// Erstellt Tresor.
            // [BEZIEHUNG: Polymorphe Zuweisung] Weist Coderaetsel zu.
            tresor.EnthaltenesRaetsel = new Coderaetsel("Auf dem Tresorboden liegt eine Liste mit gestohlenen Artefakten. Der Code: List<string> artefakte = new List<string> { \"Krone\", \"Ring\", \"Zepter\", \"Kelch\" }; Console.WriteLine(artefakte.Count); Welcher ganzzahlige Wert wird ermittelt?", "4", 100, "Falsch! Die Todesfalle schnappt zu!");
            raum3.MoebelListe.Add(tresor); // Fügt Tresor Raum 3 hinzu.

            var truhe = new Moebelstueck("Computer", "High End.", "💻", 1, 1); // Erstellt Computer.
            // [BEZIEHUNG: Polymorphe Zuweisung] Weist Zahlenraetsel zu.
            truhe.EnthaltenesRaetsel = new Zahlenraetsel("Wieviele Räume hat das Spiel?", 3, 30, "Falsch! Giftpfeile treffen dich!");
            raum3.MoebelListe.Add(truhe); // Fügt Computer Raum 3 hinzu.

            var tuer3 = new Moebelstueck("Ausgang", "Der Weg nach draußen.", "🚪", 5, 5);// Erstellt finalen Ausgang.
            raum3.MoebelListe.Add(tuer3);// Fügt Ausgang Raum 3 hinzu.

            raeumeListe.Add(raum3);// Speichert Raum 3.
        }

        public bool GeheZuNaechstemRaum() // Handhabt das Weiterschalten in den nächsten Raum.
        {
            if (AktuellerRaum.AlleRaetselGeloest()) // Prüft zur Sicherheit nochmals den Rätsel-Fortschritt des Raumes.
            {
                AktuellerRaumIndex++; // Inkrementiert den Raumindex um 1.
                if (!AlleRaeumeGeloest) // Wenn es noch weitere Räume gibt...
                {   // Öffnet den Reset-Block.
                    AktuellerSpieler.XPosition = 0;// Das Spiel wird im neuen Raum an Pos X=0 versetzt.
                    AktuellerSpieler.YPosition = 0;// Das Spiel wird im neuen Raum an Pos Y=0 versetzt.
                    return true; // Erfolgreichen Wechsel zurückgeben.
                }   // Schließt den Reset-Block.
            }// Schließt den Wechsel-Block.
            return false; // Raumwechsel konnte nicht durchgeführt werden.
        }// Schließt die Methode GeheZuNaechstemRaum.
    }// Schließt die Klasse Spielsteuerung.
}

using System;// Importiert System für int.TryParse.

namespace EscapeRoom // Definiert den Namensbereich des Projekts.
{
    public class Zahlenraetsel : Raetsel // Erbt von der Basisklasse Raetsel 
                                        // [BEZIEHUNG: Vererbung / "ist-ein"] Subklasse erbt von der abstrakten Klasse Raetsel.
    {
        public int LoesungsZahl { get; set; } // Die gesuchte Ganzzahl.

        public Zahlenraetsel(string frage, int loesungsZahl, int schadenBeiFalsch, string strafText) // loesungszahl wird nicht geerbt 
            : base(frage, schadenBeiFalsch, strafText)  // diese Parameter werden von der Klasse Raetsel geerbt 
                                                        // [BEZIEHUNG: Konstruktorweiterleitung] Reicht Parameter an den Raetsel-Konstruktor weiter
        {
            LoesungsZahl = loesungsZahl;   // Speichert die gesuchte Lösungszahl.
        }

        // Überschreibt die Methode (Polymorphie) mit "override" durch die abstrakte Klasse Raetsel
        public override bool PruefeAntwort(string eingabe) // [BEZIEHUNG: Polymorphie] Konkrete Überladung für numerische Werte.
        {
            // Konvertiert die Eingabe in eine Zahl und prüft sie 
            if (int.TryParse(eingabe.Trim(), out int eingabeZahl)) // wenn ok -> Konvertiert Eingabe-String sicher in Integer.
            {
                return eingabeZahl == LoesungsZahl; // Vergleicht eingegebene Zahl mit der Lösungszahl.
            }                                       // Schließt den Konvertierungs-Erfolgs-Block. !!!!!
            return false; // Liefert false zurück, falls die Eingabe keine gültige Zahl war.
        }                  // Schließt die Methode PruefeAntwort.
    }
}






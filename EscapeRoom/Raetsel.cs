// Datei: Raetsel.cs
using System;

namespace EscapeRoom
{
    // Die Basisklasse ist 'abstract', da es "das eine" Rätsel nicht gibt, 
    // sondern immer nur konkrete Unterarten (Wort, Zahl, Code).
    public abstract class Raetsel
    {
        public string Frage { get; set; }
        public bool IstGeloest { get; set; }
        public string BenoetigterGegenstand { get; set; }

        // Eigenschaften für Bestrafungen
        public int SchadenBeiFalsch { get; set; }
        public string StrafText { get; set; }

        public Raetsel(string frage, int schadenBeiFalsch, string strafText)
        {
            Frage = frage;
            SchadenBeiFalsch = schadenBeiFalsch;
            StrafText = strafText;
            IstGeloest = false;
        }

        // Abstrakte Methode: Jede vererbte Klasse MUSS ihre eigene 
        // Logik zur Überprüfung der Antwort bereitstellen.
        public abstract bool PruefeAntwort(string eingabe);
    }
}

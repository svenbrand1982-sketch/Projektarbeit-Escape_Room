using System;

namespace EscapeRoom
{
    public abstract class Raetsel
    {
        public string Frage { get; set; }
        public bool IstGeloest { get; set; }
        public int SchadenBeiFalsch { get; set; }
        public string StrafText { get; set; }

        public Raetsel(string frage, int schadenBeiFalsch, string strafText)
        {
            Frage = frage;
            SchadenBeiFalsch = schadenBeiFalsch;
            StrafText = strafText;
            IstGeloest = false;
        }

        // Abstrakte Methode: Muss von Unterklassen überschrieben werden (Polymorphie)
        public abstract bool PruefeAntwort(string eingabe);
    }
}
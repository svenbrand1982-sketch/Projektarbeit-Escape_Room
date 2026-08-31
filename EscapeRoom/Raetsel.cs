using System;
using System.Collections.Generic;
using System.Text;

namespace EscapeRoom
{
    // ==========================================
    // START: KLASSE Raetsel (Raetsel.cs)
    // ==========================================
    public abstract class Raetsel
    {
        public string Beschreibung { get; protected set; }
        public bool IstGeloest { get; protected set; }

        public Raetsel(string beschreibung)
        {
            Beschreibung = beschreibung;
            IstGeloest = false;
        }

        public abstract bool PruefeAntwort(string eingabe);
        public abstract void ZeigeRaetsel();
    }
}

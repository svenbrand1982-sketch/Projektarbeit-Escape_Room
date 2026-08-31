using System;
using System.Collections.Generic;
using System.Text;

namespace EscapeRoom
{
    public class Wortraetsel : Raetsel
    {
        public string LoesungsWort { get; private set; }

        public Wortraetsel(string beschreibung, string loesungsWort) : base(beschreibung)
        {
            LoesungsWort = loesungsWort;
        }

        public override void ZeigeRaetsel()
        {
            Console.WriteLine(Beschreibung);
        }

        public override bool PruefeAntwort(string eingabe)
        {
            if (!string.IsNullOrWhiteSpace(eingabe) && eingabe.Trim().Equals(LoesungsWort, StringComparison.OrdinalIgnoreCase))
            {
                IstGeloest = true;
                return true;
            }
            return false;
        }
    }
}

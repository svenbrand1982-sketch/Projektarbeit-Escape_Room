using System;
using System.Collections.Generic;
using System.Text;

namespace EscapeRoom
{
    public class Zahlenraetsel : Raetsel
    {
        public int LoesungsZahl { get; private set; }

        public Zahlenraetsel(string beschreibung, int loesungsZahl) : base(beschreibung)
        {
            LoesungsZahl = loesungsZahl;
        }

        public override void ZeigeRaetsel()
        {
            Console.WriteLine(Beschreibung);
        }

        public override bool PruefeAntwort(string eingabe)
        {
            if (int.TryParse(eingabe?.Trim(), out int zahl) && zahl == LoesungsZahl)
            {
                IstGeloest = true;
                return true;
            }
            return false;
        }
    }
    
    }


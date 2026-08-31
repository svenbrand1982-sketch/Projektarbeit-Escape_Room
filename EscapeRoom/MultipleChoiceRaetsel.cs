using System;
using System.Collections.Generic;
using System.Text;

namespace EscapeRoom
{
    
    
        public class MultipleChoiceRaetsel : Raetsel
        {
            public List<string> Optionen { get; private set; }
            public int KorrekterIndex { get; private set; }

            public MultipleChoiceRaetsel(string beschreibung, List<string> optionen, int korrekterIndex)
                : base(beschreibung)
            {
                Optionen = optionen;
                KorrekterIndex = korrekterIndex;
            }

            public override void ZeigeRaetsel()
            {
                Console.WriteLine(Beschreibung + "\n");
                for (int i = 0; i < Optionen.Count; i++)
                {
                    char buchstabe = (char)('A' + i);
                    Console.WriteLine($"  [{i + 1}] / [{buchstabe}] {Optionen[i]}");
                }
            }

            public override bool PruefeAntwort(string eingabe)
            {
                if (string.IsNullOrWhiteSpace(eingabe)) return false;
                eingabe = eingabe.Trim();

                if (int.TryParse(eingabe, out int nummer))
                {
                    if (nummer - 1 == KorrekterIndex)
                    {
                        IstGeloest = true;
                        return true;
                    }
                }
                else if (eingabe.Length == 1)
                {
                    int buchstabenIndex = char.ToUpper(eingabe[0]) - 'A';
                    if (buchstabenIndex == KorrekterIndex)
                    {
                        IstGeloest = true;
                        return true;
                    }
                }
                return false;
            }
        }
    }


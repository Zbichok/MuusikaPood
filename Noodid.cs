using System;
using System.Collections.Generic;
using System.Text;

namespace MuusikaPood
{
    namespace MusicShop
    {
        class Noodid : Toode
        {
            public string Helilooja { get; set; }
            public string Raskusaste { get; set; }

            public Noodid(string nimi, double hind, int laoKogus,
                string helilooja, string raskusaste)
                : base(nimi, hind, laoKogus)
            {
                Helilooja = helilooja;
                Raskusaste = raskusaste;
            }

            public override string Kirjelda()
            {
                return $"Noodid: {Nimi}, Helilooja: {Helilooja}, Tase: {Raskusaste}";
            }
        }
    }
}

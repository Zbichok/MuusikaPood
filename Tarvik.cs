using System;
using System.Collections.Generic;
using System.Text;

namespace MuusikaPood
{
    class Tarvik : Toode
    {
        public string SobibInstrumendile { get; set; }

        public Tarvik(string nimi, double hind, int laoKogus,
            string sobibInstrumendile)
            : base(nimi, hind, laoKogus)
        {
            SobibInstrumendile = sobibInstrumendile;
        }

        public override string Kirjelda()
        {
            return $"Tarvik: {Nimi}, Sobib: {SobibInstrumendile}";
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace MuusikaPood
{
    class KomplektPakkumine : Toode
    {
        public double Allahindlus { get; set; }

        public KomplektPakkumine(string nimi, double hind,
            int laoKogus, double allahindlus)
            : base(nimi, hind, laoKogus)
        {
            Allahindlus = allahindlus;
        }

        public override string Kirjelda()
        {
            return $"Komplekt: {Nimi}, Allahindlus: {Allahindlus}%";
        }

        public override double SaaHind()
        {
            return Hind - (Hind * Allahindlus / 100);
        }
    }
}
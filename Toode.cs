using System;
using System.Collections.Generic;
using System.Text;

namespace MuusikaPood
{
    abstract class Toode : IMüüdav
    {
        public string Nimi { get; set; }
        public double Hind { get; set; }
        public int LaoKogus { get; set; }

        public Toode(string nimi, double hind, int laoKogus)
        {
            Nimi = nimi;
            Hind = hind;
            LaoKogus = laoKogus;
        }

        public virtual double SaaHind()
        {
            return Hind;
        }

        public virtual bool OnLaos(int kogus)
        {
            return LaoKogus >= kogus;
        }

        public virtual void Müü(int kogus)
        {
            if (kogus <= 0)
            {
                Console.WriteLine("Kogus peab olema positiivne arv!");
                return;
            }

            if (!OnLaos(kogus))
            {
                Console.WriteLine("Laos pole piisavalt kaupa!");
                return;
            }

            LaoKogus -= kogus;
            Console.WriteLine($"{kogus} tk müüdud: {Nimi}");
        }

        public abstract string Kirjelda();
    }
}
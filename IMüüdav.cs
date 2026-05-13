using System;
using System.Collections.Generic;
using System.Text;

namespace MuusikaPood
{
    interface IMüüdav
    {
        double SaaHind();
        string Kirjelda();
        bool OnLaos(int kogus);
        void Müü(int kogus);
    }
}

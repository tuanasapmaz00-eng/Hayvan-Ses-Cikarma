using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HayvanSesCikarma
{
    public abstract class Hayvan
    {

        public string Ad;
        public Hayvan(string ad)
        {
            Ad = ad;
        }
        public abstract  string SesCikar();
    }
}

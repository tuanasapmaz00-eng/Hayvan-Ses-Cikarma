using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HayvanSesCikarma
{
    public class Inek : Hayvan
    {
        public Inek(string ad) : base(ad) { }
        public override string SesCikar()
        {
            return "Moo";
        }
    }
}

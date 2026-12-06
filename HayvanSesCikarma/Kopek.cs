using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HayvanSesCikarma
{
    public  class  Kopek : Hayvan
    {
        public Kopek(string ad) : base(ad)
        {
        }
        public override string SesCikar()
        {
            
            return "Hav hav";
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HayvanSesCikarma
{
    public  class Kedi : Hayvan
    {
        public Kedi(string ad) : base(ad) { }
        public override string SesCikar()
        {
            return "Miyav"; 
        }
    }
}

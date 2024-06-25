using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11._RGB
{
    public class Invert
    {
        public Invert(int r, int g,int b) 
        {
            int rPer = 30;
            int gPer = 59;
            int bPer = 11;
            int result = (r * rPer) + (g * gPer) + (b * bPer);

        }

    }
}

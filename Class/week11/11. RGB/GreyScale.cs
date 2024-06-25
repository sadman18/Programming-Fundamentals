using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace _11._RGB
{
    public class GreyScale
    {
        //properties
        public byte Red { get; set; }
        public byte Green { get; set; }
        public byte Blue { get; set; }

        //constructor

        public GreyScale()
        {
            
        }
        public GreyScale(byte r, byte g, byte b)
        {
            Red = r;
            Green = g;
            Blue = b;




        }



        //static void override ToString()
        //{

        //}

    }
}

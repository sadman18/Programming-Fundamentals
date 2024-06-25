using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _11._RGB
{
    internal class RGB
    {
        //properties
        public byte R { get; set; }
        public byte G { get; set; }
        public byte B { get; set; }
        public Random r;


        //constructor
        public RGB()
        {
            r= new Random();
            R= (byte)r.Next(0,256);
            G= (byte)r.Next(0,256);
            B= (byte)r.Next(0,256);
        }

        public GreyScale()
        {

        }
        public RGB GreyScale()
        {
            double greyR = 0.3 * R;
            double greyG = 0.59 * G;
            double greyB = 0.11 * B;
            return new RGB = 




        }
        public override string ToString()
        {
            return $"RGB() {R} " ;
        }
    }
}

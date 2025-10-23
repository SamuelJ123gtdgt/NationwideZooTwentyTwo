using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zoom_Class_Library
{
    public class Penguin: Animal //The colon means inheritance. Don't need to rewrite all the code in Animal class.
    {
        public double QuiffLength { get; set; } //New property specific to Penguin class.

        public string Waddle(string direction, int wobbleQuotient)
        {
            return $"{Name} is waddling {direction} with a wobble quotient of {wobbleQuotient}.";
        }

     
    }
}

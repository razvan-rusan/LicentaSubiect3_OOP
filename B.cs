using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace LicentaSubiect3_OOP
{
    public class B : IOps
    {
        private int gcd(int a, int b) => (b != 0) ? gcd(b, a % b) : a;

        public string f1(int a, int b)
        {
            return gcd(a,b).ToString();
        }

        public string f2(int a, int b)
        {
            int g = gcd(a, b);
            return ((g == 0) ? 0 : (a * b) / g).ToString(); 
        }
    }
}

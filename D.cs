using System;
using System.Collections.Generic;
using System.Text;

namespace LicentaSubiect3_OOP
{
    public class D : A
    {
        override public string f1(int a, int b)
        {
            int s = 0;
            while (a>0)
            {
                s += a % 10;
                a /= 10;
            }
            while (b>0)
            {
                s += b % 10;
                b /= 10;
            }
            return s.ToString();
        }

        public override string f2(int a, int b)
        {
            int div_a=0, div_b=0;
            for (int i = 2; i < a; i++) if (a % i == 0) div_a++;
            for (int i = 2; i < b; i++) if (b % i == 0) div_b++;
            return ((div_a > div_b) ? a : b).ToString();
        }
    }
}

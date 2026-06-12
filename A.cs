using System;
using System.Collections.Generic;
using System.Text;

namespace LicentaSubiect3_OOP
{
    public class A : IOps
    {
        virtual public string f1(int a, int b)
        {
            return (a + b).ToString();
        }

        virtual public string f2(int a, int b)
        {
            return a.ToString() + b.ToString();
        }
    }
}

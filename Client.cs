using System;
using System.Collections.Generic;
using System.Text;

namespace LicentaSubiect3_OOP
{
    public class Client(int a, int b)
    {
        int a = a, b = b;
        public void run(ref IOps obj)
        {
            Console.WriteLine($"f1={obj.f1(a, b)} f2={obj.f2(a, b)}");
        }
    }
}

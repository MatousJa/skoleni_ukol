using System;
using System.Collections.Generic;
using System.Text;

namespace kalkulacka
{
    public class Kalkulacka
    {
            public int Secti(int a, int b)
            {
                return a + b;
            }
            public int Odecti(int a, int b)
            {
                return a - b;
            }
            public int Vynasob(int a, int b)
            {
                return a * b;
            }
            public double Vydel(int a, int b)
            {
                if (b == 0)
                {
                    throw new DivideByZeroException("Cannot divide by zero.");
                }
                return (double)a / b;
            }

        
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace l5._4
{
    internal class Triangle
    {
        public double a;
        public double b;
        public double c;

        public Triangle(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public bool IsValid()
        {
            if (a + b > c)
            {
                return true;
            }
            return false;
        }

        public string PrintSides()
        {
            return $"a: {a}, b: {b}, c: {c}";
        }
    }
}

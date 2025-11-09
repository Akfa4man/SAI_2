using System;
using System.Collections.Generic;
using System.Linq;
namespace SAI_2
{
    public static class Objective
    {
        public const double MinX = -10.0;
        public const double MaxX = 53.0;

        public static double F(double x)
            => 62 - 57 * x - 97 * x * x + 5 * x * x * x;

        public static bool InOpenRange(int x) => x >= MinX && x <= MaxX;
    }
}
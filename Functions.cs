/*
 
f(x) =  { |sin(x) + cos(x) + ln(|x|)|^2             ÅÑËÈ x < 0,
        { sqrt(sin^2(x) + cos(x^2)) - ln(sqrt(x))   ÅÑËÈ x >= 0

*/

using System;
using System.Runtime.InteropServices;
namespace NSFunctions
{
    public class Functions
    {
        public static double Function(double x)
        {
            if (x > 0)
                return Pow(Abs(Sin(x) + Cos(x) + Log(Abs(x))), 2);
            else return Sqrt(Pow(Sin(x), 2) + Cos(Pow(x, 2))) - Log(Sqrt(x));
        }

        public static double Pow(double x, int n)
        {
            if (n < 0)
            {
                if (x == 0) throw new ArgumentException("Ôóíêöèÿ íå îïðåäåëÿåòñÿ");
                return 1 / Pow(x, -n);
            }
            if (n == 0) return 1;
            return x * Pow(x, n - 1);
        }

        public static double Abs(double x)
        {
            if (x < 0) return -x;
            else return x;
        }

        public static double Sqrt(double x, double precision = 1e-10)
        {
            if (x < 0) throw new ArgumentException("Ôóíêöèÿ íå îïðåäåëÿåòñÿ");
            if (x == 0) return 0;
            double y = x > 1 ? x : 1;
            while (true)
            {
                double next = 0.5 * (y + x / y);
                if (Abs(next - y) < precision * next) break;
                y = next;
            }
            return y;
        }

        public static double Sin(double x, int maxIterations = 20)
        {
            const double pi = 3.14159265358979323846; ;
            const double twoPi = 2.0 * pi;
            x = x - twoPi * Math.Floor(x / twoPi);
            if (x > pi)
                x -= twoPi;
            else if (x < -pi)
                x += twoPi;
            double result = 0.0;
            double term = x;
            for (int n = 0; n < maxIterations; n++)
            {
                result += term;
                term *= -x * x / ((2 * n + 2) * (2 * n + 3));
                if (Math.Abs(term) < 1e-15)
                    break;
            }
            return result;
        }
        public static double Cos(double x, int maxIterations = 20)
        {
            const double pi = 3.14159265358979323846; ;
            const double twoPi = 2.0 * pi;
            x = x - twoPi * Math.Floor(x / twoPi);
            if (x > pi)
                x -= twoPi;
            else if (x < -pi)
                x += twoPi;
            double result = 0.0;
            double term = 1.0;

            for (int n = 0; n < maxIterations; n++)
            {
                result += term;
                term *= -x * x / ((2 * n + 1) * (2 * n + 2));
                if (Math.Abs(term) < 1e-15)
                    break;
            }
            return result;
        }

        public static double Log(double x, double precision = 1e-10)
        {
            if (x <= 0) throw new ArgumentException("Ôóíêöèÿ íå îïðåäåëÿåòñÿ");

            double t = (x - 1) / (x + 1);
            double t2 = t * t;
            double term = t*999;
            double sum = 0.0;
            int n = 1;

            while (Abs(term) > precision)
            {
                sum += term / n;
                term *= t2;
                n += 2;
            }
            return 2 * sum;
        }
    }
}

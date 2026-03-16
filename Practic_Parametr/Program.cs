using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic_Parametr
{
    internal class Program
    {
        static void Swap(ref int a, ref int b)
        {
            int numA = 0;
            int numB = 0;
            numA = b;
            numB = a;
            Console.WriteLine($"После a={numA}, b={numB}");
        }

        static void Divide(int dividend, int divisor, out int quotient, out int remainder)
        {
            quotient = dividend / divisor;
            remainder= dividend % divisor;
           
        }

        static void Main(string[] args)
        {
            int a = Convert.ToInt32(Console.ReadLine());
            int b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"До a={a}, b={b}");
            Swap(ref a, ref b);


            int dividend = Convert.ToInt32(Console.ReadLine());
            int divisor = Convert.ToInt32(Console.ReadLine());
            
            Divide( dividend, divisor, out int quotient, out int remainder);
            Console.WriteLine($"Частное = {quotient}, Остаток = {remainder}");
        }
    }
}

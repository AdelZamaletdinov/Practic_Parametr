using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Z_2
{
    internal class Program
    {
        static void FindMinMax(out int min, out int max, params int[] numbers)
        {
            min = numbers.Min(b => b);
            max = numbers.Max(b => b);
            if (numbers.Length == 0)
            {
                min = int.MaxValue;
                max = int.MinValue;
                Console.WriteLine("Вы ничего не ввели");
            }
        }


        static void Main(string[] args)
            {
                string num = Console.ReadLine();
                string[] strnum = num.Split(' ');
                int[] numbers = new int[strnum.Length];
                for (int i = 0; i < strnum.Length; i++)
                {
                    numbers[i] = int.Parse(strnum[i]);
                }
                FindMinMax(out int min, out int max, numbers);
            Console.WriteLine($"мин = {min}, макс = {max}");
            }
        
    }
}
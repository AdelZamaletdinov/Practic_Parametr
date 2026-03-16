using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Z_3
{
    internal class Program
    {
        static void FillRandom(int[] array, int min, int max)
        {
             Random random = new Random();
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = random.Next(min,max+1);
            }
        }

        static int CountEven(int[] array, int index = 0)
        {
            if (index == array.Length)
            {
                return 0;
            }
            int count = 0;
            if (array[index] % 2 == 0)
            {
                count=1;
            }
            int count2 = CountEven(array,index+1);
            return count + count2;
           
        }
        

        static void PrintArray(params int[] array)
        {
           for (int i = 0;i < array.Length;i++) 
                Console.Write($"{array[i]},");
           Console.WriteLine("");
        }


        static void Main(string[] args)
        {
            int[] numbers = new int[10];
            FillRandom(numbers,1, 100);
            PrintArray(numbers);

            int result = CountEven(numbers);
            Console.WriteLine($"Количество чётных элементов: {result}");
            Console.WriteLine("");

            string num = Console.ReadLine();
            string[] strnum = num.Split(',');
            int[] newnumbers = new int[strnum.Length];
            for (int i = 0; i < strnum.Length; i++)
            {
                newnumbers[i] = int.Parse(strnum[i]);
            }
            int Length1 = numbers.Length;          
            Array.Resize(ref numbers, Length1 + newnumbers.Length);
            for (int i = 0; i < newnumbers.Length; i++)
            {
                numbers[Length1 + i] = newnumbers[i]; 
            }
            
            Console.WriteLine("Обновлённый массив:");
            string numbers2 = string.Join(",", numbers);
            Console.WriteLine(numbers2);
            Console.WriteLine($"Количество чётных: {CountEven(numbers)}");
        }
    }
}

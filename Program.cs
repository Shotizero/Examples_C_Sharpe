using System;
using System.Linq.Expressions;
namespace Task2
{
    internal class Program
    {
        static void PrintArray()
        {
            Console.Write("Comma-separated output of array elements: ");

            int[] array = new int[10] {0,1,2,3,4,5,6,7,8,9};
            var result = String.Join(',', array);
            Console.Write(result);
            Console.WriteLine('.');
        }

        static void LastNameArray()
        {
            Console.Write("\nThe output of the array elements is true and false: ");

            bool[] array = new bool[8];
            array[1] = true;
            array[3] = true;
            array[6] = true;
            var result = String.Join(',', array);
            Console.Write(result);
            Console.WriteLine('.');

        }

        static void PrintArrayReverse()
        {
            Console.Write("\nThe output of the array elements in reverse order: ");

            float[] array = new float[5] {1.2f, 4.3f, 0.5f, 2.5f, 4.6f};
            Array.Reverse(array);
                var result = String.Join(", ", array);
                Console.Write(result);
                Console.WriteLine('.');
        }

        static void ArithmeticMean()
        {
            float result = 0f;
            float summ = 0f;
            int[] array = new int[5] { 1, 2, 10, 12, 9 };
            for(int i = 0; i < array.Length; i++)
            {
                summ += array[i]; 
            }
            result = summ / array.Length;
            Console.WriteLine($"\nThe arithmetic meen of the array elements: {result}.");
        }

        static void PrintNumberASCII()
        {
            int[] result = new int[5];
            Console.Write("\nASCII array code: ");
            char[] array = new char[5] { 'A', 'r', 't', 'e', 'm' };
            for (int i = 0; i < array.Length; i++)
            {
                result[i] = (int)array[i];
            }
            var arrayAfter = String.Join(',', result);
            Console.Write(arrayAfter);
            Console.WriteLine('.');
        }

         static int Main(string[] args) 
        {
            PrintArray();
            LastNameArray();
            PrintArrayReverse();
            ArithmeticMean();
            PrintNumberASCII();
            Console.ReadLine();
            return 0;
        
        }
      
    }
}

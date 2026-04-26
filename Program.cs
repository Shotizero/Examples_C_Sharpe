using System.Linq;

namespace Task3
{
    internal class Program
    {
        public static void SelectDivided()
        {
            int[] array = { -100, 58, 49, 90, 25, -30, -75, -65, 10, 100};
            var divided = array.Where(n => n % 5 == 0 && n > 0);

            var numString = String.Join(',', divided);
            Console.WriteLine($"\nSampling of the maximum and mimimum value, divisible by 5, and more than 0: { numString}.");
        }

        public static void MinMaxSummArray()
        {
            float[] array = { 0.5f, 3.4f, 6.4f, 11.3f, 2.5f, 9.5f, 1.2f, 17.5f, 0.001f, 1.5f };
            float sum = array.Sum();
            float max = array.Max();
            float min = array.Min();

            Console.WriteLine($"\nMaximum value: {max} \nMinimum value: {min} \nThe sum of the elements: {sum}.");
        }

        public static void SortReverse()
        {
            int[] array = { 3, 7, 8, 2, 4, 6, 0, 9, 1, 5 };
            var reverse = array.OrderByDescending(a => a);
            var result = String.Join(',', reverse);
            Console.WriteLine($"\nReverse order: {result}.");
        }

        public static void Main(string[] args)
        {
            SelectDivided();
            MinMaxSummArray();
            SortReverse();
            Console.ReadKey();
        }
    }
}

using System;
using System.Drawing;
using System.Runtime.InteropServices;
namespace Task1
{
    internal class Program
    {
         static int Main(string[] args) 
        {
            Type[] types =
            {
                typeof(Int32),
                typeof(Int16),
                typeof(Boolean),
                typeof(Byte),
                typeof(SByte),
                typeof(UInt16),
                typeof(UInt32),
                typeof(Int64),
                typeof(UInt64),
                typeof(Single),
                typeof(Double),
                typeof(Decimal),
                typeof(Object),
                typeof(String),
                typeof(Char)
            };

            foreach (Type type in types)
            {
                Print (type);
            }
            Console.ReadLine();

            return 0;
        
        }
        
        static void Print(Type type)
        {
            try
            {
                int size = Marshal.SizeOf(type);
                Console.WriteLine($"Name type: {type.Name}; Size: {size} byte");
            }
            catch(Exception)
            {
                Console.WriteLine($"Name type: {type.Name}; Size: unknown");
            }
        }
    }
}

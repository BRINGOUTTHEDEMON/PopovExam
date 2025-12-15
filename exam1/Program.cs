using System;
using System.Linq;

class Program
{
    static void Main()
    {
        int[] numbers = { 1, 2, 3, 4, 5 };
        bool contains3 = numbers.Contains(3);
        Console.WriteLine(contains3); 
    }
}
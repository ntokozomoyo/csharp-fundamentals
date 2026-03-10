using System;
using System.Linq;

class Program
{
    static void Main()
    {
        int number = int.Parse(Console.ReadLine());
        
        int i = 1;
        while (i <= 10)
        {
            Console.WriteLine(number + " x " + i + " = " + (number * i));
            i++;
        }
    }
}
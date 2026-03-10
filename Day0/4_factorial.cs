using System;
using System.Linq;

class Program
{
    static void Main()
    {
        int number = int.Parse(Console.ReadLine());
        int factorial = 1;
    
        int i = 1;
        while (i <= number)
        {
            factorial *= i;
            i++;
        }
        Console.Write(number + "! = " + factorial);
    }
}
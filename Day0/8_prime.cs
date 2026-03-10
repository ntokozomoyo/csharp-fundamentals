using System;
using System.Linq;

class Program
{
    static void Main()
    {
        int number = int.Parse(Console.ReadLine());

        if (number < 2)
        {
            Console.Write("Not Prime");
            return;
        }

        int i = 2;
        while (i < number)
        {
            if (number % i == 0)
            {
                Console.Write("Not Prime");
                return;
            }
            i++;
        }
        
        Console.Write("Prime");
    }
}

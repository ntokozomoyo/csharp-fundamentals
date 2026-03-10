using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<int> list = new List<int> {0, 1};
        int number = int.Parse(Console.ReadLine());
        int next;

        int i = 2;
        while (i <= number)
        {
            next = list[list.Count - 1] + list[list.Count - 2];
            list.Add(next);
            i++;
        }
        
        int index = 0;
        while (index < list.Count - 1)
        {
            int num = list[index];
            Console.Write(num + " ");
            index++;
        }
    }
}

using System;
using System.Linq;

class Program
{
    static void Main()
    {
        string result = "Ascending";
        int[] array = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);

        int prev = array[0];
        int i = 1;
        while (i < array.Length)
        {
            int num = array[i];
            if (prev > num)
            {
                result = "Not Ascending";
                break;
            }
            prev = num;
            i++;
        }

        Console.Write(result);
    }
}
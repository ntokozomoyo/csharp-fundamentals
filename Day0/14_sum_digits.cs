using System;

class Program
{
    static void Main()
    {
        int number = int.Parse(Console.ReadLine());

        string str = "" + number;
        int sum = 0;

        int index = 0;
        while (index < str.Length)
        {
            char digit = str[index];
            sum = sum + (digit - '0');
            index++;
        }

        Console.Write(sum);
    }
}
using System;

class Program
{
    static void Main()
    {
        string str = Console.ReadLine().Trim();
        int countWords = 1;
        
        int index = 0;
        while (index < str.Length)
        {
            char c = str[index];
            if (c == ' ')
                countWords += 1;
            index++;
        }

        Console.Write(countWords);
    }
}

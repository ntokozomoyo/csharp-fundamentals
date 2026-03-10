using System;

class Program
{
    static void Main()
    {
        string s = Console.ReadLine();
        int countVowels = 0;
        int index = 0;
        while (index < s.Length)
        {
            char c = s[index];
            if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
                countVowels += 1;
            index++;
        }
        Console.Write(countVowels);
    }
}
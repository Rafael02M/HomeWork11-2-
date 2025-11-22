using System;
using System.Text;

namespace Project
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number n:");
            int n = int.Parse(Console.ReadLine());

            string pattern = "Dao";
            StringBuilder str = new StringBuilder(pattern.Length * n);

            for (int i = 0; i < n; ++i)
            {
                str.Append(pattern);
            }

            Console.WriteLine(str);
        }
    }
}

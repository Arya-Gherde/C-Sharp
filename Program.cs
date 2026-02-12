using System;

namespace array_practice
{
    class Program
    {
        static void Main(string[] args)
        {
           string[] movies = new string[4];

           Console.WriteLine("Enter four movies:");

           for (int i = 0; i < movies.Length; i++)
           {
             movies[i] = Console.ReadLine();
           }

       
           Console.WriteLine("Here are the movies alphabetically: ");

           Array.Sort(movies);

           for (int i =0; i < movies.Length ; i++)
           {
            Console.WriteLine(movies[i]);
           }

        }
    }
}

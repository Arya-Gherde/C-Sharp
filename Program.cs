using System;

namespace My_Application
{
    class Program
{
    static void Main(String[] args)
    {
        int num1;
        int num2;

        Console.WriteLine("Enter a number: ");
        num1 = Convert.ToInt32(Console.ReadLine());

       Console.WriteLine("Enter a second number: ");
       num2 = Convert.ToInt32(Console.ReadLine());

       int result = num1 * num2;
       Console.WriteLine("The result is:" + result);


    }
}
}

using System;

namespace Day1_CSharp
{
    class UserInput
    {
        public static void Run()
        {
            Console.WriteLine("Program 3");

            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Hello " + name);
        }
    }
}
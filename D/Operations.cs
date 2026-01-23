using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.D
{
    internal class Operations : IOperations
    {
        public void addition(int a, int b)
        {
            Console.WriteLine($"Addition: {a + b}");
        }
        public void division(int a, int b)
        {
            if (b != 0)
            {
                Console.WriteLine($"Division: {a / b}");
            }
            else
            {
                Console.WriteLine("Division by zero is not allowed.");
            }
        }
        public void multiplication(int a, int b)
        {
            Console.WriteLine($"Multiplication: {a * b}");
        }
        public void subtraction(int a, int b)
        {
            Console.WriteLine($"Subtraction: {a - b}");
        }
    }
}

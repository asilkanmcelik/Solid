using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.I
{
    public class Circle : IArea
    {
        public void HasArea()
        {
            Console.WriteLine("Circle has area.");
        }
    }
}

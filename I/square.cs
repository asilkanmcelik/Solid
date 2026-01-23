using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.I
{
    public class square : IArea, IEdge
    {
        public void HasArea()
        {
            Console.WriteLine("Square has area.");
        }
        public void HasEdge()
        {
            Console.WriteLine("Square has edges.");
        }
    }
}

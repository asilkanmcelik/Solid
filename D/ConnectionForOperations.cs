using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.D
{
    public class ConnectionForOperations
    {
        private readonly IOperations _operations;
        public ConnectionForOperations(IOperations operations)
        {
            _operations = operations;
        }
        public void PerformOperations(int a, int b)
        {
            _operations.addition(a, b);
            _operations.subtraction(a, b);
            _operations.multiplication(a, b);
            _operations.division(a, b);
        }
    }
}

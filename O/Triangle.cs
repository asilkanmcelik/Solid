using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.O
{
    public class Triangle : IShape
    {
        private double _base;
        private double _height;
        public Triangle(double triangleBase, double height)
        {
            _base = triangleBase;
            _height = height;
        }
        public double Area()
        {
            return 0.5 * _base * _height;
        }
    }
}

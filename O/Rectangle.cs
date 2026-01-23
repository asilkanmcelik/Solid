using System;
using System.Collections.Generic;
using System.Text;

namespace SOLID.O
{
    public class Rectangle : IShape
    {
        private double _width;
        private double _height;
        public Rectangle(double width, double height)
        {
            _width = width;
            _height = height;
        }
        public double Area()
        {
            return _width * _height;
        }
    }
}

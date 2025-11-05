using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeHierarchy
{
    public class Circle : Shape
    {
        private double Radius { get; set; }
        private const double PI = Math.PI;
        public Circle(double radius)
        {
            Radius = radius;
        }
        public override double CalculateArea()
        {
            return PI * Radius * Radius;
        }
    }
}

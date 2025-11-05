using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShapeHierarchy
{
    public abstract class Shape
    {
        public abstract double CalculateArea();

        public void DisplayArea()
        {
            double area = CalculateArea();
            Console.WriteLine($" {GetType().Name}: Area = {area:F2} units");
        }
        
    }
}

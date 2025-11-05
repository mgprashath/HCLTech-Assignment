using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee
{
    public class Employee
    {
        private int Id;
        private string? Name;
        private decimal MonthlySalary;

        public Employee(int id, string name, decimal monthlySalary)
        {
            Id=id; 
            Name=name; 
            MonthlySalary=monthlySalary;
        }

        public decimal GetAnnualSalary()
        {
            return MonthlySalary * 12;
        }

        public override string ToString()
        {
            return $"\nEmployee Id: {Id} \nName: {Name} \nMonthly Salary: {MonthlySalary:C} Annual Income: {GetAnnualSalary():C}";
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem
{
    public class Patient : Person
    {
        public int Age { get; set; }
        public Patient(int id, string name, int age) : base(id, name)
        {
            Age = age;
        }

        public override string GetDetails()
        {
            return $"[Patient] {base.GetDetails()}, Age: {Age}";
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem
{
    public class Doctor : Person
    {
        public string Specialty { get; set; }
        public Doctor(int id, string name, string specialty) : base(id, name)
        {
            Specialty = specialty;
        }

        public override string GetDetails()
        {
            return $"[Doctor] {base.GetDetails()}, Specialty: {Specialty}";
        }
    }
}

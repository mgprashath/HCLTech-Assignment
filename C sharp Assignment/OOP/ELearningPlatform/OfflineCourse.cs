using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningPlatform
{
    public class OfflineCourse : Course
    {
        public decimal FullCourseFee { get; }
        public decimal MaterialFee { get; }
        public decimal FacilityFee { get; set; }
        public OfflineCourse(string courseId, string title, decimal fullCourseFee, decimal materialFee, decimal facultyFee) : base(courseId, title)
        {
            FullCourseFee = fullCourseFee;
            MaterialFee = materialFee;
            FacilityFee = facultyFee;
        }
        public override void CalculateFee()
        {
            decimal totalFee = FullCourseFee + MaterialFee + FacilityFee;

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[Offline] Fee: {totalFee}");
            Console.ResetColor();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningPlatform
{
    public class OnlineCourse : Course
    {
        public decimal HourlyRate { get; }
        public decimal PlatformFee { get; }
        public int Hours { get; }
        public OnlineCourse(string courseId, string title, int hours, decimal platformFee, decimal hourlyRate) : base(courseId, title)
        {
            PlatformFee = platformFee;
            HourlyRate = hourlyRate;
            Hours = hours;
        }

        public override void CalculateFee()
        {
            decimal totalFee = PlatformFee + HourlyRate * Hours;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[Online] Fee: {totalFee}");
            Console.ResetColor();
        }
    }
}

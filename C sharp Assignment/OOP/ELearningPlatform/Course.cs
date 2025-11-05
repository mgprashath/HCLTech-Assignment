using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELearningPlatform
{
    public abstract class Course
    {
        public string CourseId { get; set; }
        public string Title { get; set; }      

        protected Course(string courseId, string title)
        {
            CourseId = courseId;
            Title = title;
        }

        public abstract void CalculateFee();
    }
}

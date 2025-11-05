namespace ELearningPlatform
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Course off1 = new OfflineCourse("OF001", "MSc In Computer Science", 10000.00m, 200.00m, 500.00m);
            Course off2 = new OfflineCourse("OF002", "Msc in Bio Tech", 12000.00m, 200.00m, 500.00m);
            Course off3 = new OfflineCourse("OF003", "BSc in Physics", 20000.00m, 200.00m, 500.00m);
            Course off4 = new OfflineCourse("OF004", "Bsc in Applied Science", 15000.00m, 200.00m, 500.00m);

            Course on1 = new OnlineCourse("ON001", "Python", 14, 200.00m, 10.00m);
            Course on2 = new OnlineCourse("ON002", "Java", 31, 200.00m, 10.00m);

            List<Course> courses = [off1, off2, off3, off4, on1, on2];

            foreach (Course course in courses)
            {
                course.CalculateFee();
            }
        }
    }
}
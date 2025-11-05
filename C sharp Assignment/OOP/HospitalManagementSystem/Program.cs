namespace HospitalManagementSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Doctor doctor1 = new Doctor(1,"Ranmini","Cardiology");
            Doctor doctor2 = new Doctor(2, "Madushika", "Dermatology");

            Patient patient1 = new Patient(1, "Prashath", 41);
            Patient patient2 = new Patient(2, "Karthik", 30);
            Patient patient3 = new Patient(3, "Gayan", 42);

            AppointmentManager appointmentManager = new AppointmentManager();
            var today = DateTime.Today.AddHours(9); // Start checking from morning 9AM

            MakeAppointment(appointmentManager, doctor1, patient1, today, TimeSpan.FromMinutes(30));
            MakeAppointment(appointmentManager, doctor1, patient2, today.AddMinutes(30), TimeSpan.FromMinutes(30));
            MakeAppointment(appointmentManager, doctor1, patient3, today.AddMinutes(20), TimeSpan.FromMinutes(30));
            MakeAppointment(appointmentManager, doctor2, patient3, today.AddMinutes(15), TimeSpan.FromMinutes(30));

            foreach (var item in appointmentManager.GetAll())
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("");
                Console.WriteLine(item);
                Console.ResetColor();
            }
        }   
        
        public static void MakeAppointment(AppointmentManager appointmentManager, Doctor doctor, 
            Patient patient, DateTime start, TimeSpan duration)
        {
            bool isOk = appointmentManager.Schedule(doctor,patient,start,duration, out Appointment appointment);

            if (isOk && appointment != null)
            {
                Console.WriteLine($"Scheduled: {appointment}");
            }
            else
            {
                Console.WriteLine($"Conflict, Could't schedule for {patient.Name} with Dr.{doctor.Name} at {start:HH:mm}");
            }
        }
    }
}
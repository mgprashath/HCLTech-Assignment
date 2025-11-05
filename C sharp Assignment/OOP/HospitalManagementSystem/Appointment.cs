using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem
{
    public class Appointment
    {
        public string AppointmentId { get; } = Guid.NewGuid().ToString();
        public Doctor Doctor { get; }
        public Patient Patient { get; }
        public DateTime Start { get; }
        public DateTime End { get; }

        public Appointment(Doctor doctor, Patient patient, DateTime start, TimeSpan duration)
        {
            Doctor = doctor;
            Patient = patient;
            Start = start;
            End = start.Add(duration);
        }

        public override string ToString()
        {
            return $"Appointment Id {AppointmentId[..8]} | Start Time: {Start} |" +
                $"Doctor: {Doctor.Name} | Patient: {Patient.Name}";
        }
    }
}

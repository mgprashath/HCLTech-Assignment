using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalManagementSystem
{
    public class AppointmentManager
    {
        private readonly List<Appointment> _appointments = new List<Appointment>();

        public bool Schedule(Doctor doctor, Patient patient,DateTime start, TimeSpan duration, out Appointment? appointment)
        {
            appointment = null;
            if (doctor == null || patient == null) return false;

            DateTime end = start.Add(duration);

            foreach (var item in _appointments)
            {
                //bool docVal = (item.Doctor.Id != doctor.Id) && (item.Doctor.Specialty == doctor.Specialty);
                if (item.Doctor.Id != doctor.Id) continue;

                bool overlaps = start < item.End && end > item.Start;
                if (overlaps) return false;
            }

            appointment = new Appointment(doctor, patient, start, duration);
            _appointments.Add(appointment);

            return true;
        }

        public IEnumerable<Appointment> GetAppointmentsForDoctor(Doctor doctor)
        {
            foreach (var item in _appointments)
            {
                if (item.Doctor.Id == doctor.Id)
                {
                    yield return item;
                }
            }
        }

        public IEnumerable<Appointment> GetAll()=> _appointments;
    }
}

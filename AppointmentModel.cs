using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace medical_appointment
{
    public class AppointmentModel
    {
        /// <summary>
        /// The unique identifier for the appointment.
        /// </summary>
        public int AppointmentId { get; set; }

        /// <summary>
        /// The ID of the patient attending the appointment.
        /// </summary>
        public int PatientId { get; set; }

        /// <summary>
        /// The ID of the provider (doctor or clinician) conducting the appointment.
        /// </summary>
        public int ProviderId { get; set; }

        /// <summary>
        /// The scheduled start date and time of the appointment.
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// The duration of the appointment in minutes.
        /// </summary>
        public int DurationMinutes { get; set; }

        /// <summary>
        /// The reason or purpose of the appointment.
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// The current status of the appointment (e.g., Scheduled, Arrived, InRoom, Completed, NoShow).
        /// </summary>
        public string Status { get; set; }
    }

}

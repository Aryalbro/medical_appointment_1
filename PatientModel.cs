using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace medical_appointment
{
    public class PatientModel: PersonModel
    // Inherits from PersonModel to reuse common attributes
    {
        /// <summary>
        /// Unique identifier for the patient.
        /// </summary>
        public int PatientID { get; set; }

        /// <summary>
        /// Takes any important medical notes about the patient.
        /// Eg., but not limited to allergies, chronic conditions, medications, etc.
        /// </summary>  
        public string MedicalNotes { get; set; }

        /// <summary>
        /// Takes note of any allergies the patient has.
        /// </summary>
        public string Allergies { get; set; }

        /// <summary>
        /// Takes the emergency contact information for the patient.
        /// </summary>
        public string EmergencyContact { get; set; }

        /// <summary>
        /// From the patient to the doctor of anything specific to be aware of before the appointment.
        /// Eg., patient is anxious, patient has mobility issues, hates needles, restraints, etc.
        /// </summary>
        public string HeadsUpNotes { get; set; }
    }
}

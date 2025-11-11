using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace medical_appointment
{
    public class PersonModel
    {
        /// <summary>
        /// Represents the person's first name.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Represents the person's last name.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Represents the person's email address.
        /// </summary>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Represents the person's cellphone number.
        /// Stored as a string because phone numbers may include non-numeric characters.
        /// </summary>
        public string CellphoneNumber { get; set; }

        /// <summary>
        /// Represents the name of the insurance provider associated with the person.
        /// </summary>
        public string InsuranceProvider { get; set; }

        /// <summary>
        /// Represents the person's insurance policy or member identification number.
        /// </summary>
        public string InsuranceNumber { get; set; }
    }
   
    /// PersonModel is used as a base class to hold shared attributes 
    /// such as name, contact information, and insurance details.
    /// This prevents duplication of code between PatientModel 
    /// and ProviderModel and follows object-oriented principles of
    /// reusability and maintainability
    
}

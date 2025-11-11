using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace medical_appointment
{
    public class ProviderModel: PersonModel
    // Inherits from PersonModel to reuse common attributes
    {
        /// <summary>
        /// Unique Identifier for the healthcare provider.
        /// </summary>
        public int ProviderID { get; set; }

        /// <summary>
        /// The mdical speciality of the healthcare provider.
        /// </summary>
        public string Specialty { get; set; }

        /// <summary>  
        /// Indicates if the provider is currently active.
        public bool IsActive { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS_EntityLayer.DtoModels
{
    public class CreatePatientDto
    {
        public Guid UserId { get; set; }
        public string PatientName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public bool IsInsured { get; set; }
        public string Email { get; set; }
    }

}

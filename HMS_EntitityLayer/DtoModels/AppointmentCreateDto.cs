using HMS_EntityLayer.Static.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS_EntityLayer.DtoModels
{
    public class AppointmentCreateDto
    {
        public Guid PatientId { get; set; }
        public DepartmentEnum DepartmentId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Reason { get; set; }
    }

}

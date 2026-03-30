using HMS_EntityLayer.Static.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS_EntityLayer.DtoModels
{
    public class AppointmentListDto
    {
        public int AppointmentId { get; set; }

        public Guid PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;

        public Guid DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;

        public DepartmentEnum DepartmentId { get; set; }

        public DateTime AppointmentDate { get; set; }

        public string Reason { get; set; } = string.Empty;

        public AppointmentStatusEnum Status { get; set; }
    }
}

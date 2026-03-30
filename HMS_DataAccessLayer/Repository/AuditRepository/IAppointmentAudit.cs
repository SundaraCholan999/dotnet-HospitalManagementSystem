using HMS_DataAccessLayer.Data;
using HMS_DataAccessLayer.Repository.AuditRepository.GenericAuditRepository;
using HMS_EntityLayer.Entities.AuditModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS_DataAccessLayer.Repository.AuditRepository
{
    public interface IAppointmentAudit : IAuditRepository<AppointmentAudit>
    {
    }
    public class AppointmentAuditRepository : AuditRepository<AppointmentAudit>, IAppointmentAudit
    {
        private readonly ApplicationDbContext _dbContext;
        public AppointmentAuditRepository(ApplicationDbContext context) : base(context)
        {
            _dbContext = context;
        }
    }
}

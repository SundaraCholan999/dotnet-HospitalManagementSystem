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
    public interface IDoctorAudit : IAuditRepository<DoctorAudit>
    {
    }
    public class DoctorAuditRepository : AuditRepository<DoctorAudit> , IDoctorAudit
    {
        private readonly ApplicationDbContext _dbContext;
        public DoctorAuditRepository(ApplicationDbContext context) : base (context)
        {
            _dbContext = context;
        }
    }
}

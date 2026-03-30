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
    public interface IPatientAudit : IAuditRepository<PatientAudit>
    {
    }
    public class PatientAuditRepository : AuditRepository<PatientAudit> ,  IPatientAudit
    {
        private readonly ApplicationDbContext _dbContext;
        public PatientAuditRepository(ApplicationDbContext context) : base (context)
        {
            _dbContext = context;
        }
    }
}

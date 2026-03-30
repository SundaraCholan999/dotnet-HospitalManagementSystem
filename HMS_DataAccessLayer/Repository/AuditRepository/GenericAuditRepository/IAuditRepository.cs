using HMS_DataAccessLayer.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS_DataAccessLayer.Repository.AuditRepository.GenericAuditRepository
{
    public interface IAuditRepository<T> where T : class
    {
        void AddAuditRecord(T auditRecordObj);
        IEnumerable<T> GetAllAuditRecords();
    }

    public class AuditRepository<T> : IAuditRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _dbContext;
        public AuditRepository(ApplicationDbContext context)
        {
            _dbContext = context;
        }
        public void AddAuditRecord(T auditRecordObj)
        {
            _dbContext.Set<T>().Add(auditRecordObj);
        }
        public IEnumerable<T> GetAllAuditRecords()
        {
            return _dbContext.Set<T>().ToList();
        }
    }
}

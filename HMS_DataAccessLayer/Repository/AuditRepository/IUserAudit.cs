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
    public interface IUserAudit : IAuditRepository<UserAudit>
    {
    }
    public class UserAuditRepository : AuditRepository<UserAudit> , IUserAudit
    {
        private readonly ApplicationDbContext _dbContext;
        public UserAuditRepository(ApplicationDbContext context) : base(context) 
        {
            _dbContext = context;
        }

    }
}

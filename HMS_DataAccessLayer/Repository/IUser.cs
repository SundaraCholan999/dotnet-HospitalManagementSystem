using HMS_DataAccessLayer.Data;
using HMS_DataAccessLayer.Repository.GenericRepository;
using HMS_EntityLayer.Entities;
using HMS_EntityLayer.Entities.AuditModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS_DataAccessLayer.Repository
{
    public interface IUser : IRepository<User>
    {
        void Update(User userObj);
    }
    public class UserRepository : Repository<User>, IUser
    {
        private readonly ApplicationDbContext _dbContext;
        public UserRepository(ApplicationDbContext context) : base(context)
        {
            _dbContext = context;
        }
        public void Update(User userObj)
        {
            _dbContext.Update(userObj);
        }

    }
}

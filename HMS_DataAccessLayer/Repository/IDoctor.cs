using HMS_DataAccessLayer.Data;
using HMS_DataAccessLayer.Repository.GenericRepository;
using HMS_EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS_DataAccessLayer.Repository
{
    public interface IDoctor : IRepository<Doctor>
    {
        void Update(Doctor doctorObj);
    }

    public class DoctorRepository : Repository<Doctor>, IDoctor
    {
        private readonly ApplicationDbContext _dbContext;
        public DoctorRepository(ApplicationDbContext context) : base(context)
        {
            _dbContext = context;
        }
        public void Update(Doctor doctorObj)
        {
            _dbContext.Update(doctorObj);
        }
    }
}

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
    public interface IPatient : IRepository<Patient>
    {
        void Update(Patient patientObj);
    }

    public class PatientRepository : Repository<Patient>, IPatient
    {
        private readonly ApplicationDbContext _dbContext;
        public PatientRepository(ApplicationDbContext context) : base(context)
        {
            _dbContext = context;
        }
        public void Update(Patient patientObj)
        {
           _dbContext.Update(patientObj);
        }
    }
}

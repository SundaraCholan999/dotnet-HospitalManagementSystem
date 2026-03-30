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
    public interface IAppointment : IRepository<Appointment>
    {
        void Update (Appointment appointmentObj);
    }
    public class AppointmentRepository : Repository<Appointment>, IAppointment  
    {
        private readonly ApplicationDbContext _dbContext;
        public AppointmentRepository(ApplicationDbContext context) : base(context)
        {
            _dbContext = context;
        }
        public void Update(Appointment appointmentObj)
        {
            _dbContext.Update(appointmentObj);
        }
    }
}

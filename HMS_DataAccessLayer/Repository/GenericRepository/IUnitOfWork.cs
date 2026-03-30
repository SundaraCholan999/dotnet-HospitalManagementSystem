using HMS_DataAccessLayer.Data;
using HMS_DataAccessLayer.Repository.AuditRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS_DataAccessLayer.Repository.GenericRepository
{
    public interface IUnitOfWork
    {
        // Models
        public IPatient Patients { get; }
        public IDoctor Doctors { get; }
        public IAppointment Appointments { get; }
        public IBilling Billings { get; }
        public IUser Users { get; }

        // Audit Models
        public IPatientAudit PatientAudits { get; }
        public IDoctorAudit DoctorAudits { get; }
        public IAppointmentAudit AppointmentAudits { get; }
        public IBillingAudit BillingAudits { get; }
        public IUserAudit UserAudits { get; }

        void saveChanges();
    }

    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;
        public IPatient Patients { get; private set; }
        public IDoctor Doctors { get; private set; }
        public IAppointment Appointments { get; private set; }
        public IBilling Billings { get; private set; }
        public IUser Users { get; private set; }

        public IPatientAudit PatientAudits { get; private set; }
        public IDoctorAudit DoctorAudits { get; private set; }
        public IAppointmentAudit AppointmentAudits { get; private set; }
        public IBillingAudit BillingAudits { get; private set; }
        public IUserAudit UserAudits { get; private set; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _dbContext = context;
            Patients = new PatientRepository(_dbContext);
            Doctors = new DoctorRepository(_dbContext);
            Appointments = new AppointmentRepository(_dbContext);
            Billings = new BillingRepository(_dbContext);
            Users = new UserRepository(_dbContext);
            PatientAudits = new PatientAuditRepository(_dbContext);
            DoctorAudits = new DoctorAuditRepository(_dbContext);
            AppointmentAudits = new AppointmentAuditRepository(_dbContext);
            BillingAudits = new BillingAuditRepository(_dbContext);
            UserAudits = new UserAuditRepository(_dbContext);
        }
        public void saveChanges()
        {
            _dbContext.SaveChanges();
        }
    }
}

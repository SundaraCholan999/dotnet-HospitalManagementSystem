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
    public interface IBilling : IRepository<Billing>
    {
        void Update(Billing billingObj);
    }

    public class BillingRepository : Repository<Billing>, IBilling
    {
        private readonly ApplicationDbContext _dbContext;
        public BillingRepository(ApplicationDbContext context) : base(context)
        {
            _dbContext = context;
        }
        public void Update(Billing billingObj)
        {
            _dbContext.Update(billingObj);
        }
    }
}

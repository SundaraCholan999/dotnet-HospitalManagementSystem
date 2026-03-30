using HMS_EntityLayer.Entities;
using HMS_EntityLayer.Entities.AuditModels;
using HMS_EntityLayer.Static.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS_DataAccessLayer.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Billing> Billings { get; set; }

        //public DbSet<UserAudit> UserAudits { get; set; }
        //public DbSet<PatientAudit> PatientAudits { get; set; }
        //public DbSet<DoctorAudit> DoctorAudits { get; set; }
        //public DbSet<AppointmentAudit> AppointmentAudits { get; set; }
        //public DbSet<BillingAudit> BillingAudits { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    var u1 = Guid.Parse("11111111-1111-1111-1111-111111111111");
        //    var u2 = Guid.Parse("22222222-2222-2222-2222-222222222222");
        //    var u3 = Guid.Parse("33333333-3333-3333-3333-333333333333");
        //    var u4 = Guid.Parse("44444444-4444-4444-4444-444444444444");
        //    var u5 = Guid.Parse("55555555-5555-5555-5555-555555555555");
        //    var u6 = Guid.Parse("66666666-6666-6666-6666-666666666666");
        //    var u7 = Guid.Parse("77777777-7777-7777-7777-777777777777");
        //    var u8 = Guid.Parse("88888888-8888-8888-8888-888888888888");
        //    var u9 = Guid.Parse("99999999-9999-9999-9999-999999999999");
        //    var u10 = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");

        //    modelBuilder.Entity<User>().HasData(
        //        new User { UserId = u1, Username = "admin", PasswordHash = "SeededEncryptedPassword1", Role = UserRolesEnum.Admin, CreatedOn = new DateTime(2024, 1, 1), IsActive = true },
        //        new User { UserId = u2, Username = "drsujith", PasswordHash = "SeededEncryptedPassword2", Role = UserRolesEnum.Doctor, CreatedOn = new DateTime(2024, 2, 1), IsActive = true },
        //        new User { UserId = u3, Username = "reception1", PasswordHash = "SeededEncryptedPassword3", Role = UserRolesEnum.Receptionist, CreatedOn = new DateTime(2024, 3, 1), IsActive = true },
        //        new User { UserId = u4, Username = "reception2", PasswordHash = "SeededEncryptedPassword4", Role = UserRolesEnum.Receptionist, CreatedOn = new DateTime(2024, 4, 1), IsActive = true },
        //        new User { UserId = u5, Username = "patient1", PasswordHash = "SeededEncryptedPassword5", Role = UserRolesEnum.Patient, CreatedOn = new DateTime(2024, 5, 1), IsActive = true },
        //        new User { UserId = u6, Username = "patient2", PasswordHash = "SeededEncryptedPassword6", Role = UserRolesEnum.Patient, CreatedOn = new DateTime(2024, 6, 1), IsActive = true },
        //        new User { UserId = u7, Username = "user7", PasswordHash = "SeededEncryptedPassword7", Role = UserRolesEnum.Patient, CreatedOn = new DateTime(2024, 7, 1), IsActive = true },
        //        new User { UserId = u8, Username = "user8", PasswordHash = "SeededEncryptedPassword8", Role = UserRolesEnum.Patient, CreatedOn = new DateTime(2024, 8, 1), IsActive = true },
        //        new User { UserId = u9, Username = "user9", PasswordHash = "SeededEncryptedPassword9", Role = UserRolesEnum.Patient, CreatedOn = new DateTime(2024, 9, 1), IsActive = true },
        //        new User { UserId = u10, Username = "user10", PasswordHash = "SeededEncryptedPassword10", Role = UserRolesEnum.Patient, CreatedOn = new DateTime(2024, 10, 1), IsActive = true }
        //    );

        //    var p1 = Guid.Parse("12121212-1212-1212-1212-121212121212");
        //    var p2 = Guid.Parse("13131313-1313-1313-1313-131313131313");
        //    var p3 = Guid.Parse("14141414-1414-1414-1414-141414141414");
        //    var p4 = Guid.Parse("15151515-1515-1515-1515-151515151515");
        //    var p5 = Guid.Parse("16161616-1616-1616-1616-161616161616");
        //    var p6 = Guid.Parse("17171717-1717-1717-1717-171717171717");
        //    var p7 = Guid.Parse("18181818-1818-1818-1818-181818181818");
        //    var p8 = Guid.Parse("19191919-1919-1919-1919-191919191919");
        //    var p9 = Guid.Parse("1a1a1a1a-1a1a-1a1a-1a1a-1a1a1a1a1a1a");
        //    var p10 = Guid.Parse("1b1b1b1b-1b1b-1b1b-1b1b-1b1b1b1b1b1b");

        //    modelBuilder.Entity<Patient>().HasData(
        //        new Patient { PatientId = p1, PatientName = "John Doe", DateOfBirth = new DateTime(1985, 4, 12), Gender = "Male", Address = "123 Main St", PhoneNumber = "555-1001", IsInsured = true, Email = "johndoe@example.com", CreatedOn = new DateTime(2024, 1, 5), IsActive = true },
        //        new Patient { PatientId = p2, PatientName = "Jane Smith", DateOfBirth = new DateTime(1990, 7, 23), Gender = "Female", Address = "456 Oak Ave", PhoneNumber = "555-1002", IsInsured = false, Email = "janesmith@example.com", CreatedOn = new DateTime(2024, 2, 6), IsActive = true },
        //        new Patient { PatientId = p3, PatientName = "Michael Brown", DateOfBirth = new DateTime(1978, 11, 3), Gender = "Male", Address = "789 Pine Rd", PhoneNumber = "555-1003", IsInsured = true, Email = "michaelb@example.com", CreatedOn = new DateTime(2024, 3, 7), IsActive = true },
        //        new Patient { PatientId = p4, PatientName = "Emily Johnson", DateOfBirth = new DateTime(2000, 2, 14), Gender = "Female", Address = "321 Elm St", PhoneNumber = "555-1004", IsInsured = false, Email = "emilyj@example.com", CreatedOn = new DateTime(2024, 4, 8), IsActive = true },
        //        new Patient { PatientId = p5, PatientName = "Robert Wilson", DateOfBirth = new DateTime(1965, 9, 30), Gender = "Male", Address = "654 Maple Ln", PhoneNumber = "555-1005", IsInsured = true, Email = "robertw@example.com", CreatedOn = new DateTime(2024, 5, 9), IsActive = true },
        //        new Patient { PatientId = p6, PatientName = "Linda Davis", DateOfBirth = new DateTime(1988, 6, 6), Gender = "Female", Address = "987 Birch Blvd", PhoneNumber = "555-1006", IsInsured = true, Email = "lindad@example.com", CreatedOn = new DateTime(2024, 6, 10), IsActive = true },
        //        new Patient { PatientId = p7, PatientName = "David Martinez", DateOfBirth = new DateTime(1995, 12, 1), Gender = "Male", Address = "246 Cedar Ct", PhoneNumber = "555-1007", IsInsured = false, Email = "davidm@example.com", CreatedOn = new DateTime(2024, 7, 11), IsActive = true },
        //        new Patient { PatientId = p8, PatientName = "Sarah Lee", DateOfBirth = new DateTime(1975, 3, 18), Gender = "Female", Address = "579 Spruce Dr", PhoneNumber = "555-1008", IsInsured = true, Email = "sarahlee@example.com", CreatedOn = new DateTime(2024, 8, 12), IsActive = true },
        //        new Patient { PatientId = p9, PatientName = "Chris Green", DateOfBirth = new DateTime(1982, 10, 5), Gender = "Male", Address = "135 Walnut St", PhoneNumber = "555-1009", IsInsured = false, Email = "chrisg@example.com", CreatedOn = new DateTime(2024, 9, 13), IsActive = true },
        //        new Patient { PatientId = p10, PatientName = "Olivia King", DateOfBirth = new DateTime(1999, 5, 22), Gender = "Female", Address = "864 Chestnut Ave", PhoneNumber = "555-1010", IsInsured = true, Email = "oliviak@example.com", CreatedOn = new DateTime(2024, 10, 14), IsActive = true }
        //    );

        //    var d1 = Guid.Parse("21212121-2121-2121-2121-212121212121");
        //    var d2 = Guid.Parse("22222222-2222-2222-2222-222222222222");
        //    var d3 = Guid.Parse("23232323-2323-2323-2323-232323232323");
        //    var d4 = Guid.Parse("24242424-2424-2424-2424-242424242424");
        //    var d5 = Guid.Parse("25252525-2525-2525-2525-252525252525");
        //    var d6 = Guid.Parse("26262626-2626-2626-2626-262626262626");
        //    var d7 = Guid.Parse("27272727-2727-2727-2727-272727272727");
        //    var d8 = Guid.Parse("28282828-2828-2828-2828-282828282828");
        //    var d9 = Guid.Parse("29292929-2929-2929-2929-292929292929");
        //    var d10 = Guid.Parse("2a2a2a2a-2a2a-2a2a-2a2a-2a2a2a2a2a2a");

        //    //modelBuilder.Entity<Doctor>().HasData(
        //    //    new Doctor { DoctorId = d1, FirstName = "Sujith", LastName = "Kumar", Specialty = DepartmentEnum.Pediatrics, PhoneNumber = "555-2001", Email = "sujith.k@example.com", CreatedOn = new DateTime(2024, 1, 10), IsActive = true },
        //    //    new Doctor { DoctorId = d2, FirstName = "Aisha", LastName = "Patel", Specialty = DepartmentEnum.Orthopedics, PhoneNumber = "555-2002", Email = "aisha.p@example.com", CreatedOn = new DateTime(2024, 2, 11), IsActive = true },
        //    //    new Doctor { DoctorId = d3, FirstName = "Raj", LastName = "Singh", Specialty = DepartmentEnum.Cardiology, PhoneNumber = "555-2003", Email = "raj.s@example.com", CreatedOn = new DateTime(2024, 3, 12), IsActive = true },
        //    //    new Doctor { DoctorId = d4, FirstName = "Maya", LastName = "Rao", Specialty = DepartmentEnum.General, PhoneNumber = "555-2004", Email = "maya.r@example.com", CreatedOn = new DateTime(2024, 4, 13), IsActive = true },
        //    //    new Doctor { DoctorId = d5, FirstName = "Omar", LastName = "Khan", Specialty = DepartmentEnum.General, PhoneNumber = "555-2005", Email = "omar.k@example.com", CreatedOn = new DateTime(2024, 5, 14), IsActive = true },
        //    //    new Doctor { DoctorId = d6, FirstName = "Lina", LastName = "Gomez", Specialty = DepartmentEnum.Pediatrics, PhoneNumber = "555-2006", Email = "lina.g@example.com", CreatedOn = new DateTime(2024, 6, 15), IsActive = true },
        //    //    new Doctor { DoctorId = d7, FirstName = "Peter", LastName = "Wong", Specialty = DepartmentEnum.Cardiology, PhoneNumber = "555-2007", Email = "peter.w@example.com", CreatedOn = new DateTime(2024, 7, 16), IsActive = true },
        //    //    new Doctor { DoctorId = d8, FirstName = "Nora", LastName = "Ali", Specialty = DepartmentEnum.General, PhoneNumber = "555-2008", Email = "nora.a@example.com", CreatedOn = new DateTime(2024, 8, 17), IsActive = true },
        //    //    new Doctor { DoctorId = d9, FirstName = "Ken", LastName = "Tan", Specialty = DepartmentEnum.Pediatrics, PhoneNumber = "555-2009", Email = "ken.t@example.com", CreatedOn = new DateTime(2024, 9, 18), IsActive = true },
        //    //    new Doctor { DoctorId = d10, FirstName = "Sara", LastName = "Lopez", Specialty = DepartmentEnum.Cardiology, PhoneNumber = "555-2010", Email = "sara.l@example.com", CreatedOn = new DateTime(2024, 10, 19), IsActive = true }
        //    //);

        //    modelBuilder.Entity<Appointment>().HasData(
        //        new Appointment { AppointmentId = 1, PatientId = p1, DoctorId = d1, AppointmentDate = new DateTime(2024, 11, 1, 9, 0, 0), Reason = "General checkup", Status = AppointmentStatusEnum.Scheduled, CreatedOn = new DateTime(2024, 10, 1) },
        //        new Appointment { AppointmentId = 2, PatientId = p2, DoctorId = d2, AppointmentDate = new DateTime(2024, 11, 2, 10, 30, 0), Reason = "Fever", Status = AppointmentStatusEnum.Completed, CreatedOn = new DateTime(2024, 10, 2) },
        //        new Appointment { AppointmentId = 3, PatientId = p3, DoctorId = d3, AppointmentDate = new DateTime(2024, 11, 3, 11, 0, 0), Reason = "Cardiac consultation", Status = AppointmentStatusEnum.Canceled, CreatedOn = new DateTime(2024, 10, 3) },
        //        new Appointment { AppointmentId = 4, PatientId = p4, DoctorId = d4, AppointmentDate = new DateTime(2024, 11, 4, 14, 0, 0), Reason = "Skin rash", Status = AppointmentStatusEnum.Completed, CreatedOn = new DateTime(2024, 10, 4) },
        //        new Appointment { AppointmentId = 5, PatientId = p5, DoctorId = d5, AppointmentDate = new DateTime(2024, 11, 5, 15, 30, 0), Reason = "Knee pain", Status = AppointmentStatusEnum.Pending, CreatedOn = new DateTime(2024, 10, 5) },
        //        new Appointment { AppointmentId = 6, PatientId = p6, DoctorId = d6, AppointmentDate = new DateTime(2024, 11, 6, 9, 30, 0), Reason = "Headache", Status = AppointmentStatusEnum.Scheduled, CreatedOn = new DateTime(2024, 10, 6) },
        //        new Appointment { AppointmentId = 7, PatientId = p7, DoctorId = d7, AppointmentDate = new DateTime(2024, 11, 7, 13, 0, 0), Reason = "Ear pain", Status = AppointmentStatusEnum.Scheduled, CreatedOn = new DateTime(2024, 10, 7) },
        //        new Appointment { AppointmentId = 8, PatientId = p8, DoctorId = d8, AppointmentDate = new DateTime(2024, 11, 8, 16, 0, 0), Reason = "Prenatal check", Status = AppointmentStatusEnum.Completed, CreatedOn = new DateTime(2024, 10, 8) },
        //        new Appointment { AppointmentId = 9, PatientId = p9, DoctorId = d9, AppointmentDate = new DateTime(2024, 11, 9, 10, 0, 0), Reason = "Urinary issue", Status = AppointmentStatusEnum.Scheduled, CreatedOn = new DateTime(2024, 10, 9) },
        //        new Appointment { AppointmentId = 10, PatientId = p10, DoctorId = d10, AppointmentDate = new DateTime(2024, 11, 10, 9, 0, 0), Reason = "Eye check", Status = AppointmentStatusEnum.Pending, CreatedOn = new DateTime(2024, 10, 10) }
        //    );

        //    var b1 = Guid.Parse("b1111111-1111-1111-1111-111111111111");
        //    var b2 = Guid.Parse("b2222222-2222-2222-2222-222222222222");
        //    var b3 = Guid.Parse("b3333333-3333-3333-3333-333333333333");
        //    var b4 = Guid.Parse("b4444444-4444-4444-4444-444444444444");
        //    var b5 = Guid.Parse("b5555555-5555-5555-5555-555555555555");
        //    var b6 = Guid.Parse("b6666666-6666-6666-6666-666666666666");
        //    var b7 = Guid.Parse("b7777777-7777-7777-7777-777777777777");
        //    var b8 = Guid.Parse("b8888888-8888-8888-8888-888888888888");
        //    var b9 = Guid.Parse("b9999999-9999-9999-9999-999999999999");
        //    var b10 = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");

        //    modelBuilder.Entity<Billing>().HasData(
        //        new Billing { BillingId = b1, PatientId = p1, Amount = 150.00m, BillingDate = new DateTime(2024, 11, 1), PaymentMethod = PaymethodEnum.Cash, PaymentStatus = PaymentStatusEnum.Completed, PhoneNumber = "555-1001", CreatedOn = new DateTime(2024, 11, 1) },
        //        new Billing { BillingId = b2, PatientId = p2, Amount = 75.50m, BillingDate = new DateTime(2024, 11, 2), PaymentMethod = PaymethodEnum.Card, PaymentStatus = PaymentStatusEnum.Pending, PhoneNumber = "555-1002", CreatedOn = new DateTime(2024, 11, 2) },
        //        new Billing { BillingId = b3, PatientId = p3, Amount = 250.00m, BillingDate = new DateTime(2024, 11, 3), PaymentMethod = PaymethodEnum.OnlinePayment, PaymentStatus = PaymentStatusEnum.Completed, PhoneNumber = "555-1003", CreatedOn = new DateTime(2024, 11, 3) },
        //        new Billing { BillingId = b4, PatientId = p4, Amount = 40.00m, BillingDate = new DateTime(2024, 11, 4), PaymentMethod = PaymethodEnum.Cash, PaymentStatus = PaymentStatusEnum.Failed, PhoneNumber = "555-1004", CreatedOn = new DateTime(2024, 11, 4) },
        //        new Billing { BillingId = b5, PatientId = p5, Amount = 120.00m, BillingDate = new DateTime(2024, 11, 5), PaymentMethod = PaymethodEnum.Card, PaymentStatus = PaymentStatusEnum.Completed, PhoneNumber = "555-1005", CreatedOn = new DateTime(2024, 11, 5) },
        //        new Billing { BillingId = b6, PatientId = p6, Amount = 60.00m, BillingDate = new DateTime(2024, 11, 6), PaymentMethod = PaymethodEnum.Cash, PaymentStatus = PaymentStatusEnum.Pending, PhoneNumber = "555-1006", CreatedOn = new DateTime(2024, 11, 6) },
        //        new Billing { BillingId = b7, PatientId = p7, Amount = 90.00m, BillingDate = new DateTime(2024, 11, 7), PaymentMethod = PaymethodEnum.OnlinePayment, PaymentStatus = PaymentStatusEnum.Completed, PhoneNumber = "555-1007", CreatedOn = new DateTime(2024, 11, 7) },
        //        new Billing { BillingId = b8, PatientId = p8, Amount = 30.00m, BillingDate = new DateTime(2024, 11, 8), PaymentMethod = PaymethodEnum.Cash, PaymentStatus = PaymentStatusEnum.Refunded, PhoneNumber = "555-1008", CreatedOn = new DateTime(2024, 11, 8) },
        //        new Billing { BillingId = b9, PatientId = p9, Amount = 200.00m, BillingDate = new DateTime(2024, 11, 9), PaymentMethod = PaymethodEnum.Card, PaymentStatus = PaymentStatusEnum.Completed, PhoneNumber = "555-1009", CreatedOn = new DateTime(2024, 11, 9) },
        //        new Billing { BillingId = b10, PatientId = p10, Amount = 15.00m, BillingDate = new DateTime(2024, 11, 10), PaymentMethod = PaymethodEnum.Cash, PaymentStatus = PaymentStatusEnum.Pending, PhoneNumber = "555-1010", CreatedOn = new DateTime(2024, 11, 10) }
        //    );

        //    modelBuilder.Entity<UserAudit>().HasData(
        //        new UserAudit { UserAuditId = 1, UserId = u1, Operation = "Create", ModifiedBy = u1, ModifiedAt = new DateTime(2024, 1, 2) },
        //        new UserAudit { UserAuditId = 2, UserId = u2, Operation = "Create", ModifiedBy = u1, ModifiedAt = new DateTime(2024, 2, 2) },
        //        new UserAudit { UserAuditId = 3, UserId = u3, Operation = "Create", ModifiedBy = u1, ModifiedAt = new DateTime(2024, 3, 2) },
        //        new UserAudit { UserAuditId = 4, UserId = u4, Operation = "Create", ModifiedBy = u1, ModifiedAt = new DateTime(2024, 4, 2) },
        //        new UserAudit { UserAuditId = 5, UserId = u5, Operation = "Create", ModifiedBy = u1, ModifiedAt = new DateTime(2024, 5, 2) }
        //    );

        //    modelBuilder.Entity<PatientAudit>().HasData(
        //        new PatientAudit { PatientAuditId = 1, PatientId = p1, Operation = "Create", ModifiedBy = u1, ModifiedAt = new DateTime(2024, 1, 6) },
        //        new PatientAudit { PatientAuditId = 2, PatientId = p2, Operation = "Create", ModifiedBy = u2, ModifiedAt = new DateTime(2024, 2, 6) },
        //        new PatientAudit { PatientAuditId = 3, PatientId = p3, Operation = "Create", ModifiedBy = u2, ModifiedAt = new DateTime(2024, 3, 6) },
        //        new PatientAudit { PatientAuditId = 4, PatientId = p4, Operation = "Create", ModifiedBy = u3, ModifiedAt = new DateTime(2024, 4, 6) },
        //        new PatientAudit { PatientAuditId = 5, PatientId = p5, Operation = "Create", ModifiedBy = u3, ModifiedAt = new DateTime(2024, 5, 6) }
        //    );

        //    modelBuilder.Entity<DoctorAudit>().HasData(
        //        new DoctorAudit { DoctorAuditId = 1, DoctorId = d1, Operation = "Create", ModifiedBy = u1, ModifiedAt = new DateTime(2024, 1, 11) },
        //        new DoctorAudit { DoctorAuditId = 2, DoctorId = d2, Operation = "Create", ModifiedBy = u1, ModifiedAt = new DateTime(2024, 2, 11) },
        //        new DoctorAudit { DoctorAuditId = 3, DoctorId = d3, Operation = "Create", ModifiedBy = u2, ModifiedAt = new DateTime(2024, 3, 11) },
        //        new DoctorAudit { DoctorAuditId = 4, DoctorId = d4, Operation = "Create", ModifiedBy = u2, ModifiedAt = new DateTime(2024, 4, 11) },
        //        new DoctorAudit { DoctorAuditId = 5, DoctorId = d5, Operation = "Create", ModifiedBy = u3, ModifiedAt = new DateTime(2024, 5, 11) }
        //    );

        //    modelBuilder.Entity<AppointmentAudit>().HasData(
        //        new AppointmentAudit { AppointmentAuditId = 1, AppointmentId = Guid.NewGuid(), Operation = "Create", ModifiedBy = u1, ModifiedAt = new DateTime(2024, 10, 1) },
        //        new AppointmentAudit { AppointmentAuditId = 2, AppointmentId = Guid.NewGuid(), Operation = "Create", ModifiedBy = u2, ModifiedAt = new DateTime(2024, 10, 2) },
        //        new AppointmentAudit { AppointmentAuditId = 3, AppointmentId = Guid.NewGuid(), Operation = "Update", ModifiedBy = u2, ModifiedAt = new DateTime(2024, 10, 3) },
        //        new AppointmentAudit { AppointmentAuditId = 4, AppointmentId = Guid.NewGuid(), Operation = "Delete", ModifiedBy = u3, ModifiedAt = new DateTime(2024, 10, 4) },
        //        new AppointmentAudit { AppointmentAuditId = 5, AppointmentId = Guid.NewGuid(), Operation = "Create", ModifiedBy = u3, ModifiedAt = new DateTime(2024, 10, 5) }
        //    );

        //    modelBuilder.Entity<BillingAudit>().HasData(
        //        new BillingAudit { BillingAuditId = 1, BillingId = b1, Operation = "Create", ModifiedBy = u1, ModifiedAt = new DateTime(2024, 11, 1) },
        //        new BillingAudit { BillingAuditId = 2, BillingId = b2, Operation = "Create", ModifiedBy = u1, ModifiedAt = new DateTime(2024, 11, 2) },
        //        new BillingAudit { BillingAuditId = 3, BillingId = b3, Operation = "Update", ModifiedBy = u2, ModifiedAt = new DateTime(2024, 11, 3) },
        //        new BillingAudit { BillingAuditId = 4, BillingId = b4, Operation = "Delete", ModifiedBy = u3, ModifiedAt = new DateTime(2024, 11, 4) },
        //        new BillingAudit { BillingAuditId = 5, BillingId = b5, Operation = "Create", ModifiedBy = u3, ModifiedAt = new DateTime(2024, 11, 5) }
        //    );
        //}
    }
}

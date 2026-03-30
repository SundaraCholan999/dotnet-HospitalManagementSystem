using HMS_EntityLayer.Static.Enums;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HMS_EntityLayer.Entities
{
    public class Billing
    {
        [Key]
        public Guid BillingId { get; set; } = Guid.NewGuid();

        [Required(ErrorMessage = "PatientId is required.")]
        [ForeignKey("Patient")]
        public Guid PatientId { get; set; }

        [Required(ErrorMessage = "Amount is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Billing Date is required.")]
        [DisplayName("Billing Date")]
        [DataType(DataType.DateTime)]
        public DateTime BillingDate { get; set; } = DateTime.UtcNow;

        [Required]
        [DisplayName("Payment Method")]
        [EnumDataType(typeof(PaymethodEnum), ErrorMessage = "Invalid payment method.")]
        public PaymethodEnum PaymentMethod { get; set; } = PaymethodEnum.Cash;

        [Required]
        [DisplayName("Payment Status")]
        [EnumDataType(typeof(PaymentStatusEnum), ErrorMessage = "Invalid payment status.")]
        public PaymentStatusEnum PaymentStatus { get; set; } = PaymentStatusEnum.Pending;

        [Required(ErrorMessage = "Phone number is required.")]
        [DisplayName("Contact Number")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [StringLength(15, MinimumLength = 8, ErrorMessage = "Phone number must be 8–15 digits.")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [DisplayName("Created On")]
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}

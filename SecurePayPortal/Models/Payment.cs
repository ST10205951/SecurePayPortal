using System.ComponentModel.DataAnnotations;

namespace SecurePayPortal.Models
{
    public class Payment
    {
        public int Id { get; set; }

        [Required]
        public string RecipientName { get; set; }

        [Required]
        public string BankName { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public DateTime DateCreated { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class RentalRequestItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UsageRequestId { get; set; }
        public UsageRequest UsageRequest { get; set; } = null!;

        [Required]
        public int EquipmentId { get; set; }
        public Equipment Equipment { get; set; } = null!;

        [Required]
        public int RequestedQuantity { get; set; }
    }
}
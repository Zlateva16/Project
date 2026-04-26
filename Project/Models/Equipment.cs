using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Project.Models
{
    public class Equipment
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(64)]
        public string Name { get; set; } = null!;

        [MaxLength(255)]
        public string? ShortDescription { get; set; }

        [Required]
        public int QuantityAvailable { get; set; }

        [MaxLength(255)]
        public string? ImageUrl { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "ново";

       
        public ICollection<RentalRequestItem> RentalRequestItems { get; set; } = new List<RentalRequestItem>();
    }
}
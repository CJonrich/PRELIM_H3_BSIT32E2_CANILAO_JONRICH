using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PRELIM_H3_BSIT32E2_CANILAO_JONRICH.Models
{
    [Table("tanker")]
    public class Tanker
    {
        [Key]
        [Column("tanker_id")]
        public int TankerId { get; set; }

        [Required]
        [Column("plate_number")]
        public string PlateNumber { get; set; }

        [Required]
        [Column("status")]
        public string Status { get; set; }

        public ICollection<Compartment> Compartments { get; set; } = new List<Compartment>();
    }
}

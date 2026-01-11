using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PRELIM_H3_BSIT32E2_CANILAO_JONRICH.Models
{
    [Table("compartment")]
    public partial class Compartment
    {
        [Key]
        [Column("compartment_id")]
        public int CompartmentId { get; set; }

        [Required]
        [Column("tanker_id")]
        public int TankerId { get; set; }

        [Required]
        [Column("compartment_code")]
        public string CompartmentCode { get; set; }

        [Required]
        [Column("capacity_liters")]
        public double CapacityLiters { get; set; }

        [Required]
        [Column("fuel_type")]
        public string FuelType { get; set; }

        [ForeignKey("TankerId")]
        [JsonIgnore]
        public virtual Tanker? Tanker { get; set; }
    }
}

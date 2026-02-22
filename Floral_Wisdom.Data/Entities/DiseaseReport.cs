using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Floral_Wisdom.Models.Entities
{
    public class DiseaseReport
    {
        [Key]
        public string? Id { get; set; }

        [Required]
        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        [MaxLength(100)]
        public string? Diagnosis { get; set; }

        [Required]
        [MaxLength(100)]
        public string? RecommendedTreatment { get; set; }

        [Required]
        [ForeignKey(nameof(Plant))]
        public string? PlantId { get; set; }

        public virtual Plant? Plant { get; set; }

		public string UserId { get; set; }

		public User User { get; set; }
	}
}

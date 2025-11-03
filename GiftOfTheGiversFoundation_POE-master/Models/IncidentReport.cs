using System;
using System.ComponentModel.DataAnnotations;

namespace DisasterAlleviation.Models
{
    public class IncidentReport
    {
        [Key]
        public int IncidentID { get; set; }

        [Required]
        [StringLength(100)]
        public string IncidentTitle { get; set; }   // matches your form

        [Required]
        public DateTime IncidentDateTime { get; set; }   // matches your form

        [Required]
        [StringLength(100)]
        public string Location { get; set; }

        [Required]
        [StringLength(50)]
        public string DisasterType { get; set; }     // matches your form

        [StringLength(500)]
        public string Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;   // timestamp for creation
    }
}

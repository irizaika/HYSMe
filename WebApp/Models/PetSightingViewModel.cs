using System.ComponentModel.DataAnnotations;

namespace WebApp.Models
{
    public class PetSightingViewModel
    {
        public int? Id { get; set; }

        [Range(1, int.MaxValue)]
        public int PetId { get; set; }

        [Range(-90, 90)]
        public double Latitude { get; set; }

        [Range(-180, 180)]
        public double Longitude { get; set; }
        public string? SeenAddress { get; set; }
        public DateTime? DateSeen { get; set; }
        public string? Comment { get; set; }
        public string? ReporterName { get; set; }
        public string? ReporterEmail { get; set; }
        public string? ImageUrl { get; set; } 
        public string? PetName { get; set; }
    }
}

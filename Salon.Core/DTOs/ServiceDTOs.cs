using System.ComponentModel.DataAnnotations;

namespace Salon.Core.DTOs
{
    public class ServiceDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public string Category { get; set; }
        public string Emoji { get; set; }
        public bool IsActive { get; set; }
        public decimal? OldPrice { get; set; }
        public int Popularity { get; set; }
    }

    public class ServiceCreateRequest
    {
        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Range(0, 100000)]
        public decimal Price { get; set; }

        [Range(1, 480)]
        public int Duration { get; set; }

        [Required]
        public string Category { get; set; }

        public string Emoji { get; set; }
    }
}
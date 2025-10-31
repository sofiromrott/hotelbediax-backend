using HotelBediaX.Api.Models;
using System.ComponentModel.DataAnnotations;

namespace HotelBediaX.API.DTOs
{
    public class DestinationUpdateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [Required]
        [StringLength(2, MinimumLength = 2)]
        public string CountryCode { get; set; } = string.Empty;

        [Required]
        public DestinationType Type { get; set; }
    }
}

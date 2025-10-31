using HotelBediaX.Api.Models;

namespace HotelBediaX.API.DTOs
{
    public class DestinationListItemDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CountryCode { get; set; } = string.Empty;
        public DestinationType Type { get; set; }
        public DateTime LastModif { get; set; }
    }
}

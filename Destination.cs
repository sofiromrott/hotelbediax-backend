
namespace HotelBediaX.Api.Models
    {
        public enum DestinationType
        {
            Beach,
            Mountain,
            City,
            Cultural,
            Adventure,
            Other
        }

        public class Destination
        {
            public int Id { get; set; }
            public string Name { get; set; } = default!;
            public string Description { get; set; } = default!;
            public string CountryCode { get; set; } = default!;
            public DestinationType Type { get; set; }
            public DateTime LastModif { get; set; }
        }
    }



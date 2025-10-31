using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBediaX.Api.Models;


namespace HotelBediaX.API.Services
{
    public interface IDestinationService
    {
        Task<(int total, IEnumerable<Destination> items)> GetAsync(int page = 1, int pageSize = 50, string? q = null, string? countryCode = null, DestinationType? type = null, string sortBy = "LastModif", string sortDir = "desc");
        Task<Destination?> GetByIdAsync(int id);
        Task<Destination> CreateAsync(Destination dto);
        Task<bool> UpdateAsync(int id, Destination dto);
        Task<bool> DeleteAsync(int id);
    }
}

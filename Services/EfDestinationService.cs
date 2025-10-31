using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using HotelBediaX.API.Data;
using HotelBediaX.Api.Models;
using Microsoft.EntityFrameworkCore;


namespace HotelBediaX.API.Services
{
    public class EfDestinationService : IDestinationService
    {
        private readonly AppDbContext _db;
        public EfDestinationService(AppDbContext db) => _db = db;

        public async Task<(int total, IEnumerable<Destination> items)> GetAsync(int page = 1, int pageSize = 50, string? q = null, string? countryCode = null, DestinationType? type = null, string sortBy = "LastModif", string sortDir = "desc")
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 1000) pageSize = 50;

            var query = _db.Destinations.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim().ToLowerInvariant();
                query = query.Where(d => d.Name.ToLower().Contains(q) || d.Description.ToLower().Contains(q));
            }

            if (!string.IsNullOrWhiteSpace(countryCode))
            {
                query = query.Where(d => d.CountryCode == countryCode);
            }

            if (type.HasValue)
            {
                query = query.Where(d => d.Type == type.Value);
            }

            query = (sortBy.ToLower(), sortDir.ToLower()) switch
            {
                ("name", "asc") => query.OrderBy(d => d.Name),
                ("name", _) => query.OrderByDescending(d => d.Name),
                ("lastmodif", "asc") => query.OrderBy(d => d.LastModif),
                _ => query.OrderByDescending(d => d.LastModif),
            };

            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return (total, items);
        }

        public Task<Destination?> GetByIdAsync(int id) => _db.Destinations.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);

        public async Task<Destination> CreateAsync(Destination dto)
        {
            dto.LastModif = DateTime.UtcNow;
            _db.Destinations.Add(dto);
            await _db.SaveChangesAsync();
            return dto;
        }

        public async Task<bool> UpdateAsync(int id, Destination dto)
        {
            var existing = await _db.Destinations.FindAsync(id);
            if (existing == null) return false;

            existing.Name = dto.Name;
            existing.Description = dto.Description;
            existing.CountryCode = dto.CountryCode;
            existing.Type = dto.Type;
            existing.LastModif = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _db.Destinations.FindAsync(id);
            if (existing == null) return false;
            _db.Destinations.Remove(existing);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}

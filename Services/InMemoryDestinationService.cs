using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Collections.Concurrent;
using HotelBediaX.Api.Models;


namespace HotelBediaX.API.Services
{
    public class InMemoryDestinationService : IDestinationService
    {
        private readonly ConcurrentDictionary<int, Destination> _store = new();
        private int _nextId = 0;

        public InMemoryDestinationService()
        {
            // Seed demo data (puedes incrementar aquí para pruebas de rendimiento)
            for (int i = 0; i < 200; i++)
            {
                var id = Interlocked.Increment(ref _nextId);
                var d = new Destination
                {
                    Id = id,
                    Name = $"Demo Destination {i + 1}",
                    Description = $"Descripción demo {i + 1}",
                    CountryCode = i % 2 == 0 ? "ES" : "FR",
                    Type = (DestinationType)(i % Enum.GetValues(typeof(DestinationType)).Length),
                    LastModif = DateTime.UtcNow.AddMinutes(-i)
                };
                _store[d.Id] = d;
            }
        }

        public Task<(int total, IEnumerable<Destination> items)> GetAsync(int page = 1, int pageSize = 50, string? q = null, string? countryCode = null, DestinationType? type = null, string sortBy = "LastModif", string sortDir = "desc")
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 1000) pageSize = 50;

            var query = _store.Values.AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                q = q.Trim().ToLowerInvariant();
                query = query.Where(d => (d.Name ?? "").ToLower().Contains(q) || (d.Description ?? "").ToLower().Contains(q));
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

            var total = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return Task.FromResult((total, (IEnumerable<Destination>)items));
        }

        public Task<Destination?> GetByIdAsync(int id)
        {
            _store.TryGetValue(id, out var d);
            return Task.FromResult(d);
        }

        public Task<Destination> CreateAsync(Destination dto)
        {
            var id = Interlocked.Increment(ref _nextId);
            dto.Id = id;
            dto.LastModif = DateTime.UtcNow;
            _store[id] = dto;
            return Task.FromResult(dto);
        }

        public Task<bool> UpdateAsync(int id, Destination dto)
        {
            if (!_store.ContainsKey(id)) return Task.FromResult(false);
            dto.Id = id;
            dto.LastModif = DateTime.UtcNow;
            _store[id] = dto;
            return Task.FromResult(true);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return Task.FromResult(_store.TryRemove(id, out _));
        }
    }
}

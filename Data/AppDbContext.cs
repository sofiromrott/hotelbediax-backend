using HotelBediaX.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace HotelBediaX.API.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Destination> Destinations { get; set; } = null!;

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Destination>(entity =>
            {
                entity.ToTable("Destinations");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(e => e.Description)
                      .HasMaxLength(2000);

                entity.Property(e => e.CountryCode)
                      .IsRequired()
                      .HasMaxLength(2);

                entity.Property(e => e.LastModif)
                      .IsRequired();

                // Índices para acelerar filtros/ordenación
                entity.HasIndex(e => e.CountryCode);
                entity.HasIndex(e => e.Type);
                entity.HasIndex(e => e.LastModif);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}

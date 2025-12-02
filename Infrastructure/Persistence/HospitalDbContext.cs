using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence
{
    public class HospitalDbContext : DbContext
    {
        public HospitalDbContext(DbContextOptions<HospitalDbContext> options)
            : base(options)
        {
        }
        public HospitalDbContext()
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<ResourceType> ResourceTypes { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Availability> Availabilities { get; set; }
        public DbSet<Resource> Resources { get; set; }
        public DbSet<Role> Roles { get; set;
        }
}}

using ManagementApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace ManagementApi.Data
{

    public class ManagementDbContext : DbContext
    {
        public ManagementDbContext(DbContextOptions<ManagementDbContext> options) : base(options)
        {
        }

        public DbSet<Device> Dispositivos { get; set; }
        public DbSet<User> Usuarios { get; set; }
        public DbSet<Autoridad> Autoridades { get; set; }
        public DbSet<Propietario> Propietarios { get; set; }
        public DbSet<Regla> Reglas { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Vehiculo> Vehiculos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>().ToTable("usuario");
        }
    }
}
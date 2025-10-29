using Microsoft.EntityFrameworkCore;
using Application.Core.Models;

namespace Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Proposta> Propostas { get; set; }
        public DbSet<Cliente> Clientes { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cliente>().HasKey(c => c.Id);
            modelBuilder.Entity<Proposta>().HasKey(p => p.Id);
            modelBuilder.Entity<Proposta>()
                .HasOne(p => p.Cliente)
                .WithMany()
                .HasForeignKey(p => p.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }
}

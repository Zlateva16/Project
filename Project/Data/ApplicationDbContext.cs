using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Project.Models;

namespace Project.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

       
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<UsageRequest> UsageRequests { get; set; }
        public DbSet<RentalRequestItem> RentalRequestItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

           
            builder.Entity<RentalRequestItem>()
                .HasKey(rri => rri.Id);

            builder.Entity<RentalRequestItem>()
                .HasOne(rri => rri.UsageRequest)
                .WithMany(ur => ur.RentalRequestItems)
                .HasForeignKey(rri => rri.UsageRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<RentalRequestItem>()
                .HasOne(rri => rri.Equipment)
                .WithMany(eq => eq.RentalRequestItems)
                .HasForeignKey(rri => rri.EquipmentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
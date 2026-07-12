using Microsoft.EntityFrameworkCore;
using ServiceRequestApi.Models;

namespace ServiceRequestApi.Data
{
    public class ServiceRequestDbContext : DbContext
    {
        public ServiceRequestDbContext(
            DbContextOptions<ServiceRequestDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers => Set<Customer>();

        public DbSet<ServiceRequest> ServiceRequests =>
            Set<ServiceRequest>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.ToTable("Customers");

                entity.HasKey(customer => customer.Id);

                entity.Property(customer => customer.Name)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(customer => customer.Email)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(customer => customer.PhoneNumber)
                    .HasMaxLength(50);

                entity.Property(customer => customer.Address)
                    .HasMaxLength(255);
            });

            modelBuilder.Entity<ServiceRequest>(entity =>
            {
                entity.ToTable("ServiceRequests");

                entity.HasKey(serviceRequest => serviceRequest.Id);

                entity.Property(serviceRequest => serviceRequest.Description)
                    .HasMaxLength(1000)
                    .IsRequired();

                entity.HasOne(serviceRequest => serviceRequest.Customer)
                    .WithMany(customer => customer.ServiceRequests)
                    .HasForeignKey(serviceRequest => serviceRequest.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}

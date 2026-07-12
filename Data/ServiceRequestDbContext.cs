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

            modelBuilder.Entity<Customer>().HasData(
            new
            {
                Id = 1,
                Name = "Dundee Retail Services",
                Email = "support@dundeeretail.example",
                PhoneNumber = "01382 555001",
                Address = "1 Example Street, Dundee"
            },
            new
            {
                Id = 2,
                Name = "Caledonia Banking Group",
                Email = "facilities@caledoniabank.example",
                PhoneNumber = "0131 555002",
                Address = "10 Example Square, Edinburgh"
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

            modelBuilder.Entity<ServiceRequest>().HasData(
            new
            {
                Id = 1,
                Description = "Investigate and repair a cash dispenser that is failing to dispense notes.",
                CustomerId = 1
            },
            new
            {
                Id = 2,
                Description = "Replace the damaged customer display and verify normal operation.",
                CustomerId = 1
            },
            new
            {
                Id = 3,
                Description = "Inspect an intermittent card reader fault and provide a diagnostic report.",
                CustomerId = 2
            });
        }
    }
}

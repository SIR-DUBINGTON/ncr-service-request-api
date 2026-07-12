namespace ServiceRequestApi.Models
{
    public class ServiceRequest
    {
        public int Id { get; set; }

        public required string Description { get; set; }

        public int CustomerId { get; set; }

        public Customer Customer { get; set; } = null!;
    }
}

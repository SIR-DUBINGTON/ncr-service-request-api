namespace ServiceRequestApi.DTOs
{
    public class CustomerResponseDto
    {
        public int Id { get; init; }

        public required string Name { get; init; }

        public required string Email { get; init; }

        public string? PhoneNumber { get; init; }

        public string? Address { get; init; }
    }
}

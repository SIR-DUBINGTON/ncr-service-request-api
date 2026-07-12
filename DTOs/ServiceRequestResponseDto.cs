namespace ServiceRequestApi.DTOs
{
    public class ServiceRequestResponseDto
    {
        public int Id { get; init; }

        public required string Description { get; init; }

        public required CustomerResponseDto Customer { get; init; }
    }
}

using ServiceRequestApi.DTOs;

namespace ServiceRequestApi.Services
{
    public interface IServiceRequestService
    {
        Task<ServiceRequestResponseDto?> GetByIdAsync(
            int id, 
            CancellationToken cancellationToken = default);

    }
}

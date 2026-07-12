using ServiceRequestEntity = ServiceRequestApi.Models.ServiceRequest;

namespace ServiceRequestApi.Repositories
{
    public interface IServiceRequestRepository
    {
        Task<ServiceRequestEntity?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);
    }
}

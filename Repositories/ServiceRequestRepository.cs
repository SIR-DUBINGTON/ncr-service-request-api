using Microsoft.EntityFrameworkCore;
using ServiceRequestApi.Data;
using ServiceRequestEntity = ServiceRequestApi.Models.ServiceRequest;


namespace ServiceRequestApi.Repositories
{
    public class ServiceRequestRepository : IServiceRequestRepository
    {
        private readonly ServiceRequestDbContext _dbContext;

        public ServiceRequestRepository(
            ServiceRequestDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ServiceRequestEntity?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _dbContext.ServiceRequests
                .AsNoTracking()
                .Include(serviceRequest => serviceRequest.Customer)
                .SingleOrDefaultAsync(
                    serviceRequest => serviceRequest.Id == id,
                    cancellationToken);
        }
    }
}
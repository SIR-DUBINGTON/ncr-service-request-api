using ServiceRequestApi.DTOs;
using ServiceRequestApi.Repositories;


namespace ServiceRequestApi.Services
{
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly IServiceRequestRepository _repository;

        public ServiceRequestService(
            IServiceRequestRepository repository)
        {
            _repository = repository;
        }

        public async Task<ServiceRequestResponseDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var serviceRequest = await _repository.GetByIdAsync(
                id,
                cancellationToken);

            if (serviceRequest is null)
            {
                return null;
            }

            return new ServiceRequestResponseDto
            {
                Id = serviceRequest.Id,
                Description = serviceRequest.Description,
                Customer = new CustomerResponseDto
                {
                    Id = serviceRequest.Customer.Id,
                    Name = serviceRequest.Customer.Name,
                    Email = serviceRequest.Customer.Email,
                    PhoneNumber = serviceRequest.Customer.PhoneNumber,
                    Address = serviceRequest.Customer.Address
                }
            };
        }
    }
}

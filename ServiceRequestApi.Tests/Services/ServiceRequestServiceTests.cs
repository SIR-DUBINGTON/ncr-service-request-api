using Moq;
using ServiceRequestApi.Models;
using ServiceRequestApi.Repositories;
using ServiceRequestApi.Services;
using ServiceRequestEntity = ServiceRequestApi.Models.ServiceRequest;

namespace ServiceRequestApi.Tests.Services;

[TestClass]
public sealed class ServiceRequestServiceTests
{
    private Mock<IServiceRequestRepository> _repositoryMock = null!;
    private ServiceRequestService _service = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _repositoryMock =
            new Mock<IServiceRequestRepository>();

        _service = new ServiceRequestService(
            _repositoryMock.Object);
    }

    [TestMethod]
    public async Task GetByIdAsync_WhenRequestExists_MapsEntityToDto()
    {
        // Arrange
        const int serviceRequestId = 1;

        var entity = new ServiceRequestEntity
        {
            Id = serviceRequestId,
            Description = "Repair cash dispenser.",
            CustomerId = 10,
            Customer = new Customer
            {
                Id = 10,
                Name = "Dundee Retail Services",
                Email = "support@example.com",
                PhoneNumber = "01382 555001",
                Address = "1 Example Street, Dundee"
            }
        };

        _repositoryMock
            .Setup(repository => repository.GetByIdAsync(
                serviceRequestId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);

        // Act
        var result = await _service.GetByIdAsync(
            serviceRequestId,
            CancellationToken.None);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(entity.Id, result.Id);
        Assert.AreEqual(
            entity.Description,
            result.Description);

        Assert.IsNotNull(result.Customer);
        Assert.AreEqual(
            entity.Customer.Id,
            result.Customer.Id);
        Assert.AreEqual(
            entity.Customer.Name,
            result.Customer.Name);
        Assert.AreEqual(
            entity.Customer.Email,
            result.Customer.Email);
        Assert.AreEqual(
            entity.Customer.PhoneNumber,
            result.Customer.PhoneNumber);
        Assert.AreEqual(
            entity.Customer.Address,
            result.Customer.Address);

        _repositoryMock.Verify(
            repository => repository.GetByIdAsync(
                serviceRequestId,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [TestMethod]
    public async Task GetByIdAsync_WhenRequestDoesNotExist_ReturnsNull()
    {
        // Arrange
        const int missingId = 999;

        _repositoryMock
            .Setup(repository => repository.GetByIdAsync(
                missingId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ServiceRequestEntity?)null);

        // Act
        var result = await _service.GetByIdAsync(
            missingId,
            CancellationToken.None);

        // Assert
        Assert.IsNull(result);

        _repositoryMock.Verify(
            repository => repository.GetByIdAsync(
                missingId,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
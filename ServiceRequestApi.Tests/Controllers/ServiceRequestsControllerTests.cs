using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using ServiceRequestApi.Controllers;
using ServiceRequestApi.DTOs;
using ServiceRequestApi.Services;

namespace ServiceRequestApi.Tests.Controllers;

[TestClass]
public sealed class ServiceRequestsControllerTests
{
    private Mock<IServiceRequestService> _serviceMock = null!;
    private ServiceRequestsController _controller = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        _serviceMock = new Mock<IServiceRequestService>();

        _controller = new ServiceRequestsController(
            _serviceMock.Object);
    }

    [TestMethod]
    public async Task GetById_WhenIdIsZero_ReturnsBadRequest()
    {
        // Arrange
        const int invalidId = 0;

        // Act
        var result = await _controller.GetById(
            invalidId,
            CancellationToken.None);

        // Assert
        var badRequestResult =
            result.Result as BadRequestObjectResult;

        Assert.IsNotNull(badRequestResult);

        var problemDetails =
            badRequestResult.Value as ProblemDetails;

        Assert.IsNotNull(problemDetails);
        Assert.AreEqual(
            StatusCodes.Status400BadRequest,
            problemDetails.Status);
        Assert.AreEqual(
            "Invalid service request ID",
            problemDetails.Title);

        _serviceMock.Verify(
            service => service.GetByIdAsync(
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [TestMethod]
    public async Task GetById_WhenRequestDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        const int missingId = 999;

        _serviceMock
            .Setup(service => service.GetByIdAsync(
                missingId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ServiceRequestResponseDto?)null);

        // Act
        var result = await _controller.GetById(
            missingId,
            CancellationToken.None);

        // Assert
        var notFoundResult =
            result.Result as NotFoundObjectResult;

        Assert.IsNotNull(notFoundResult);

        var problemDetails =
            notFoundResult.Value as ProblemDetails;

        Assert.IsNotNull(problemDetails);
        Assert.AreEqual(
            StatusCodes.Status404NotFound,
            problemDetails.Status);
        Assert.AreEqual(
            "Service request not found",
            problemDetails.Title);
        StringAssert.Contains(
            problemDetails.Detail,
            missingId.ToString());

        _serviceMock.Verify(
            service => service.GetByIdAsync(
                missingId,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [TestMethod]
    public async Task GetById_WhenRequestExists_ReturnsOkWithRequest()
    {
        // Arrange
        const int serviceRequestId = 1;

        var expectedResponse = new ServiceRequestResponseDto
        {
            Id = serviceRequestId,
            Description = "Repair cash dispenser.",
            Customer = new CustomerResponseDto
            {
                Id = 1,
                Name = "Dundee Retail Services",
                Email = "support@example.com",
                PhoneNumber = "01382 555001",
                Address = "1 Example Street, Dundee"
            }
        };

        _serviceMock
            .Setup(service => service.GetByIdAsync(
                serviceRequestId,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        // Act
        var result = await _controller.GetById(
            serviceRequestId,
            CancellationToken.None);

        // Assert
        var okResult = result.Result as OkObjectResult;

        Assert.IsNotNull(okResult);
        Assert.AreEqual(
            StatusCodes.Status200OK,
            okResult.StatusCode);

        var actualResponse =
            okResult.Value as ServiceRequestResponseDto;

        Assert.IsNotNull(actualResponse);
        Assert.AreSame(expectedResponse, actualResponse);

        _serviceMock.Verify(
            service => service.GetByIdAsync(
                serviceRequestId,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
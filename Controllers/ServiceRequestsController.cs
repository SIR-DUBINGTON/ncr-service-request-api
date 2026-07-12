using Microsoft.AspNetCore.Mvc;
using ServiceRequestApi.DTOs;
using ServiceRequestApi.Services;

namespace ServiceRequestApi.Controllers;

[ApiController]
[Route("api/service-requests")]
public sealed class ServiceRequestsController : ControllerBase
{
    private readonly IServiceRequestService _service;

    public ServiceRequestsController(
        IServiceRequestService service)
    {
        _service = service;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(
        typeof(ServiceRequestResponseDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ServiceRequestResponseDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid service request ID",
                Detail = "The service request ID must be greater than zero.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        var serviceRequest = await _service.GetByIdAsync(
            id,
            cancellationToken);

        if (serviceRequest is null)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Service request not found",
                Detail = $"No service request exists with ID {id}.",
                Status = StatusCodes.Status404NotFound
            });
        }

        return Ok(serviceRequest);
    }
}
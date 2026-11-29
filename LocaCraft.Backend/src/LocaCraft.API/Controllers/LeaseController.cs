using LocaCraft.Application.Dtos.Leases;
using LocaCraft.Application.Leases.Query;
using LocaCraft.Application.Leases.Request;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace LocaCraft.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeaseController(
        IMediator mediator) : ControllerBase
    {
        public readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));

        [HttpGet]
        public async Task<IActionResult> GetAll() 
        {
            var leases = await _mediator.Send(new GetAllLeaseQuery(null));
            return Ok(leases);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var lease = await _mediator.Send(new GetLeaseByIdQuery(id));
            if (lease == null)
                return NotFound();
            return Ok(lease);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string query)
        {
            if (string.IsNullOrEmpty(query))
                return await GetAll();
            var leases = await _mediator.Send(new GetAllLeaseQuery(l => l.Name.Contains(query)));
            return Ok(leases);
        }

        [HttpGet("realestate/{realEstateId}")]
        public async Task<IActionResult> GetByRealEstateId(int realEstateId)
        {
            var leases = await _mediator.Send(new GetAllLeaseQuery(l => l.RealEstateId == realEstateId));
            return Ok(leases);
        }

        [HttpPost]
        public async Task<ActionResult<LeaseResponseDto>> CreateLease(CreateLeaseDto dto)
        {
            var leaseCreated = await _mediator.Send(new CreateLeaseRequest(dto));
            return Ok(leaseCreated);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<LeaseResponseDto>> UpdateLease(int id, UpdateLeaseDto dto)
        {
            try
            {
                var lease = await _mediator.Send(new UpdateLeaseRequest(id, dto));
                return Ok(lease);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch
            {
                return StatusCode(500, "An error occurred while updating the lease.");
            }
        }
    }
}

using LocaCraft.API.Entities;
using LocaCraft.Application.Dtos.RealEstates;
using LocaCraft.Application.RealEstates.Queries;
using LocaCraft.Application.RealEstates.Requests;
using Mediator;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace LocaCraft.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RealEstateController(
        IMediator mediator
        ) : ControllerBase
    {
        private readonly IMediator _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var realEstates = await _mediator.Send(new GetAllRealEstateQuery(null));
            return Ok(realEstates);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string query)
        {
            if (string.IsNullOrEmpty(query))
                return await GetAll();
            var whereExpression = (Expression<Func<RealEstate, bool>>)(re => re.Name.Contains(query) || re.Address.Contains(query));
            var realEstates = await _mediator.Send(new GetAllRealEstateQuery(whereExpression));
            return Ok(realEstates);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var realEstate = await _mediator.Send(new GetRealEstateByIdQuery(id));
            if (realEstate == null)
                return NotFound();
            return Ok(realEstate);
        }

        [HttpPost]
        public async Task<ActionResult<RealEstateResponseDto>> CreateRealEstate(CreateRealEstateDto dto)
        {
            var realEstate = _mediator.Send(new CreateRealEstateRequest(dto));
            return Ok(realEstate);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<RealEstateResponseDto>> UpdateRealEstate(int id, UpdateRealEstateDto dto)
        {            
            try
            {
                var realEstate = await _mediator.Send(new UpdateRealEstateRequest(id, dto));
                return Ok(realEstate);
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

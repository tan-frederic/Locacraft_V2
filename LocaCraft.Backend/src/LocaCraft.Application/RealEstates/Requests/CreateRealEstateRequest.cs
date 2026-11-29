using LocaCraft.Application.Dtos.RealEstates;
using Mediator;

namespace LocaCraft.Application.RealEstates.Requests
{
    public record class CreateRealEstateRequest(CreateRealEstateDto dto) : IRequest<RealEstateResponseDto>;
}

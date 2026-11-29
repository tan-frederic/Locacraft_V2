using LocaCraft.Application.Dtos.RealEstates;
using Mediator;

namespace LocaCraft.Application.RealEstates.Requests
{
    public record UpdateRealEstateRequest(
        int Id,
        UpdateRealEstateDto Dto)
        : IRequest<RealEstateResponseDto>;
}

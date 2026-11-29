using LocaCraft.Application.Dtos.RealEstates;
using Mediator;

namespace LocaCraft.Application.RealEstates.Queries
{
    public record GetRealEstateByIdQuery(int Id) : IRequest<RealEstateResponseDto>;
}

using LocaCraft.API.Entities;
using LocaCraft.Application.Dtos.RealEstates;
using Mediator;
using System.Linq.Expressions;

namespace LocaCraft.Application.RealEstates.Queries
{
    public record GetAllRealEstateQuery(Expression<Func<RealEstate, bool>>? where) : IRequest<IEnumerable<RealEstateResponseDto>>;
}

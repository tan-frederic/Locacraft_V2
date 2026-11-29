using LocaCraft.Application.Dtos.Leases;
using Mediator;

namespace LocaCraft.Application.Leases.Query
{
    public record GetLeaseByIdQuery(int Id) : IRequest<LeaseResponseDto>;
}

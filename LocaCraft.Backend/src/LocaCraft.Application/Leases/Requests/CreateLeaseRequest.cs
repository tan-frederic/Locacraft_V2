using LocaCraft.Application.Dtos.Leases;
using Mediator;

namespace LocaCraft.Application.Leases.Request
{
    public record CreateLeaseRequest(CreateLeaseDto dto) : IRequest<LeaseResponseDto>;
}

using LocaCraft.Application.Dtos.Leases;
using Mediator;

namespace LocaCraft.Application.Leases.Request
{
    public record UpdateLeaseRequest(int Id, UpdateLeaseDto Dto) : IRequest<LeaseResponseDto>;
}

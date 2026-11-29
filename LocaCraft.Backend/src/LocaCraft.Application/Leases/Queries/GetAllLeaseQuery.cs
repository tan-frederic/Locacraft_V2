using LocaCraft.Application.Dtos.Leases;
using LocaCraft.Domain.Entities;
using Mediator;
using System.Linq.Expressions;

namespace LocaCraft.Application.Leases.Query
{
    public record GetAllLeaseQuery(Expression<Func<Lease, bool>>? where) : IRequest<IEnumerable<LeaseResponseDto>>
    {
    }
}

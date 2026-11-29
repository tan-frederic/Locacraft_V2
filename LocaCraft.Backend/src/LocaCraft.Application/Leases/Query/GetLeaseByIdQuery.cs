using LocaCraft.Application.Dtos.Leases;
using Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocaCraft.Application.Leases.Query
{
    public record GetLeaseByIdQuery(int Id) : IRequest<LeaseResponseDto>;
}

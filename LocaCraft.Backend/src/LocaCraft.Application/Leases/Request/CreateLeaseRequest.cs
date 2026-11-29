using LocaCraft.Application.Dtos.Leases;
using Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocaCraft.Application.Leases.Request
{
    public record CreateLeaseRequest(CreateLeaseDto dto) : IRequest<LeaseResponseDto>;
}

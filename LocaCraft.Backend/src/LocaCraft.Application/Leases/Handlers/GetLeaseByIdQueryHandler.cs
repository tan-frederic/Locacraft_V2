using LocaCraft.Application.Dtos.Leases;
using LocaCraft.Application.Leases.Query;
using LocaCraft.Infrastructure.Repositories;
using Mediator;

namespace LocaCraft.Application.Leases.Handlers
{
    public class GetLeaseByIdQueryHandler : IRequestHandler<GetLeaseByIdQuery, LeaseResponseDto>
    {
        private readonly ILeaseRepository _repository;
        public GetLeaseByIdQueryHandler(ILeaseRepository repository)
        {
            _repository = repository;
        }

        public async ValueTask<LeaseResponseDto> Handle(GetLeaseByIdQuery request, CancellationToken cancellationToken)
        {
            var lease = await _repository.GetByIdAsync(request.Id);
            if (lease == null)
                throw new KeyNotFoundException($"Lease with ID {request.Id} not found.");
            return LeaseMapper.ToResponseDto(lease);
        }
    }
}

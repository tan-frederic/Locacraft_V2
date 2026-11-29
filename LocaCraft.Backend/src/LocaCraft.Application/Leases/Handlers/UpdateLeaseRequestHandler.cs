using LocaCraft.Application.Dtos.Leases;
using LocaCraft.Application.Leases.Request;
using LocaCraft.Infrastructure.Repositories;
using Mediator;

namespace LocaCraft.Application.Leases.Handlers
{
    public class UpdateLeaseRequestHandler(
        ILeaseRepository repository
        ) : IRequestHandler<UpdateLeaseRequest, LeaseResponseDto>
    {
        private readonly ILeaseRepository _repository = repository ?? throw new ArgumentNullException(nameof(repository));

        public async ValueTask<LeaseResponseDto> Handle(UpdateLeaseRequest request, CancellationToken cancellationToken)
        {
            var lease = await _repository.GetByIdAsync(request.Id);
            if (lease == null)
                throw new KeyNotFoundException($"Lease with ID {request.Id} not found.");
            LeaseMapper.ApplyUpdate(request.Dto, lease);
            await repository.SaveAsync();
            return LeaseMapper.ToResponseDto(lease);
        }
    }
}

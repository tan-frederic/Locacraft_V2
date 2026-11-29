using LocaCraft.Application.Dtos.Leases;
using LocaCraft.Application.Leases.Request;
using LocaCraft.Infrastructure.Repositories;
using Mediator;

namespace LocaCraft.Application.Leases.Handlers
{
    public class CreateLeaseRequestHandler(
        ILeaseRepository repository
        ) : IRequestHandler<CreateLeaseRequest, LeaseResponseDto>
    {
        private readonly ILeaseRepository _repository = repository ?? throw new ArgumentNullException(nameof(repository));

        public async ValueTask<LeaseResponseDto> Handle(CreateLeaseRequest request, CancellationToken cancellationToken)
        {
            var lease = LeaseMapper.ToEntity(request.dto);
            await _repository.CreateLeaseAsync(lease);
            await _repository.SaveAsync();
            var response = LeaseMapper.ToResponseDto(lease);
            return (response);
        }
    }
}

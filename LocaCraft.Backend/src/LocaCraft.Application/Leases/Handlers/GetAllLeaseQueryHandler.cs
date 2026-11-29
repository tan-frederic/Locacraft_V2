using LocaCraft.Application.Dtos.Leases;
using LocaCraft.Application.Leases.Query;
using LocaCraft.Infrastructure.Repositories;
using Mediator;

namespace LocaCraft.Application.Leases.Handlers
{
    public class GetAllLeaseQueryHandler : IRequestHandler<GetAllLeaseQuery, IEnumerable<LeaseResponseDto>>
    {
        private readonly ILeaseRepository _repository;

        public GetAllLeaseQueryHandler(ILeaseRepository repository)
        {
            _repository = repository;
        }

        public async ValueTask<IEnumerable<LeaseResponseDto>> Handle(GetAllLeaseQuery request, CancellationToken cancellationToken)
        {
            
            if (request.where == null)
            {
                var leases = await _repository.GetAllAsync();
                return leases.Select(LeaseMapper.ToResponseDto);
            }
            var leasesWithFilter = await _repository.GetAllAsync(request.where);
            return leasesWithFilter.Select(LeaseMapper.ToResponseDto);
        }
    }
}

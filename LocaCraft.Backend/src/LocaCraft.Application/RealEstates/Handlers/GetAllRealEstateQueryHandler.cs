using LocaCraft.Application.Dtos.RealEstates;
using LocaCraft.Application.RealEstates.Queries;
using LocaCraft.Infrastructure.Repositories;
using Mediator;

namespace LocaCraft.Application.RealEstates.Handlers
{
    public class GetAllRealEstateQueryHandler(
        IRealEstateRepository repository
        ) : IRequestHandler<GetAllRealEstateQuery, IEnumerable<RealEstateResponseDto>>
    {
        IRealEstateRepository _repository = repository ??  throw new ArgumentNullException(nameof(repository));

        public async ValueTask<IEnumerable<RealEstateResponseDto>> Handle(GetAllRealEstateQuery request, CancellationToken cancellationToken)
        {
            if (request.where == null)
            {
                var realEstates = await _repository.GetAllAsync();
                return realEstates.Select(RealEstateMapper.ToResponseDto);
            }
            var realEstatesWithFilter = await _repository.GetAllAsync(request.where);
            return realEstatesWithFilter.Select(RealEstateMapper.ToResponseDto);
        }
    }
}

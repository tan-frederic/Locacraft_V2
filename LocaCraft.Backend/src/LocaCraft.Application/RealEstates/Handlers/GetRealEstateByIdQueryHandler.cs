using LocaCraft.Application.Dtos.RealEstates;
using LocaCraft.Application.RealEstates.Queries;
using LocaCraft.Infrastructure.Repositories;
using Mediator;

namespace LocaCraft.Application.RealEstates.Handlers
{
    public class GetRealEstateByIdQueryHandler(
        IRealEstateRepository repository
        ) : IRequestHandler<GetRealEstateByIdQuery, RealEstateResponseDto>
    {
        IRealEstateRepository _repository = repository ?? throw new ArgumentNullException(nameof(repository));

        public async ValueTask<RealEstateResponseDto> Handle(GetRealEstateByIdQuery request, CancellationToken cancellationToken)
        {
            var realEstate = await _repository.GetByIdAsync(request.Id);
            return RealEstateMapper.ToResponseDto(realEstate);
        }
    }
}

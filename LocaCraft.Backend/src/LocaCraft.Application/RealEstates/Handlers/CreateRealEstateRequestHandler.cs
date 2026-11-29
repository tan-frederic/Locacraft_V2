using LocaCraft.Application.Dtos.RealEstates;
using LocaCraft.Application.RealEstates.Requests;
using LocaCraft.Infrastructure.Repositories;
using Mediator;

namespace LocaCraft.Application.RealEstates.Handlers
{
    public class CreateRealEstateRequestHandler(
        IRealEstateRepository repository
        ) : IRequestHandler<CreateRealEstateRequest, RealEstateResponseDto>
    {
        private readonly IRealEstateRepository _repository = repository ?? throw new ArgumentNullException(nameof(repository));

        public async ValueTask<RealEstateResponseDto> Handle(CreateRealEstateRequest request, CancellationToken cancellationToken)
        {
            var realEstate = RealEstateMapper.ToEntity(request.dto);
            await _repository.CreateRealEstateAsync(realEstate);
            await _repository.SaveAsync();
            var response = RealEstateMapper.ToResponseDto(realEstate);
            return response;
        }
    }
}

using LocaCraft.Application.Dtos.RealEstates;
using LocaCraft.Application.RealEstates.Requests;
using LocaCraft.Infrastructure.Repositories;
using Mediator;

namespace LocaCraft.Application.RealEstates.Handlers
{
    public class UpdateRealEstateRequestHandler(
        IRealEstateRepository repository
        ) : IRequestHandler<UpdateRealEstateRequest, RealEstateResponseDto>
    {
        private readonly IRealEstateRepository _repository = repository ?? throw new ArgumentNullException(nameof(repository));

        public async ValueTask<RealEstateResponseDto> Handle(UpdateRealEstateRequest request, CancellationToken cancellationToken)
        {
            var realEstate = await _repository.GetByIdAsync(request.Id);
            if (realEstate == null)
                throw new KeyNotFoundException($"Real estate with ID {request.Id} not found.");
            RealEstateMapper.ApplyUpdate(request.Dto, realEstate);
            await _repository.SaveAsync();
            return RealEstateMapper.ToResponseDto(realEstate);
        }
    }
}

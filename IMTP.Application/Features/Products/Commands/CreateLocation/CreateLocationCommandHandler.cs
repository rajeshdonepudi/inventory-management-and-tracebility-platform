using Inventory.Domain.Entities;
using MediatR;

namespace IMTP.Application.Features.Products.Commands.CreateLocation
{
    public class CreateLocationCommandHandler : IRequestHandler<CreateLocationCommand, Guid>
    {
        private readonly IMTPDbContext _context;

        public CreateLocationCommandHandler(IMTPDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(CreateLocationCommand request, CancellationToken cancellationToken)
        {
            var location = new Location
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Code = request.Code,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = request.CreatedBy
            };

            _context.Locations.Add(location);
            await _context.SaveChangesAsync(cancellationToken);

            return location.Id;
        }
    }
}

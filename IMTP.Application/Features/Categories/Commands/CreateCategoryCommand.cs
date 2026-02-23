using Inventory.Domain.Entities;
using MediatR;

namespace IMTP.Application.Features.Categories.Commands
{
    public record CreateCategoryCommand(
        string Name,
        string? Description,
        string? ColorHex
    ) : IRequest<Guid>;

    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, Guid>
    {
        private readonly IMTPDbContext _context;
        public CreateCategoryCommandHandler(IMTPDbContext context) => _context = context;

        public async Task<Guid> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                ColorHex = request.ColorHex
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync(cancellationToken);
            return category.Id;
        }
    }
}

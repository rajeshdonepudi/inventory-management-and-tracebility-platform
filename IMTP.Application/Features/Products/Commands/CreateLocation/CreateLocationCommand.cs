using MediatR;

namespace IMTP.Application.Features.Products.Commands.CreateLocation
{
    public class CreateLocationCommand : IRequest<Guid>
    {
        public string Name { get; }
        public string Code { get; }
        public string CreatedBy { get; }

        public CreateLocationCommand(string name, string code, string createdBy)
        {
            Name = name;
            Code = code;
            CreatedBy = createdBy;
        }
    }
}

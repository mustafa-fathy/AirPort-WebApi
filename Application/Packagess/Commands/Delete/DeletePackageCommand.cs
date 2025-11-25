using Application.Common.Dtos;
using Application.Interfaces;
using MediatR;
using SendGrid.Helpers.Errors.Model;

namespace Application.Packagess.Commands.Delete
{
    public class DeletePackageCommand : IRequest<ResponseDto<object>>
    {
        public int Id { get; set; }
        public string? CurrentUserId { get; set; }

        public class DeletePackageCommandHandler : IRequestHandler<DeletePackageCommand, ResponseDto<object>>
        {
            private readonly IAppDbContext _dbContext;
            public DeletePackageCommandHandler(IAppDbContext dbContext)
            {
                _dbContext = dbContext;
            }
            public async Task<ResponseDto<object>> Handle(DeletePackageCommand request, CancellationToken cancellationToken)
            {

                var package = await _dbContext.Packages.FindAsync( request.Id, cancellationToken)?? throw new NotFoundException("Package Not Found");
               
                package.Deleted= true;
                
                package.ModifiedById = request.CurrentUserId;

                package.ModificationDate = DateTime.UtcNow;

                await _dbContext.SaveChangesAsync(cancellationToken);

                return ResponseDto<object>.Success(new ResultDto
                {
                    Message = "Deleted Successfully",
                    Result = new
                    {
                        PackageId = request.Id
                    }
                });
            }
        }
    }
}

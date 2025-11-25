using Application.Common.Dtos;
using Application.Interfaces;
using MediatR;

namespace Application.Packagess.Commands.Edit
{
    public class UpdatePackageCommand : IRequest<ResponseDto<object>>
    {
        public class UpdatePackageCommandHandler : IRequestHandler<UpdatePackageCommand, ResponseDto<object>>
        {
            private readonly IAppDbContext _dbContext;
            public UpdatePackageCommandHandler(IAppDbContext dbContext)
            {
                _dbContext = dbContext;
            }
            public async Task<ResponseDto<object>> Handle(UpdatePackageCommand request, CancellationToken cancellationToken)
            {
                
                return ResponseDto<object>.Success(new ResultDto
                {
                    Message = "Updated Successfully",
                    Result = new
                    {
                       
                    }
                });
            }
        }
    }
}

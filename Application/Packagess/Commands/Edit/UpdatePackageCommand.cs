using Application.Common.Dtos;
using Application.Interfaces;
using Application.Packagess.Dtos;
using AutoMapper;
using MediatR;
using SendGrid.Helpers.Errors.Model;

namespace Application.Packagess.Commands.Edit
{
    public class UpdatePackageCommand : IRequest<ResponseDto<object>>
    {
        public int Id { get; set; }
        public string? CurrentUserId { get; set; }
        public UpdatePackageDto dto { get; set; }
        public class UpdatePackageCommandHandler : IRequestHandler<UpdatePackageCommand, ResponseDto<object>>
        {
            private readonly IAppDbContext _dbContext;
            private readonly IMapper _mapper;
            public UpdatePackageCommandHandler(IAppDbContext dbContext, IMapper mapper)
            {
                _dbContext = dbContext;
                _mapper = mapper;
            }
            public async Task<ResponseDto<object>> Handle(UpdatePackageCommand request, CancellationToken cancellationToken)
            {
                var package = await _dbContext.Packages.FindAsync(request.Id)?? throw new NotFoundException("Package not found");

                _mapper.Map(request.dto, package);
                package.ModifiedById = request.CurrentUserId;
                package.ModificationDate = DateTime.Now;

                await _dbContext.SaveChangesAsync(cancellationToken);
                return ResponseDto<object>.Success(new ResultDto
                {
                    Message = "Updated Successfully",
                    Result = new
                    {
                       PackageId =package.Id
                    }
                });
            }
        }
    }
}

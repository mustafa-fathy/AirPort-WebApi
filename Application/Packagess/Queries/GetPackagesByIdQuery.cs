using Application.Common.Dtos;
using Application.Interfaces;
using Application.Packagess.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Packagess.Queries
{
    public class GetPackagesByIdQuery :IRequest<ResponseDto<object>>
    {
        public int Id { get; set; }
        public class GetPackagesByIdHandler : IRequestHandler<GetPackagesByIdQuery,ResponseDto<object>>
        {
            private readonly IAppDbContext _dbContext;
            
            public GetPackagesByIdHandler(IAppDbContext dbContext , IMapper mapper)
            {
                _dbContext = dbContext;
            }

            public async Task<ResponseDto<object>> Handle (GetPackagesByIdQuery request , CancellationToken cancellationToken)
            {
                
                
                
                
                return ResponseDto<object>.Success(new ResultDto
                {
                    Message = "",
                    
                });
            }
        }
    }
}

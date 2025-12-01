using Application.Common.Dtos;
using Application.Interfaces;
using Application.Packagess.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Packagess.Queries
{
    public class GetPackagesQuery : IRequest<ResponseDto<object>>
    {
        public int PageNumber { get; set; } = 1;
        public class GetAllPackagesHandler :IRequestHandler<GetPackagesQuery, ResponseDto<object>>
        {
            private readonly IAppDbContext _dbContext;
            private readonly IMapper _mapper;
            public GetAllPackagesHandler(IAppDbContext dbContext , IMapper mapper)
            {
                _dbContext = dbContext;
                _mapper = mapper;
            }

            public async Task<ResponseDto<object>> Handle (GetPackagesQuery request ,CancellationToken cancellationToken)
            {
                var pagenumber = request.PageNumber <=0 ?1 : request.PageNumber;
                var pagesize = 10;
                var query = _dbContext.Packages.AsQueryable().AsNoTracking();
                var totalcount = await query.CountAsync(cancellationToken);
                var totalpages = (totalcount + pagesize-1) / pagesize;

                
                var packages = await query.ProjectTo<GetPackagesDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
                return ResponseDto<object>.Success(new ResultDto
                {
                    Message = "All Packages ",
                    Result = packages
                });
            }
        }
    }
}

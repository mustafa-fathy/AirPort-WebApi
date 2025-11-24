using Application.Common.Dtos;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using MediatR;

namespace Application.Packagess.Commands.Create
{
    public class CreatePackageCommand : IRequest<ResponseDto<object>>
    {
        public string Name { get; set; }
        public DateTime StartingDate { get; set; }
        public DateTime EndingDate { get; set; }
        public bool IsRefundable { get; set; }
        public decimal AdultPrice { get; set; }
        public decimal ChildPrice { get; set; }
        public int FromCityId { get; set; }
        public int ToCityId { get; set; }
        public string AboutExploreTour { get; set; }
        public List<string> PackagePlan { get; set; }
        public DateTime CreationDate { get; set; }
        public string? CurrentUserId { get; set; }

        public class CreatePackageHandler : IRequestHandler<CreatePackageCommand, ResponseDto<object>>
        {
            private readonly IAppDbContext _dbContext;
            private readonly IMapper _mapper;
            public CreatePackageHandler(IAppDbContext dbContext,IMapper mapper)
            {
                _dbContext = dbContext;
                _mapper = mapper;
            }
            public async Task<ResponseDto<object>> Handle(CreatePackageCommand request, CancellationToken cancellationToken)
            {

                var package = _mapper.Map<Package>(request);
                package.CreatedById = request.CurrentUserId;
                package.CreationDate = DateTime.Now;



                _dbContext.Packages.Add(package);

                await _dbContext.SaveChangesAsync(cancellationToken);

                return ResponseDto<object>.Success(new ResultDto()
                {
                    Message = "Created Successfully ✔️",
                    Result = new
                    {
                        Package = package.Id
                    }
                });
            }
        }
    }
}

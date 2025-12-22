using Application.Common.Dtos;
using Application.Interfaces;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Employees.Commands.Create
{
    public class CreateEmployeeCommand :IRequest<ResponseDto<object>>
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public IFormFile ProfilePicture { get; set; }
        public int CountryId { get; set; }
        public string? CurrentUserId { get; set; }
        public class CreateEmpolyeeHandler : IRequestHandler<CreateEmployeeCommand, ResponseDto<object>>
        {
            private readonly IAppDbContext _dbContext;
            private readonly IMapper _mapper;
            public CreateEmpolyeeHandler(IAppDbContext dbContext , IMapper mapper)
            {
                _dbContext = dbContext;
                _mapper = mapper;
            }
            public async Task<ResponseDto<object>> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
            {
                var emp = _mapper.Map<Domain.Entities.Employee>(request);
                _dbContext.Employees.Add(emp);
                await _dbContext.SaveChangesAsync(cancellationToken);

                return ResponseDto<object>.Success(new ResultDto
                {
                    Message = "Employee created successfully",
                    

                });
                
                    
                
            }
        }
    }
}

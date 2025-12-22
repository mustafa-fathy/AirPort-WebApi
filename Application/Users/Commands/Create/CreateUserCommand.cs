using Application.Common.Dtos;
using Application.Interfaces;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Application.Users.Commands.Create
{
    public class CreateUserCommand :IRequest<ResponseDto<object>>
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public UserType UserType { get; set; }
        public IFormFile ProfilePicture { get; set; }
        public int CountryId { get; set; }
        public string? CurrentUserId { get; set; }
        public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, ResponseDto<object>>
        {
            private readonly IAppDbContext _dbContext;
            public CreateUserCommandHandler(IAppDbContext dbContext)
            {
                 _dbContext = dbContext;
            }
            public async Task<ResponseDto<object>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
            {
                
                return  ResponseDto<object>.Success(new ResultDto { /* Populate result data */ });
            }
        }
    }
}

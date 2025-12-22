using Application.Employees.Commands.Create;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Mappings
{
    public class EmpolyeeProfile : Profile
    {
        public EmpolyeeProfile()
        {
            CreateMap<CreateEmployeeCommand, Employee>();
        }
    }
}

using Application.Packagess.Commands.Create;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Mappings
{
    public class PackageProfile : Profile
    {
        public PackageProfile()
        {
            CreateMap<CreatePackageCommand, Package>()
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.AdultPrice))
                .ForMember(dest => dest.CreatedById, opt => opt.MapFrom(src => src.CurrentUserId))
                .ForMember(dest => dest.CreationDate, opt => opt.MapFrom(src => DateTime.Now));
        }
    }
}

using Application.Packagess.Commands.Create;
using Application.Packagess.Dtos;
using AutoMapper;
using Domain.Entities;

namespace Application.Common.Mappings
{
    public class PackageProfile : Profile
    {
        public PackageProfile()
        {
            CreateMap<CreatePackageCommand, Package>()
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.AdultPrice));

            CreateMap<UpdatePackageDto, Package>().
                ForMember(dest => dest.Price,
                                opt => opt.MapFrom(src => src.AdultPrice ?? 0));
            CreateMap<GetPackagesDto, Package>().
                ForMember(dest => dest.Price,
                                opt => opt.MapFrom(src => src.AdultPrice ?? 0));

        }
    }
}

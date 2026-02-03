using AutoMapper;
using Entities.Models;
using Microsoft.AspNetCore.Identity;
using Shared.DataTransferObjects;

namespace CompanyEmployees;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Company, CompanyDto>()
            .ForMember("FullAddress",
                                opt =>
                                {
                                    opt.MapFrom(x => string.Join(' ', x.Address, x.Country));
                                });

        CreateMap<Employee, EmployeeDto>();

        CreateMap<CompanyForCreationDto, Company>();

        CreateMap<EmployeeForCreationDto, Employee>();

        CreateMap<Employee, EmployeeForUpdateDto>();
        CreateMap<EmployeeForUpdateDto, Employee>();
        CreateMap<CompanyToUpdateDto, Company>().ReverseMap();
        CreateMap<RoleForRegistrationDto, Role>();
        CreateMap<userForRegistrationDto, User>();
    }
}

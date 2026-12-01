using AutoMapper;
using MVC01.Entities;
using MVC01.ViewModels.Members;
using MVC01.ViewModels.Plans;

namespace MVC01.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapPlan();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
            .ForMember(Dest => Dest.Gender,
            options => options.MapFrom(src => src.Gender.ToString()));



            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.PlanName,
                    opt => opt.MapFrom(src => src.MemberSubscriptions.Select(ms => ms.Plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.MembershipStartDate,
                    opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipEndDate,
                    opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null));



            CreateMap<MemberCreateViewModel, Member>()
    .ForMember(dest => dest.Address,
        opt => opt.MapFrom(src => new Address
        {
            BuildingNumber = src.BuildingNumber,
            City = src.City,
            Street = src.Street
        }));

        }

        private void MapPlan()
        {
            CreateMap<Plan, PlanViewModel>();

            CreateMap<Plan, UpdatePlanViewModel>()
                   .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Name));
        }
    }

   
    }

using AutoMapper;
using GymMangement.Models;
using GymMangement.ViewModel;

namespace GymMangement.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ===== Member =====

            // Create: ViewModel -> Member (Address built from BuildingNumber/Street/City)
            CreateMap<MemberCreateViewModel, Address>()
                .ForMember(d => d.Building, o => o.MapFrom(s => s.BuildingNumber));

            CreateMap<MemberCreateViewModel, Member>()
                .ForMember(d => d.DateOfBrith, o => o.MapFrom(s => s.DateOfBirth.ToDateTime(TimeOnly.MinValue)))
                .ForMember(d => d.Address, o => o.MapFrom(s => s));

            // List
            CreateMap<Member, MemberViewModel>();

            // Details
            CreateMap<Member, MemberDetailsViewModel>()
                .IncludeBase<Member, MemberViewModel>()
                .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBrith.ToString("dd/MM/yyyy")))
                .ForMember(d => d.Address, o => o.MapFrom(s => s.Address != null ? s.Address.ToString() : "Not specified"));

            // Edit (GET): Member -> ViewModel
            CreateMap<Member, MemberUpdateViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address != null ? s.Address.Building : 0))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address != null ? s.Address.Street : string.Empty))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address != null ? s.Address.City : string.Empty));

            // Edit (POST): ViewModel -> existing Member (updates its Address, or creates one if missing)
            CreateMap<MemberUpdateViewModel, Address>()
                .ForMember(d => d.Building, o => o.MapFrom(s => s.BuildingNumber));

            CreateMap<MemberUpdateViewModel, Member>()
                .ForMember(d => d.Address, o => o.MapFrom(s => s));

            // ===== Trainer =====

            // Create
            CreateMap<CreateTrainerViewModel, Address>()
                .ForMember(d => d.Building, o => o.MapFrom(s => s.BuildingNumber));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(d => d.DateOfBrith, o => o.MapFrom(s => s.DateOfBirth.ToDateTime(TimeOnly.MinValue)))
                .ForMember(d => d.Speciality, o => o.MapFrom(s => s.Specialties))
                .ForMember(d => d.Address, o => o.MapFrom(s => s));

            // Index / Details / Delete
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(d => d.Specialties, o => o.MapFrom(s => s.Speciality.ToString()))
                .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBrith.ToString("dd/MM/yyyy")))
                .ForMember(d => d.Address, o => o.MapFrom(s => s.Address != null ? s.Address.ToString() : "Not specified"))
                .ForMember(d => d.HireDate, o => o.MapFrom(s => s.StartDate ?? DateTime.MinValue));

            // Edit (GET)
            CreateMap<Trainer, TrainerToUpdateViewModel>()
                .ForMember(d => d.Specialties, o => o.MapFrom(s => s.Speciality))
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address != null ? s.Address.Building : 0))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address != null ? s.Address.Street : string.Empty))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address != null ? s.Address.City : string.Empty));

            // Edit (POST): the name can't be changed
            CreateMap<TrainerToUpdateViewModel, Address>()
                .ForMember(d => d.Building, o => o.MapFrom(s => s.BuildingNumber));

            CreateMap<TrainerToUpdateViewModel, Trainer>()
                .ForMember(d => d.Name, o => o.Ignore())
                .ForMember(d => d.Speciality, o => o.MapFrom(s => s.Specialties))
                .ForMember(d => d.Address, o => o.MapFrom(s => s));

            // ===== Plans =====
            CreateMap<Plans, PlanViewModel>()
                .ForMember(d => d.id, o => o.MapFrom(s => s.Id));

            CreateMap<Plans, EditPlanViewModel>();
            CreateMap<EditPlanViewModel, Plans>();
            MapMemberShipToViewModel();
        }

        private void MapMemberShipToViewModel()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
                .ForMember(d => d.MemberName, o => o.MapFrom(s => s.member != null ? s.member.Name : "Unknown"))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Plans != null ? s.Plans.Name : "Unknown"));
                
        }
    }
}

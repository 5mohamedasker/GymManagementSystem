using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.Entities.Enums;
using GymManagementSystem.ViewModels.Members;
using GymManagementSystem.ViewModels.Memberships;
using GymManagementSystem.ViewModels.Plans;
using GymManagementSystem.ViewModels.Trainers;
using Microsoft.AspNetCore.Mvc.Infrastructure;


namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            PlanMapping();
            MembershipMapping();
            TrainerMapping();

        }

        private void TrainerMapping()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(D => D.Specialty, opt => opt.MapFrom(S => S.Speciality.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNumber} - {S.Address.Street} - {S.Address.City}"));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Address() { BuildingNumber = S.BuildingNumber, Street = S.Street, City = S.City }));

            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.City));

            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((S, D) => {D.Address.BuildingNumber = S.BuildingNumber;  D.Address.Street = S.Street;  D.Address.City = S.City;});

            CreateMap<Trainer, DeleteTrainerViewModel>()
                .ForMember(D => D.Specialty, opt => opt.MapFrom(S => S.Speciality.ToString()));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.Specialty, opt => opt.MapFrom(S => S.Speciality.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNumber} - {S.Address.Street} - {S.Address.City}"))
                .ForMember(D => D.HiredDate, opt => opt.MapFrom(S => DateOnly.FromDateTime(S.CreatedAt)));
        }
        private void MembershipMapping()
        {
            CreateMap<Membership,MembershipViewModel>()
                .ForMember(D => D.MemberName, opt => opt.MapFrom(S => S.Member.Name))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plan.Name));
        }

        private void PlanMapping()
        {
            CreateMap<Plan, PlanViewModel>();

            CreateMap<Plan, EditPlanViewModel>()
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Name));

            CreateMap<EditPlanViewModel, Plan>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .ForMember(D => D.UpdateAt, opt => opt.MapFrom(S => DateTime.Now));

        }

        private void MemberMapping()
        {
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Address() { BuildingNumber = S.BuildingNumber, Street = S.Street, City = S.City }));


            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.City));


            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));


            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNumber} - {S.Address.Street} - {S.Address.City}"))
                .ForMember(D => D.DateOfBirth, opt => opt.MapFrom(S => S.DateOfBirth.ToString()))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().Plan.Name : null))
                .ForMember(D => D.MembershipStatus, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().Status : null))
                .ForMember(D => D.MembershipStartDate, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().StartDate.ToString() : null))
                .ForMember(D => D.MembershipEndDate, opt => opt.MapFrom(S => S.Plans.Any() ? S.Plans.First().EndDate.ToString() : null));


            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((S, D) => { D.Address.BuildingNumber = S.BuildingNumber;  D.Address.Street = S.Street; D.Address.City = S.City; });
        }

    }
}

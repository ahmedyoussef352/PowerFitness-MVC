using AutoMapper;
using ProjectGym.BusinessLogic.ViewModel.Trainers;
using ProjectGym.DataAccess.Entities;
using ProjectGym.DataAccess.Entities.ValueObjects;
using GymTrainer = ProjectGym.DataAccess.Entities.Trainer;

namespace ProjectGym.BusinessLogic.Mapping;

public class TrainerImportProfile : Profile
{
    public TrainerImportProfile()
    {
        CreateMap<TrainerImportRow, GymTrainer>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore())
            .ForMember(d => d.Deleted, o => o.Ignore())
            .ForMember(d => d.IsDeleted, o => o.Ignore())
            .ForMember(d => d.HireDate, o => o.Ignore())
            .ForMember(d => d.Sessions, o => o.Ignore())
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Name.Trim()))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Trim().ToLowerInvariant()))
            .ForMember(d => d.Phone, o => o.MapFrom(s => s.Phone.Trim()))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth!.Value))
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender!.Value))
            .ForMember(d => d.Speciality, o => o.MapFrom(s => s.Speciality!.Value))
            .ForMember(d => d.ImageUrl, o => o.MapFrom(s => s.Photo))
            .ForMember(d => d.Address, o => o.MapFrom(s => new Address
            {
                Street = s.Street.Trim(),
                City = s.City.Trim(),
                BuildingNumber = s.BuildingNumber!.Value
            }));
    }
}

using AutoMapper;
using ProjectGym.BusinessLogic.ViewModel.Members;
using ProjectGym.DataAccess.Entities;
using ProjectGym.DataAccess.Entities.ValueObjects;
using GymMember = ProjectGym.DataAccess.Entities.Member;

namespace ProjectGym.BusinessLogic.Mapping;

public class MemberImportProfile : Profile
{
    public MemberImportProfile()
    {
        CreateMap<MemberImportRow, GymMember>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore())
            .ForMember(d => d.Deleted, o => o.Ignore())
            .ForMember(d => d.IsDeleted, o => o.Ignore())
            .ForMember(d => d.ImageUrl, o => o.MapFrom(s => s.Photo))
            .ForMember(d => d.JoinDate, o => o.Ignore())
            .ForMember(d => d.MemberShips, o => o.Ignore())
            .ForMember(d => d.Bookings, o => o.Ignore())
            .ForMember(d => d.Name, o => o.MapFrom(s => s.Name.Trim()))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.Email.Trim().ToLowerInvariant()))
            .ForMember(d => d.Phone, o => o.MapFrom(s => s.Phone.Trim()))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth!.Value))
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender!.Value))
            .ForMember(d => d.Address, o => o.MapFrom(s => new Address
            {
                Street = s.Street.Trim(),
                City = s.City.Trim(),
                BuildingNumber = s.BuildingNumber!.Value
            }))
            .ForMember(d => d.HealthRecord, o => o.MapFrom(s => new HealthRecord
            {
                Height = s.Height!.Value,
                Weight = s.Weight!.Value,
                BloodType = s.BloodType!.Value,
                Notes = string.IsNullOrWhiteSpace(s.Notes) ? null : s.Notes.Trim()
            }));
    }
}

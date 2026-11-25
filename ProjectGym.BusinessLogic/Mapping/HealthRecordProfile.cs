using AutoMapper;
using ProjectGym.BusinessLogic.ViewModel.HeathRecord;
using ProjectGym.BusinessLogic.ViewModel.Session;
using ProjectGym.DataAccess.Entities;

namespace ProjectGym.BusinessLogic.Mapping
{
    public class HealthRecordProfile : Profile
    {
        public HealthRecordProfile()
        {
            CreateMap<HealthRecordViewModel, HealthRecord>();
            CreateMap<HealthRecord, HealthRecordViewModel>()
                .ForMember(dest => dest.BloodType,
        opt => opt.MapFrom(src => BloodTypeExtensions.ToDisplayBloodType(src.BloodType)));
        }
    }
}

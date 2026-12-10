using ProjectGym.BusinessLogic.ViewModel.Members;
using ProjectGym.BusinessLogic.ViewModel.Trainers;
using ProjectGym.DataAccess.Entities;
using ProjectGym.DataAccess.Entities.ValueObjects;

namespace ProjectGym.BusinessLogic.Mapping
{
    public static class TrainerMappingExtensions
    {
        public static TrainerIndexViewModel ToIndexViewModel(this Trainer trainer)
        {
            return new TrainerIndexViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                PhotoUrl = trainer.ImageUrl,
                Specialties = trainer.Speciality.ToString()
            };
        }

        public static List<TrainerIndexViewModel> ToIndexViewModelList(this IEnumerable<Trainer> trainers)
        {
            return trainers.Select(t => t.ToIndexViewModel()).ToList();
        }

        public static Trainer ToEntity(
            this CreateTrainerViewModel model,
            string normalizedEmail,
            string trimmedName,
            string trimmedPhone,
            DateOnly hireDate)
        {
            return new Trainer
            {
                Name = trimmedName,
                Email = normalizedEmail,
                Phone = trimmedPhone,
                Gender = model.Gender!.Value,
                Speciality = model.Specialties!.Value,
                DateOfBirth = model.DateOfBirth,
                HireDate = hireDate,
                Address = new Address
                {
                    BuildingNumber = model.BuildingNumber,
                    City = model.City,
                    Street = model.Street
                }
            };
        }

        public static TrainerDetailsViewModel ToDetailsViewModel(this Trainer trainer)
        {
            return new TrainerDetailsViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                PhotoUrl = trainer.ImageUrl,
                DateOfBirth = trainer.DateOfBirth.ToShortDateString(),
                Address = $"{trainer.Address.BuildingNumber} - {trainer.Address.Street} - {trainer.Address.City}",
                Specialties = trainer.Speciality.ToString()
            };
        }

        public static EditTrainerViewModel ToEditViewModel(this Trainer trainer)
        {
            return new EditTrainerViewModel
            {
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                BuildingNumber = trainer.Address.BuildingNumber,
                Street = trainer.Address.Street,
                City = trainer.Address.City,
                Specialties = trainer.Speciality
            };
        }

        public static void ApplyUpdate(
            this Trainer trainer,
            EditTrainerViewModel model,
            string normalizedEmail,
            string trimmedPhone)
        {
            trainer.Email = normalizedEmail;
            trainer.Phone = trimmedPhone;
            trainer.Speciality = model.Specialties!.Value;
            trainer.Address = new Address
            {
                BuildingNumber = model.BuildingNumber,
                City = model.City.Trim(),
                Street = model.Street.Trim()
            };
        }

        public static DeleteTrainerViewModel ToDeleteViewModel(this TrainerDetailsViewModel details)
        {
            return new DeleteTrainerViewModel
            {
                Id = details.Id,
                Name = details.Name,
                Email = details.Email,
                Phone = details.Phone,
                DateOfBirth = details.DateOfBirth,
                Address = details.Address,
                Specialties = details.Specialties
            };
        }
    }
}

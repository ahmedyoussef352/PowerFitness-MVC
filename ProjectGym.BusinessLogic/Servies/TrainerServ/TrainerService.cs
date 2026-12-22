using Gymy.BusinessLogic.Common;
using Microsoft.Extensions.Logging;
using ProjectGym.BusinessLogic.Comman;
using ProjectGym.BusinessLogic.Mapping;
using ProjectGym.BusinessLogic.ViewModel.Members;
using ProjectGym.BusinessLogic.ViewModel.Trainers;
using ProjectGym.DataAccess.Repositories;

namespace ProjectGym.BusinessLogic.Servies.TrainerServ
{
    public class TrainerService(
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    ILogger<TrainerService> logger) : ITrainerService
    {
        public async Task<Result<IReadOnlyList<TrainerIndexViewModel>>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Getting all trainers");

            var trainers = await unitOfWork.Trainers.GetAllAsync(cancellationToken);
            var trainerList = trainers.ToIndexViewModelList();

            logger.LogInformation(
                "Successfully retrieved {TrainersCount} trainers",
                trainerList.Count);

            return Result<IReadOnlyList<TrainerIndexViewModel>>.Success(trainerList);
        }

        public async Task<Result> CreateAsync(
            CreateTrainerViewModel model,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation("Creating new Trainer");

            var email = model.Email.Trim().ToLowerInvariant();
            var name = model.Name.Trim();
            var phone = model.Phone.Trim();

            if (await unitOfWork.Trainers.IsEmailTakenAsync(email, cancellationToken: cancellationToken))
            {
                logger.LogWarning("Trainer creation failed: Email already exists");
                return Result.Failure("A Trainer with this email already exists.");
            }

            if (await unitOfWork.Trainers.IsPhoneTakenAsync(phone, cancellationToken: cancellationToken))
            {
                logger.LogWarning("Trainer creation failed: Phone number already exists");
                return Result.Failure("A Trainer with this phone number already exists.");
            }

            if (model.Gender is null)
            {
                logger.LogWarning("Trainer creation failed: Invalid gender selection");
                return Result.Failure("Invalid gender selection.");
            }

            var hireDate = DateOnly.FromDateTime(clock.UtcNow);
            var trainer = model.ToEntity(email, name, phone, hireDate);

            await unitOfWork.Trainers.AddAsync(trainer, cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);

            logger.LogInformation(
                "Trainer with ID {TrainerId} was created successfully",
                trainer.Id);

            return Result.Success();
        }

        public async Task<Result<TrainerDetailsViewModel>> GetDetailsByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation("Getting Trainer details for TrainerId: {TrainerId}", id);

            var trainer = await unitOfWork.Trainers.GetByIdAsync(id, cancellationToken: cancellationToken);

            if (trainer is null)
            {
                logger.LogWarning("Trainer with ID {TrainerId} was not found", id);
                return Result<TrainerDetailsViewModel>.Failure("Trainer not found.");
            }

            var viewModel = trainer.ToDetailsViewModel();

            logger.LogInformation(
                "Successfully retrieved Trainer details for TrainerId: {TrainerId}",
                id);

            return Result<TrainerDetailsViewModel>.Success(viewModel);
        }

        public async Task<Result<EditTrainerViewModel>> GetForUpdateAsync(
            int id,
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Getting Trainer data for update. TrainerId: {TrainerId}", id);

            var trainer = await unitOfWork.Trainers.GetByIdAsync(id, cancellationToken);

            if (trainer is null)
            {
                logger.LogWarning("Get for update failed: TrainerId {TrainerId} was not found", id);
                return Result<EditTrainerViewModel>.Failure("Trainer not found.");
            }

            var viewModel = trainer.ToEditViewModel();

            logger.LogInformation(
                "Successfully retrieved Trainer data for update. TrainerId: {TrainerId}",
                id);

            return Result<EditTrainerViewModel>.Success(viewModel);
        }

        public async Task<Result> UpdateAsync(
            int id,
            EditTrainerViewModel model,
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Updating Trainer with ID {TrainerId}", id);

            var trainer = await unitOfWork.Trainers.GetByIdAsync(id, cancellationToken);

            if (trainer is null)
            {
                logger.LogWarning("Trainer update failed: TrainerId {TrainerId} was not found", id);
                return Result.Failure("Trainer not found.");
            }

            if (trainer.Name != model.Name)
            {
                logger.LogWarning(
                    "Trainer update failed: Attempt to change name for TrainerId {TrainerId}",
                    id);
                return Result.Failure("Name cannot be changed");
            }

            var email = model.Email.Trim().ToLowerInvariant();
            var phone = model.Phone;
            var emailChanged = !string.Equals(trainer.Email, email, StringComparison.OrdinalIgnoreCase);
            var phoneChanged = !string.Equals(trainer.Phone, phone, StringComparison.Ordinal);

            if (await unitOfWork.Trainers.IsEmailTakenAsync(email, excludeId: id))
            {
                logger.LogWarning(
                    "Trainer update failed: Email already exists for TrainerId {TrainerId}",
                    id);
                return Result.Failure("A Trainer with this email already exists.");
            }

            if (await unitOfWork.Trainers.IsPhoneTakenAsync(phone, excludeId: id))
            {
                logger.LogWarning(
                    "Trainer update failed: Phone number already exists for TrainerId {TrainerId}",
                    id);
                return Result.Failure("A Trainer with this phone number already exists.");
            }

            trainer.ApplyUpdate(model, email, phone);

            await unitOfWork.CommitAsync(cancellationToken);

            logger.LogInformation("Trainer with ID {TrainerId} was updated successfully. EmailChanged={EmailChanged}, PhoneChanged={PhoneChanged}", id, emailChanged, phoneChanged);

            return Result.Success();
        }

        public async Task<Result<DeleteTrainerViewModel>> GetForDeleteAsync(
            int id,
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Getting Trainer data for delete. TrainerId: {TrainerId}", id);

            var detailsResult = await GetDetailsByIdAsync(id, cancellationToken);

            if (detailsResult.IsFailure)
            {
                logger.LogWarning("Get for delete failed: TrainerId {TrainerId} was not found", id);
                return Result<DeleteTrainerViewModel>.Failure("Trainer not found");
            }

            var itemDelete = detailsResult.Value.ToDeleteViewModel();

            logger.LogInformation(
                "Successfully retrieved Trainer data for delete. TrainerId: {TrainerId}",
                id);

            return Result<DeleteTrainerViewModel>.Success(itemDelete);
        }

        public async Task<Result> DeleteAsync(
            int id,
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Deleting Trainer with ID {TrainerId}", id);

            var trainer = await unitOfWork.Trainers.GetDetailsByIdAsync(
                id,
                includes: m => m.Sessions,
                cancellationToken: cancellationToken);

            if (trainer is null)
            {
                logger.LogWarning("Trainer deletion failed: TrainerId {TrainerId} was not found", id);
                return Result.Failure("Trainer not found");
            }

            if (await unitOfWork.Trainers.HasUpCommingSessionAsync(
                id,
                cancellationToken: cancellationToken))
            {
                logger.LogWarning(
                    "Trainer deletion failed: TrainerId {TrainerId} has upcoming sessions",
                    id);
                return Result.Failure("Trainer has upcoming sessions and cannot be deleted");
            }

            await unitOfWork.Trainers.SoftDeleteAsync(trainer, cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);

            logger.LogInformation("Trainer with ID {TrainerId} was deleted successfully", id);

            return Result.Success();
        }
    }
}

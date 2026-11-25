using Gymy.BusinessLogic.Common;
using Microsoft.Extensions.Logging;
using ProjectGym.BusinessLogic.Mapping;
using ProjectGym.BusinessLogic.ViewModel.Plans;
using ProjectGym.DataAccess.Repositories;

namespace ProjectGym.BusinessLogic.Servies.Plan
{
    public class PlanService(
        IUnitOfWork unitOfWork,
        ILogger<PlanService> logger) : IPlanService
    {
        public async Task<Result<IReadOnlyList<PlanViewModel>>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var plans = await unitOfWork.Plans.GetAllAsync(cancellationToken);

            var planList = plans
                .Select(p => p.ToPlanViewModel())
                .ToList();

            return Result<IReadOnlyList<PlanViewModel>>.Success(planList);
        }

        public async Task<Result<PlanViewModel>> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var plan = await unitOfWork.Plans.GetByIdAsync(id, cancellationToken);

            if (plan is null)
            {
                logger.LogWarning(
                    "Plan with ID {PlanId} was not found",
                    id);

                return Result<PlanViewModel>.Failure("Plan not found.");
            }

            return Result<PlanViewModel>.Success(plan.ToPlanViewModel());
        }

        // Get Data To Edit
        public async Task<Result<EditPlanViewModel>> GetForUpdateAsync(
            int id,
            CancellationToken cancellationToken)
        {
            var plan = await unitOfWork.Plans.GetByIdAsync(id, cancellationToken);

            if (plan is null)
            {
                logger.LogWarning(
                    "Get for update failed: Plan with ID {PlanId} was not found",
                    id);

                return Result<EditPlanViewModel>.Failure("Plan not found.");
            }

            return Result<EditPlanViewModel>.Success(
                plan.ToEditPlanViewModel());
        }

        // Post Update
        public async Task<Result> UpdateAsync(
            int id,
            EditPlanViewModel model,
            CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Updating Plan with ID {PlanId}",
                id);

            var plan = await unitOfWork.Plans.GetByIdAsync(id, cancellationToken);

            if (plan is null)
            {
                logger.LogWarning(
                    "Plan operation failed: Plan with ID {PlanId} was not found",
                    id);

                return Result.Failure("Plan not found.");
            }

            if (plan.Name != model.PlanName)
            {
                logger.LogWarning(
                    "Update failed for Plan ID {PlanId}: attempt to change its name",
                    id);

                return Result.Failure("Name cannot be changed");
            }

            plan.Description = model.Description;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;

            await unitOfWork.CommitAsync(cancellationToken);

            logger.LogInformation(
                "Plan with ID {PlanId} was updated successfully",
                id);

            return Result.Success();
        }

        public async Task<Result> ChangeStatusStatusAsync(
            int id,
            CancellationToken cancellationToken)
        {
            var plan = await unitOfWork.Plans.GetByIdAsync(id, cancellationToken);

            if (plan is null)
            {
                logger.LogWarning(
                    "Plan operation failed: Plan with ID {PlanId} was not found",
                    id);

                return Result.Failure("Plan not found.");
            }

            plan.IsActive = !plan.IsActive;

            await unitOfWork.CommitAsync(cancellationToken);

            logger.LogInformation(
                "Plan with ID {PlanId} active status changed to {IsActive}",
                id,
                plan.IsActive);

            return Result.Success();
        }
    }

}

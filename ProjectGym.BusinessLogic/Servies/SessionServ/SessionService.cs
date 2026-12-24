using Gymy.BusinessLogic.Common;
using Microsoft.Extensions.Logging;
using ProjectGym.BusinessLogic.Comman;
using ProjectGym.BusinessLogic.Realtime;
using ProjectGym.BusinessLogic.Mapping;
using ProjectGym.BusinessLogic.ViewModel.Session;
using ProjectGym.DataAccess.QueryService;
using ProjectGym.DataAccess.Repositories;

namespace ProjectGym.BusinessLogic.Servies
{
    public class SessionService(
    ISessionQueryService sessionQueries,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    ILogger<SessionService> logger,
    IGymRealtimeNotifier realtimeNotifier) : ISessionService
    {
        public async Task<Result<IReadOnlyList<SessionIndexViewModel>>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation("Getting all sessions");

            var sessions = await sessionQueries.GetIndexItemAsync(cancellationToken);
            var items = sessions.ToIndexViewModelList(clock.UtcNow, ResolveStatus);

            logger.LogInformation(
                "Successfully retrieved {SessionsCount} sessions",
                items.Count);

            return Result<IReadOnlyList<SessionIndexViewModel>>.Success(items);
        }

        public async Task<Result<SessionDetailsViewModel>> GetDetailsById(
            int Id,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "Getting session details for SessionId: {SessionId}", Id);

            var session = await sessionQueries.GetDetailsItemAsync(
                id: Id,
                cancellationToken: cancellationToken);

            if (session is null)
            {
                logger.LogWarning(
                    "Session with ID {SessionId} was not found", Id);

                return Result<SessionDetailsViewModel>.Failure("Session not found.");
            }

            var status = ResolveStatus(session.StartTime, session.EndTime, clock.UtcNow);
            var viewModel = session.ToDetailsViewModel(status);

            logger.LogInformation(
                "Successfully retrieved session details for SessionId: {SessionId}", Id);

            return Result<SessionDetailsViewModel>.Success(viewModel);
        }

        public async Task<Result<IReadOnlyList<CategoryLookupItem>>> GetCategoriesAsync(
            CancellationToken cancellationToken)
        {
            logger.LogInformation("Getting all categories");

            var categories = await unitOfWork.Categories.GetAllAsync(cancellationToken);

            if (categories is null)
            {
                logger.LogWarning("No categories were found");

                return Result<IReadOnlyList<CategoryLookupItem>>.Failure("Categories not found.");
            }

            var items = categories.ToCategoryLookupList();

            logger.LogInformation(
                "Successfully retrieved {CategoriesCount} categories",
                items.Count);

            return Result<IReadOnlyList<CategoryLookupItem>>.Success(items);
        }

        public async Task<Result<IReadOnlyList<TrainerLookupItem>>> TrainersByCategoryAsync(
            int categoryId,
            CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Getting trainers for CategoryId: {CategoryId}", categoryId);

            var category = await unitOfWork.Categories.GetByIdAsync(
                id: categoryId,
                cancellationToken: cancellationToken);

            if (category is null)
            {
                logger.LogWarning(
                    "Category with ID {CategoryId} was not found", categoryId);

                return Result<IReadOnlyList<TrainerLookupItem>>.Failure("Category not found.");
            }

            var trainers = await unitOfWork.Trainers.GetAllAsync(cancellationToken);
            var item = trainers.ToTrainerLookupList(category.Speciality);

            logger.LogInformation(
                "Successfully retrieved {TrainersCount} trainers for CategoryId: {CategoryId}",
                item.Count,
                categoryId);

            return Result<IReadOnlyList<TrainerLookupItem>>.Success(item);
        }

        public async Task<Result> CreateAsync(
            SessionCreateVeiwModel model,
            CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Creating session for TrainerId: {TrainerId}, CategoryId: {CategoryId}",
                model.TrainerId,
                model.CategoryId);

            var description = model.Description.Trim();

            var category = await unitOfWork.Categories.GetByIdAsync(
                id: model.CategoryId,
                cancellationToken: cancellationToken);

            if (category is null)
            {
                logger.LogWarning(
                    "Session creation failed: CategoryId {CategoryId} was not found",
                    model.CategoryId);

                return Result.Failure("Select category is invalid", nameof(model.CategoryId));
            }

            var trainer = await unitOfWork.Trainers.GetByIdAsync(
                id: model.TrainerId,
                cancellationToken: cancellationToken);

            if (trainer is null)
            {
                logger.LogWarning(
                    "Session creation failed: TrainerId {TrainerId} was not found",
                    model.TrainerId);

                return Result.Failure("Select trainer is invalid", nameof(model.TrainerId));
            }

            if (trainer.Speciality != category.Speciality)
            {
                logger.LogWarning(
                    "Session creation failed: TrainerId {TrainerId} is not qualified for CategoryId {CategoryId}",
                    model.TrainerId,
                    model.CategoryId);

                return Result.Failure(
                    "trainer not Qualified for this category",
                    nameof(model.TrainerId));
            }

            if (await unitOfWork.Sessions.HasOverlappingSessionAsync(
                model.TrainerId,
                model.StartTime,
                model.EndTime,
                cancellationToken: cancellationToken))
            {
                logger.LogWarning(
                    "Session creation failed: TrainerId {TrainerId} has an overlapping session",
                    model.TrainerId);

                return Result.Failure(
                    "The selected trainer already has another session during this time.",
                    nameof(model.TrainerId));
            }

            var session = model.ToEntity(description);

            await unitOfWork.Sessions.AddAsync(session, cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);
            await realtimeNotifier.ScheduleChangedAsync(cancellationToken);
            await realtimeNotifier.DashboardChangedAsync(cancellationToken);

            logger.LogInformation(
                "Session with ID {SessionId} was created successfully",
                session.Id);

            return Result.Success();
        }

        // Get For Edit ById
        public async Task<Result<EditSessionViewModel>> GetForEditById(
            int id,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "Getting session for edit. SessionId: {SessionId}", id);

            var session = await unitOfWork.Sessions.GetDetailsByIdAsync(
                id,
                cancellationToken: cancellationToken,
                includes: [s => s.Category]);

            if (session is null)
            {
                logger.LogWarning(
                    "Get for edit failed: SessionId {SessionId} was not found", id);

                return Result<EditSessionViewModel>.Failure("Session not found.");
            }

            if (ResolveStatus(session.StartTime, session.EndTime, clock.UtcNow)
                != SessionStatus.Upcoming)
            {
                logger.LogWarning(
                    "Edit session failed: SessionId {SessionId} is not upcoming", id);

                return Result<EditSessionViewModel>.Failure("Can not Edit Session");
            }

            var item = session.ToEditViewModel();

            logger.LogInformation(
                "Successfully retrieved session for edit. SessionId: {SessionId}", id);

            return Result<EditSessionViewModel>.Success(item);
        }

        public async Task<Result> UpdateAsync(
            int id,
            EditSessionViewModel model,
            CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Updating Session with ID {SessionId}", id);

            if (id != model.Id)
            {
                logger.LogWarning(
                    "Session update failed: Route ID {SessionId} does not match Model ID {ModelId}",
                    id,
                    model.Id);

                return Result.Failure("Session is invalid", nameof(model.Id));
            }

            if (model.EndTime <= model.StartTime)
            {
                logger.LogWarning(
                    "Session update failed: Invalid time range for SessionId {SessionId}",
                    id);

                return Result.Failure(
                    "End Date & Time must be later than Start Date & Time.",
                    nameof(model.EndTime));
            }

            var session = await unitOfWork.Sessions.GetDetailsByIdAsync(
                id,
                includes: [s => s.Category],
                cancellationToken: cancellationToken);

            if (session is null)
            {
                logger.LogWarning(
                    "Session update failed: SessionId {SessionId} was not found", id);

                return Result.Failure("Session is invalid", nameof(model.CategoryId));
            }

            if (ResolveStatus(session.StartTime, session.EndTime, clock.UtcNow)
                != SessionStatus.Upcoming)
            {
                logger.LogWarning(
                    "Session update failed: SessionId {SessionId} is not upcoming", id);

                return Result.Failure("Can not Edit Session");
            }

            if (session.CategoryId != model.CategoryId)
            {
                logger.LogWarning(
                    "Session update failed: Category cannot be changed for SessionId {SessionId}",
                    id);

                return Result.Failure("Session Category is invalid", nameof(model.CategoryId));
            }

            var trainer = await unitOfWork.Trainers.GetByIdAsync(
                id: model.TrainerId,
                cancellationToken: cancellationToken);

            if (trainer is null)
            {
                logger.LogWarning(
                    "Session update failed: TrainerId {TrainerId} was not found",
                    model.TrainerId);

                return Result.Failure("Select trainer is invalid", nameof(model.TrainerId));
            }

            if (trainer.Speciality != session.Category.Speciality)
            {
                logger.LogWarning(
                    "Session update failed: TrainerId {TrainerId} is not qualified for SessionId {SessionId}",
                    model.TrainerId,
                    id);

                return Result.Failure(
                    "trainer not Qualified for this category",
                    nameof(model.TrainerId));
            }

            if (await unitOfWork.Sessions.HasOverlappingSessionAsync(
                model.TrainerId,
                model.StartTime,
                model.EndTime,
                exculedSessionId: session.Id,
                cancellationToken: cancellationToken))
            {
                logger.LogWarning(
                    "Session update failed: TrainerId {TrainerId} has an overlapping Session. SessionId: {SessionId}",
                    model.TrainerId,
                    id);

                return Result.Failure(
                    "The selected trainer already has another Session during this time.",
                    nameof(model.TrainerId));
            }

            session.ApplyUpdate(model, model.Description.Trim());

            await unitOfWork.CommitAsync(cancellationToken);
            await realtimeNotifier.ScheduleChangedAsync(cancellationToken);
            await realtimeNotifier.DashboardChangedAsync(cancellationToken);

            logger.LogInformation(
                "Session with ID {SessionId} was updated successfully", id);

            return Result.Success();
        }

        public async Task<Result<DeleteSessionViewModel>> GetForDeleteAsync(
            int id,
            CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Getting Session for delete. SessionId: {SessionId}", id);

            var detailsResult = await GetDetailsById(id, cancellationToken);

            if (detailsResult.IsFailure)
            {
                logger.LogWarning(
                    "Get for delete failed: SessionId {SessionId} was not found", id);

                return Result<DeleteSessionViewModel>.Failure("Session not found");
            }

            var itemDelete = detailsResult.Value.ToDeleteViewModel();

            logger.LogInformation(
                "Successfully retrieved Session for delete. SessionId: {SessionId}", id);

            return Result<DeleteSessionViewModel>.Success(itemDelete);
        }

        public async Task<Result> DeleteAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            logger.LogInformation(
                "Deleting session with ID {SessionId}", id);

            var session = await unitOfWork.Sessions.GetDetailsByIdAsync(
                id,
                includes: [s => s.Bookings],
                cancellationToken: cancellationToken);

            if (session is null)
            {
                logger.LogWarning(
                    "Session deletion failed: SessionId {SessionId} was not found", id);

                return Result.Failure("Session not found");
            }

            if (ResolveStatus(session.StartTime, session.EndTime, clock.UtcNow)
                != SessionStatus.Upcoming)
            {
                logger.LogWarning(
                    "Session deletion failed: SessionId {SessionId} is not upcoming", id);

                return Result.Failure("Can not Delete Session");
            }

            if (session.Bookings.Count > 0)
            {
                logger.LogWarning(
                    "Session deletion failed: SessionId {SessionId} has {BookingsCount} bookings",
                    id,
                    session.Bookings.Count);

                return Result.Failure("Can not Delete Session");
            }

            await unitOfWork.Sessions.SoftDeleteAsync(session, cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);
            await realtimeNotifier.ScheduleChangedAsync(cancellationToken);
            await realtimeNotifier.DashboardChangedAsync(cancellationToken);

            logger.LogInformation(
                "Session with ID {SessionId} was deleted successfully", id);

            return Result.Success();
        }

        // Resolve Status
        private static SessionStatus ResolveStatus(
            DateTime startDate,
            DateTime endDate,
            DateTime utcNow)
        {
            if (utcNow < startDate)
                return SessionStatus.Upcoming;

            if (utcNow <= endDate)
                return SessionStatus.Ongoing;

            return SessionStatus.Completed;
        }
    }

}


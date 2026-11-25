using ProjectGym.BusinessLogic.ViewModel.Session;
using ProjectGym.DataAccess.Entities;
using ProjectGym.DataAccess.Enums;
using ProjectGym.DataAccess.QueryService.Dtos;

namespace ProjectGym.BusinessLogic.Mapping;

public static class SessionMappingExtensions
{
    public static SessionIndexViewModel ToIndexViewModel(
        this SessionIndexViewModelQueryService item,
        SessionStatus status)
    {
        return new SessionIndexViewModel
        {
            Id = item.Id,
            Speciality = item.Speciality,
            Description = item.Description,
            TrainerName = item.TrainerName,
            StartTime = item.StartTime,
            EndTime = item.EndTime,
            Capacity = item.Capacity,
            BookedCount = item.BookedCount,
            Status = status
        };
    }

    public static List<SessionIndexViewModel> ToIndexViewModelList(
        this IEnumerable<SessionIndexViewModelQueryService> items,
        DateTime utcNow,
        Func<DateTime, DateTime, DateTime, SessionStatus> resolveStatus)
    {
        return items
            .Select(s => s.ToIndexViewModel(resolveStatus(s.StartTime, s.EndTime, utcNow)))
            .ToList();
    }

    public static SessionDetailsViewModel ToDetailsViewModel(
        this SessionDetailsViewModelQueryService item,
        SessionStatus status)
    {
        return new SessionDetailsViewModel
        {
            Id = item.Id,
            Speciality = item.Speciality,
            Description = item.Description,
            TrainerName = item.TrainerName,
            StartTime = item.StartTime,
            EndTime = item.EndTime,
            MaxCapacity = item.Capacity,
            BookedCount = item.BookedCount,
            Status = status,
            CategoryName = item.CategoryName
        };
    }

    public static CategoryLookupItem ToLookupItem(this Category category)
    {
        return new CategoryLookupItem
        {
            Id = category.Id,
            Name = category.Name
        };
    }

    public static List<CategoryLookupItem> ToCategoryLookupList(this IEnumerable<Category> categories)
    {
        return categories
            .OrderBy(c => c.Name)
            .Select(c => c.ToLookupItem())
            .ToList();
    }

    public static TrainerLookupItem ToTrainerLookupItem(this Trainer trainer)
    {
        return new TrainerLookupItem
        {
            Id = trainer.Id,
            Name = trainer.Name
        };
    }

    public static List<TrainerLookupItem> ToTrainerLookupList(
        this IEnumerable<Trainer> trainers,
        Speciality speciality)
    {
        return trainers
            .Where(t => t.Speciality == speciality)
            .OrderBy(t => t.Name)
            .Select(t => t.ToTrainerLookupItem())
            .ToList();
    }

    public static Session ToEntity(
        this SessionCreateVeiwModel model,
        string trimmedDescription)
    {
        return new Session
        {
            Description = trimmedDescription,
            Capacity = model.Capacity,
            StartTime = model.StartTime,
            EndTime = model.EndTime,
            TrainerId = model.TrainerId,
            CategoryId = model.CategoryId
        };
    }

    public static EditSessionViewModel ToEditViewModel(this Session session)
    {
        return new EditSessionViewModel
        {
            Id = session.Id,
            Description = session.Description,
            StartTime = session.StartTime,
            EndTime = session.EndTime,
            TrainerId = session.TrainerId,
            CategoryId = session.CategoryId
        };
    }

    public static void ApplyUpdate(
        this Session session,
        EditSessionViewModel model,
        string trimmedDescription)
    {
        session.Description = trimmedDescription;
        session.StartTime = model.StartTime;
        session.EndTime = model.EndTime;
        session.TrainerId = model.TrainerId;
        session.CategoryId = model.CategoryId;
    }

    public static DeleteSessionViewModel ToDeleteViewModel(this SessionDetailsViewModel details)
    {
        return new DeleteSessionViewModel
        {
            Id = details.Id,
            CategoryName = details.CategoryName,
            TrainerName = details.TrainerName,
            Capacity = details.Capacity,
            Description = details.Description,
            EndTime = $"{details.EndTime:t}",
            StartTime = $"{details.StartTime:t}"
        };
    }
}
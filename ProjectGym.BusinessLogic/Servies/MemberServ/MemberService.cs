

using AutoMapper;
using Gymy.BusinessLogic.Common;
using Microsoft.Extensions.Logging;
using ProjectGym.BusinessLogic.Attachment;
using ProjectGym.BusinessLogic.Comman;
using ProjectGym.BusinessLogic.Servies.Member;
using ProjectGym.BusinessLogic.ViewModel.HeathRecord;
using ProjectGym.BusinessLogic.ViewModel.Members;
using ProjectGym.BusinessLogic.ViewModel.Session;
using ProjectGym.DataAccess.Entities;
using ProjectGym.DataAccess.Entities.ValueObjects;
using ProjectGym.DataAccess.Repositories;

public class MemberService(IUnitOfWork unitOfWork,
    IMapper mapper,
    IDateTimeProvider clock,
    IAttachmentService attachmentService,
    ILogger<MemberService> logger) : IMemberService
{
    public async Task<Result> CreateAsync(CreateMemberViewModel model, CancellationToken cancellationToken = default)
    {
        var email = model.Email.Trim().ToLower();
        var name = model.Name.Trim();
        var phone = model.Phone.Trim();

        logger.LogInformation("Attempting to create Member");

        if (await unitOfWork.Members.IsEmailTakenAsync(email: email, cancellationToken: cancellationToken))
        {
            logger.LogWarning("Create Member failed: email is already taken");
            return Result.Failure("A Member with this email already exists.", nameof(model.Email));
        }

        if (await unitOfWork.Members.IsPhoneTakenAsync(phone: phone, cancellationToken: cancellationToken))
        {
            logger.LogWarning("Create Member failed: phone number is already taken");
            return Result.Failure("A Member with this phone number already exists.", nameof(model.Phone));
        }

        if (model.Gender is null)
        {
            logger.LogWarning("Create Member failed: invalid gender selection");
            return Result.Failure("Invalid gender selection.", nameof(model.Gender));
        }

        if (model.HealthRecord.BloodType is null)
        {
            logger.LogWarning("Create Member failed: invalid blood type selection");
            return Result.Failure("Invalid blood type selection.");
        }

        var member = mapper.Map<Member>(model);
        if (model.Photo is { Length: > 0 })
        {
            var saveResult = await attachmentService.SaveAsync(model.Photo,
                AttachmentCategories.Members, cancellationToken);

            if (saveResult.IsFailure)
            {
                logger.LogWarning("Member creation failed while saving the profile image: {Error}", saveResult.Error);
                return Result.Failure(saveResult.Error ?? "Cannot save the image");
            }
            member.ImageUrl = saveResult.Value;
        }

        await unitOfWork.Members.AddAsync(member, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);
        logger.LogInformation("Member with ID {MemberId} was created successfully", member.Id);

        return Result.Success();

    }
    public async Task<Result<IReadOnlyList<MemberIndexViewModel>>> GetAllAsync(CancellationToken cancellationToken)
    {
        var members = await unitOfWork.Members.GetAllAsync(cancellationToken);

        logger.LogDebug("Load {Count} members", members.Count);

        return Result<IReadOnlyList<MemberIndexViewModel>>.Success(
            mapper.Map<IReadOnlyList<MemberIndexViewModel>>(members));
    }

    public async Task<Result<MemberDetailsViewModel>> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var member = await unitOfWork.Members.GetWithMemberShipAsyncById(
            today: clock.Today,
            id: id,
            cancellationToken: cancellationToken
            );

        if (member is null)
        {
            logger.LogWarning("Member with ID {MemberId} was not found", id);
            return Result<MemberDetailsViewModel>.Failure("Member not Found", nameof(id));
        }
        var activeMemberShip =
            member
            .MemberShips
            .FirstOrDefault();
        return Result<MemberDetailsViewModel>.Success(mapper.Map<MemberDetailsViewModel>(member));
    }
    // Health Record
    public async Task<Result<HealthRecordViewModel>> GetHealthRecordAsync(int id, CancellationToken cancellationToken = default)
    {
        var member = await unitOfWork.Members.GetHealthRecordsyncById(id, cancellationToken);
        if (member == null || member.HealthRecord == null)
        {
            logger.LogWarning("Health record not found for Member ID {MemberId}", id);
            return Result<HealthRecordViewModel>.Failure("Dosenot exist");
        }
        var viewModel = mapper.Map<HealthRecordViewModel>(member.HealthRecord);
        var formattedBloodType = BloodTypeExtensions.ToDisplayBloodType(member.HealthRecord.BloodType);

        logger.LogInformation("Health record loaded for Member ID {MemberId} with blood type {BloodType}",
            id, formattedBloodType);

        return Result<HealthRecordViewModel>.Success(viewModel);
    }

    // Get Data To Edit
    public async Task<Result<EditMemberViewModel>> GetForUpdateAsync(int id, CancellationToken cancellationToken)
    {
        var member = await unitOfWork.Members.GetByIdAsync(id, cancellationToken);

        if (member is null)
        {
            logger.LogWarning("GetForUpdate failed: Member with ID {MemberId} not found", id);
            return Result<EditMemberViewModel>.Failure("Member is not Found", nameof(id));
        }

        return Result<EditMemberViewModel>.Success(mapper.Map<EditMemberViewModel>(member));
    }
    // Post Update
    public async Task<Result> UpdateAsync(int id, EditMemberViewModel model, CancellationToken cancellationToken)
    {
        var member = await unitOfWork.Members.GetByIdAsync(id, cancellationToken);
        if (member is null)
        {
            logger.LogWarning("Update failed: Member with ID {MemberId} not found", id);
            return Result.Failure("Member not found.");
        }
        if (member.Name != model.Name)
        {
            logger.LogWarning("Update failed for Member ID {MemberId}: changing the member name is not allowed", id);
            return Result.Failure("Name cannot be changed", nameof(model.Name));

        }

        var email = model.Email.Trim().ToLowerInvariant();
        var phone = model.Phone.Trim();
        var emailChanged = !string.Equals(member.Email, email, StringComparison.OrdinalIgnoreCase);
        var phoneChanged = !string.Equals(member.Phone, phone, StringComparison.Ordinal);
        if (await unitOfWork.Members.IsEmailTakenAsync(email, excludeId: id))
        {
            logger.LogWarning("Update failed for Member ID {MemberId}: email is already taken", id);
            return Result.Failure("A Member with this email already exists.", nameof(model.Email));
        }
        if (await unitOfWork.Members.IsPhoneTakenAsync(phone, excludeId: id))
        {
            logger.LogWarning("Update failed for Member ID {MemberId}: phone number is already taken", id);
            return Result.Failure("A Member with this phone number already exists.", nameof(model.Phone));
        }
        member.Email = email;
        member.Phone = phone;
        member.Address = new Address
        {
            BuildingNumber = model.BuildingNumber,
            City = model.City.Trim(),
            Street = model.Street.Trim()

        };

        await unitOfWork.CommitAsync(cancellationToken);
        logger.LogInformation("Member with ID {MemberId} was updated. EmailChanged={EmailChanged}, PhoneChanged={PhoneChanged}, AddressChanged=true",
            id, emailChanged, phoneChanged);
        return Result.Success();
    }

    public async Task<Result<MemberDeleteViewModel>> GetForDeleteAsync(int id, CancellationToken cancellationToken)
    {
        Result<MemberDetailsViewModel>? detailsResult = await GetByIdAsync(id, cancellationToken);

        if (detailsResult.IsFailure)
        {
            logger.LogWarning("GetForDelete failed for Member ID {MemberId}: {Error}", id, detailsResult.Error);
            return Result<MemberDeleteViewModel>.Failure(detailsResult.Error!, detailsResult.Errorkey);
        }
        var details = detailsResult.Value!;

        return Result<MemberDeleteViewModel>.Success(mapper.Map<MemberDeleteViewModel>(detailsResult.Value));
    }


    // Post Delete Member 
    public async Task<Result> DeleteAsync(int id,
        CancellationToken cancellationToken)
    {
        var member = await unitOfWork.Members.GetDetailsByIdAsync(id,
            includes: [m => m.Bookings, m => m.HealthRecord],
           cancellationToken: cancellationToken);


        if (member is null)
        {
            logger.LogWarning("Delete failed: Member with ID {MemberId} not found", id);
            return Result.Failure("Member not found", nameof(id));
        }

        if (await unitOfWork.Members.HasUpCommingBookingAsync(id, clock.UtcNow, cancellationToken: cancellationToken))
        {
            logger.LogWarning("Delete blocked for Member ID {MemberId}: Member has upcoming bookings", id);
            return Result.Failure("Member Has a Session");
        }
        if (!string.IsNullOrEmpty(member.ImageUrl))
        {
            await attachmentService.DeleteAsync(member.ImageUrl!);
        }

        await unitOfWork.Members.SoftDeleteAsync(member, cancellationToken);

        if (member.HealthRecord is not null)
        {
            await unitOfWork.HealthRecords.SoftDeleteAsync(member.HealthRecord, cancellationToken);
            logger.LogDebug("Soft-deleted health record for Member ID {MemberId}", id);
        }

        await unitOfWork.CommitAsync(cancellationToken);

        logger.LogInformation("Member with ID {MemberId} soft-deleted successfully", id);
        return Result.Success();

    }
}

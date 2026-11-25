using System.ComponentModel.DataAnnotations;

namespace ProjectGym.BusinessLogic.ViewModel.Session
{
    public class SessionCreateVeiwModel : IValidatableObject
    {
        [Required(ErrorMessage = "Category is required")]
        [Display(Name = "Category")]
        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Trainer is required")]
        [Display(Name = "Trainer")]
        [Range(1, int.MaxValue)]
        public int TrainerId { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [Display(Name = "Description")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Capacity is required")]
        [Range(1, 30, ErrorMessage = "Capacity must be a positive integer")]
        public int Capacity { get; set; } = 25;
        [Required(ErrorMessage = "Start Date & Time is required")]
        [Display(Name = "Start Date & Time")]
        [DataType(DataType.DateTime)]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "End Date & Time is required")]
        [Display(Name = "End Date & Time")]
        [DataType(DataType.DateTime)]
        public DateTime EndTime { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartTime <= DateTime.Now)
            {
                yield return new ValidationResult(
                    "Start Date & Time must be in the future.",
                    new[] { nameof(StartTime) });
            }

            if (EndTime <= StartTime)
            {
                yield return new ValidationResult(
                    "End Date & Time must be later than Start Date & Time.",
                    new[] { nameof(EndTime) });
            }
        }
        public IReadOnlyList<CategoryLookupItem> Categories { get; set; } = Array.Empty<CategoryLookupItem>();
        public IReadOnlyList<TrainerLookupItem> Trainers { get; set; } = Array.Empty<TrainerLookupItem>();

    }
    public sealed class CategoryLookupItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }

    public sealed class TrainerLookupItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }
}

namespace ProjectGym.BusinessLogic.ViewModel.Trainers;

public class TrainerIndexViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string? PhotoUrl { get; set; }
    public string Specialties { get; set; } = null!;
}

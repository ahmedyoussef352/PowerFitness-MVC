namespace ProjectGym.BusinessLogic.ViewModel.Trainers
{
    public class DeleteTrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        //public string? PhotoUrl { get; set; }
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string DateOfBirth { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Specialties { get; set; } = null!;
    }
}

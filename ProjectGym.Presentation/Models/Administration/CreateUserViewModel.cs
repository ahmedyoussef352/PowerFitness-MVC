using System.ComponentModel.DataAnnotations;

namespace ProjectGym.Presentation.Models.Administration;

public sealed class CreateUserViewModel
{
    [Required, StringLength(120)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = "user@gym.com";

    [Required, DataType(DataType.Password), MinLength(8)]
    public string Password { get; set; } = string.Empty;
}

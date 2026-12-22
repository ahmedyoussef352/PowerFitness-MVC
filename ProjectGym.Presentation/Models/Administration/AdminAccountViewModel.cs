using System.ComponentModel.DataAnnotations;

namespace ProjectGym.Presentation.Models.Administration;

public sealed class CreateAdminViewModel
{
    [Required, StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = "admin@gym.com";

    [Required, DataType(DataType.Password), MinLength(8)]
    public string Password { get; set; } = string.Empty;
}

public sealed class AdminAccountViewModel
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

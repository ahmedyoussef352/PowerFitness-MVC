using ProjectGym.DataAccess.Enums;

namespace ProjectGym.DataAccess.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; } = null!;

    public Speciality Speciality { get; set; }
    public ICollection<Session> Sessions { get; set; } = [];
}

using ProjectGym.DataAccess.Enums;

namespace ProjectGym.BusinessLogic.ViewModel.Session;

public static class BloodTypeExtensions
{
    public static string ToDisplayBloodType(this BloodType bloodType) => bloodType switch
    {
        BloodType.APositive => "A+",
        BloodType.ANegative => "A-",
        BloodType.BPositive => "B+",
        BloodType.BNegative => "B-",
        BloodType.ABPositive => "AB+",
        BloodType.ABNegative => "AB-",
        BloodType.OPositive => "O+",
        BloodType.ONegative => "O-",
        _ => bloodType.ToString()
    };
}



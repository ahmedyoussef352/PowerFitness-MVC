using ProjectGym.BusinessLogic.ViewModel.Plans;
using ProjectGym.DataAccess.Entities;

namespace ProjectGym.BusinessLogic.Mapping
{
    public static class PlanMappingExtention
    {
        public static PlanViewModel ToPlanViewModel(this Plan plan)
        {
            return new PlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                IsActive = plan.IsActive
            };
        }

        public static EditPlanViewModel ToEditPlanViewModel(this Plan plan)
        {
            return new EditPlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
        }
    }
}

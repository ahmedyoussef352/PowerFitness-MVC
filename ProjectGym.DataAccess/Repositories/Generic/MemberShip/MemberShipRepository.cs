using ProjectGym.DataAccess.Data.Contexts;
using ProjectGym.DataAccess.Entities;

namespace ProjectGym.DataAccess.Repositories;

public class MemberShipRepository(GymDbContext dbContext) :
Repository<MemberShip>(dbContext), IMemberShipRepository
{

}

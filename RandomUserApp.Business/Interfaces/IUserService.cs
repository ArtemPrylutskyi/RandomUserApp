using RandomUserApp.Domain;

namespace RandomUserApp.Business.Interfaces
{
    public interface IUserService
    {
        User GetRandomUser();
    }
}
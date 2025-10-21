using Bogus;
using RandomUserApp.Business.Interfaces;
using RandomUserApp.Domain;

namespace RandomUserApp.Business.Services
{
    public class UserService : IUserService
    {
        public User GetRandomUser()
        {
            
            var userFaker = new Faker<User>()
                .RuleFor(u => u.Id, f => Guid.NewGuid())
                .RuleFor(u => u.FirstName, f => f.Name.FirstName())
                .RuleFor(u => u.LastName, f => f.Name.LastName())
                .RuleFor(u => u.UserName, (f, u) => f.Internet.UserName(u.FirstName, u.LastName))
                .RuleFor(u => u.Email, (f, u) => f.Internet.Email(u.FirstName, u.LastName))
                .RuleFor(u => u.PhoneNumber, f => f.Phone.PhoneNumber());

           
            User randomUser = userFaker.Generate();

            return randomUser;
        }
    }
}
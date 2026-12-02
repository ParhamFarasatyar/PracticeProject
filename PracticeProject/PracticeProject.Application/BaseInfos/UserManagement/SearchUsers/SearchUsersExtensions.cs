using System.Linq;
using PracticeProject.Domain.BaseInfo.Persons;
using PracticeProject.Domain.BaseInfo.Users;

namespace PracticeProject.Application.BaseInfos.UserManagement.SearchUsers;

public static class SearchUsersExtensions
{
    public static IQueryable<User> FilterByEmail(this IQueryable<User> items, string[] keywords)
    {
        return items.Where(i => 
        keywords.Any(keyword => 
        i.Email.Contains(keyword)));
    }

    public static IQueryable<User> FilterByPerson(this IQueryable<User> items, IQueryable<Person> persons)
    {
        return from user in items
            join person in persons
                on user.PersonId equals person.Id
            select user;
    }
}
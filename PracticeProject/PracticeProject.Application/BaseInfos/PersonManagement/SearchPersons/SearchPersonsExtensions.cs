using System.Linq;
using PracticeProject.Domain.BaseInfo.Persons;

namespace PracticeProject.Application.BaseInfos.PersonManagement.SearchPersons;

public static class SearchPersonsExtensions
{
    public static IQueryable<Person> FilterByName(this IQueryable<Person> items, string[] keywords)
    {
        return items.Where(i =>
        keywords.Any(keyword =>
        i.FirstName.Contains(keyword) ||
        i.LastName.Contains(keyword)));
    }
}
using System.Linq;
using PracticeProject.Application;
using PracticeProject.Application.BaseInfos.Extensions;
using PracticeProject.Application.BaseInfos.PersonManagement.SearchPersons;
using PracticeProject.Domain.BaseInfo.Persons;

namespace PracticeProject.Persistence.DataAccess.BaseInfos.PersonManagement;

public class SearchPersons(IDb db) : ISearchPersons
{
    public IQueryable<Person> Respond(ISearchPersons.Request request = null)
    {
        return Respond(request, db.Query<Person>());
    }

    private IQueryable<Person> Respond(ISearchPersons.Request request, IQueryable<Person> items)
    {
        if (request == null)
            return items;

        if (request.Id.HasValue)
            items = items.FilterById(request.Id);

        if (request.Keywords is not null)
            items = items.Where(i => 
            request.Keywords.Any(keyword =>
            i.FirstName.Contains(keyword) ||
            i.LastName.Contains(keyword)));

        return items;
    }
}
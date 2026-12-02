using System.Linq;
using PracticeProject.Application.BaseInfos.PersonManagement.SearchPersons;
using PracticeProject.Domain.BaseInfo.Users;

namespace PracticeProject.Application.BaseInfos.UserManagement.SearchUsers;

public interface ISearchUsers
{
    IQueryable<User> Respond(Request request = null);

    public class Request
    {
        public int? Id { get; set; }
        public string Email { get; set; }
        public string[] KeyWords { get; set; }
        public ISearchPersons.Request PersonRequest { get; set; }
    }
}
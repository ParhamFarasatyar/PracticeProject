using System.Linq;
using PracticeProject.Domain.SystemManagement.Logs;

namespace PracticeProject.Application.SystemManagement.LogManagement.GetLogs;

public interface IGetLogs
{
    IQueryable<Log> Execute();
}
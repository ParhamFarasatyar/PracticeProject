using PracticeProject.Domain.BaseInfo.Logs;
using System.Linq;

namespace PracticeProject.Application.BaseInfos.LogManagement.GetLogs;

public interface IGetLogs
{
    IQueryable<Log> Execute();
}

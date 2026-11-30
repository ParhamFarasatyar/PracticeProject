using System.Linq;
using PracticeProject.Domain.BaseInfo.Logs;

namespace PracticeProject.Application.BaseInfos.LogManagement.GetLogs;

public class GetLogs(ILogDataAccess logDataAccess) : IGetLogs
{
    public IQueryable<Log> Execute()
    {
        return logDataAccess.GetLogs();
    }
}
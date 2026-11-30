using PracticeProject.Domain.BaseInfo.Logs;
using System.Linq;

namespace PracticeProject.Application.BaseInfos.LogManagement.GetLogs;

public class GetLogs(ILogDataAccess logDataAccess) : IGetLogs
{
    public IQueryable<Log> Execute()
    {
        return logDataAccess.GetLogs();
    }
}

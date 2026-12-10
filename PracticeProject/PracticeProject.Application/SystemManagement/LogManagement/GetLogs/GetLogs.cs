using System.Linq;
using PracticeProject.Application.BaseInfos;
using PracticeProject.Domain.SystemManagement.Logs;

namespace PracticeProject.Application.SystemManagement.LogManagement.GetLogs;

public class GetLogs(ILogDataAccess logDataAccess) : IGetLogs
{
    public IQueryable<Log> Respond()
    {
        return logDataAccess.GetLogs();
    }
}
using PracticeProject.Domain.BaseInfo.Logs;
using System.Linq;

namespace PracticeProject.Application.BaseInfos;

public interface ILogDataAccess
{
    void Create(Log log);
    IQueryable<Log> GetLogs();
}
using System.Linq;
using PracticeProject.Domain.BaseInfo.Logs;

namespace PracticeProject.Application.BaseInfos;

public interface ILogDataAccess
{
    void Create(Log log);
    IQueryable<Log> GetLogs();
}
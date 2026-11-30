using PracticeProject.Application;
using PracticeProject.Application.BaseInfos;
using PracticeProject.Domain.BaseInfo.Logs;
using System.Linq;

namespace PracticeProject.Persistence.DataAccess.BaseInfos.LogManagement;

public class LogDataAccess(IDb db) : ILogDataAccess
{
    public void Create(Log log)
    {
        db.Add(log);
    }

    public IQueryable<Log> GetLogs()
    {
        return db.Query<Log>();
    }
}
using System.Linq;
using PracticeProject.Application;
using PracticeProject.Application.BaseInfos;
using PracticeProject.Domain.SystemManagement.Logs;

namespace PracticeProject.Persistence.DataAccess.SystemManagement.LogManagement;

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
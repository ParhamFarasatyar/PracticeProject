using System.Linq;
using PracticeProject.Domain.BaseInfo.Logs;

namespace PracticeProject.Application.BaseInfos.LogManagement.GetLogs;

public interface IGetLogs
{
    IQueryable<Log> Execute();
}
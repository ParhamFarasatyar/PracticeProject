using PracticeProject.Domain.BaseInfo.Logs;
using System;
using System.Data;

namespace PracticeProject.Application.BaseInfos.LogManagement
{
    public class CreateLog(ILogDataAccess logDataAccess, IDb db) : ICreateLog
    {
        public void Execute(ICreateLog.Request request)
        {
            if (request is null)
                throw new NoNullAllowedException("Request cannot be null");

            Log log = new Log
            {
                Date = DateTime.UtcNow,
                Location = request.Location,
                Ip = request.Ip,
                Description = request.Description,
                ExceptionType = request.ExceptionType,
                StackTrace = request.StackTrace,
                RequestMethod = request.RequestMethod,
                UserId = request.UserId,
                UserAgent = request.UserAgent
            };

            logDataAccess.Create(log);
            db.SaveChanges();
        }
    }
}

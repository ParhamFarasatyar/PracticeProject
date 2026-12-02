using Autofac.Integration.Web;
using PracticeProject.Application.SystemManagement.LogManagement.CreateLog;
using PracticeProject.Domain.Exceptions;
using System;
using System.Diagnostics;
using System.Runtime.Remoting.Contexts;
using System.Web;

namespace EndPoint.WebForm.Helpers;

public static class ExceptionLoggers
{
    public static ICreateLog CreateLog { get; set; }
    public static void LogException(Exception exception)
    {
        try
        {
            var context = HttpContext.Current;

            if (context is null)
                return;

            int? userId = null;

            if (context.Session?["UserId"] is not null &&
                int.TryParse(context.Session["UserId"].ToString(), out var id))
                userId = id;

            CreateLog.Execute(new ICreateLog.Request
            {
                Location = context.Request.Url?.AbsolutePath,
                Ip = context.Request.UserHostAddress,
                Description = exception.Message,
                ExceptionType = exception.GetType().FullName,
                StackTrace = exception.ToString(),
                RequestMethod = context.Request.HttpMethod,
                UserId = userId,
                UserAgent = context.Request.UserAgent
            });
        }
        catch (AppException ex)
        {
            Trace.TraceError(ex.Message);
        }
        catch (Exception logException)
        {
            Trace.TraceError($"Failed to save application log: {logException}");
        }
    }
}
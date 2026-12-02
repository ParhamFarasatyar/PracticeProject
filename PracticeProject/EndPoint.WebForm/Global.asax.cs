using Autofac;
using Autofac.Integration.Web;
using PracticeProject.Application.SystemManagement.LogManagement.CreateLog;
using PracticeProject.Domain.Exceptions;
using System;
using System.Diagnostics;
using System.Runtime.Remoting.Contexts;
using System.Web;

namespace EndPoint.WebForm;

public class Global : HttpApplication, IContainerProviderAccessor
{
    private static IContainerProvider _containerProvider;

    public IContainerProvider ContainerProvider => _containerProvider;

    protected void Application_Start(object sender, EventArgs e)
    {
        var container = AutofacConfig.BuildContainer();

        _containerProvider = new ContainerProvider(container);
    }

    protected void Session_Start(object sender, EventArgs e)
    {
    }

    protected void Application_BeginRequest(object sender, EventArgs e)
    {
    }

    protected void Application_AuthenticateRequest(object sender, EventArgs e)
    {
    }

    protected void Application_Error(object sender, EventArgs e)
    {
        try
        {
            
            var exception = Server.GetLastError();

            if (exception is null)
                return;

            LogException(exception);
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

    private void LogException(Exception exception)
    {
        try
        {
            var context = HttpContext.Current;

            if (context is null)
                return;

            var createLog = ContainerProvider.RequestLifetime.Resolve<ICreateLog>();

            int? userId = null;

            if (context.Session?["UserId"] is not null &&
                int.TryParse(context.Session["UserId"].ToString(), out var id))
                userId = id;

            createLog.Execute(new ICreateLog.Request
            {
                Location = context.Request.Url?.AbsolutePath,
                Ip = context.Request.UserHostAddress,
                Description = exception.Message,
                ExceptionType = exception.GetType().FullName,
                StackTrace = exception.ToString(),
                RequestMethod = context.Request.HttpMethod,
                UserId = userId,
                UserAgent = Context.Request.UserAgent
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

    protected void Session_End(object sender, EventArgs e)
    {
    }

    protected void Application_End(object sender, EventArgs e)
    {
    }
}
using Autofac.Integration.Web;
using System;
using System.Diagnostics;
using System.Web;
using EndPoint.WebForm.Helpers;
using PracticeProject.Domain.Exceptions;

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

            ExceptionLoggers.LogException(exception);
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
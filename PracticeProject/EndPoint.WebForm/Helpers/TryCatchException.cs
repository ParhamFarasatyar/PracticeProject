using System;
using System.Web.UI.WebControls;
using EndPoint.WebForm.Extensions;
using PracticeProject.Domain.Exceptions;

namespace EndPoint.WebForm.Helpers;

public static class TryCatchException
{
    public static void Execute(Action action, Label label)
    {
        try
        {
            action();
        }
        catch (AppException ex)
        {
            label.ShowError(ex.Message);
        }
        catch (Exception ex)
        {
            label.ShowError("Something went wrong!\nTry again later.");
            ExceptionLoggers.LogException(ex);
        }
    }
}
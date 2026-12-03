using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using EndPoint.WebForm.Helpers;
using PracticeProject.Domain.Exceptions;

namespace EndPoint.WebForm.Extensions;

public static class PageExtensions
{
    public static void ExecuteSafely(this Page page, Action action, Label label)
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
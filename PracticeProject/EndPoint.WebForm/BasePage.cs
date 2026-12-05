using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using EndPoint.WebForm.Extensions;
using EndPoint.WebForm.Helpers;
using PracticeProject.Domain.Exceptions;

namespace EndPoint.WebForm;

public class BasePage : Page
{
    protected void TryCatchException(Action action, Label label)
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
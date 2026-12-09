using System;
using System.Linq;
using System.Web.UI;
using EndPoint.WebForm.Helpers;
using PracticeProject.Domain.Exceptions;

namespace EndPoint.WebForm;

public class BasePage : Page
{
    protected void TryCatchException(Action action, Page page)
    {
        try
        {
            action();
        }
        catch (AppException ex)
        {
            Toast.Error(page, ex.Message, 4000);
        }
    }
}
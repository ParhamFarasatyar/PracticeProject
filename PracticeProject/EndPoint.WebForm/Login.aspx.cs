using System;
using System.Drawing;
using System.Web.UI;
using EndPoint.WebForm.Helpers;
using PracticeProject.Application.BaseInfos.UserManagement.LoginUser;
using PracticeProject.Domain.BaseInfo.Users;
using PracticeProject.Domain.Exceptions;

namespace EndPoint.WebForm;

public partial class Login : Page
{
    public ILoginUser LoginUser { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
            return;

        try
        {
            var request = new ILoginUser.LoginUserRequest
            {
                Email = tboxEmail.Text.Trim().ToLower(),
                Password = tboxPassword.Text.Trim()
            };

            var user = LoginUser.Execute(request);

            Session["UserId"] = user.Id;
            Session["UserRole"] = user.Role;
            Session["UserFullName"] = user.Person.FirstName + " " + user.Person.LastName;
            Session["IsAuthenticated"] = true;

            if (user.Role == Role.Admin)
                Response.Redirect("./Administrator.aspx", false);

            else
                Response.Redirect("./Users.aspx", false);

            Context.ApplicationInstance.CompleteRequest();
            return;
        }
        catch (AppException ex)
        {
            lblMessage.ForeColor = Color.Red;
            lblMessage.Text = ex.Message;
        }
        catch (Exception ex)
        {
            lblMessage.ForeColor = Color.Red;
            lblMessage.Text = "Something went wrong!\nTry again later.";

            ExceptionLoggers.LogException(ex);
        }
    }
}
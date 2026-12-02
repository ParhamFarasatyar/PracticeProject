using System;
using System.Drawing;
using System.Web.UI;
using EndPoint.WebForm.Helpers;
using PracticeProject.Application.BaseInfos.UserManagement.CreateUser;
using PracticeProject.Domain.BaseInfo.Persons;
using PracticeProject.Domain.BaseInfo.Users;
using PracticeProject.Domain.Exceptions;

namespace EndPoint.WebForm;

public partial class Register : Page
{
    public ICreateUser CreateUserUseCase { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
            return;

        try
        {
            var request = new ICreateUser.Request
            {
                FirstName = tboxFirstName.Text.Trim(),
                LastName = tboxLastName.Text.Trim(),
                Age = Convert.ToInt32(tboxAge.Text.Trim()),
                Gender = (Gender)Convert.ToInt32(ddlGender.SelectedValue),
                Role = Role.User,
                Email = tboxEmail.Text.Trim().ToLower(),
                Password = tboxPassword.Text.Trim()
            };

            var createdUser = CreateUserUseCase.Execute(request);

            Session["UserId"] = createdUser.Id;
            Session["UserRole"] = createdUser.Role;
            Session["UserFullName"] = createdUser.Person.FirstName + " " + createdUser.Person.LastName;
            Session["IsAuthenticated"] = true;

            if (createdUser.Role == Role.User)
                Response.Redirect("./Users.aspx", false);
            else
                Response.Redirect("./Administrator.aspx", false);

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
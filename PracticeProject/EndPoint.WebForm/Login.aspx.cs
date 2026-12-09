using System;
using EndPoint.WebForm.Helpers;
using PracticeProject.Application.BaseInfos.UserManagement.LoginUser;
using PracticeProject.Domain.BaseInfo.Users;

namespace EndPoint.WebForm;

public partial class Login : BasePage
{
    public ILoginUser LoginUser { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Session["Toast.Message"] is string message)
            {
                Toast.Info(this, message, 4000);
                
                Session.Remove("Toast.Message");
            }
        }
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
            return;

        TryCatchException(() =>
        {
            var request = new ILoginUser.LoginUserRequest
            {
                Email = tboxEmail.Value,
                Password = tboxPassword.Value
            };

            var user = LoginUser.Execute(request);

            Session["UserId"] = user.Id;
            Session["UserRole"] = user.Role;
            Session["UserFullName"] = user.Person.FirstName + " " + user.Person.LastName;
            Session["IsAuthenticated"] = true;
            Session["Toast.Message"] = $"Welcome back {user.Person.FirstName}";
            Session["Toast.Type"] = MessageTypes.Info;

            if (user.Role == Role.Admin)
                Response.Redirect("./Administrator.aspx", false);

            else
                Response.Redirect("./Users.aspx", false);

            Context.ApplicationInstance.CompleteRequest();
        }, this);
    }
}
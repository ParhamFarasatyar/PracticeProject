using System;
using EndPoint.WebForm.Helpers;
using PracticeProject.Application.BaseInfos.UserManagement.CreateUser;
using PracticeProject.Domain.BaseInfo.Persons;
using PracticeProject.Domain.BaseInfo.Users;

namespace EndPoint.WebForm;

public partial class Register : BasePage
{
    public ICreateUser CreateUserUseCase { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
            return;

        TryCatchException(() =>
        {
            var request = new ICreateUser.Request
            {
                FirstName = tboxFirstName.Value,
                LastName = tboxLastName.Value,
                Age = tboxAge.Value,
                Gender = (Gender)Convert.ToInt32(ddlGender.SelectedValue),
                Role = Role.User,
                Email = tboxEmail.Value,
                Password = tboxPassword.Value
            };

            var createdUser = CreateUserUseCase.Execute(request);

            AuthCookie.Set(new CurrentUser
            {
                UserId = createdUser.Id,
                Role = createdUser.Role,
                FullName = createdUser.Person.FirstName + " " + createdUser.Person.LastName
            });

            Session["Toast.Message"] = $"Hi! Welcome to Practice Project {createdUser.Person.FirstName}";

            if (createdUser.Role == Role.User)
                Response.Redirect("./Users.aspx", false);
            else
                Response.Redirect("./Administrator.aspx", false);

            Context.ApplicationInstance.CompleteRequest();
        }, this);
    }
}
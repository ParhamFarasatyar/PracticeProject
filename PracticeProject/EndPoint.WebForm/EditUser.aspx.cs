using System;
using EndPoint.WebForm.Extensions;
using EndPoint.WebForm.Helpers;
using PracticeProject.Application.BaseInfos.UserManagement.GetUserById;
using PracticeProject.Application.BaseInfos.UserManagement.UpdateUser;
using PracticeProject.Domain.BaseInfo.Persons;
using PracticeProject.Domain.BaseInfo.Users;

namespace EndPoint.WebForm;

public partial class EditUser : AdminBasePage
{
    public IGetUserById GetUserById { get; set; }
    public IUpdateUser UpdateUser { get; set; }
    private int UserId => Request.QueryString.GetId();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
            return;
        
        TryCatchException(() =>
        {
            var user = GetUserById.Execute(UserId);

            tboxFirstName.Value = user.Person.FirstName;
            tboxLastName.Value = user.Person.LastName;
            tboxAge.Value = user.Person.Age;
            tboxEmail.Value = user.Email;
            tboxPassword.Value = user.Password;
        }, this);
    }

    protected void btnSubmit_Click(object sender, EventArgs e)
    {
        if (!Page.IsValid)
            return;

        TryCatchException(() =>
        {
            var request = new IUpdateUser.Request
            {
                Id = UserId,
                FirstName = string.IsNullOrWhiteSpace(tboxFirstName.Value) ? null : tboxFirstName.Value,
                LastName = string.IsNullOrWhiteSpace(tboxLastName.Value) ? null : tboxLastName.Value,
                Age = tboxAge.Value == 0 ? null : tboxAge.Value,
                Gender = ddlGender.SelectedValue == "" ? null : (Gender)Convert.ToInt32(ddlGender.SelectedValue),
                Role = ddlRole.SelectedValue == "" ? null : (Role)Convert.ToInt32(ddlRole.SelectedValue),
                Email = string.IsNullOrWhiteSpace(tboxEmail.Value) ? null : tboxEmail.Value,
                Password = string.IsNullOrWhiteSpace(tboxPassword.Value) ? null : tboxPassword.Value
            };

            if (request is
                {
                    FirstName: null,
                    LastName: null,
                    Age: null,
                    Gender: null,
                    Role: null,
                    Email: null,
                    Password: null
                })
            {
                Session["Toast.Message"] = "Nothing modified";
                Session["Toast.Type"] = MessageTypes.Info;
                Response.Redirect("./Administrator.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
            
            UpdateUser.Execute(request);

            Session["Toast.Message"] = "User modified";
            Session["Toast.Type"] = MessageTypes.Success;
            Response.Redirect("./Administrator.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }, this);
    }
}
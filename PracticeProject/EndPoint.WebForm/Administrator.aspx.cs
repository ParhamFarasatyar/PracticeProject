using System;
using System.Drawing;
using System.Linq;
using System.Web.UI.WebControls;
using EndPoint.WebForm.Extensions;
using EndPoint.WebForm.Helpers;
using PracticeProject.Application.BaseInfos.PersonManagement.SearchPersons;
using PracticeProject.Application.BaseInfos.UserManagement.DeleteUser;
using PracticeProject.Application.BaseInfos.UserManagement.GetUsersPage;
using PracticeProject.Application.BaseInfos.UserManagement.SearchUsers;

namespace EndPoint.WebForm;

public partial class Administrator : AdminBasePage
{
    public IDeleteUser DeleteUser { get; set; }
    public IGetUsersPage GetUsersPage { get; set; }

    private int CurrentPage
    {
        get => ViewState["CurrentPage"] is null ? 1 : (int)ViewState["CurrentPage"];
        set => ViewState["CurrentPage"] = value;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["Toast.Message"] is string message)
            {
                if (Session["Toast.Type"] is MessageTypes successType && successType is MessageTypes.Success)
                {
                    Toast.Success(this, message, 4000);
                
                    Session.Remove("Toast.Message");
                    Session.Remove("Toast.Type");
                }
                else if (Session["Toast.Type"] is MessageTypes infoType && infoType is MessageTypes.Info)
                {
                    Toast.Info(this, message, 4000);
                
                    Session.Remove("Toast.Message");
                    Session.Remove("Toast.Type");
                }
            }
            
            CurrentPage = 1;
            BindUsers();
        }
    }

    private void BindUsers(string keyword = null)
    {
        var response = GetUsersPage.Respond(new IGetUsersPage.Request
        {
            PageNumber = CurrentPage,
            SearchRequest = new ISearchUsers.Request
            {
                KeyWords = string.IsNullOrWhiteSpace(keyword) ? null : keyword.Split(' '),
                PersonRequest = string.IsNullOrWhiteSpace(tboxSearchFirstNameOrLastName.Value)
                    ? null
                    : new ISearchPersons.Request
                    {
                        Keywords = tboxSearchFirstNameOrLastName.Value.Split(' ')
                    }
            }
        });

        if (response is null)
        {
            Toast.Error(this, "Request failed.", 4000);
            return;
        }

        var resultList = response.Users.Select(i => new
        {
            i.Id,
            i.Email,
            i.Role,
            i.PersonId,
            i.Person.FirstName,
            i.Person.LastName,
            i.Person.Gender,
            i.Person.Age
        }).ToList();

        gvUsers.DataSource = resultList;
        gvUsers.DataBind();

        CurrentPage = response.CurrentPage;

        lblCurrentPage.Text = response.TotalPages == 0
            ? "Page 0 of 0"
            : $"Page {response.CurrentPage} of {response.TotalPages}";

        btnPrevious.Enabled = response.CurrentPage > 1;

        btnNext.Enabled = response.CurrentPage < response.TotalPages;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        CurrentPage = 1;
        BindUsers(tboxSearchEmail.Value);
    }

    protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        TryCatchException(() =>
        {
            switch (e.CommandName)
            {
                case "EditUser":
                    var userId = Convert.ToInt32(e.CommandArgument);

                    Response.Redirect($"./EditUser.aspx?id={userId}", false);
                    Context.ApplicationInstance.CompleteRequest();
                    return;

                case "DeleteUser":
                    var ids = e.CommandArgument.ToString().Split(',');
                    userId = Convert.ToInt32(ids[0]);
                    var personId = Convert.ToInt32(ids[1]);

                    DeleteUser.Execute(new IDeleteUser.Request
                    {
                        UserId = userId,
                        PersonId = personId
                    });

                    if (Convert.ToInt32(Session["UserId"]) == userId)
                    {
                        Session["UserId"] = null;
                        Session["UserRole"] = null;
                        Session["UserFullName"] = null;
                        Session["IsAuthenticated"] = false;
                        Response.Redirect("./Login.aspx", false);
                        Context.ApplicationInstance.CompleteRequest();
                    }

                    BindUsers();
                    Toast.Success(this, "User removed", 4000);
                    return;
            }
        }, this);
    }

    protected void btnAddUser_Click(object sender, EventArgs e)
    {
        Response.Redirect("./AddUser.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }

    protected void btnPrevious_Click(object sender, EventArgs e)
    {
        if (CurrentPage > 1)
        {
            CurrentPage--;
            BindUsers();
        }
    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        if (btnNext.Enabled)
        {
            CurrentPage++;
            BindUsers();
        }
    }
}
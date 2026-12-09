using System;
using System.IO;
using System.Web.UI;
using EndPoint.WebForm.Helpers;
using PracticeProject.Domain.BaseInfo.Users;

namespace EndPoint.WebForm.MasterPages;

public partial class MainMaster : MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ConfigureNavbar();
    }

    private void ConfigureNavbar()
    {
        var isAuthenticated =
            Session["IsAuthenticated"] is bool authenticated &&
            authenticated;

        Role? userRole = Session["UserRole"] is Role role
            ? role
            : null;

        var isAdmin = isAuthenticated && userRole == Role.Admin;
        var isUser = isAuthenticated && userRole == Role.User;

        phGuestNavbar.Visible = !isAuthenticated;
        phAdminNavbar.Visible = isAdmin;
        phUserNavbar.Visible = isUser;

        if (!isAuthenticated)
            return;

        var fullName = Session["UserFullName"]?.ToString() ?? "";

        if (isAdmin)
        {
            lblAdminFullName.Text = fullName;

            var currentPage =
                Path.GetFileName(Request.AppRelativeCurrentExecutionFilePath);

            if (currentPage.Equals(
                    "Logs.aspx",
                    StringComparison.OrdinalIgnoreCase))
            {
                hlAdminNavigation.Text = "Admin";
                hlAdminNavigation.NavigateUrl = "~/Administrator.aspx";
            }
            else
            {
                hlAdminNavigation.Text = "Logs";
                hlAdminNavigation.NavigateUrl = "~/Logs.aspx";
            }
        }
        else if (isUser)
        {
            lblUserFullName.Text = fullName;
        }
    }

    protected void btnMasterLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();

        Session["Toast.Message"] = "Hope to see you again";

        Response.Redirect("~/Login.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }
}
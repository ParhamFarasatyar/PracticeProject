using PracticeProject.Domain.BaseInfo.Users;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EndPoint.WebForm.MasterPages;

public partial class MainMaster : MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ConfigureNavbar();
    }

    private void ConfigureNavbar()
    {
        bool isAuthenticated =
            Session["IsAuthenticated"] is bool authenticated &&
            authenticated;

        Role? userRole = Session["UserRole"] is Role role
            ? role
            : null;

        bool isAdmin = isAuthenticated && userRole == Role.Admin;
        bool isUser = isAuthenticated && userRole == Role.User;

        phGuestNavbar.Visible = !isAuthenticated;
        phAdminNavbar.Visible = isAdmin;
        phUserNavbar.Visible = isUser;

        if (!isAuthenticated)
            return;

        string fullName = Session["UserFullName"]?.ToString() ?? "";

        if (isAdmin)
        {
            lblAdminFullName.Text = fullName;

            string currentPage =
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
            lblUserFullName.Text = fullName;
    }

    protected void btnMasterLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();

        Response.Redirect("~/Login.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }
}
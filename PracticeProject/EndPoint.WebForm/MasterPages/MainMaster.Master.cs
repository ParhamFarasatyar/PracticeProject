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
        bool isAdmin = Session["IsAuthenticated"] is bool authenticated &&
                authenticated &&
                Session["UserRole"] is Role role &&
                role == Role.Admin;

        phGuestNavbar.Visible = !isAdmin;
        phAdminNavbar.Visible = isAdmin;

        if (!isAdmin)
            return;

        lblAdminFullName.Text = Session["UserFullName"]?.ToString();
        string currentPage = Path.GetFileName(Request.AppRelativeCurrentExecutionFilePath);

        if (currentPage.Equals("Logs.aspx", StringComparison.OrdinalIgnoreCase))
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

    protected void btnMasterLogout_Click(object sender, EventArgs e)
    {
        Session.Clear();
        Session.Abandon();

        Response.Redirect("~/Login.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
    }
}
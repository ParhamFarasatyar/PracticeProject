using System;
using EndPoint.WebForm.Helpers;

namespace EndPoint.WebForm;

public partial class Users : UserBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Session["Toast.Message"] is string message)
            {
                Toast.Success(this, message);
                
                Session.Remove("Toast.Message");
            }
        }
    }

    protected void btnLogout_Click(object sender, EventArgs e)
    {
        Session["UserId"] = null;
        Session["UserRole"] = null;
        Session["UserFullName"] = null;
        Session["IsAuthenticated"] = false;

        Response.Redirect("./Login.aspx", false);
        Context.ApplicationInstance.CompleteRequest();
        return;
    }
}
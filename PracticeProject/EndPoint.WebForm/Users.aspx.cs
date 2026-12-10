using System;
using EndPoint.WebForm.Helpers;

namespace EndPoint.WebForm;

public partial class Users : UserBasePage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            SessionToast.ShowSessionMessage(this);
        }
    }
}
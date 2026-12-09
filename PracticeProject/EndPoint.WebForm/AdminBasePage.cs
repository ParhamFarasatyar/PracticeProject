using System;
using PracticeProject.Domain.BaseInfo.Users;

namespace EndPoint.WebForm;

public class AdminBasePage : BasePage
{
    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);

        RequireRole(Role.Admin);
    }
}

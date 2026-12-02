using System;
using System.Linq;
using System.Web.UI.WebControls;
using PracticeProject.Application.SystemManagement.LogManagement.GetLogs;

namespace EndPoint.WebForm;

public partial class Logs : AdminBasePage
{
    public IGetLogs GetLogs { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            LoadLogs();
    }

    private void LoadLogs()
    {
        var logs = GetLogs.Execute()
            .OrderByDescending(l => l.Date)
            .ToList();

        gvLogs.DataSource = logs;
        gvLogs.DataBind();

        lblLogsCount.Text = logs.Count.ToString();
    }

    protected void gvLogs_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName != "Details")
            return;

        if (!int.TryParse(e.CommandArgument.ToString(), out var id))
            return;

        var log = GetLogs.Execute()
            .FirstOrDefault(l => l.Id == id);

        if (log == null)
            return;

        litDescription.Text = Server.HtmlEncode(log.Description);
        litExceptionType.Text = Server.HtmlEncode(log.ExceptionType);
        litStackTrace.Text = Server.HtmlEncode(log.StackTrace);
        litUserAgent.Text = Server.HtmlEncode(log.UserAgent);

        pnlDetails.CssClass = "modal-overlay active";
    }

    protected void btnClose_Click(object sender, EventArgs e)
    {
        pnlDetails.CssClass = "modal-overlay";
    }
}
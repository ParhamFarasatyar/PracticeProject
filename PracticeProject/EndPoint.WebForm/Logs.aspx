<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Logs.aspx.cs" Inherits="EndPoint.WebForm.Logs" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Logs Page</title>
    <link href="./Assets/Styles/LogsStyle.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">

        <h1>Logs Page</h1>

        <div class="logs-card">

            <div class="logs-header">
                <div class="logs-count">
                    Total Logs:
                   
                    <asp:Label ID="lblLogsCount" runat="server" Text="0" />
                </div>
            </div>

            <div class="table-wrapper">

                <asp:GridView
                    ID="gvLogs"
                    runat="server"
                    AutoGenerateColumns="False"
                    CssClass="logs-grid"
                    GridLines="None"
                    DataKeyNames="Id"
                    EmptyDataText="No logs found."
                    OnRowCommand="gvLogs_RowCommand">

                    <Columns>
                        <asp:BoundField
                            DataField="Date"
                            HeaderText="Date"
                            DataFormatString="{0:yyyy-MM-dd HH:mm:ss}" />

                        <asp:BoundField DataField="ExceptionType" HeaderText="Exception Type" />

                        <asp:BoundField DataField="Location" HeaderText="Location" />

                        <asp:BoundField DataField="Ip" HeaderText="IP Address" />

                        <asp:BoundField DataField="RequestMethod" HeaderText="Method" />

                        <asp:BoundField DataField="UserId" HeaderText="User ID" />

                        <asp:TemplateField HeaderText="Details">
                            <ItemTemplate>
                                <asp:LinkButton
                                    ID="btnDetails"
                                    runat="server"
                                    CssClass="action-button detail-button"
                                    CommandName="Details"
                                    CommandArgument='<%# Eval("Id") %>'
                                    CausesValidation="false">
                                    View
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </asp:GridView>

            </div>
        </div>

        <asp:Panel
            ID="pnlDetails"
            runat="server"
            ClientIDMode="Static"
            CssClass="modal-overlay">

            <div class="modal">

                <div class="modal-header">
                    <h2>Log Details</h2>

                    <asp:LinkButton
                        ID="btnClose"
                        runat="server"
                        CssClass="close-button"
                        OnClick="btnClose_Click"
                        CausesValidation="false">
                        ×
                    </asp:LinkButton>
                </div>

                <div class="detail-item">
                    <label>Description</label>
                    <pre><asp:Literal ID="litDescription" runat="server" /></pre>
                </div>

                <div class="detail-item">
                    <label>Exception Type</label>
                    <pre><asp:Literal ID="litExceptionType" runat="server" /></pre>
                </div>

                <div class="detail-item">
                    <label>Stack Trace</label>
                    <pre><asp:Literal ID="litStackTrace" runat="server" /></pre>
                </div>

                <div class="detail-item">
                    <label>User Agent</label>
                    <pre><asp:Literal ID="litUserAgent" runat="server" /></pre>
                </div>

            </div>
        </asp:Panel>

    </form>
</body>
</html>

<%@ Control Language="C#" CodeBehind="~/Controls/StringTextBox.ascx.cs" Inherits="EndPoint.WebForm.Controls.StringTextBox" %>

<asp:TextBox ID="tboxInput" runat="server"></asp:TextBox>

<asp:RequiredFieldValidator 
    ID="rfvInput"
    runat="server"
    Display="Dynamic"
    ErrorMessage="Required field"
    ControlToValidate="tboxInput"
    ForeColor="Red"
    Enabled="False"></asp:RequiredFieldValidator>
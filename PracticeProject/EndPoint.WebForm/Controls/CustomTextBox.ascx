<%@ Control Language="C#" CodeBehind="CustomTextBox.ascx.cs" Inherits="EndPoint.WebForm.Controls.CustomTextBox" %>

<asp:TextBox ID="tboxInput" runat="server"></asp:TextBox>

<asp:RequiredFieldValidator 
    ID="rfvInput"
    runat="server"
    Display="Dynamic"
    ControlToValidate="tboxInput"
    ErrorMessage="This field is required"
    Enabled="False"></asp:RequiredFieldValidator>
    
<asp:RangeValidator 
    ID="rvInput"
    runat="server"
    Display="Dynamic"
    ControlToValidate="tboxInput"
    ErrorMessage="Out of range input"
    Enabled="False"></asp:RangeValidator>
    
<asp:RegularExpressionValidator 
    ID="revInput"
    runat="server"
    Display="Dynamic"
    ErrorMessage="Input doesn't match with pattern"
    Enabled="False"
    ControlToValidate="tboxInput"></asp:RegularExpressionValidator>
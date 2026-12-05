using System.Web.UI;
using System.Web.UI.WebControls;

namespace EndPoint.WebForm.Controls;

public partial class CustomTextBox : UserControl
{
    public string Value
    {
        get => tboxInput.Text.Trim();
        set => tboxInput.Text = value ?? string.Empty;
    }
    
    public string Placeholder
    {
        get => tboxInput.Attributes["placeholder"];
        set => tboxInput.Attributes["placeholder"] = value ?? string.Empty;
    }

    public string CssClass
    {
        get => tboxInput.CssClass;
        set => tboxInput.CssClass = value ?? string.Empty;
    }

    public TextBoxMode TextMode
    {
        get => tboxInput.TextMode;
        set => tboxInput.TextMode = value;
    }

    public int MaxLength
    {
        get => tboxInput.MaxLength;
        set => tboxInput.MaxLength = value;
    }

    public bool IsRequired
    {
        get => rfvInput.Enabled;
        set => rfvInput.Enabled = value;
    }

    public string RequiredErrorMessage
    {
        get => rfvInput.ErrorMessage;
        set => rfvInput.ErrorMessage = value ?? string.Empty;
    }

    public bool UseRange
    {
        get => rvInput.Enabled;
        set => rvInput.Enabled = value;
    }

    public string RangeErrorMessage
    {
        get => rvInput.ErrorMessage;
        set => rvInput.ErrorMessage = value ?? string.Empty;
    }

    public ValidationDataType RangeType
    {
        get => rvInput.Type;
        set => rvInput.Type = value;
    }

    public string RangeMinValue
    {
        get => rvInput.MinimumValue;
        set => rvInput.MinimumValue = value ?? string.Empty;
    }

    public string RangeMaxValue
    {
        get => rvInput.MaximumValue;
        set => rvInput.MaximumValue = value ?? string.Empty;
    }

    public bool UseRegex
    {
        get => revInput.Enabled;
        set => revInput.Enabled = value;
    }

    public string RegexErrorMessage
    {
        get => revInput.ErrorMessage;
        set => revInput.ErrorMessage = value ?? string.Empty;
    }

    public string RegexPattern
    {
        get => revInput.ValidationExpression;
        set => revInput.ValidationExpression = value ?? string.Empty;
    }
    
    
}
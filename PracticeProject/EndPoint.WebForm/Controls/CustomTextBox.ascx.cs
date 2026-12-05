using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EndPoint.WebForm.Controls;

public partial class CustomTextBox : UserControl
{
    public string Value
    {
        get => tboxInput.Text.Trim();
        set => tboxInput.Text = value;
    }
    
    public string Placeholder { get; set; }

    public string CssClass { get; set; }

    public TextBoxMode TextMode { get; set; }

    public int MaxLength { get; set; }

    public bool IsRequired { get; set; }

    public string RequiredErrorMessage { get; set; }
    
    public string ValidationCssClass { get; set; }

    public bool UseRange { get; set; }

    public string RangeErrorMessage { get; set; }

    public ValidationDataType RangeType { get; set; } = ValidationDataType.String;

    public string RangeMinValue { get; set; }

    public string RangeMaxValue { get; set; }

    public bool UseRegex { get; set; }

    public string RegexErrorMessage { get; set; }

    public string RegexPattern { get; set; }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        ConfigureTextBox();
        ConfigureRequiredValidator();
        ConfigureRangeValidator();
        ConfigureRegexValidator();
    }

    private void ConfigureTextBox()
    {
        tboxInput.Attributes["placeholder"] = Placeholder ?? string.Empty;
        tboxInput.CssClass = CssClass ?? string.Empty;
        tboxInput.TextMode = TextMode;
        tboxInput.MaxLength = MaxLength;
    }

    private void ConfigureRequiredValidator()
    {
        rfvInput.Enabled = IsRequired;
        rfvInput.CssClass = ValidationCssClass ?? string.Empty;
        rfvInput.ErrorMessage = RequiredErrorMessage ?? string.Empty;
    }

    private void ConfigureRangeValidator()
    {
        rvInput.Enabled = UseRange;
        rvInput.CssClass = ValidationCssClass ?? string.Empty;
        rvInput.ErrorMessage = RangeErrorMessage ?? string.Empty;
        rvInput.MinimumValue = RangeMinValue ?? string.Empty;
        rvInput.MaximumValue = RangeMaxValue ?? string.Empty;
        rvInput.Type = RangeType;
    }

    private void ConfigureRegexValidator()
    {
        revInput.Enabled = UseRegex;
        revInput.CssClass =  ValidationCssClass ?? string.Empty;
        revInput.ErrorMessage = RegexErrorMessage ?? string.Empty;
        revInput.ValidationExpression = RegexPattern ?? string.Empty;
    }
}
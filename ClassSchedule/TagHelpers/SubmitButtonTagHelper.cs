using Microsoft.AspNetCore.Razor.TagHelpers;

namespace ClassSchedule.TagHelpers
{
    [HtmlTargetElement("button", Attributes = "type=submit")]
    [HtmlTargetElement("input", Attributes = "type=submit")]
    public class SubmitButtonTagHelper : TagHelper
    {
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            // Apply Bootstrap btn and btn-dark classes using the AppendCssClass extension method
            output.Attributes.AppendCssClass("btn");
            output.Attributes.AppendCssClass("btn-dark");
        }
    }
}
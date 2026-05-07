using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.AspNetCore.Routing;

namespace ClassSchedule.TagHelpers
{
    [HtmlTargetElement("my-link-button")]
    public class MyLinkButtonTagHelper : TagHelper
    {
        private readonly LinkGenerator _linkGenerator;

        public MyLinkButtonTagHelper(LinkGenerator linkGenerator)
        {
            _linkGenerator = linkGenerator;
        }

        [ViewContext]
        public ViewContext ViewContext { get; set; }

        public string Action { get; set; }
        public string Controller { get; set; }
        public string Id { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            // Step 16: Assign the value of the Action property to a string variable
            // If Action property is null, get it from RouteData.Values
            string action = Action;
            if (string.IsNullOrEmpty(action))
            {
                action = ViewContext.RouteData.Values["action"]?.ToString();
            }

            // Step 17: Repeat for the Controller property
            string controller = Controller;
            if (string.IsNullOrEmpty(controller))
            {
                controller = ViewContext.RouteData.Values["controller"]?.ToString();
            }

            // Step 18: Use the Id property to create an anonymous object for the id route segment
            object id = null;
            if (!string.IsNullOrEmpty(Id))
            {
                id = new { id = Id };
            }

            // Step 19: Use the action, controller, and id variables with the LinkGenerator to create a URL
            string url = _linkGenerator.GetPathByAction(
                ViewContext.HttpContext,
                action: action,
                controller: controller,
                values: id
            );

            // Step 20: Assign Bootstrap CSS classes to a string variable named css
            string css;
            string currentId = ViewContext.RouteData.Values["id"]?.ToString();

            if (!string.IsNullOrEmpty(currentId) && currentId == Id)
            {
                css = "btn btn-dark";
            }
            else
            {
                css = "btn btn-outline-dark";
            }

            // Step 21: Use BuildLink() extension method to transform to standard <a> element
            output.BuildLink(url, css);

            // Copy any inner content (the link text)
            var content = output.GetChildContentAsync().Result;
            if (!content.IsEmptyOrWhiteSpace)
            {
                output.Content.SetContent(content.GetContent());
            }
        }
    }
}
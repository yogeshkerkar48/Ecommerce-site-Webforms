using System;
using Ecommerce.Core.Interfaces;
using Ecommerce.Web.Infrastructure;

namespace Ecommerce.Web.Controls
{
    // Category navigation. In MVC this was the [ChildActionOnly] Product/Sidebar action
    // rendering _Sidebar with ICategoryService.GetTree(). Bound once (ViewState persists it
    // across postbacks) since the category tree is effectively static per session.
    public partial class Sidebar : BaseControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                rptCategories.DataSource = Resolve<ICategoryService>().GetTree();
                rptCategories.DataBind();
            }
        }
    }
}

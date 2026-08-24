using System;
using Ecommerce.Core.Interfaces;
using Ecommerce.Core.ViewModels;
using Ecommerce.Web.Infrastructure;

namespace Ecommerce.Web
{
    // Replaces ProductController.Index (full page) and Product/Filter (AJAX fragment).
    // The filter form + product grid live in one UpdatePanel, so "Apply" is an async
    // postback that re-renders the list - the Web Forms equivalent of the jQuery AJAX filter.
    public partial class Products : BasePage
    {
        // CategoryId comes from the query string on first load and is preserved across
        // postbacks via ViewState (the hidden field the MVC filter form used).
        private int? CategoryId
        {
            get { return ViewState["CategoryId"] as int?; }
            set { ViewState["CategoryId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int cid;
                if (int.TryParse(Request.QueryString["categoryId"], out cid))
                {
                    CategoryId = cid;
                }
                LoadProducts();
            }
        }

        protected void btnApply_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            var filter = new ProductFilterViewModel
            {
                CategoryId = CategoryId,
                MinPrice = ParseDecimal(txtMinPrice.Text),
                MaxPrice = ParseDecimal(txtMaxPrice.Text),
                SortBy = ddlSortBy.SelectedValue
            };

            var model = Resolve<IProductService>().GetList(filter);
            productList.Bind(model);
        }

        private static decimal? ParseDecimal(string text)
        {
            decimal value;
            return decimal.TryParse(text, out value) ? value : (decimal?)null;
        }
    }
}

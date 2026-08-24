using System;
using Ecommerce.Core.Interfaces;
using Ecommerce.Core.ViewModels;
using Ecommerce.Web.Infrastructure;

namespace Ecommerce.Web
{
    // Replaces ProductController.Detail. The product id arrives via query string
    // (~/ProductDetail.aspx?id=5) instead of the MVC route /Product/Detail/5.
    public partial class ProductDetail : BasePage
    {
        private int ProductId
        {
            get { return (int)(ViewState["ProductId"] ?? 0); }
            set { ViewState["ProductId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int id;
                if (!int.TryParse(Request.QueryString["id"], out id))
                {
                    ShowNotFound();
                    return;
                }

                var model = Resolve<IProductService>().GetDetail(id);
                if (model == null)
                {
                    ShowNotFound();
                    return;
                }

                ProductId = id;
                BindDetail(model);
            }
        }

        private void ShowNotFound()
        {
            pnlDetail.Visible = false;
            pnlNotFound.Visible = true;
        }

        private void BindDetail(ProductDetailViewModel model)
        {
            Page.Title = model.Product.Name;
            litName.Text = Server.HtmlEncode(model.Product.Name);
            litDescription.Text = Server.HtmlEncode(model.Product.Description);
            litPrice.Text = model.Product.Price.ToString("C");

            rptImages.DataSource = model.Images;
            rptImages.DataBind();

            if (model.Variants.Count > 0)
            {
                ddlVariants.DataSource = model.Variants;
                ddlVariants.DataBind();
                if (model.SelectedVariantId > 0)
                {
                    ddlVariants.SelectedValue = model.SelectedVariantId.ToString();
                }
                ddlVariants.Visible = true;
            }
        }

        // Server-side equivalent of the MVC card's client-side Add-to-Cart button.
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            var cartService = Resolve<ICartService>();
            var cart = cartService.AddItem(SessionBase.GetCart(), ProductId, 1);
            SessionBase.SaveCart(cart);
            lblAdded.Visible = true;
        }
    }
}

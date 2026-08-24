using System;
using System.Web.UI.WebControls;
using Ecommerce.Core.Interfaces;
using Ecommerce.Web.Infrastructure;

namespace Ecommerce.Web.Controls
{
    // Replaces MVC's _CartTable partial. The Update/Remove actions that cart.js posted
    // to Cart/UpdateQuantity and Cart/RemoveItem are now server-side Repeater commands.
    public partial class CartTable : BaseControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bind();
            }
        }

        public void Bind()
        {
            var cart = SessionBase.GetCart();
            pnlEmpty.Visible = cart.Items.Count == 0;
            pnlItems.Visible = cart.Items.Count > 0;
            rptItems.DataSource = cart.Items;
            rptItems.DataBind();
            litTotal.Text = cart.TotalPrice.ToString("C");
        }

        protected void rptItems_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int productId = Convert.ToInt32(e.CommandArgument);
            var cartService = Resolve<ICartService>();
            var cart = SessionBase.GetCart();

            if (e.CommandName == "Remove")
            {
                cart = cartService.RemoveItem(cart, productId);
            }
            else if (e.CommandName == "Update")
            {
                var txtQty = (TextBox)e.Item.FindControl("txtQty");
                int quantity;
                int.TryParse(txtQty.Text, out quantity);
                cart = cartService.UpdateQuantity(cart, productId, quantity);
            }

            SessionBase.SaveCart(cart);
            Bind();
        }
    }
}

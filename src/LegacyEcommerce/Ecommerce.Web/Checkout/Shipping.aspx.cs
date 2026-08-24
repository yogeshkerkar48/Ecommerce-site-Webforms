using System;
using System.Web.UI.WebControls;
using Ecommerce.Core.ViewModels;
using Ecommerce.Web.Infrastructure;

namespace Ecommerce.Web.Checkout
{
    // Replaces CheckoutController.Shipping (GET + POST). Step 2 of the wizard.
    public partial class Shipping : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Guards mirror the MVC action: cart must be non-empty and step 1 complete.
            if (SessionBase.GetCart().Items.Count == 0)
            {
                Response.Redirect("~/Cart.aspx");
                return;
            }
            var info = SessionBase.GetCheckoutInfo();
            if (info.Address == null)
            {
                Response.Redirect("~/Checkout/Address.aspx");
                return;
            }

            if (!IsPostBack)
            {
                foreach (var opt in ShippingViewModel.Options)
                {
                    rblShipping.Items.Add(new ListItem(
                        string.Format("{0} - {1:C}", opt.Key, opt.Value), opt.Key));
                }
                if (!string.IsNullOrEmpty(info.ShippingMethod))
                {
                    var selected = rblShipping.Items.FindByValue(info.ShippingMethod);
                    if (selected != null) selected.Selected = true;
                }
            }
        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;

            var info = SessionBase.GetCheckoutInfo();
            info.ShippingMethod = rblShipping.SelectedValue;
            info.ShippingCost = ShippingViewModel.CostFor(rblShipping.SelectedValue);
            SessionBase.SaveCheckoutInfo(info);
            Response.Redirect("~/Checkout/Payment.aspx");
        }
    }
}

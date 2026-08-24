using System;
using Ecommerce.Core.Interfaces;
using Ecommerce.Core.Models;
using Ecommerce.Web.Infrastructure;

namespace Ecommerce.Web.Checkout
{
    // Replaces CheckoutController.Payment (GET + POST). Step 3 of the wizard: shows totals,
    // takes payment details, completes the order, clears cart + wizard state.
    public partial class Payment : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Guards mirror the MVC action: cart non-empty, steps 1 and 2 complete.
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
            if (string.IsNullOrEmpty(info.ShippingMethod))
            {
                Response.Redirect("~/Checkout/Shipping.aspx");
                return;
            }

            ShowTotals(info);
        }

        private void ShowTotals(CheckoutInfo info)
        {
            var cartTotal = SessionBase.GetCart().TotalPrice;
            litCartTotal.Text = cartTotal.ToString("C");
            litShipping.Text = info.ShippingCost.ToString("C");
            litGrandTotal.Text = (cartTotal + info.ShippingCost).ToString("C");
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;

            var cart = SessionBase.GetCart();
            var info = SessionBase.GetCheckoutInfo();
            var total = cart.TotalPrice + info.ShippingCost;

            var orderId = Resolve<ICheckoutService>().CompleteOrder(info, cart);

            SessionBase.SaveCart(new Cart());   // clear cart
            SessionBase.ClearCheckout();        // clear wizard state

            // Carry the total to the confirmation page once (TempData equivalent).
            Session["ConfirmTotal"] = total;
            Response.Redirect("~/Checkout/Confirmation.aspx?orderId=" + orderId);
        }
    }
}

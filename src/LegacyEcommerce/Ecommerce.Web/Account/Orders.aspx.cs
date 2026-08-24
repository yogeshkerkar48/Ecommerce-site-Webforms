using System;
using System.Linq;
using Ecommerce.Core.Interfaces;
using Ecommerce.Web.Infrastructure;

namespace Ecommerce.Web.Account
{
    // Replaces AccountController.Orders. Access is restricted to authenticated users via
    // a <location> authorization rule in Web.config (the config-based equivalent of the
    // controller's [Authorize] attribute).
    public partial class Orders : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var orders = Resolve<IOrderService>().GetHistory(User.Identity.Name).ToList();
                pnlEmpty.Visible = orders.Count == 0;
                pnlOrders.Visible = orders.Count > 0;
                rptOrders.DataSource = orders;
                rptOrders.DataBind();
            }
        }
    }
}

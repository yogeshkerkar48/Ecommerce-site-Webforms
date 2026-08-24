using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Ecommerce.Web.Infrastructure;
using Ecommerce.Web.Models;

namespace Ecommerce.Web.Account
{
    // Replaces AccountController.Register (GET + POST).
    public partial class Register : BasePage
    {
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;
            RegisterAsyncTask(new PageAsyncTask(CreateUserAsync));
        }

        private async Task CreateUserAsync()
        {
            var userManager = Context.GetOwinContext().GetUserManager<ApplicationUserManager>();
            var signInManager = Context.GetOwinContext().Get<ApplicationSignInManager>();

            var user = new ApplicationUser
            {
                UserName = txtEmail.Text,
                Email = txtEmail.Text,
                FullName = txtFullName.Text
            };

            var result = await userManager.CreateAsync(user, txtPassword.Text);
            if (result.Succeeded)
            {
                await signInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                Response.Redirect("~/Products.aspx");
                return;
            }

            lblError.Text = string.Join("<br/>", result.Errors);
            lblError.Visible = true;
        }
    }
}

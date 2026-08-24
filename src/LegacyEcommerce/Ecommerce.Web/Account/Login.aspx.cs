using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Ecommerce.Web.Infrastructure;

namespace Ecommerce.Web.Account
{
    // Replaces AccountController.Login (GET + POST). The MVC async action becomes an
    // async PageAsyncTask (page is marked Async="true").
    public partial class Login : BasePage
    {
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!IsValid) return;
            RegisterAsyncTask(new PageAsyncTask(SignInAsync));
        }

        private async Task SignInAsync()
        {
            var signInManager = Context.GetOwinContext().Get<ApplicationSignInManager>();
            var result = await signInManager.PasswordSignInAsync(
                txtEmail.Text, txtPassword.Text, chkRemember.Checked, shouldLockout: false);

            if (result == SignInStatus.Success)
            {
                RedirectToLocal(Request.QueryString["ReturnUrl"]);
                return;
            }

            lblError.Text = "Invalid login attempt.";
            lblError.Visible = true;
        }

        private void RedirectToLocal(string returnUrl)
        {
            if (IsLocalUrl(returnUrl))
            {
                Response.Redirect(returnUrl);
            }
            else
            {
                Response.Redirect("~/Products.aspx");
            }
        }

        // Web Forms has no MVC Url.IsLocalUrl; this is the standard equivalent guard
        // against open-redirect attacks via a crafted ReturnUrl.
        private static bool IsLocalUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) return false;
            return (url[0] == '/' && (url.Length == 1 || (url[1] != '/' && url[1] != '\\')))
                || (url.Length > 1 && url[0] == '~' && url[1] == '/');
        }
    }
}

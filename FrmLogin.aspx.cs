using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Owin;
using GlobalVariables;

namespace GESCO
{
    public partial class FrmLogin : System.Web.UI.Page
    {
       public Manager_Services.Manager_Service GManager= new Manager_Services.Manager_Service();
        public Manager_Services.CurrentUser GCUser = new Manager_Services.CurrentUser();

        protected void Page_Load(object sender, EventArgs e)
        {
            string LAction = "";

            AppLogin.DisplayRememberMe = false;
            AppLogin.PasswordRequiredErrorMessage = "Mot de passe requis";
            AppLogin.UserNameRequiredErrorMessage = "Nom utilisateur requis";

            LAction = Request.QueryString["action"];
            if (LAction != "")
            {
                if (LAction == "1")
                {
                    Session.Clear();
                }
            }
        }



        /*******************************************************
          '
          ' Permet d'authenfier l'utilisateur à l'aide de son nom
          ' et de son mot de passe.
          '
         '*******************************************************/

        private bool connectToApp(string pUser, string pPasswd)
        {

            if (Page.IsValid == true)
            {
                // Validate the user password
                //var manager = Context.GetOwinContext().GetUserManager<ApplicationUserManager>();
                //var signinManager = Context.GetOwinContext().GetUserManager<ApplicationSignInManager>();

                // This doen't count login failures towards account lockout
                // To enable password failures to trigger lockout, change to shouldLockout: true
                //GManager = 
                GCUser.usr_login = pUser;
                GCUser.usr_passwd = pPasswd;

                //Athentification de l'utilisateur
                GCUser = this.GManager.AuthentifyUser(GCUser.usr_login, GCUser.usr_passwd);
                if (GCUser != null)
                {
                    this.GCUser.GetRight();
                    return true;
                }
                else
                {
                    return false;
                }

            }
            else
            {
                return false;
            }

        }

        protected void AppLogin_Authenticate(object sender, AuthenticateEventArgs e)
        {
            e.Authenticated = connectToApp(AppLogin.UserName, AppLogin.Password);
        }

        protected void AppLogin_LoginError(object sender, EventArgs e)
        {
            AppLogin.InstructionText = "ACCES REFUSE! <Br> Nom Utilisateur ou mot de passe incorrecte";
        }

        protected void AppLogin_LoggedIn(object sender, EventArgs e)
        {

            Session["GCUser"] = GCUser;
            Session.Add("ACCESSDENIED", 0);
            Session["GMenu"] = "";

            //Initialise les références


            // enregistre le login dans un cookie
            Response.Cookies.Clear();
            HttpCookie UsrInfo = new HttpCookie("STKLogin");

            UsrInfo.Value = GCUser.usr_login;
            UsrInfo.Expires = DateTime.Now.AddHours(5);
            Response.Cookies.Add(UsrInfo);

            // redirection vers la page demandée
            //FormsAuthentication.RedirectFromLoginPage(GCUser.usr_login, true);

            // accessing the global variable
            String GESCOSTATUS = Globals.GlobalGESCO;

            if (GESCOSTATUS == "Old")
            {
                //GManager.GESCOSTATUS = "Old";
                Response.Redirect("ContentPage.aspx");
                    //IdentityHelper.RedirectToReturnUrl(Request.QueryString["ReturnUrl"], Response);

            }
            else if (GESCOSTATUS == "New")
            {
                //GManager.GESCOSTATUS = "New";
                Response.Redirect("ContentPage2.aspx");
                    //IdentityHelper.RedirectToReturnUrl(Request.QueryString["ReturnUrl"], Response);

            }
            else
            {
                Session["ACCESSDENIED"] = 1;
                Response.Redirect("ErrorPage.aspx");
            }

      /*      if (GCUser.user_right.Usr.cons == 1)
            {

                //Response.Redirect("ContentPage.aspx");
                Response.Redirect("Default.aspx");
                //IdentityHelper.RedirectToReturnUrl(Request.QueryString["ReturnUrl"], Response);
            }
            else
            {
                Session["ACCESSDENIED"] = 1;
                Response.Redirect("ErrorPage.aspx");
            }*/

        }

        //protected void LogIn(object sender, EventArgs e)
        //{
        //    if (IsValid)
        //    {
        //        // Validate the user password
        //        var manager = Context.GetOwinContext().GetUserManager<ApplicationUserManager>();
        //        var signinManager = Context.GetOwinContext().GetUserManager<ApplicationSignInManager>();

        //        // This doen't count login failures towards account lockout
        //        // To enable password failures to trigger lockout, change to shouldLockout: true
        //        var result = signinManager.PasswordSignIn(Email.Text, Password.Text, RememberMe.Checked, shouldLockout: false);

        //        switch (result)
        //        {
        //            case SignInStatus.Success:
        //                GESCO.Logic.ShoppingCartActions usersShoppingCart = new GESCO.Logic.ShoppingCartActions();
        //                String cartId = usersShoppingCart.GetCartId();
        //                usersShoppingCart.MigrateCart(cartId, Email.Text);

        //                IdentityHelper.RedirectToReturnUrl(Request.QueryString["ReturnUrl"], Response);
        //                break;
        //            case SignInStatus.LockedOut:
        //                Response.Redirect("/Account/Lockout");
        //                break;
        //            case SignInStatus.RequiresVerification:
        //                Response.Redirect(String.Format("/Account/TwoFactorAuthenticationSignIn?ReturnUrl={0}&RememberMe={1}",
        //                                                Request.QueryString["ReturnUrl"],
        //                                                RememberMe.Checked),
        //                                  true);
        //                break;
        //            case SignInStatus.Failure:
        //            default:
        //                FailureText.Text = "Invalid login attempt";
        //                ErrorMessage.Visible = true;
        //                break;
        //        }
        //    }
        //}

        protected void AppLogin_LoggingIn(object sender, LoginCancelEventArgs e)
        {
            if (AppLogin.UserName.Trim() != "" && AppLogin.Password.Trim() != "")
            {
                AppLogin.InstructionText = "";
                e.Cancel = false;
            }
            else
            {
                AppLogin.InstructionText = "Veuillez préciser le nom utilisateur et le mot de passe";
                e.Cancel = true;
            }
        }



        private void Page_Error(object sender, EventArgs e)
        {
            // Get last error from the server.
            Exception exc = Server.GetLastError();

            // Handle specific exception.
            if (exc is InvalidOperationException)
            {
                // Pass the error on to the error page.
                Server.Transfer("ErrorPage.aspx?handler=Page_Error%20-%20FrmLogin.aspx",
                    true);
            }
        }
    }
}
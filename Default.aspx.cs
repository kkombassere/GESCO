using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using GlobalVariables;

namespace GESCO
{
    public partial class _Default : Page
    {
        public Manager_Services.Manager_Service GManager = new Manager_Services.Manager_Service();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void ChoixVersion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.ChoixVersion.SelectedIndex > 0)
            {
                if (this.ChoixVersion.SelectedValue == "Old")
                {
                    Globals.SetGlobalGescoStatus("Old");
                    //GManager.GESCOSTATUS="Old";
                    Response.Redirect("FrmLogin.aspx");
                    //IdentityHelper.RedirectToReturnUrl(Request.QueryString["ReturnUrl"], Response);
                }
                else if (this.ChoixVersion.SelectedValue == "New")
                {
                    Globals.SetGlobalGescoStatus("New");
                    //GManager.GESCOSTATUS = "New";
                    Response.Redirect("FrmLogin.aspx");
                    //IdentityHelper.RedirectToReturnUrl(Request.QueryString["ReturnUrl"], Response);
                }
                else
                {
                    this.LbMessage.Text = "SVP, selectionnez une version de GESCO";
                    this.ChoixVersion.Focus();
                }


            }
        }
    }
}
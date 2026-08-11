using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DentaSoft
{
    public partial class LabguruChat : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (objLogin_Information != null && objLogin_Information.LoginUserID !=0)
                {
                    ChatPath.Attributes.Add("src", System.Configuration.ConfigurationManager.AppSettings["LabguruChat"] + objLogin_Information.LoginUserID);
                }
            }
        }
    }
}
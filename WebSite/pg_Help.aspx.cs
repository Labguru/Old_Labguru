using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DentaSoft
{
    public partial class pg_Help : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString != null)
            {
                string  varPath = Request.QueryString["Path"].ToString();
                FlashVideo1.VideoURL = varPath;
                FlashVideo1.EolasFixEnabled = true;
                FlashVideo1.AutoPlay = true;
            }

            ajxmngr.FocusControl(txtHelp.ClientID + "_text");
        }
    }
}


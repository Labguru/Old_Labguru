using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_Admin_MUser_ForgotPassword : System.Web.UI.Page
    {
        #region Varibles_Declaration
        WS_DentaSoft.WS_Admin objWS_Admin;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                objWS_Admin = new WS_DentaSoft.WS_Admin();
                try
                {
                    ViewState["UserCode"] = Request.QueryString["UserCode"];
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                    btnrdwinClose.Text = "Do You Want To Exit?";
                }
                catch (Exception ex)
                {

                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                }
                finally
                {
                    objWS_Admin = null;
                }
            }

        }


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MUser_AddAdditionalInformation);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            if (varSearchComponent.Length > 2)
                                BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                        }

                    }
                    break;
            }
        }


        protected void ajxmngr_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }


        protected void btnContinue_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {

                objWS_Admin = new WS_DentaSoft.WS_Admin();

                if (txtUserCode.Text == "")
                {
                    ajxmngr.Alert("Please Provide User Code ");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                    return;
                }
                int varError_Number = 0;
                try
                {
                    string varMessage;

                    varError_Number = objWS_Admin.Admin_MUser_ForgotPassword(txtUserCode.Text, out varMessage);

                    if (varError_Number == 0)
                    {
                        ajxmngr.Alert(varMessage);
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnContinue);
                    }

                    else
                    {

                        //ajxmngr.Alert("User not Found ..");
                        txtUserCode.Text = "";
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtUserCode);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    txtUserCode.Text = "";
                }
                finally
                {
                         objWS_Admin = null;
                }


            }

        }


    }
}
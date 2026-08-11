using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;
using OfficeOpenXml;
using System.Web.Services;
using Newtonsoft.Json;


namespace DentaSoft.Reports
{
    public partial class pg_mm_DirectSale_TrackPackingBarcode : System.Web.UI.Page
    {
        #region Varible_Declaration
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        #endregion



        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                txtBarcodeNo.Text = "";
                grdPackingBarcodeDetails.DataSource = "";
                grdPackingBarcodeDetails.DataBind();

                lblRecordCount.Text = "";
                lblRecordCount.Visible = false;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion



        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_DirectSale_TrackPackingBarcode, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["MM_DirectSale_TrackPackingBarcode_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbPages);
                }

                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBarcodeNo);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
               
            }

        }


        protected void btnGetDetails_Click(object sender, EventArgs e)
        {

            try
            {

                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                if (txtBarcodeNo.Text.Trim() == "")
                {
                    ajxmngr.Alert("Please Provide Barcode No");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBarcodeNo);
                    return;
                }
                DataSet ds = new DataSet();
                ds = objWS_ProductionPlanning.Get_PackingBarcodeDetails(txtBarcodeNo.Text.Trim(), Convert.ToInt32(cmbPages.SelectedValue));
                Session["PackingBarcodeDetails"] = ds;
                if (ds.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record Found");
                   // txtBarcodeNo.Text = "";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtBarcodeNo);
                    grdPackingBarcodeDetails.DataSource = "";
                    grdPackingBarcodeDetails.DataBind();
                    return;
                }
                else
                {
                    grdPackingBarcodeDetails.DataSource = ds;
                    grdPackingBarcodeDetails.VirtualItemCount = ds.Tables[0].Rows.Count;
                    grdPackingBarcodeDetails.CurrentPageIndex = 0;
                    grdPackingBarcodeDetails.DataBind();
                }
             

            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                ajxmngr.Alert(ex.Message);
            }

        }


        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {

        }

    }
}

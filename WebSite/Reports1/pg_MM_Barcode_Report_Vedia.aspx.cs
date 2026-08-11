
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


namespace DentaSoft.Reports1
{
    public partial class pg_MM_Barcode_Report_Vedia : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                try
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.MM_Barcode_Report_Vedia, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["pg_pp_BarcodeReportVediaDashboard_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    dtpFromDate.SelectedDate = new DateTime(objLogin_Information.ServerDate.Year, objLogin_Information.ServerDate.Month, 1); ;
                    dtpToDate.SelectedDate = objLogin_Information.ServerDate;
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
                }
                finally
                {
                    objWS_ProductionPlanning = null;

                }
            }
        }

        protected void grdBarcodeReportVedia_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdBarcodeReportVedia.DataSource = (ViewState["BarcodeReportVedia"] as DataSet).Tables[0];
            }
        }

        private void SetGrid()
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = new BL_Common.Form_Common_Method().Get_pp_Barcode_Report_Vedia(Convert.ToDateTime(dtpFromDate.SelectedDate), Convert.ToDateTime(dtpToDate.SelectedDate));

            ViewState["BarcodeReportVedia"] = SQL_MyDataSet_Detail_Information;
            ViewState["BarcodeReportVedia"] = SQL_MyDataSet_Detail_Information.Copy();
            grdBarcodeReportVedia.DataSource = (DataSet)ViewState["BarcodeReportVedia"];
            grdBarcodeReportVedia.VirtualItemCount = (ViewState["BarcodeReportVedia"] as DataSet).Tables[0].Rows.Count;
            grdBarcodeReportVedia.DataBind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);

            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count <= 0)
            {
                ajxmngr.Alert("No Record found");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtpFromDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide From Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpFromDate);
                }
                else if (dtpToDate.SelectedDate == null)
                {
                    ajxmngr.Alert("Please Provide To Date");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpToDate);
                }
                else
                {
                    SetGrid();
                }
            }

            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetails);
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
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_JobEntryRegister);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                    //break;

            }
        }

        protected void grdBarcodeReportVedia_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            grdBarcodeReportVedia.Rebind();
        }

        protected void grdBarcodeReportVedia_ItemCreated(object sender, GridItemEventArgs e)
        {
            //Below code has been added by Rupesh on 22-10-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                if (Convert.ToBoolean((Session["pg_pp_BarcodeReportVediaDashboard_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }
            }
            //End
        }
    }
}

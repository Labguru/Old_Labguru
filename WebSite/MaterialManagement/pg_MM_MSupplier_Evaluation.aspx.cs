using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using Telerik.Web.UI;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.MaterialManagement
{
    public partial class pg_MM_MSupplier_Evaluation : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TComments = 0;
        WS_DentaSoft.WS_MaterialManagement objWS_MaterialManagement;
        WS_DentaSoft.WS_Reports objWS_Report;
        // int pvarDataSet_RowCounter;
        const byte pconstDataSet_Table_PP_TJobEntry_AppliedCoupons = 0;
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    ViewState["ModuleID"] = Request.QueryString["ModuleID"];
                    ViewState["Code"] = Request.QueryString["Code"];
                    ViewState["Description"] = Request.QueryString["Description"];
                    ViewState["ModuleSoftwareSubcomponentID"] = Request.QueryString["ModuleSoftwareSubcomponentID"];

                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Set_Edit_grdInspectionDetails"] = false;
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();

                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdInspectionDetails);

                    lblScreenInformation.Text = "SUPPLIER EVALUATION FORM : " + ViewState["Description"].ToString();
                    ViewState["Evaluation_Dataset_MySQLDataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["Evaluation_Dataset_MySQLDataSet_org"] = (ViewState["Evaluation_Dataset_MySQLDataSet"] as DataSet).Copy();
                    grdInspectionDetails.DataSource = ViewState["Evaluation_Dataset_MySQLDataSet"];
                    grdInspectionDetails.DataBind();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_Including_Current, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbYear, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_CurrentYear, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                    cmbMonth.SelectedValue = System.DateTime.Now.Month.ToString();
                    cmbYear.SelectedValue = System.DateTime.Now.Year.ToString();

                    btnUpdatelotnumber_Click(null, null);
                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments, hlnkHelp);
                    // Set_Operation_Button();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {

                }
            }
        }

        //Search_Component
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        #region Update Lot Number...
        protected void grdInspectionDetails_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_grdInspectionDetails"]) == true)
            {
                for (int i = 0; i < grdInspectionDetails.Items.Count; i++)
                {
                    grdInspectionDetails.Items[i].Edit = true;
                }
                ViewState["Set_Edit_grdInspectionDetails"] = false;
                grdInspectionDetails.Rebind();
            }
        }

        protected void grdInspectionDetails_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdInspectionDetails, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item["Rate"].Controls[0] as RadNumericTextBox).MaxValue = 10;
                (item["Rate"].Controls[0] as RadNumericTextBox).MinValue = 0;
            }
        }

        protected void grdInspectionDetails_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdInspectionDetails.DataSource = (ViewState["Evaluation_Dataset_MySQLDataSet"] as DataSet).Tables[0];
            }
        }

        protected void btnUpdatelotnumber_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["Set_Edit_grdInspectionDetails"] = true;
                objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                DataSet Dataset_MySQL_DataSet = new DataSet();
                Dataset_MySQL_DataSet = objWS_MaterialManagement.Get_EvaluationDeatil(Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(cmbMonth.SelectedValue == "" ? "0" : cmbMonth.SelectedValue), Convert.ToInt32(cmbYear.SelectedValue == "" ? "0" : cmbYear.SelectedValue));
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                if (Dataset_MySQL_DataSet != null && Dataset_MySQL_DataSet.Tables[0].Rows.Count != 0)
                {
                    for (int i = 0; i < Dataset_MySQL_DataSet.Tables[0].Rows.Count; i++)
                    {
                        if (Dataset_MySQL_DataSet.Tables[0].Rows[i]["Month"].ToString() != "0")
                        {
                            cmbMonth.SelectedValue = Dataset_MySQL_DataSet.Tables[0].Rows[i]["Month"].ToString();
                        }
                        if (Dataset_MySQL_DataSet.Tables[0].Rows[i]["Year"].ToString() != "0")
                        {
                            cmbYear.SelectedValue = Dataset_MySQL_DataSet.Tables[0].Rows[i]["Year"].ToString();
                        }
                        if (Dataset_MySQL_DataSet.Tables[0].Rows[i]["Remark_Header"].ToString() != "")
                        {
                            txtRemark.Text = Dataset_MySQL_DataSet.Tables[0].Rows[i]["Remark_Header"].ToString();
                        }
                        else
                        {
                            txtRemark.Text = "";
                        }
                        if (Convert.ToDateTime(Dataset_MySQL_DataSet.Tables[0].Rows[i]["EvaluationDate"]) == objLogin_Information.NullDate)
                        {
                            dtpEvaluationDate.SelectedDate = null;
                        }
                        else
                        {
                            dtpEvaluationDate.SelectedDate = Convert.ToDateTime(Dataset_MySQL_DataSet.Tables[0].Rows[i]["EvaluationDate"]);
                        }
                        if (Convert.ToDateTime(Dataset_MySQL_DataSet.Tables[0].Rows[i]["NextEvaluationDate"]) == objLogin_Information.NullDate)
                        {
                            dtpNextEvaluationDate.SelectedDate = null;
                        }
                        else
                        {
                            dtpNextEvaluationDate.SelectedDate = Convert.ToDateTime(Dataset_MySQL_DataSet.Tables[0].Rows[i]["NextEvaluationDate"]);
                        }

                        if (Dataset_MySQL_DataSet.Tables[0].Rows[i]["Rating"].ToString() != "")
                        {
                            lblOverAllRating.Text = "Over all Rating : " + Dataset_MySQL_DataSet.Tables[0].Rows[i]["Rating"].ToString();
                        }
                        else
                        {
                            lblOverAllRating.Text = "";
                        }
                    }
                }
                grdInspectionDetails.DataSource = Dataset_MySQL_DataSet;
                grdInspectionDetails.DataBind();
                ViewState["Evaluation_Dataset_MySQLDataSet"] = Dataset_MySQL_DataSet;
                if (Dataset_MySQL_DataSet.Tables[0].Rows.Count > 0)
                {

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdInspectionDetails);
                }
                else
                {
                    ajxmngr.Alert("Nothing to display.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUpdatelotNumberdetail);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
        }

        protected void btnUpdatelotNumberdetail_Click(object sender, EventArgs e)
        {
            try
            {
                int varReturn = 0;
                if ((Update_Into_Detail_DataSet_LotNumber() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    objWS_MaterialManagement = new WS_DentaSoft.WS_MaterialManagement();
                    varReturn = objWS_MaterialManagement.Save_EvaluationDeatil_Information(Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(cmbMonth.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMonth.SelectedValue), Convert.ToInt32(cmbYear.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbYear.SelectedValue), (ViewState["Evaluation_Dataset_MySQLDataSet"] as DataSet),
                        Convert.ToDateTime(dtpEvaluationDate.SelectedDate), Convert.ToDateTime(dtpNextEvaluationDate.SelectedDate), txtRemark.Text.Trim());
                    if (varReturn == 0)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnUpdatelotNumberdetail);
                        ajxmngr.Alert("Information update successfuly.");
                        btnUpdatelotnumber_Click(null, null);
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_MaterialManagement.Dispose();
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet_LotNumber()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["Evaluation_Dataset_MySQLDataSet"] as DataSet);
                for (int i = 0; i < grdInspectionDetails.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"] = (grdInspectionDetails.Items[i]["Rate"].Controls[0] as RadNumericTextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Remark"] = (grdInspectionDetails.Items[i]["Remark"].Controls[0] as TextBox).Text;
                }
                ViewState["Evaluation_Dataset_MySQLDataSet"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        #endregion

        protected void cmbMonth_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            btnUpdatelotnumber_Click(null, null);
        }

        protected void cmbYear_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            btnUpdatelotnumber_Click(null, null);
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            objWS_Report = new WS_DentaSoft.WS_Reports();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            ReportDocument myReportDocument = new ReportDocument();
            myReportDocument.Load(Server.MapPath(@"~/Reports1/rpt_MM_MSupplier_Evaluation.rpt"));
            if (objWS_Report.MM_MSupplier_Evaluation(Session, this, myReportDocument, Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(cmbMonth.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbMonth.SelectedValue), Convert.ToInt32(cmbYear.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbYear.SelectedValue), objLogin_Information.LoginCompanyID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnPrint);
                return;
            }
        }
    }
}

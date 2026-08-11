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
using System.IO;
using Ionic.Zip;
using System.Globalization;

namespace DentaSoft.HR1
{
    public partial class pg_HR_MDepartmentProcessSequence : System.Web.UI.Page
    {
        WS_MetaCube.WS_HR objWS_HR;

        // int pvarDataSet_RowCounter;

        const string pconst_grdBlankSpace = "&nbsp;";
        const byte pconstDataSet_Table_hr_MDepartmentProcessSequence = 0;
        const string pconst_grdDepartmentProcessSequence_ProductionSequence = "ProductionSequence";
        const int pconst_grdDepartmentProcessSequence_ColIndex_ProductionSequence = 7;


        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["hr_DepartmentProcessSequence"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            try
            {

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductionSequence"].ToString() == "0" || SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ProductionSequence"].ToString() == "")
                    {
                        ajxmngr.Alert("Please Provide Production Sequence Number");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdDepartmentProcessSequence, i, pconst_grdDepartmentProcessSequence_ProductionSequence, true);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void grdDepartmentProcessSequence_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {

                grdDepartmentProcessSequence.DataSource = (ViewState["hr_DepartmentProcessSequence"] as DataSet);
            }
        }

        protected void grdDepartmentProcessSequence_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdDepartmentProcessSequence.Items.Count; i++)
                {
                    grdDepartmentProcessSequence.Items[i].Edit = true;

                }
                grdDepartmentProcessSequence.Rebind();
                ViewState["Set_Edit_Delete_Column"] = false;

            }
        }

        protected void grdDepartmentProcessSequence_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdDepartmentProcessSequence, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdDepartmentProcessSequence);

        }

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                try
                {
                    //*** Screen wise changes for softwaresubcomponent

                    ViewState["Set_Edit_Delete_Column"] = true;
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDepartmentProcessSequence);
                    ViewState["hr_DepartmentProcessSequence"] = SQL_MyDataSet_Detail_Information.Copy();
                    grdDepartmentProcessSequence.DataSource = SQL_MyDataSet_Detail_Information;
                    grdDepartmentProcessSequence.DataBind();

                    Fill_Combo();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                }
                catch (Exception ex)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_HR = null;
                }
            }

        }

        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDepartment, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Admin_USystemConfiguration_SDConfig, BL_Common.Common.Enum_ComboListType.Clt_Boundid, (byte)BL_Common.Common.Enum_DepartmentTypeID.Production);
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void cmbDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ViewState["Set_Edit_Delete_Column"] = true;
                DataSet Sql_MyDataSet = new DataSet();
                objWS_HR = new WS_MetaCube.WS_HR();
                Sql_MyDataSet = objWS_HR.Select_PP_MProcess_Process_Sequence(Convert.ToInt32(cmbDepartment.SelectedValue), 1, 0, 0);

                ViewState["hr_DepartmentProcessSequence"] = Sql_MyDataSet;
                grdDepartmentProcessSequence.DataSource = (DataSet)ViewState["hr_DepartmentProcessSequence"];
                grdDepartmentProcessSequence.DataBind();
                if (Sql_MyDataSet.Tables[0].Rows.Count == 0)
                {
                    ajxmngr.Alert("No Record(s) Found.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdDepartmentProcessSequence);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                objWS_HR = null;
            }


        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        private void Clear_Page_Control()
        {
            try
            {

                cmbDepartment.SelectedIndex = 0;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["Set_Edit_Delete_Column"] = true;
                Clear_Grid();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbDepartment);

            }
            catch (Exception ex)
            {

                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {

            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (ViewState["hr_DepartmentProcessSequence"] as DataSet);
                for (int i = 0; i < grdDepartmentProcessSequence.Items.Count; i++)
                {

                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdDepartmentProcessSequence.PageSize * grdDepartmentProcessSequence.CurrentPageIndex) + i]["ProductionSequence"] = Convert.ToInt32((grdDepartmentProcessSequence.Items[i]["ProductionSequence"].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (grdDepartmentProcessSequence.Items[i]["ProductionSequence"].Controls[0] as RadNumericTextBox).Text);
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                ViewState["hr_DepartmentProcessSequence"] = SQL_MyDataSet_Detail_Information;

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
        
        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_HR = new WS_MetaCube.WS_HR();

            if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (ViewState["hr_DepartmentProcessSequence"] as DataSet != null))
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    //string varUOMGroupCode;
                    int varError_Number = 0;

                    try
                    {
                        varError_Number = objWS_HR.Department_Process_Sequence_save(0, 0, 0, 0, (ViewState["hr_DepartmentProcessSequence"] as DataSet));
                        if (varError_Number == 0)
                        {
                            Clear_Page_Control();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);


                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_HR = null;

                    }
                }

            }


        }

        private void Clear_Grid()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdDepartmentProcessSequence);
            ViewState["hr_DepartmentProcessSequence"] = SQL_MyDataSet_Detail_Information.Copy();
            grdDepartmentProcessSequence.DataSource = SQL_MyDataSet_Detail_Information;
            grdDepartmentProcessSequence.DataBind();
        }

    }
}
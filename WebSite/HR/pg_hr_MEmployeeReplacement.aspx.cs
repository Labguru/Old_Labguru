using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using Telerik.Web.UI;
using Telerik.Web.UI.Grid;
using System.Data.SqlClient;
using System.Collections;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.HR
{
    public partial class pg_hr_MEmployeeReplacement : System.Web.UI.Page
    {
        WS_MetaCube.WS_HR objWS_HR;

        const byte pconstDataSet_Table_EmployeeReplacement = 0;
        //int pvarDataSet_RowCounter;

        const string pconst_grdReplacementEmployeeInformation_Select = "Select";
        const string pconst_grdReplacementEmployeeInformation_EmployeeID = "EmployeeID";
        const string pconst_grdReplacementEmployeeInformation_ReplacementEmployeeID = "ReplacementEmployeeID";
        const string pconst_grdReplacementEmployeeInformation_ReplacementEmployeeEmployeeCode = "ReplacementEmployeeCode";
        const string pconst_grdReplacementEmployeeInformation_ReplacementEmployeeEmployee = "ReplacementEmployee";
        const string pconst_grdReplacementEmployeeInformation_ReplacementEmployeeEmployee1 = "ReplacementEmployee";
        const string pconst_grdReplacementEmployeeInformation_CreationDate = "CreationDate";
        const string pconst_grdReplacementEmployeeInformation_ModificationDate = "ModificationDate";

        const int pconst_grdReplacementEmployeeInformation_ColIndex_Select = 0;
        const int pconst_grdReplacementEmployeeInformation_ColIndex_EmployeeID = 1;
        const int pconst_grdReplacementEmployeeInformation_ColIndex_ReplacementEmployeeEmployeeID = 2;
        const int pconst_grdReplacementEmployeeInformation_ColIndex_ReplacementEmployeeEmployeeCode = 3;
        const int pconst_grdReplacementEmployeeInformation_ColIndex_ReplacementEmployeeEmployee = 4;
        const int pconst_grdReplacementEmployeeInformation_ColIndex_ReplacementEmployeeEmployee1 = 5;


        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition, txtPositionCode, txtPositionCode.ID, imgbtnPosition.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode, txtJobCode.ID, imgbtnJob.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment, txtDepartmentCode, txtDepartmentCode.ID, imgbtnDepartment.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode, txtWarehouseCode.ID, imgbtnWarehouse.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Logistic, BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnitCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode, txtEmployeeCode.ID, imgbtnEmployee.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, txtGradeCode, txtGradeCode.ID, imgbtnGrade.ID, "", 0, "");

        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MEmployeeReplacement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MEmployeeReplacement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], true, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvEmployeeCode.ErrorMessage = (Session["HR_MEmployeeReplacement_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion


        #region Employee Attendance And PaySlip(Grid)

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_ReplacementEmployee(int varEmployeeID, bool varGetDetail, bool varFromPageLoad)
        {
            DataSet SQL_MyDataSet_Detail_Information_ReplacementEmployeeInformation = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information_ReplacementEmployeeInformation = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdReplacementEmployeeInformation);
                    Session["HR_MEmployeeReplacement_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_ReplacementEmployeeInformation.Copy();
                }
                else
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    SQL_MyDataSet_Detail_Information_ReplacementEmployeeInformation = objWS_HR.HR_MEmployeeReplacement_Search_Detail_Information(varEmployeeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value),
                        Convert.ToInt32(hdfWarehouseID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfWarehouseID.Value), Convert.ToInt32(hdfDepartmentID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDepartmentID.Value),
                        Convert.ToInt32(hdfGradeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGradeID.Value), Convert.ToInt32(hdfJobID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobID.Value),
                        Convert.ToInt32(hdfPositionID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPositionID.Value), varGetDetail);
                    Session["HR_MEmployeeReplacement_Detail_DataSet"] = SQL_MyDataSet_Detail_Information_ReplacementEmployeeInformation;
                }

                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information_ReplacementEmployeeInformation = null;
                objWS_HR = null;
            }
        }

        private void Set_Grid_Value_From_DataSet_ReplacementEmployee(int varEmployeeID, bool varGetDetail, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_ReplacementEmployee(varEmployeeID, varGetDetail, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdReplacementEmployeeInformation.DataSource = (Session["HR_MEmployeeReplacement_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_EmployeeReplacement];
                    grdReplacementEmployeeInformation.DataBind();
                    grdReplacementEmployeeInformation.CurrentPageIndex = 0;
                    grdReplacementEmployeeInformation.VirtualItemCount = (Session["HR_MEmployeeReplacement_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_EmployeeReplacement].Rows.Count;
                    ViewState["grdReplacementEmployeeInformation_Edit_Row"] = true;

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void grdReplacementEmployeeInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdReplacementEmployeeInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdReplacementEmployeeInformation.DataSource = (DataSet)Session["HR_MEmployeeReplacement_Detail_DataSet"];
            }
        }
        protected void grdReplacementEmployeeInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if (Session["HR_MEmployeeReplacement_Detail_DataSet"] != null)
            {
                foreach (DataRow dr in (Session["HR_MEmployeeReplacement_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_EmployeeReplacement].Rows)
                {
                    dr[pconst_grdReplacementEmployeeInformation_Select] = (sender as CheckBox).Checked;
                }
                grdReplacementEmployeeInformation.Rebind();
            }
            //if ((sender as CheckBox).Checked)
            //{
            //foreach (GridDataItem dataItem in grdReplacementEmployeeInformation.MasterTableView.Items)
            //{
            //    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
            //    dataItem.Selected = true;
            //}
            // }
            //else
            //{
            //foreach (GridDataItem dataItem in grdReplacementEmployeeInformation.MasterTableView.Items)
            //{
            //    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
            //    dataItem.Selected = false;
            //}


            //}
        }

        protected void grdReplacementEmployeeInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdReplacementEmployeeInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR);
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdReplacementEmployeeInformation, e);

                //(item[pconst_grdReplacementEmployeeInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdReplacementEmployeeInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;

                //(item[pconst_grdReplacementEmployeeInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                //(item[pconst_grdReplacementEmployeeInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, (e.Item as GridEditableItem), grdReplacementEmployeeInformation,
                //   pconst_grdReplacementEmployeeInformation_CreationDate,
                //   pconst_grdReplacementEmployeeInformation_ModificationDate);
            }

        }

        protected void grdReplacementEmployeeInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdReplacementEmployeeInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdReplacementEmployeeInformation.Items.Count; i++)
                {
                    grdReplacementEmployeeInformation.Items[i].Edit = true;
                }
                grdReplacementEmployeeInformation.Rebind();
                ViewState["grdReplacementEmployeeInformation_Edit_Row"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, null, grdReplacementEmployeeInformation,
                   pconst_grdReplacementEmployeeInformation_CreationDate,
                   pconst_grdReplacementEmployeeInformation_ModificationDate);
        }

        protected void grdReplacementEmployeeInformation_PageIndexChanged(object source, GridPageChangedEventArgs e)
        {
            Update_Into_Detail_DataSet();
            ViewState["grdReplacementEmployeeInformation_Edit_Row"] = true;
            grdReplacementEmployeeInformation.Rebind();
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdReplacementEmployeeInformation);
        }


        #endregion


        private void Clear_Page_Control()
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                ViewState["EmployeeID"] = 0;
                txtEmployeeCode.Text = "";
                txtEmployee.Text = "";
                hdfEmployeeID.Value = "";
                txtDepartment.Text = "";
                txtDepartmentCode.Text = "";
                hdfDepartmentID.Value = "";

                txtGrade.Text = "";
                txtGradeCode.Text = "";
                hdfGradeID.Value = "";

                txtJob.Text = "";
                txtJobCode.Text = "";
                hdfJobID.Value = "";

                txtPosition.Text = "";
                txtPositionCode.Text = "";
                hdfPositionID.Value = "";

                txtOrganizationUnit.Text = "";
                txtOrganizationUnitCode.Text = "";
                hdfOrganizationUnitID.Value = "";

                txtWarehouse.Text = "";
                txtWarehouseCode.Text = "";
                hdfWarehouseID.Value = "";

                Set_Grid_Value_From_DataSet_ReplacementEmployee(0, false, true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }



        #region btnRefresh_Click

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                Set_Grid_Value_From_DataSet_ReplacementEmployee(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), false, false);
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #endregion
        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button)
        {
            try
            {
                //$$ Grid Validation

                //$$ Check Grid For Sufficient Row
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["HR_MEmployeeReplacement_Detail_DataSet"] as DataSet).Tables[0], pconst_grdReplacementEmployeeInformation_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdReplacementEmployeeInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_HR = new WS_MetaCube.WS_HR();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    int varError_Number = 0;

                    try
                    {
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_HR.HR_MEmployeeReplacement_Save(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee_ID_Lang,
                               Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                               objLogin_Information.LoginUserID, (Session["HR_MEmployeeReplacement_Detail_DataSet"] as DataSet));

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            //Clear_Page_Control();
                            Set_Grid_Value_From_DataSet_ReplacementEmployee(Convert.ToInt32(ViewState["EmployeeID"]), true, false);
                            Set_Operation_Button();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        }
                        //$$$ If insert into database is not sucessful
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }

                    }

                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_HR = null;
                    }
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        //#region Delete_From_DataSet

        //protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        //{
        //    bool varReturnVal = true;
        //    try
        //    {
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_EmployeeReplacement].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
        //        varReturnVal = false;
        //    }
        //    return varReturnVal;
        //}

        //#endregion

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == false)
            {
                BL_Common.Error_Message.ShowConfirm((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(int)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteConfirmation]["Description"].ToString(), btnDelete.ID, hdfSoftwareSubComponentID.ID);
                ViewState["Delete_Confirmation"] = true;
                return;
            }
            if (Convert.ToBoolean(ViewState["Delete_Confirmation"]) == true)
            {
                ViewState["Delete_Confirmation"] = false;
                if ((hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1] == "" ? false : Convert.ToBoolean(hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' })[1])) == false)
                {
                    hdfSoftwareSubComponentID.Value = "";
                    return;
                }
                hdfSoftwareSubComponentID.Value = "";
                objWS_HR = new WS_MetaCube.WS_HR();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();
                try
                {

                    varError_Number = objWS_HR.HR_MEmployeeReplacement_Delete(Convert.ToInt32(ViewState["EmployeeID"]));

                    //$$$ If delete from database is successful
                    if (varError_Number == 0)
                    {
                        Sql_MyDataSet.AcceptChanges();
                        Session["HR_MEmployeeReplacement_Detail_DataSet"] = Sql_MyDataSet;
                        Clear_Page_Control();
                        Set_Grid_Value_From_DataSet_ReplacementEmployee(Convert.ToInt32(ViewState["EmployeeID"]), true, false);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                    }
                    //$$$ If delete from database is not successful
                    else
                    {
                        if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                        {
                            Sql_MyDataSet.RejectChanges();
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                        }
                        else
                        {
                            Sql_MyDataSet.RejectChanges();
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    }
                    //}
                    ////$$$ If delete from dataset is not successful
                    //else
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                    //}
                }

                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {

            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                    //objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeReplacement, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID); ;
                    //
                    //SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeReplacement);
                    Session["HR_MEmployeeReplacement_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmEmployeeReplacement);

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeReplacement, hlnkHelp);
                    //BL_Common.Form_Common_Method.InsertPageContolLableInMultiLanguage(frmEmployeeReplacement, 9130, 2, "A", "Metacube", "Common_i18N", 0);
                    Set_Validator_Error_Message();
                    ViewState["EmployeeID"] = 0;
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["EmployeeID"] = Request.QueryString["ModuleID"];
                        hdfEmployeeID.Value = Request.QueryString["ModuleID"];
                        txtEmployeeCode.Text = Server.UrlDecode(Request.QueryString["Code"]);
                        txtEmployee.Text = Server.UrlDecode(Request.QueryString["Description"]);
                        Set_Grid_Value_From_DataSet_ReplacementEmployee(Convert.ToInt32(ViewState["EmployeeID"]), false, false);
                    }

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdReplacementEmployeeInformation.Columns[pconst_grdReplacementEmployeeInformation_ColIndex_ReplacementEmployeeEmployee1].Visible = true;
                    }
                    else
                    {
                        grdReplacementEmployeeInformation.Columns[pconst_grdReplacementEmployeeInformation_ColIndex_ReplacementEmployeeEmployee1].Visible = false;
                    }
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdReplacementEmployeeInformation, null);

                    Set_Operation_Button();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());


                }
                finally
                {
                    objWS_HR = null;

                }
            }
        }

        protected void btnGetDetailEmployee_Click(object sender, EventArgs e)
        {
            Set_Grid_Value_From_DataSet_ReplacementEmployee(Convert.ToInt32(ViewState["EmployeeID"]), true, false);

            if (grdReplacementEmployeeInformation.Items.Count > 0)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdReplacementEmployeeInformation);
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailEmployee);
            }
        }

        protected void imgbtnEmployeeCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtEmployeeCode_TextChanged(sender, e);
        }
        protected void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow, 0, 0, 0, 0, 0, txtEmployeeCode.Text.Trim(), 0, 0, Convert.ToDateTime(objLogin_Information.ServerDate), Convert.ToDateTime(objLogin_Information.ServerDate), Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtEmployeeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtEmployeeCode.ID, out My_DataRow,
            0, 0, 0, 0, 0, txtEmployeeCode.Text.Trim(), 0, 0, objLogin_Information.NullDate, Convert.ToByte(BL_Common.Common.Enum_SituationID.None));
            ViewState["ImageButtonClicked"] = false;
            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtEmployeeCode.Text = My_DataRow["Code"].ToString();
            txtEmployee.Text = My_DataRow["Description"].ToString();
            if (hdfEmployeeID.Value != "")
            {
                ViewState["EmployeeID"] = hdfEmployeeID.Value;
                Set_Grid_Value_From_DataSet_ReplacementEmployee(Convert.ToInt32(ViewState["EmployeeID"]), false, false);
                Set_Operation_Button();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }

            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                txtEmployee.Text = "";
                Set_Grid_Value_From_DataSet_ReplacementEmployee(0, false, true);
            }
        }
        protected void imgbtnOrganizationUnitCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }
        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Logistic, (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, objLogin_Information.LoginCompanyID, 0, txtOrganizationUnitCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, txtOrganizationUnitCode.Text.Trim());
            ViewState["ImageButtonClicked"] = false;

            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void imgbtnWarehouse_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtWarehouseCode_TextChanged(sender, e);
        }
        protected void txtWarehouseCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Warehouse_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse, txtWarehouseCode.Text.Trim(), false, (bool)ViewState["ImageButtonClicked"], txtWarehouseCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfWarehouseID.Value = My_DataRow["ID"].ToString();
            txtWarehouseCode.Text = My_DataRow["Code"].ToString();
            txtWarehouse.Text = My_DataRow["Description"].ToString();
            if (hdfWarehouseID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
            }
        }

        protected void imgbtnDepartment_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtDepartmentCode_TextChanged(sender, e);
        }
        protected void txtDepartmentCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false,
                (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment,
                txtDepartmentCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDepartmentCode.ID, out My_DataRow,
                0, txtDepartmentCode.Text.Trim(), 0, (byte)BL_Common.Common.Enum_SituationID.None);
            ViewState["ImageButtonClicked"] = false;

            hdfDepartmentID.Value = My_DataRow["ID"].ToString();
            txtDepartmentCode.Text = My_DataRow["Code"].ToString();
            txtDepartment.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["ID"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
            }
        }

        protected void imgbtnGrade_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtGradeCode_TextChanged(sender, e);
        }
        protected void txtGradeCode_TextChanged(object sender, EventArgs e)
        {

            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, txtGradeCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtGradeCode.ID, out My_DataRow);
            hdfGradeID.Value = My_DataRow["ID"].ToString();
            txtGradeCode.Text = My_DataRow["Code"].ToString();
            txtGrade.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
            }
        }

        protected void imgbtnJob_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobCode_TextChanged(sender, e);
        }
        protected void txtJobCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob, txtJobCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtJobCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;


            hdfJobID.Value = My_DataRow["ID"].ToString();
            txtJobCode.Text = My_DataRow["Code"].ToString();
            txtJob.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
            }
        }

        protected void imgbtnPosition_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtPositionCode_TextChanged(sender, e);
        }
        protected void txtPositionCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages],
                ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two,
                false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition,
                txtPositionCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtPositionCode.ID, out My_DataRow,
                0, 0, txtPositionCode.Text.Trim(), Convert.ToDateTime(objLogin_Information.NullDate), 0, 0, 0, 0, false, true, (byte)BL_Common.Common.Enum_SituationID.Two);

            hdfPositionID.Value = My_DataRow["ID"].ToString();
            txtPositionCode.Text = My_DataRow["Code"].ToString();
            txtPosition.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailEmployee);

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
            }

        }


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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeReplacement);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtEmployeeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtEmployeeCode);
                                            varControlArrayList.Add(txtEmployee);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            ViewState["EmployeeID"] = hdfEmployeeID.Value;
                                            if (hdfEmployeeID.Value != "")
                                            {
                                                Set_Grid_Value_From_DataSet_ReplacementEmployee(Convert.ToInt32(ViewState["EmployeeID"]), false, false);
                                                Set_Operation_Button();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtEmployeeCode);
                                                Set_Grid_Value_From_DataSet_ReplacementEmployee(0, false, true);
                                            }
                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.LO_MOrganizationUnit:
                                    {

                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.WM_MWarehouse:
                                    {
                                        if (varSearchComponent[2].ToString() == txtWarehouseCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfWarehouseID);
                                            varControlArrayList.Add(txtWarehouseCode);
                                            varControlArrayList.Add(txtWarehouse);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                            if (hdfWarehouseID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtWarehouseCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MPosition:
                                    {
                                        if (varSearchComponent[2].ToString() == txtPositionCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPositionID);
                                            varControlArrayList.Add(txtPositionCode);
                                            varControlArrayList.Add(txtPosition);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                            if (hdfPositionID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetailEmployee);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MJob:
                                    {
                                        if (varSearchComponent[2].ToString() == txtJobCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfJobID);
                                            varControlArrayList.Add(txtJobCode);
                                            varControlArrayList.Add(txtJob);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.Two);
                                            if (hdfJobID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPositionCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MDepartment:
                                    {
                                        if (varSearchComponent[2].ToString() == txtDepartmentCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfDepartmentID);
                                            varControlArrayList.Add(txtDepartmentCode);
                                            varControlArrayList.Add(txtDepartment);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SituationID.None);
                                            if (hdfDepartmentID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDepartmentCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade:
                                    {
                                        if (varSearchComponent[2].ToString() == txtGradeCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfGradeID);
                                            varControlArrayList.Add(txtGradeCode);
                                            varControlArrayList.Add(txtGrade);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (txtGradeCode.Text != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtGradeCode);
                                            }
                                        }
                                    }
                                    break;

                            }
                        }
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }
        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        #region Update_Into_Detail_DataSet

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_MEmployeeReplacement_Detail_DataSet"];
                if (SQL_MyDataSet_Detail_Information != null && SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < grdReplacementEmployeeInformation.Items.Count; i++)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdReplacementEmployeeInformation.PageSize * grdReplacementEmployeeInformation.CurrentPageIndex) + i][pconst_grdReplacementEmployeeInformation_Select] = (grdReplacementEmployeeInformation.Items[i][pconst_grdReplacementEmployeeInformation_Select].FindControl("chkSelectAll") as CheckBox).Checked;

                    }
                }
                Session["HR_MEmployeeReplacement_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion

    }
}

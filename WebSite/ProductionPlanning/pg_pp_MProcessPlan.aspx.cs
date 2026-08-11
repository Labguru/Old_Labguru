using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Collections;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MProcessPlan : System.Web.UI.Page
    {
        //*** Replace PP_MProcessPlan With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        //*** Changes required if module is different
        const byte pconstDataSet_Table_PP_MProcessPlanDetail = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        const string pconst_grdProcessPlanInformation_Edit = "Edit";
        const string pconst_grdProcessPlanInformation_Delete = "Delete";
        const string pconst_grdProcessPlanInformation_ProcessPlanDetailID = "ProcessPlanDetailID";
        const string pconst_grdProcessPlanInformation_ProcessPlanID = "ProcessPlanID";
        const string pconst_grdProcessPlanInformation_SequenceNo = "SequenceNo#";
        const string pconst_grdProcessPlanInformation_JobStageID = "JobStageID#";
        const string pconst_grdProcessPlanInformation_JobStageCode = "JobStageCode@";
        const string pconst_grdProcessPlanInformation_JobStage = "JobStage$";
        const string pconst_grdProcessPlanInformation_ProcessID = "ProcessID#";
        const string pconst_grdProcessPlanInformation_ProcessCode = "ProcessCode@";
        const string pconst_grdProcessPlanInformation_Process = "Process$";
        const string pconst_grdProcessPlanInformation_IsMandatory = "IsMandatory";
        const string pconst_grdProcessPlanInformation_DepartmentID = "DepartmentID";
        const string pconst_grdProcessPlanInformation_DepartmentCode = "DepartmentCode@";
        const string pconst_grdProcessPlanInformation_Department = "Department";
        const string pconst_grdProcessPlanInformation_ProcessTime = "ProcessTime#";
        const string pconst_grdProcessPlanInformation_PercentageProcessTime = "PercentageProcessTime#";
        const string pconst_grdProcessPlanInformation_EmergencyProcessTime = "EmergencyProcessTime#";
        const string pconst_grdProcessPlanInformation_PerformancePoints = "PerformancePoints";
        const string pconst_grdProcessPlanInformation_Performancebonuspoint_A = "Performance_BP_A";
        const string pconst_grdProcessPlanInformation_Performancebonuspoint_P = "Performance_BP_P";
        const string pconst_grdProcessPlanInformation_Remarks = "Remarks";
        const string pconst_grdProcessPlanInformation_Remarks1 = "Remarks1";
        const string pconst_grdProcessPlanInformation_Createdby = "Createdby";
        const string pconst_grdProcessPlanInformation_CreationDate = "CreationDate";
        const string pconst_grdProcessPlanInformation_ModifyBy = "ModifyBy";
        const string pconst_grdProcessPlanInformation_ModificationDate = "ModificationDate";

        //*** Changes required grid column index constants
        const int pconst_grdProcessPlanInformation_ColIndex_Edit = 0;
        const int pconst_grdProcessPlanInformation_ColIndex_Delete = 1;
        const int pconst_grdProcessPlanInformation_ColIndex_ProcessPlanDetailID = 2;
        const int pconst_grdProcessPlanInformation_ColIndex_ProcessPlanID = 3;
        const int pconst_grdProcessPlanInformation_ColIndex_SequenceNo = 4;
        const int pconst_grdProcessPlanInformation_ColIndex_JobStageID = 5;
        const int pconst_grdProcessPlanInformation_ColIndex_JobStageCode = 6;
        const int pconst_grdProcessPlanInformation_ColIndex_JobStage = 7;
        const int pconst_grdProcessPlanInformation_ColIndex_ProcessID = 8;
        const int pconst_grdProcessPlanInformation_ColIndex_ProcessCode = 9;
        const int pconst_grdProcessPlanInformation_ColIndex_Process = 10;
        const int pconst_grdProcessPlanInformation_ColIndex_IsMandatory = 11;
        const int pconst_grdProcessPlanInformation_ColIndex_DepartmentID = 12;
        const int pconst_grdProcessPlanInformation_ColIndex_DepartmentCode = 13;
        const int pconst_grdProcessPlanInformation_ColIndex_Department = 14;
        const int pconst_grdProcessPlanInformation_ColIndex_ProcessTime = 15;
        const int pconst_grdProcessPlanInformation_ColIndex_PercentageProcessTime = 16;
        const int pconst_grdProcessPlanInformation_ColIndex_EmergencyProcessTime = 17;
        const int pconst_grdProcessPlanInformation_ColIndex_PerformancePoints = 18;
        const int pconst_grdProcessPlanInformation__ColIndex_Performancebonuspoint_A = 19;
        const int pconst_grdProcessPlanInformation__ColIndex_Performancebonuspoint_P = 20;
        const int pconst_grdProcessPlanInformation_ColIndex_Remarks = 21;
        const int pconst_grdProcessPlanInformation_ColIndex_Remarks1 = 22;
        const int pconst_grdProcessPlanInformation_ColIndex_Createdby = 23;
        const int pconst_grdProcessPlanInformation_ColIndex_CreationDate = 24;
        const int pconst_grdProcessPlanInformation_ColIndex_ModifyBy = 25;
        const int pconst_grdProcessPlanInformation_ColIndex_ModificationDate = 26;

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MProcessPlan_Detail"];
            decimal varTotalPercentage = 0;
            decimal varPerPercentage = 0;
            try
            {
                if ((grdProcessPlanInformation.EditItems.Count != 0) || (grdProcessPlanInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessPlanInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PP_MProcessPlan_Detail"] as DataSet).Tables[0], pconst_grdProcessPlanInformation_ProcessID, pconst_grdProcessPlanInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessPlanInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdProcessPlanInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_MProcessPlan_Detail"] as DataSet).Tables[0], pconst_grdProcessPlanInformation_ColIndex_ProcessPlanDetailID, pconst_grdProcessPlanInformation_ColIndex_Delete, false, pconst_grdProcessPlanInformation_ColIndex_SequenceNo) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessPlanInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdProcessPlanInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_MProcessPlan_Detail"] as DataSet).Tables[0], pconst_grdProcessPlanInformation_ColIndex_ProcessPlanDetailID, pconst_grdProcessPlanInformation_ColIndex_Delete, false, pconst_grdProcessPlanInformation_ColIndex_JobStageID, pconst_grdProcessPlanInformation_ColIndex_ProcessID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessPlanInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("Delete = true");
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SequenceNo"]) > (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count - dr.Length)) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Delete"]) == false))
                    {
                        ajxmngr.Alert((ViewState["PP_MProcessPlan_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProcessPlanInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }


                //Neha
                for (int i = 0; i < (Session["PP_MProcessPlan_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean((Session["PP_MProcessPlan_Detail"] as DataSet).Tables[0].Rows[i]["Delete"]) == false)
                    {
                        varTotalPercentage = varTotalPercentage + Convert.ToDecimal((Session["PP_MProcessPlan_Detail"] as DataSet).Tables[0].Rows[i]["PercentageProcessTime"]);
                    }
                }
                if (varTotalPercentage > 100 || varTotalPercentage < 100)
                {
                    ajxmngr.Alert("Total Process Time Percentage Should Be 100, Currently It Is " + varTotalPercentage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                }

                //for (int i = 0; i < (Session["PP_MProcessPlan_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                //{
                //    if (Convert.ToBoolean((Session["PP_MProcessPlan_Detail"] as DataSet).Tables[0].Rows[i]["Delete"]) == false)
                //    {
                //        varPerPercentage = varPerPercentage + Convert.ToDecimal((Session["PP_MProcessPlan_Detail"] as DataSet).Tables[0].Rows[i]["PerformancePoints"]);
                //    }
                //}
                //if (varPerPercentage > 100 || varPerPercentage < 100)
                //{
                //    ajxmngr.Alert("Total Performance Percentage Should Be 100, Currently It Is " + varPerPercentage);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (ViewState["PP_MProcessPlan_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (ViewState["PP_MProcessPlan_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["PP_MProcessPlan_DataSet"] == null ? null : (Session["PP_MProcessPlan_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MProcessPlan_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MProcessPlan_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                ViewState["ProcessPlanID"] = (Session["PP_MProcessPlan_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["ProcessPlanID"].ToString();
                txtCode.Text = (Session["PP_MProcessPlan_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (Session["PP_MProcessPlan_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                hdfOrganizationUnitID.Value = (Session["PP_MProcessPlan_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"].ToString();
                txtOrganizationUnitCode.Text = (Session["PP_MProcessPlan_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"].ToString();
                txtOrganizationUnit.Text = (Session["PP_MProcessPlan_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["OrganizationUnit"].ToString();

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ProcessPlanID"]), false, false);

                //*** Screen wise changes
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                lblCreatedBy.Text = (Session["PP_MProcessPlan_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["PP_MProcessPlan_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (Session["PP_MProcessPlan_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (Session["PP_MProcessPlan_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_MProcessPlan_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["PP_MProcessPlan_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["OrganizationUnitCode"] = txtOrganizationUnitCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["OrganizationUnit"] = txtOrganizationUnit.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["OrganizationUnitID"] = Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value);
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["PP_MProcessPlan_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
            return varReturnVal;
        }

        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";

                hdfOrganizationUnitID.Value = "";
                txtOrganizationUnitCode.Text = "";
                txtOrganizationUnit.Text = "";

                hdfReferenceProcessPlanID.Value = "";
                txtReferenceProcessPlanCode.Text = "";
                txtReferenceProcessPlan.Text = "";

                //*** Screen wise changes
                ViewState["ProcessPlanID"] = 0;

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ProcessPlanID"]), true, false);

                Session["PP_MProcessPlan_DataAdapter"] = null;
                Session["PP_MProcessPlan_DataSet"] = null;

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                hdfSearchComponent.Value = "";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varProcessPlanID, bool varFromPageLoad, bool varReferenceWise)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdProcessPlanInformation);
                if (varProcessPlanID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProcessPlanInformation);
                    Session["PP_MProcessPlan_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["PP_MProcessPlan_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varProcessPlanID == 0 && varFromPageLoad == false)
                {
                    (Session["PP_MProcessPlan_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["PP_MProcessPlan_Detail_Original"] = (Session["PP_MProcessPlan_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MProcessPlan_Search_Detail_Information(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, varProcessPlanID, varReferenceWise);
                    Session["PP_MProcessPlan_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_MProcessPlan_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varProcessPlanID, bool varFromPageLoad, bool varReferenceWise)
        {
            try
            {
                if (Search_Detail_Information(varProcessPlanID, varFromPageLoad, varReferenceWise) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdProcessPlanInformation.DataSource = (DataSet)Session["PP_MProcessPlan_Detail"];
                    grdProcessPlanInformation.VirtualItemCount = (Session["PP_MProcessPlan_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdProcessPlanInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan, hlnkHelp);
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan, txtReferenceProcessPlanCode, txtReferenceProcessPlanCode.ID, imgbtnReferenceProcessPlan.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");

        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MProcessPlan_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;

                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ProcessPlanID"] = 0;

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ProcessPlanID"]), true, false);
                    Set_Operation_Button();


                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                    {
                        grdProcessPlanInformation.Columns[pconst_grdProcessPlanInformation_ColIndex_Remarks1].Visible = true;
                    }
                    else
                    {
                        grdProcessPlanInformation.Columns[pconst_grdProcessPlanInformation_ColIndex_Remarks1].Visible = false;
                    }

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {

                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvCode.Enabled = false;
                            ViewState["AutomaticNumberingSystem"] = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }

                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void imgbtnOrganizationUnit_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationUnitCode_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                txtCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
        }

        protected void txtReferenceProcessPlan_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan, txtReferenceProcessPlanCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtReferenceProcessPlanCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfReferenceProcessPlanID.Value = My_DataRow["ID"].ToString();
            txtReferenceProcessPlanCode.Text = My_DataRow["Code"].ToString();
            txtReferenceProcessPlan.Text = My_DataRow["Description"].ToString();

            if (hdfReferenceProcessPlanID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceProcessPlanCode);
            }
        }

        protected void txtOrganizationUnitCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfOrganizationUnitID.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();

            if (hdfOrganizationUnitID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceProcessPlanCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    string varProcessPlanCode;
                    int varError_Number = 0;
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_MProcessPlan_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan,
                                Convert.ToInt32((Session["PP_MProcessPlan_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[pvarDataSet_RowCounter]["ProcessPlanID"].ToString()), objLogin_Information.LoginReferenceID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], (Session["PP_MProcessPlan_Detail"]) as DataSet);

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet() == true)
                                {
                                    Set_Control_Value_From_DataSet();
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                                }
                            }
                            //$$$ If update into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_MProcessPlan_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan, objLogin_Information.LoginReferenceID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], (Session["PP_MProcessPlan_Detail"]) as DataSet, out varProcessPlanCode);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varProcessPlanCode;
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_MProcessPlan_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan, objLogin_Information.LoginReferenceID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_MProcessPlan_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan, objLogin_Information.LoginReferenceID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_MProcessPlan_DataSet"] = Sql_MyDataSet;
                    Session["PP_MProcessPlan_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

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
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    Sql_MyDataSet = (DataSet)Session["PP_MProcessPlan_DataSet"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Count;
                    int varDeletedProcessPlanID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[(int)ViewState["DataSet_RowCounter"]]["ProcessPlanID"].ToString());

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_MProcessPlan_Delete(varDeletedProcessPlanID, objLogin_Information.LoginReferenceID);

                        //$$$ If delete from databaseLH is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["PP_MProcessPlan_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && ((int)ViewState["DataSet_RowCounter"] == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == ((int)ViewState["DataSet_RowCounter"] + 1))
                                {
                                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                }
                                Set_Control_Value_From_DataSet();
                                Set_Navigate_Button();

                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                            }
                        }
                        //$$$ If delete from database is not successful
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                            }
                            else
                            {
                                Sql_MyDataSet.RejectChanges();
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);

                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (Session["PP_MProcessPlan_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MProcessPlan_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_MProcessPlan_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #region Grid Related code

        protected void grdProcessPlanInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MProcessPlan_Detail"];

                for (int i = 0; i < grdProcessPlanInformation.Items.Count; i++)
                {
                    BL_Common.Form_Common_Method.Set_Edit_Delete_Column(grdProcessPlanInformation, (Session["PP_MProcessPlan_Detail"] as DataSet).Tables[0], pconst_grdProcessPlanInformation_Edit, pconst_grdProcessPlanInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdProcessPlanInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdProcessPlanInformation.DataSource = (DataSet)Session["PP_MProcessPlan_Detail"];
            }
        }

        protected void grdProcessPlanInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdProcessPlanInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdProcessPlanInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdProcessPlanInformation_DepartmentCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdProcessPlanInformation_DepartmentCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdProcessPlanInformation_Department].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdProcessPlanInformation_Department].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdProcessPlanInformation_PercentageProcessTime].Controls[0] as RadNumericTextBox).MinValue = 0.1;
                (item[pconst_grdProcessPlanInformation_PercentageProcessTime].Controls[0] as RadNumericTextBox).MaxValue = 100;

                (item[pconst_grdProcessPlanInformation_PerformancePoints].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdProcessPlanInformation_PerformancePoints].Controls[0] as RadNumericTextBox).MaxValue = 1000;
                (item[pconst_grdProcessPlanInformation_PerformancePoints].Controls[0] as RadNumericTextBox).MaxLength = 6;
                (item[pconst_grdProcessPlanInformation_PerformancePoints].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                (item[pconst_grdProcessPlanInformation_PerformancePoints].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;

                (item[pconst_grdProcessPlanInformation_Performancebonuspoint_A].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdProcessPlanInformation_Performancebonuspoint_A].Controls[0] as RadNumericTextBox).MaxValue = 1000;
                (item[pconst_grdProcessPlanInformation_Performancebonuspoint_A].Controls[0] as RadNumericTextBox).MaxLength = 6;
                (item[pconst_grdProcessPlanInformation_Performancebonuspoint_A].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                (item[pconst_grdProcessPlanInformation_Performancebonuspoint_A].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;

                (item[pconst_grdProcessPlanInformation_Performancebonuspoint_P].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdProcessPlanInformation_Performancebonuspoint_P].Controls[0] as RadNumericTextBox).MaxValue = 1000;
                (item[pconst_grdProcessPlanInformation_Performancebonuspoint_P].Controls[0] as RadNumericTextBox).MaxLength = 6;
                (item[pconst_grdProcessPlanInformation_Performancebonuspoint_P].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                (item[pconst_grdProcessPlanInformation_Performancebonuspoint_P].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                //Add Auto sequence number in item InitInsert Command
                (item[pconst_grdProcessPlanInformation_ProcessTime].Controls[0] as RadTimePicker).DateInput.DateFormat = "hh:mm:ss tt";
                (item[pconst_grdProcessPlanInformation_ProcessTime].Controls[0] as RadTimePicker).DateInput.DisplayDateFormat = "HH:mm:ss tt";
                (item[pconst_grdProcessPlanInformation_ProcessTime].Controls[0] as RadDatePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);

                (item[pconst_grdProcessPlanInformation_EmergencyProcessTime].Controls[0] as RadTimePicker).DateInput.DisplayDateFormat = "HH:mm:ss tt";
                (item[pconst_grdProcessPlanInformation_EmergencyProcessTime].Controls[0] as RadTimePicker).DateInput.DateFormat = "hh:mm:ss tt";
                (item[pconst_grdProcessPlanInformation_EmergencyProcessTime].Controls[0] as RadDatePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);


                if (Convert.ToBoolean(ViewState["IsInitInsertMode"]) == true)
                {
                    if (grdProcessPlanInformation.Items.Count == 0)
                    {
                        (item[pconst_grdProcessPlanInformation_SequenceNo].Controls[0] as RadNumericTextBox).Text = ((item[pconst_grdProcessPlanInformation_SequenceNo].Controls[0] as RadNumericTextBox).Text) + 1.ToString();
                    }
                    else
                    {
                        (item[pconst_grdProcessPlanInformation_SequenceNo].Controls[0] as RadNumericTextBox).Text = (grdProcessPlanInformation.Items.Count + 1).ToString();
                    }
                    ViewState["IsInitInsertMode"] = false;
                }
                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdProcessPlanInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdProcessPlanInformation_SequenceNo].Controls[0] as RadNumericTextBox), (item[pconst_grdProcessPlanInformation_Remarks1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdProcessPlanInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdProcessPlanInformation_SequenceNo].Controls[0] as RadNumericTextBox), (item[pconst_grdProcessPlanInformation_Remarks].Controls[0] as TextBox));
                }
            }
            if (e.Item is GridCommandItem)
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    hdfItemCommandLabelName.Value = pconst_grdProcessPlanInformation_ProcessCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
                else
                {
                    hdfItemCommandLabelName.Value = pconst_grdProcessPlanInformation_Process + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
            }
        }
        protected void grdProcessPlanInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdProcessPlanInformation_Row"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdProcessPlanInformation_JobStageCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdProcessPlanInformation_JobStageCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobStageCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobStage, ((e.Item as GridEditableItem)[pconst_grdProcessPlanInformation_JobStageCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProcessPlanInformation_JobStageCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProcessPlanInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdProcessPlanInformation_ProcessCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdProcessPlanInformation_ProcessCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProcessCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, ((e.Item as GridEditableItem)[pconst_grdProcessPlanInformation_ProcessCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProcessPlanInformation_ProcessCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProcessPlanInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdProcessPlanInformation_JobStage].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdProcessPlanInformation_JobStage].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobStageCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobStage, ((e.Item as GridEditableItem)[pconst_grdProcessPlanInformation_JobStage].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProcessPlanInformation_JobStage.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProcessPlanInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdProcessPlanInformation_Process].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdProcessPlanInformation_Process].Controls[0] as TextBox).TextChanged += new EventHandler(txtProcessCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, ((e.Item as GridEditableItem)[pconst_grdProcessPlanInformation_Process].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProcessPlanInformation_Process.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProcessPlanInformation.ID);
                }

            }
            //Below code has been added by rupesh on 05-07-2019 to restrict Export to Excel based on User access..
            if (e.Item.ItemType == GridItemType.CommandItem)
            {
                if (Convert.ToBoolean((ViewState["PP_MProcessPlan_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_ExporttoExcel]["Hasprivilege"]) == false)
                {
                    var BtnExceltoExcel = (Button)e.Item.FindControl("gridBtnExcel");
                    BtnExceltoExcel.Visible = false;
                }
            }
            //End
        }

        protected void txtJobStageCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobStage, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdProcessPlanInformation_JobStageCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdProcessPlanInformation_JobStageID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdProcessPlanInformation_JobStageCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdProcessPlanInformation_JobStage].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdProcessPlanInformation_JobStageID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProcessPlanInformation_ProcessCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProcessPlanInformation_Process].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProcessPlanInformation_JobStageCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProcessPlanInformation_JobStage].Controls[0] as TextBox));
                }
            }
        }

        protected void txtProcessCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdProcessPlanInformation_ProcessCode.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdProcessPlanInformation_ProcessID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdProcessPlanInformation_ProcessCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdProcessPlanInformation_Process].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdProcessPlanInformation_IsMandatory].Controls[0] as CheckBox).Checked = Convert.ToBoolean((My_DataRow["IsMandatory"].ToString() == "" ? false : My_DataRow["IsMandatory"]));
            (varGridEditableItem[pconst_grdProcessPlanInformation_DepartmentID].Controls[0] as RadNumericTextBox).Text = My_DataRow["DepartmentID"].ToString();
            (varGridEditableItem[pconst_grdProcessPlanInformation_DepartmentCode].Controls[0] as TextBox).Text = My_DataRow["DepartmentCode"].ToString();
            (varGridEditableItem[pconst_grdProcessPlanInformation_Department].Controls[0] as TextBox).Text = My_DataRow["Department"].ToString();


            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdProcessPlanInformation_ProcessID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProcessPlanInformation_ProcessTime].Controls[0] as RadTimePicker));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProcessPlanInformation_ProcessCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProcessPlanInformation_Process].Controls[0] as TextBox));
                }
            }
        }

        protected void grdProcessPlanInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            //$$$ If New row or exiting row information confirmed by user
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["PP_MProcessPlan_Detail"] = null;
                Session["PP_MProcessPlan_Detail"] = (Session["PP_MProcessPlan_Detail_Original"] as DataSet).Copy();
            }

            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                )
            {
                ViewState["Set_Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    ViewState["ProcessPlanID"] = (grdProcessPlanInformation.Items[e.Item.ItemIndex][pconst_grdProcessPlanInformation_ProcessPlanID]).Text;

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MProcessPlan_Detail"];

                    if ((objWS_ProductionPlanning.PP_MProcessPlan_Check_Process_Plan(Convert.ToInt32(ViewState["ProcessPlanID"])) == true) && (Convert.ToInt32(ViewState["ProcessPlanID"]) != 0))
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["PP_MProcessPlan_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    }
                    else
                    {
                        e.Canceled = false;
                    }
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdProcessPlanInformation.EditItems.Count != 0) || (grdProcessPlanInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MProcessPlan_Detail"];

                    if ((objWS_ProductionPlanning.PP_MProcessPlan_Check_Process_Plan(Convert.ToInt32(ViewState["ProcessPlanID"])) == true) && (Convert.ToInt32(ViewState["ProcessPlanID"]) != 0))
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["PP_MProcessPlan_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    }
                    else
                    {
                        e.Canceled = false;
                    }
                    ViewState["IsInitInsertMode"] = true;
                }

                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["PP_MProcessPlan_Detail"] as DataSet).Tables[0], pconst_grdProcessPlanInformation_Edit, pconst_grdProcessPlanInformation_Delete, "SequenceNo");
                }
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdProcessPlanInformation_SequenceNo)
                {
                    ajxmngr.Alert((ViewState["PP_MProcessPlan_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProcessPlanInformation, varItemIndex, pconst_grdProcessPlanInformation_SequenceNo);
                }
                if (varColumnUniqueName == pconst_grdProcessPlanInformation_JobStageID)
                {
                    ajxmngr.Alert((ViewState["PP_MProcessPlan_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProcessPlanInformation, varItemIndex, pconst_grdProcessPlanInformation_JobStageCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProcessPlanInformation, varItemIndex, pconst_grdProcessPlanInformation_JobStage);
                    }
                }
                if (varColumnUniqueName == pconst_grdProcessPlanInformation_ProcessID)
                {
                    ajxmngr.Alert((ViewState["PP_MProcessPlan_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProcessPlanInformation, varItemIndex, pconst_grdProcessPlanInformation_ProcessCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProcessPlanInformation, varItemIndex, pconst_grdProcessPlanInformation_Process);
                    }
                }
                if (varColumnUniqueName == pconst_grdProcessPlanInformation_ProcessTime)
                {
                    ajxmngr.Alert((ViewState["PP_MProcessPlan_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProcessPlanInformation, varItemIndex, pconst_grdProcessPlanInformation_ProcessTime);
                }
                if (varColumnUniqueName == pconst_grdProcessPlanInformation_PercentageProcessTime)
                {
                    ajxmngr.Alert("Please Select Percentage Process Time");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProcessPlanInformation, varItemIndex, pconst_grdProcessPlanInformation_PercentageProcessTime);
                }

                if (varColumnUniqueName == pconst_grdProcessPlanInformation_EmergencyProcessTime)
                {
                    ajxmngr.Alert((ViewState["PP_MProcessPlan_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdProcessPlanInformation, varItemIndex, pconst_grdProcessPlanInformation_EmergencyProcessTime);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MProcessPlan_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {

                                DataSet_Row[pconst_grdProcessPlanInformation_Delete] = false;
                                DataSet_Row[pconst_grdProcessPlanInformation_ProcessPlanDetailID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Add(DataSet_Row);
                                Session["PP_MProcessPlan_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdProcessPlanInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdProcessPlanInformation_Edit] = true;
                                Session["PP_MProcessPlan_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdProcessPlanInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    if ((objWS_ProductionPlanning.PP_MProcessPlan_Check_Process_Plan(Convert.ToInt32(ViewState["ProcessPlanID"])) == true) && (Convert.ToInt32(ViewState["ProcessPlanID"]) != 0))
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["PP_MProcessPlan_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MProcessPlan_Detail"];
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[e.Item.ItemIndex][pconst_grdProcessPlanInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[e.Item.ItemIndex][pconst_grdProcessPlanInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MProcessPlanDetail].Rows[e.Item.ItemIndex][pconst_grdProcessPlanInformation_Delete].ToString()));
                        Session["PP_MProcessPlan_Detail"] = SQL_MyDataSet_Detail_Information;
                    }
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        #endregion
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobStage))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessPlanInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtJobStageCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_JobStageCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtJobStageCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_JobStage].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessPlanInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtProcessCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_ProcessCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtProcessCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_Process].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            //Exit
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (varSearchComponent_Grid.Length == 1)
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        }
                        else
                        {
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                        }
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcessPlan:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (txtCode.Text != "" && txtDescription.Text != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                            }
                                        }
                                        if (varSearchComponent[2].ToString() == txtReferenceProcessPlanCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfReferenceProcessPlanID);
                                            varControlArrayList.Add(txtReferenceProcessPlanCode);
                                            varControlArrayList.Add(txtReferenceProcessPlan);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfReferenceProcessPlanID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnGetDetail);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceProcessPlanCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit:
                                    {
                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnitID);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            if (hdfOrganizationUnitID.Value != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceProcessPlanCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobStage:
                                    {
                                        if (varSearchComponent_Grid[2] == grdProcessPlanInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessPlanInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdProcessPlanInformation_JobStageCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_JobStageID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_JobStageCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_JobStage].Controls[0] as TextBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_JobStageID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_ProcessCode].Controls[0] as TextBox);
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_Process].Controls[0] as TextBox);
                                                    }
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_JobStageCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_JobStage].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdProcessPlanInformation_Row"] = null;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProcess:
                                    {
                                        //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                        if (varSearchComponent_Grid[2] == grdProcessPlanInformation.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProcessPlanInformation_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdProcessPlanInformation_ProcessCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_ProcessID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_ProcessCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_Process].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_DepartmentID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_DepartmentCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_Department].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_IsMandatory].Controls[0] as CheckBox);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";

                                                if (((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_ProcessID].Controls[0] as RadNumericTextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_ProcessTime].Controls[0] as RadTimePicker);
                                                }
                                                else
                                                {
                                                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_ProcessCode].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProcessPlanInformation_Process].Controls[0] as TextBox));
                                                    }
                                                }
                                            }
                                            Session["grdProcessPlanInformation_Row"] = null;
                                        }
                                    }
                                    break;
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                            hdfSearchComponent.Value = "";
                        }
                    }
                    break;
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void btnGetDetail_SearchCriteria_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["GetDetail_SearchCriteria"] = true;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfReferenceProcessPlanID.Value), false, true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtReferenceProcessPlanCode);
            }
        }
        protected void imgbtnReferenceProcessPlan_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtReferenceProcessPlan_TextChanged(sender, e);
        }


    }
}

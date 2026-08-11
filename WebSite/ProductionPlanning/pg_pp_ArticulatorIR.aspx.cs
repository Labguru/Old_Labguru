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
using System.IO;
using CrystalDecisions.CrystalReports.Engine;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_ArticulatorIR : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_ArticulatorIR = 0;
        //const byte pconstDataSet_Table_PP_TJobDispatchDetail = 0;
        //const byte pconstDataSet_Table_Invoice_TCD_Information = 0;
        //const byte pconstDataSet_Table_Invoice_Slab_Information = 1;
        //const byte pconstDataSet_Table_Invoice_OtherTCD_Information = 2;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        //WS_DentaSoft.WS_General objWS_General;
        int pvarDataSet_RowCounter;

        ////Grid New Code
        ////*** Changes required grid column uniquename constants
        const string pconst_grdArticulatorIR_Edit = "Edit";
        const string pconst_grdArticulatorIR_Delete = "Delete";
        //const string pconst_grdArticulatorIR_JobDispatchDetailID = "JobDispatchDetailID";
        const string pconst_grdArticulatorIR_IRID = "IRID";
        const string pconst_grdArticulatorIR_JobEntryID = "JobEntryID";
        const string pconst_grdArticulatorIR_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdArticulatorIR_JobEntryNo = "JobEntryNo#";
        const string pconst_grdArticulatorIR_BarCodeNo = "BarCodeNo";
        const string pconst_grdArticulatorIR_EmployeeID = "EmployeeID";
        const string pconst_grdArticulatorIR_EmployeeCode = "EmployeeCode";
        const string pconst_grdArticulatorIR_Employee = "Employee#";
        const string pconst_grdArticulatorIR_FinalPrice = "FinalPrice";
        const string pconst_grdArticulatorIR_TypeID = "TypeID#";
        const string pconst_grdArticulatorIR_Date = "Date#";
        const string pconst_grdArticulatorIR_Remark = "Remark";
        //const string pconst_grdArticulatorIR_Remark1 = "Remark1";
        const string pconst_grdArticulatorIR_Createdby = "Createdby";
        const string pconst_grdArticulatorIR_CreationDate = "CreationDate";
        const string pconst_grdArticulatorIR_ModifyBy = "ModifyBy";
        const string pconst_grdArticulatorIR_ModificationDate = "ModificationDate";

        ////*** Changes required grid column index constants

        const int pconst_grdArticulatorIR_ColIndex_Edit = 0;
        const int pconst_grdArticulatorIR_ColIndex_Delete = 1;
        const int pconst_grdArticulatorIR_ColIndex_IRID = 2;
        const int pconst_grdArticulatorIR_ColIndex_JobEntryID = 3;
        const int pconst_grdArticulatorIR_ColIndex_JobEntryReferenceID = 4;
        const int pconst_grdArticulatorIR_ColIndex_JobEntryNo = 5;
        const int pconst_grdArticulatorIR_ColIndex_BarCodeNo = 6;
        const int pconst_grdArticulatorIR_ColIndex_EmployeeID = 7;
        const int pconst_grdArticulatorIR_ColIndex_EmployeeCode = 8;
        const int pconst_grdArticulatorIR_ColIndex_Employee = 9;
        const int pconst_grdArticulatorIR_ColIndex_FinalPrice = 10;
        const int pconst_grdArticulatorIR_ColIndex_TypeID = 11;
        const int pconst_grdArticulatorIR_ColIndex_Remark = 12;
        //const int pconst_grdArticulatorIR_ColIndex_Remark1 = 31;
        const int pconst_grdArticulatorIR_ColIndex_Createdby = 13;
        const int pconst_grdArticulatorIR_ColIndex_CreationDate = 14;
        const int pconst_grdArticulatorIR_ColIndex_ModifyBy = 15;
        const int pconst_grdArticulatorIR_ColIndex_ModificationDate = 16;




        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
            }
            catch (Exception ex)
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PP_TJobDispatch_DataSet"] as DataSet) == null ? null : (ViewState["PP_TJobDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_ArticulatorIR]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TJobDispatch_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TJobDispatch_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, false);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);


                ViewState["JobDispatchID"] = (ViewState["PP_TJobDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows[pvarDataSet_RowCounter]["JobDispatchID"].ToString();
                ViewState["ReferenceID"] = (ViewState["PP_TJobDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();



                lblCreatedBy.Text = (ViewState["PP_TJobDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (ViewState["PP_TJobDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (ViewState["PP_TJobDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (ViewState["PP_TJobDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["PP_TJobDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows.Count.ToString();

                Set_Grid_Value_From_DataSet_JobDelivery(Convert.ToInt32(ViewState["JobDispatchID"]), false, false);




            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information
        //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_JobDelivery(int varJobDeliveryID, bool varFromPageLoad, bool varGetDetail)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            try
            {
                //BL_Common.Grid_Common_Function.Clear_Grid(grdArticulatorIR);
                if (varFromPageLoad == false && varJobDeliveryID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdArticulatorIR);
                    ViewState["PP_TJobDispatch_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TJobDispatch_Detail_Original"] = (ViewState["PP_TJobDispatch_Detail"] as DataSet).Copy();
                }
                else if (varFromPageLoad == true)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();


                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_Articulator_Search_Detail_Information("", 0, 0, Convert.ToDateTime(objLogin_Information.NullDate));

                    ViewState["PP_TJobDispatch_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TJobDispatch_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //*** Screen wise changes for parameter
                    //SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobDispatch_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, Convert.ToInt32(ViewState["ReferenceID"]), varJobDeliveryID, 0, false, false, objLogin_Information.NullDate, objLogin_Information.NullDate, 0, 0, 0, txtOutgoingCourierAWBNo.Text, varGetDetail);
                    //SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobDispatch_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, varJobDeliveryID, 0, false, false, objLogin_Information.NullDate, objLogin_Information.NullDate, Convert.ToByte(cmbDeliveryMode.SelectedValue), Convert.ToInt32(hdfoutgoingcourierid.Value == "" ? "0" : hdfoutgoingcourierid.Value), Convert.ToInt32(hdfDeliveryBoyEMPID.Value == "" ? "0" : hdfDeliveryBoyEMPID.Value), txtOutgoingCourierAWBNo.Text, varGetDetail);
                    ViewState["PP_TJobDispatch_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_TJobDispatch_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }
        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet_JobDelivery(int varJobDeliveryID, bool varFromPageLoad, bool varGetDetail)
        {
            try
            {
                if (Search_Detail_Information_JobDelivery(varJobDeliveryID, varFromPageLoad, varGetDetail) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    // decimal varTotalPrice = 0;

                    grdArticulatorIR.DataSource = (DataSet)ViewState["PP_TJobDispatch_Detail"];
                    grdArticulatorIR.VirtualItemCount = (ViewState["PP_TJobDispatch_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdArticulatorIR.Rebind();

                    //for (int i = 0; i < (ViewState["PP_TJobDispatch_Detail"] as DataSet).Tables[0].Rows.Count ; i++)
                    //{
                    //    varTotalPrice = varTotalPrice + Math.Round(Convert.ToDecimal((ViewState["PP_TJobDispatch_Detail"] as DataSet).Tables[0].Rows[i]["TotalPrice"].ToString()),2);// + varAlloyRate), 2);
                    //}

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }
        #endregion

        #region Saving_Validation
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if ((grdArticulatorIR.EditItems.Count != 0) || (grdArticulatorIR.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdArticulatorIR);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_TJobDispatch_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_ArticulatorIR], pconst_grdArticulatorIR_JobEntryNo, pconst_grdArticulatorIR_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdArticulatorIR);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdArticulatorIR, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_TJobDispatch_Detail"] as DataSet).Tables[0], pconst_grdArticulatorIR_ColIndex_IRID, pconst_grdArticulatorIR_ColIndex_Delete, false, pconst_grdArticulatorIR_ColIndex_JobEntryID, pconst_grdArticulatorIR_ColIndex_JobEntryReferenceID, pconst_grdArticulatorIR_ColIndex_JobEntryNo, pconst_grdArticulatorIR_ColIndex_BarCodeNo, pconst_grdArticulatorIR_ColIndex_EmployeeID, pconst_grdArticulatorIR_ColIndex_EmployeeCode, pconst_grdArticulatorIR_ColIndex_Employee, pconst_grdArticulatorIR_ColIndex_TypeID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdArticulatorIR);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                DataSet MyDataSet = (ViewState["PP_TJobDispatch_Detail"] as DataSet);

                if (MyDataSet.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < MyDataSet.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(MyDataSet.Tables[0].Rows[i][pconst_grdArticulatorIR_Delete]) == true && Convert.ToInt32(MyDataSet.Tables[0].Rows[i][pconst_grdArticulatorIR_IRID]) != 0)
                        {
                            int varJobEntryID, varJobEntryreferenceID;
                            varJobEntryID = Convert.ToInt32(MyDataSet.Tables[0].Rows[i][pconst_grdArticulatorIR_JobEntryID]);
                            varJobEntryreferenceID = Convert.ToInt32(MyDataSet.Tables[0].Rows[i][pconst_grdArticulatorIR_JobEntryReferenceID]);
                            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                            if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch,
                                varJobEntryID, varJobEntryreferenceID, 1) == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReferenceExisNotAllowed]["Description"].ToString());
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }



                // }
                //grid repeated row information Screen wise

                DataRow[] dr = (ViewState["PP_TJobDispatch_Detail"] as DataSet).Tables[0].Select("Delete = false");
                if (dr.Length > 0)
                {
                    for (int i = 0; i < dr.Length; i++)
                    {
                        for (int j = 0; j < dr.Length; j++)
                        {
                            if (i != j)
                            {
                                if ((dr[i][pconst_grdArticulatorIR_JobEntryNo.Remove(pconst_grdArticulatorIR_JobEntryNo.IndexOf("#"))].ToString() == dr[j][pconst_grdArticulatorIR_JobEntryNo.Remove(pconst_grdArticulatorIR_JobEntryNo.IndexOf("#"))].ToString()) && (dr[i][pconst_grdArticulatorIR_JobEntryReferenceID].ToString() == dr[j][pconst_grdArticulatorIR_JobEntryReferenceID].ToString()))
                                {
                                    //if ((dr[i][pconst_grdArticulatorIR_ProductID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType) || (dr[j][pconst_grdArticulatorIR_ProductID].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType))
                                    //{
                                    //    grdArticulatorIR.MasterTableView.ItemStyle.BackColor = System.Drawing.Color.White;
                                    //    grdArticulatorIR.Items[i].BackColor = System.Drawing.Color.Tan;
                                    //    grdArticulatorIR.Items[j].BackColor = System.Drawing.Color.Tan;
                                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString() + (i + 1) + " & " + (j + 1));
                                    //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    //}

                                    //if (dr[i][pconst_grdArticulatorIR_ProductID].ToString() == dr[j][pconst_grdArticulatorIR_ProductID].ToString())
                                    //{
                                    //    if ((dr[i][pconst_grdArticulatorIR_JobDesignComp].ToString() == "") || (dr[j][pconst_grdArticulatorIR_JobDesignComp].ToString() == ""))
                                    //    {
                                    //        grdArticulatorIR.MasterTableView.ItemStyle.BackColor = System.Drawing.Color.White;
                                    //        grdArticulatorIR.Items[i].BackColor = System.Drawing.Color.Tan;
                                    //        grdArticulatorIR.Items[j].BackColor = System.Drawing.Color.Tan;
                                    //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString() + (i + 1) + " & " + (j + 1));
                                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    //    }
                                    //    if (dr[i][pconst_grdArticulatorIR_JobDesignComp].ToString() == dr[j][pconst_grdArticulatorIR_JobDesignComp].ToString())
                                    //    {
                                    //        grdArticulatorIR.MasterTableView.ItemStyle.BackColor = System.Drawing.Color.White;
                                    //        grdArticulatorIR.Items[i].BackColor = System.Drawing.Color.Tan;
                                    //        grdArticulatorIR.Items[j].BackColor = System.Drawing.Color.Tan;
                                    //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString() + (i + 1) + " & " + (j + 1));
                                    //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    //    }
                                    //}
                                }
                            }
                        }

                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {

            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                Sql_MyDataSet = (ViewState["PP_TJobDispatch_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);


                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_TJobDispatch_DataSet"] = Sql_MyDataSet;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {


                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblRecord.Text = "";
                txtRecord.Text = "";





                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Value_In_Controls();
                }
                else
                {

                }


                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                if (objLogin_Information.LoginRoleTypeID != Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                {

                }
                else
                {

                }




                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["PP_TJobDispatch_DataAdapter"] = null;
                ViewState["PP_TJobDispatch_DataSet"] = null;
                ViewState["JobDeliveryID"] = 0;
                ViewState["ReferenceID"] = 0;
                //set_Link_Button_Information();
                Set_Grid_Value_From_DataSet_JobDelivery(Convert.ToInt32(ViewState["JobDeliveryID"]), false, false);


                ViewState["ConfirmationPostBackSave"] = false;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Default_Value_In_Controls

        protected void Set_Default_Value_In_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Set_Value_To_DateTime_Controls();

            Set_Default_OU_Value();

        }

        #endregion

        #region Set_Control_DeliveryType_Wise


        #endregion

        #region Set_Value_To_DateTime_Controls

        public void Set_Value_To_DateTime_Controls()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
        }

        #endregion

        #region Set_Default_OU_Value

        protected void Set_Default_OU_Value()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);


        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
        }
        #endregion

        #region Numbering_Type_Defined


        #endregion

        #region Set_Numbering_System_ViewState

        #endregion

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobDispatch_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdArticulatorIR.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_ArticulatorIR].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdArticulatorIR.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows[e.Item.ItemIndex];
                        }
                    }
                    //***Check Delivery person Validation

                    //if (Convert.ToBoolean(ViewState["GridColumnVisible"]) == true)
                    //{
                    //    // pconst_grdArticulatorIR_DeliveryBoyEmployeeCode                        
                    //    if (DataSet_Row[pconst_grdArticulatorIR_ColIndex_DeliveryBoyEmployeeCode].ToString() == "")
                    //    {
                    //        ajxmngr.Alert((ViewState["PP_TJobDispatch_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    //        e.Canceled = true;
                    //    }
                    //}
                    //********

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdArticulatorIR.ID)
                                {
                                    DataSet_Row[pconst_grdArticulatorIR_Delete] = false;
                                    DataSet_Row[pconst_grdArticulatorIR_IRID] = 0;
                                    //DataSet_Row[pconst_grdArticulatorIR_JobEntryID] = Convert.ToInt32(ViewState["JobEntryID"]);
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows.Add(DataSet_Row);
                                }
                                ViewState["PP_TJobDispatch_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdArticulatorIR.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdArticulatorIR.ID)
                                {
                                    DataSet_Row[pconst_grdArticulatorIR_Edit] = true;
                                }
                                ViewState["PP_TJobDispatch_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdArticulatorIR.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TJobDispatch_Detail"];
                    if (e.Item.OwnerGridID == grdArticulatorIR.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows[e.Item.ItemIndex][pconst_grdArticulatorIR_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows[e.Item.ItemIndex][pconst_grdArticulatorIR_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows[e.Item.ItemIndex][pconst_grdArticulatorIR_Delete].ToString()));
                    }
                    ViewState["PP_TJobDispatch_Detail"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;

                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (varColumnUniqueName == pconst_grdArticulatorIR_JobEntryNo)
                {
                    ajxmngr.Alert("Please Provide Impression Number");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdArticulatorIR, varItemIndex, pconst_grdArticulatorIR_JobEntryNo);
                }
                //if (varColumnUniqueName == pconst_grdArticulatorIR_BarCodeNo)
                //{
                //    ajxmngr.Alert("Please Provide BarCode Number");
                //    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdArticulatorIR, varItemIndex, pconst_grdArticulatorIR_BarCodeNo);
                //}
                if (varColumnUniqueName == pconst_grdArticulatorIR_Employee)
                {
                    ajxmngr.Alert("Please Provide Employee Code");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdArticulatorIR, varItemIndex, pconst_grdArticulatorIR_Employee);
                }
                if (varColumnUniqueName == pconst_grdArticulatorIR_TypeID)
                {
                    ajxmngr.Alert("Please Provide Type");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdArticulatorIR, varItemIndex, pconst_grdArticulatorIR_TypeID);
                }

                if (varColumnUniqueName == pconst_grdArticulatorIR_Date)
                {
                    ajxmngr.Alert("Please Enter Date");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdArticulatorIR, varItemIndex, pconst_grdArticulatorIR_Date);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdArticulatorIR);
            }
        }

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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_ArticulatorIR, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TJobDispatch_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    ViewState["Edit_Delete_Column"] = true;

                    ViewState["RefDocReferenceID"] = 0;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SetReadOnlyColumn_JobDelivery"] = true;
                    ViewState["ConfirmationPostBack"] = false;
                    ViewState["ConfirmationPostBack_DeliveryMode"] = false;

                    ViewState["cmbDeliverytype_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["cmbDeliveryMode_Old"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    ViewState["GridColumnVisible"] = true;
                    ViewState["JobDeliveryID"] = 0;
                    ViewState["ReferenceID"] = 0;

                    Fill_Combo();

                    Set_Validator_Error_Message();
                    //Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Default_Value_In_Controls();



                    //set_Link_Button_Information();

                    Set_Grid_Value_From_DataSet_JobDelivery(Convert.ToInt32(ViewState["JobDeliveryID"]), true, false);
                    Set_Operation_Button();

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtJobDeliveryNo);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    ReportDocument myReportDocument = new ReportDocument();
                    if (objLogin_Information.LoginCompanyCode == "Solitaire Smile")
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_Delivery_Challan_SS.rpt"));
                    }
                    else
                    {
                        myReportDocument.Load(Server.MapPath(@"~/Reports/rpt_pp_Delivery_Challan.rpt"));

                    }
                    //if (objWS_ProductionPlanning.Show_RPT_PP_Delivery_Challan(Session, this, myReportDocument, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, Convert.ToInt32(ViewState["JobDeliveryID"] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["JobDeliveryID"]), objLogin_Information.LoginCompanyID, Convert.ToInt32(ViewState["ReferenceID"]), "", "", false, 0, 0, (null as DataSet)) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    //{
                    //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    //    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    //    return;
                    //}
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                    int varError_Number = 0;
                    try
                    {

                        {
                            varError_Number = objWS_ProductionPlanning.pp_ArticulatorIR_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch, objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (byte)objLogin_Information.LoginLanguageID, (DataSet)ViewState["PP_TJobDispatch_Detail"], null);
                            if (varError_Number == 0)
                            {
                                Set_Grid_Value_From_DataSet_JobDelivery(Convert.ToInt32(ViewState["JobDeliveryID"]), true, false);
                                lblMessage.Text = "Record inserted successfully";
                            }
                            else
                            {
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());

                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        ViewState["ConfirmationPostBackSave"] = false;
                        //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        ajxmngr.Alert(ex.Message);
                        //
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
            //BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    //SearchResult = objWS_ProductionPlanning.PP_TJobDispatch_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (short)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, 0, txtJobDeliveryNo.Text.Trim(), objLogin_Information.NullDate, "", objLogin_Information.NullDate, 0, 0, "", out Sql_MyDataSet, out SQL_MyDataAdapter, objLogin_Information.NullDate, objLogin_Information.NullDate);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    //SearchResult = objWS_ProductionPlanning.PP_TJobDispatch_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), (short)objLogin_Information.LoginUserID, 0, objLogin_Information.LoginReferenceID, Convert.ToInt32(cmbNumberingType.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbNumberingType.SelectedValue), txtJobDeliveryNo.Text, Convert.ToDateTime(dtpJobDate.SelectedDate == null ? objLogin_Information.NullDate : dtpJobDate.SelectedDate), txtReferenceEntryNo.Text, Convert.ToDateTime(dtpEntryDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEntryDate.SelectedDate), Convert.ToByte(cmbDeliverytype.SelectedValue), Convert.ToInt32(hdfGroupCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value), txtRemarks.Text, out Sql_MyDataSet, out SQL_MyDataAdapter, Convert.ToDateTime(dtpStartDate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartDate.SelectedDate), Convert.ToDateTime(dtpEndDate.SelectedDate == null ? objLogin_Information.NullDate : dtpEndDate.SelectedDate));
                }

            }
            catch (Exception ex)
            {
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            Set_Grid_Value_From_DataSet_JobDelivery(Convert.ToInt32(ViewState["JobDeliveryID"]), false, true);
            if (ViewState["PP_TJobDispatch_Detail"] != null)
            {
                if ((ViewState["PP_TJobDispatch_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows.Count == 0)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }

            }

        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {

            DataSet MyDataSet = (ViewState["PP_TJobDispatch_Detail"] as DataSet);

            if (MyDataSet.Tables[0].Rows.Count > 0)
            {
                for (int i = 0; i < MyDataSet.Tables[0].Rows.Count; i++)
                {
                    int varJobEntryID, varJobEntryreferenceID;
                    varJobEntryID = Convert.ToInt32(MyDataSet.Tables[0].Rows[i][pconst_grdArticulatorIR_JobEntryID]);
                    varJobEntryreferenceID = Convert.ToInt32(MyDataSet.Tables[0].Rows[i][pconst_grdArticulatorIR_JobEntryReferenceID]);
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch,
                        varJobEntryID, varJobEntryreferenceID, 1) == true)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReferenceExisNotAllowed]["Description"].ToString());
                        return;
                    }

                }
            }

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

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["PP_TJobDispatch_DataSet"];
                    pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows.Count;
                    int varDeletedJobDeliveryID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows[pvarDataSet_RowCounter]["JobDispatchID"]);
                    int varReferenceID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows[pvarDataSet_RowCounter]["ReferenceID"]);
                    //$$$ If delete from dataset is successful

                    if (objWS_ProductionPlanning.PP_Common_Check_Referenceexist((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobDispatch,
                        varDeletedJobDeliveryID, varReferenceID, 0) == false)
                    {

                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_ProductionPlanning.PP_TJobDelivery_Delete(varDeletedJobDeliveryID, varReferenceID,"",0);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                ViewState["PP_TJobDispatch_DataSet"] = Sql_MyDataSet;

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
                                }
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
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
                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                            }
                        }
                        //$$$ If delete from dataset is not successful
                        else
                        {
                            Sql_MyDataSet.RejectChanges();
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                            //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                        }
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ReferenceExisNotAllowed]["Description"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();
                Set_Navigate_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            try
            {
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= (ViewState["PP_TJobDispatch_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();
                    Set_Navigate_Button();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();

                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtRecord);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_TJobDispatch_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records

                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_TJobDispatch_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_ArticulatorIR].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control(true);
                    Set_Operation_Button();
                    //if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
                    //{
                    //    cmbNumberingType.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                    //}
                    //else
                    //{
                    //    cmbNumberingType.SelectedValue = "-1";
                    //}
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void dsTypeID_Init(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsTypeID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_IssueType, objLogin_Information.LoginLanguageID, true);
        }

        protected void grdArticulatorIR_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdArticulatorIR.DataSource = (ViewState["PP_TJobDispatch_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_ArticulatorIR];
                //grdArticulatorIR.DataSource = (DataSet)ViewState["PP_TJobDispatch_Detail"];
            }
        }

        protected void grdArticulatorIR_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdArticulatorIR.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdArticulatorIR, (ViewState["PP_TJobDispatch_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_ArticulatorIR], pconst_grdArticulatorIR_Edit, pconst_grdArticulatorIR_Delete, i);

                }
                ViewState["Edit_Delete_Column"] = false;

            }

        }

        protected void grdArticulatorIR_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdArticulatorIR, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdArticulatorIR, e);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdArticulatorIR);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;


                if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdArticulatorIR, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdArticulatorIR_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdArticulatorIR_Remark].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdArticulatorIR, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdArticulatorIR_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdArticulatorIR_Remark].Controls[0] as TextBox));
                }

                //ScriptManager.RegisterStartupScript(Page, Page.GetType(), "fireCommand_Barcode", "fireCommand_Barcode('" + grdArticulatorIR + "', '" + e.Item.ItemIndex + "', " + grdArticulatorIR.Items.Count + " );", true);

                if ((item[pconst_grdArticulatorIR_Date].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    if (objLogin_Information.LoginApplicationID == Convert.ToByte(BL_Common.Common.Enum_Auto_MenuItem_Application.Company))
                    {
                        (item[pconst_grdArticulatorIR_Date].Controls[0] as RadDatePicker).SelectedDate = BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate);
                    }
                    else
                    {
                        (item[pconst_grdArticulatorIR_Date].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate.Date;
                    }
                }
            }
            if (e.Item is GridCommandItem)
            {
                //hdfItemCommandLabelName.Value = pconst_grdArticulatorIR_JobEntryNo + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdArticulatorIR_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdArticulatorIR_Row"] = e;


                ((e.Item as GridEditableItem)[pconst_grdArticulatorIR_Employee].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdArticulatorIR_Employee].Controls[0] as TextBox).TextChanged += new EventHandler(txtDeliveryBoyGrid_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, ((e.Item as GridEditableItem)[pconst_grdArticulatorIR_Employee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdArticulatorIR_Employee.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdArticulatorIR.ID);


                ((e.Item as GridEditableItem)[pconst_grdArticulatorIR_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdArticulatorIR_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobEntryNo_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, ((e.Item as GridEditableItem)[pconst_grdArticulatorIR_JobEntryNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdArticulatorIR_JobEntryNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdArticulatorIR.ID);

                ((e.Item as GridEditableItem)[pconst_grdArticulatorIR_BarCodeNo].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdArticulatorIR_BarCodeNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtBarCodeNo_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_ArticulatorIR, ((e.Item as GridEditableItem)[pconst_grdArticulatorIR_BarCodeNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdArticulatorIR_BarCodeNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdArticulatorIR.ID);

            }
        }

        protected void grdArticulatorIR_ItemCommand(object source, GridCommandEventArgs e)
        {

            hdfSoftwareSubComponentID.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);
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
                ViewState["Edit_Delete_Column"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["Edit_Delete_Column"] = true;
                        grdArticulatorIR.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)(DataSet)ViewState["PP_TJobDispatch_Detail"];

                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdArticulatorIR.EditItems.Count != 0) || (grdArticulatorIR.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        grdArticulatorIR.Rebind();
                    }
                }
            }
        }

        protected void txtDeliveryBoyGrid_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdArticulatorIR_Employee.ToString()), out My_DataRow);
            (varGridEditableItem[pconst_grdArticulatorIR_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdArticulatorIR_EmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdArticulatorIR_Employee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdArticulatorIR_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdArticulatorIR_Employee].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdArticulatorIR_TypeID].Controls[0] as DropDownList));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdArticulatorIR_TypeID].Controls[0] as DropDownList));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdArticulatorIR_TypeID].Controls[0] as DropDownList));
                }
            }

        }



        protected void txtJobEntryNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            //if (hdfOrganizationUnitID.Value != "")
            //{
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            //if (cmbDeliverytype.SelectedValue == Convert.ToString((int)BL_Common.Common.Enum_Auto_PP_JobDeliveryType.Group_Customer))
            //{
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TWeightBook, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdArticulatorIR_JobEntryNo.ToString()), out My_DataRow,
                BL_Common.Common.Enum_SoftwareSubComponent.PP_TWeightBook, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginCompanyID, Convert.ToInt32(0),
                 0, 0, 2, (sender as TextBox).Text.Trim(), Convert.ToDateTime(objLogin_Information.NullDate),
                 Convert.ToDateTime(objLogin_Information.NullDate));
            //}
            //else
            //{
            //    Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), HttpUtility.UrlEncode(pconst_grdWeightBook_JobEntryNo.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TWeightBook, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, Convert.ToInt32(hdfOrganizationUnitID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnitID.Value), objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, 0, 0, 0, 0, 0, (sender as TextBox).Text, "", Convert.ToInt32(hdfGroupCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfGroupCustomerID.Value), false, false);
            //}
            (varGridEditableItem[pconst_grdArticulatorIR_JobEntryID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryID"].ToString();
            (varGridEditableItem[pconst_grdArticulatorIR_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryReferenceID"].ToString();
            (varGridEditableItem[pconst_grdArticulatorIR_JobEntryNo].Controls[0] as TextBox).Text = My_DataRow["JobEntryNo"].ToString();

            if ((varGridEditableItem[pconst_grdArticulatorIR_JobEntryID].Controls[0] as RadNumericTextBox).Text == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdArticulatorIR_JobEntryNo].Controls[0] as TextBox));

            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdArticulatorIR_BarCodeNo].Controls[0] as TextBox));
            }
            ViewState["ImageButtonClicked"] = false;

        }

        protected void txtBarCodeNo_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataSet My_DataSet = new DataSet();
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            string CaseNotAvailable = "";

            My_DataSet = objWS_ProductionPlanning.PP_ArticulatorIR_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_ArticulatorIR, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginCompanyID, 1, (sender as TextBox).Text.Trim(), objLogin_Information.NullDate, objLogin_Information.NullDate, out CaseNotAvailable);

            if (My_DataSet != null && My_DataSet.Tables[0].Rows.Count > 0)
            {
                (varGridEditableItem[pconst_grdArticulatorIR_EmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataSet.Tables[0].Rows[0]["EmployeeID"].ToString();
                (varGridEditableItem[pconst_grdArticulatorIR_EmployeeCode].Controls[0] as TextBox).Text = My_DataSet.Tables[0].Rows[0]["EmployeeCode"].ToString();
                (varGridEditableItem[pconst_grdArticulatorIR_Employee].Controls[0] as TextBox).Text = My_DataSet.Tables[0].Rows[0]["Employee"].ToString();
                (varGridEditableItem[pconst_grdArticulatorIR_BarCodeNo].Controls[0] as TextBox).Text = My_DataSet.Tables[0].Rows[0]["BarCodeNo"].ToString();
                (varGridEditableItem[pconst_grdArticulatorIR_FinalPrice].Controls[0] as RadNumericTextBox).Text = My_DataSet.Tables[0].Rows[0]["FinalPrice"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdArticulatorIR_TypeID].Controls[0] as RadComboBox));
            }

            else
            {
                (varGridEditableItem[pconst_grdArticulatorIR_EmployeeID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdArticulatorIR_EmployeeCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdArticulatorIR_Employee].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdArticulatorIR_BarCodeNo].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdArticulatorIR_FinalPrice].Controls[0] as RadNumericTextBox).Text = "";

                ajxmngr.Alert("No Record Found");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as TextBox));
            }

        }


        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                    {
                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                (ViewState["PP_TJobDispatch_Detail"] as DataSet).Tables[0].Rows.Clear();
                                grdArticulatorIR.Rebind();

                            }
                            else
                            {


                            }
                            ViewState["ConfirmationPostBack"] = false;

                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_Customer"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                (ViewState["PP_TJobDispatch_Detail"] as DataSet).Tables[0].Rows.Clear();
                                grdArticulatorIR.Rebind();

                            }
                            else
                            {


                            }
                            ViewState["ConfirmationPostBack_Customer"] = false;

                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdArticulatorIR.ID.ToString(), false);
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBack_DeliveryMode"]) == true)
                        {
                            if ((varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1])) == true)
                            {
                                for (int i = 0; i < (ViewState["PP_TJobDispatch_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                                {


                                }
                                grdArticulatorIR.Rebind();


                            }
                            else
                            {


                            }
                            ViewState["ConfirmationPostBack_DeliveryMode"] = false;
                        }

                        if (Convert.ToBoolean(ViewState["ConfirmationPostBackSave"]) == true)
                        {
                            if ((Convert.ToBoolean(varSearchComponent[1] == "" ? false : Convert.ToBoolean(varSearchComponent[1]))) == true)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["JobDeliveryTransactionNumber"];
                                btnPrint_Click(sender, e);
                                Clear_Page_Control(true);
                            }
                            else
                            {
                                Clear_Page_Control(true);
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + ViewState["JobDeliveryTransactionNumber"];
                                //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);

                            }
                            ViewState["ConfirmationPostBackSave"] = false;
                            hdfSoftwareSubComponentID.Value = "";
                            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, btnPrint.ID.ToString(), false);
                        }
                    }
                    break;

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_ArticulatorIR);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TWeightBook:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {

                                            if (varSearchComponent_Grid[2] == grdArticulatorIR.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdArticulatorIR_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdArticulatorIR_JobEntryNo)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_JobEntryID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_JobEntryReferenceID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_JobEntryNo].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if (((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_JobEntryID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_JobEntryNo].Controls[0] as TextBox));
                                                    }
                                                    else
                                                    {
                                                        // BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_BarCodeNo].Controls[0] as TextBox));
                                                    }

                                                }
                                                Session["grdArticulatorIR_Row"] = null;
                                                hdfSearchComponent.Value = "";
                                            }
                                        }
                                    }

                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdArticulatorIR.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdArticulatorIR_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdArticulatorIR_Employee)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_EmployeeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_EmployeeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_Employee].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    Session["grdArticulatorIR_Row"] = null;
                                                    if (((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_EmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_Employee].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_TypeID].Controls[0] as DropDownList));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_TypeID].Controls[0] as DropDownList));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_TypeID].Controls[0] as DropDownList));
                                                        }
                                                    }
                                                }
                                                Session["grdArticulatorIR_Row"] = null;
                                            }
                                        }

                                    }
                                    break;

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                    }
                    break;
                    //}
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdArticulatorIR_Row"];
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["ImageButtonClicked"] = true;
                e1 = (GridItemEventArgs)Session["grdArticulatorIR_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry))
                {
                    txtJobEntryNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_JobEntryNo].Controls[0] as TextBox), e);

                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                {


                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtDeliveryBoyGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_Employee].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtDeliveryBoyGrid_TextChanged(((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_Employee].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_ArticulatorIR))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtBarCodeNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_BarCodeNo].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtBarCodeNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdArticulatorIR_BarCodeNo].Controls[0] as TextBox), e);
                    }
                }
            }
        }


        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }




        private void SearchDefaultCourier()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            SearchResult = objWS_ProductionPlanning.PP_MCourier_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCourier, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", "", "", "", true, false, false, out Sql_MyDataSet, out SQL_MyDataAdapter);

            if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                //hdfoutgoingcourierid.Value = Sql_MyDataSet.Tables[0].Rows[0]["CourierID"].ToString();
                //txtOutgoingcourier.Text = Sql_MyDataSet.Tables[0].Rows[0]["Code"].ToString();
                //txtOutgoingdescription.Text = Sql_MyDataSet.Tables[0].Rows[0]["Description"].ToString();
            }
        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Telerik.Web.UI;
using System.Data.SqlClient;
using System.Collections;

namespace DentaSoft.Account
{
    public partial class pg_fi_acc_MSalaryheadAccountDefination : System.Web.UI.Page
    {
        //*** Replace Admin_MUserDefinedType With the your table name
        //*** Replace WS_Account With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration


        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;

        //int pvarDataSet_RowCounter;
        const byte pconstDataSet_Table_SalaryHeadAccountDefinationDetail = 0;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdAccountDefinationInformtaion_Edit = "Edit";
        const string pconst_grdAccountDefinationInformtaion_Delete = "Delete";
        const string pconst_grdAccountDefinationInformtaion_SalaryHeadAccountDefinationID = "SalaryHeadAccountDefinationID";
        const string pconst_grdAccountDefinationInformtaion_SalaryHeadID = "SalaryHeadID";
        const string pconst_grdAccountDefinationInformtaion_SalaryHeadCode = "SalaryHeadCode";
        const string pconst_grdAccountDefinationInformtaion_SalaryHead = "SalaryHead$";
        const string pconst_grdAccountDefinationInformtaion_GradeID = "ParentGradeID";
        const string pconst_grdAccountDefinationInformtaion_GradeCode = "ParentGradeCode@";
        const string pconst_grdAccountDefinationInformtaion_Grade = "ParentGrade$";
        const string pconst_grdAccountDefinationInformtaion_ChartofAccountID = "ChartofaccountID#";
        const string pconst_grdAccountDefinationInformtaion_ChartofAccountCode = "ChartofaccountCode@";
        const string pconst_grdAccountDefinationInformtaion_ChartofAccount = "Chartofaccount$";
        const string pconst_grdAccountDefinationInformation_GeneralLedgerAccountID = "GeneralLedgerAccountID#";
        const string pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode = "GeneralLedgerAccountCode";
        const string pconst_grdAccountDefinationInformation_GeneralLedgerAccount = "GeneralLedgerAccount";
        const string pconst_grdAccountDefinationInformtaion_CreditDebitID = "CreditDebitID#";
        const string pconst_grdAccountDefinationInformtaion_CreditDebit = "CreditDebit";
        const string pconst_grdAccountDefinationInformtaion_CurrencyID = "CurrencyID#";
        const string pconst_grdAccountDefinationInformtaion_Currency = "Currency";
        const string pconst_grdAccountDefinationInformtaion_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdAccountDefinationInformtaion_EffectiveFrom_Old = "EffectiveFrom_Old";
        const string pconst_grdAccountDefinationInformtaion_EffectiveTo = "EffectiveTo";
        const string pconst_grdAccountDefinationInformtaion_Createdby = "Createdby";
        const string pconst_grdAccountDefinationInformtaion_CreationDate = "CreationDate";
        const string pconst_grdAccountDefinationInformtaion_ModifyBy = "ModifyBy";
        const string pconst_grdAccountDefinationInformtaion_ModificationDate = "ModificationDate";


        const int pconst_grdAccountDefinationInformtaion_ColIndex_Edit = 0;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_Delete = 1;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_SalaryHeadAccountDefinationID = 2;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_SalaryHeadID = 3;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_SalaryHeadCode = 4;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_SalaryHead = 5;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_GradeID = 6;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_GradeCode = 7;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_Grade = 8;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_ChartofaccountID = 9;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_ChartofaccountCode = 10;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_Chartofaccount = 11;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_GeneralLedgerAccountID = 12;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_GeneralLedgerAccountCode = 13;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_GeneralLedgerAccount = 14;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_CurrencyID = 15;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_Currency = 16;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_CreditDebitID = 17;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_CreditDebit = 18;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveFrom = 19;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveTo = 20;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_Createdby = 21;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_CreationDate = 22;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_ModifyBy = 23;
        const int pconst_grdAccountDefinationInformtaion_ColIndex_ModificationDate = 24;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvSalaryheadcode.ErrorMessage = (Session["FI_ACC_MSalaryheadAccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAccountDefinationInformtaion, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["FI_ACC_MSalaryheadAccountdefination"] as DataSet).Tables[0], pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode, pconst_grdAccountDefinationInformtaion_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformtaion);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdAccountDefinationInformtaion, (Session["FI_ACC_MSalaryheadAccountdefination"] as DataSet).Tables[pconstDataSet_Table_SalaryHeadAccountDefinationDetail], pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveFrom, pconst_grdAccountDefinationInformtaion_EffectiveFrom, pconst_grdAccountDefinationInformtaion_ColIndex_EffectiveTo, pconst_grdAccountDefinationInformtaion_EffectiveTo, pconst_grdAccountDefinationInformtaion_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAccountDefinationInformtaion_ColIndex_ChartofaccountID, pconst_grdAccountDefinationInformtaion_ColIndex_CurrencyID, pconst_grdAccountDefinationInformtaion_ColIndex_CreditDebitID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAccountDefinationInformtaion);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                try
                {
                    WS_DentaSoft.WS_Admin objWS_Admin = new WS_DentaSoft.WS_Admin();
                    DataSet Sql_MyDataSet = (Session["FI_ACC_MSalaryheadAccountdefination"] as DataSet);

                    for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_Delete]) == false)
                        {
                            //if (objWS_Admin.HR_MGrade_Check_deactivate(Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_GradeID].ToString()), 0) == true)
                            //{
                            //    ajxmngr.Alert((Session["FI_ACC_MSalaryheadAccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                            //    if (objLogin_Information.MultiLanguageSupported == true)
                            //    {
                            //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformtaion, i, pconst_grdAccountDefinationInformtaion_GradeCode, false);
                            //    }
                            //    else
                            //    {
                            //        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformtaion, i, pconst_grdAccountDefinationInformtaion_Grade, false);
                            //    }
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}

                            //if (Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom_Old] == DBNull.Value)
                            //{
                            //    if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom.Remove(pconst_grdAccountDefinationInformtaion_EffectiveFrom.IndexOf("#"))]) < BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date)
                            //    {
                            //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformtaion, i, pconst_grdAccountDefinationInformtaion_EffectiveFrom, true);
                            //        ajxmngr.Alert((Session["FI_ACC_MSalaryheadAccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            //    if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom.Remove(pconst_grdAccountDefinationInformtaion_EffectiveFrom.IndexOf("#"))]) <= objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom.Remove(pconst_grdAccountDefinationInformtaion_EffectiveFrom.IndexOf("#"))]) > objLogin_Information.LoginFinYearEndingDate.Date)
                            //    {
                            //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformtaion, i, pconst_grdAccountDefinationInformtaion_EffectiveFrom, true    );
                            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            //}
                            //else if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom.Remove(pconst_grdAccountDefinationInformtaion_EffectiveFrom.IndexOf("#"))]) != Convert.ToDateTime(Convert.IsDBNull(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom_Old]) ? objLogin_Information.NullDate : Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom_Old]))
                            //{
                            //    if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom.Remove(pconst_grdAccountDefinationInformtaion_EffectiveFrom.IndexOf("#"))]) < BL_Common.Form_Common_Method.Get_Required_Date(Session, BL_Common.Common.Enum_Get_Required_Date.Transaction_Date, objLogin_Information.NullDate).Date)
                            //    {
                            //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformtaion, i, pconst_grdAccountDefinationInformtaion_EffectiveFrom, true);
                            //        ajxmngr.Alert((Session["FI_ACC_MSalaryheadAccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            //    if (Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom.Remove(pconst_grdAccountDefinationInformtaion_EffectiveFrom.IndexOf("#"))]) <= objLogin_Information.LoginFinYearStartingDate.Date || Convert.ToDateTime(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdAccountDefinationInformtaion_EffectiveFrom.Remove(pconst_grdAccountDefinationInformtaion_EffectiveFrom.IndexOf("#"))]) > objLogin_Information.LoginFinYearEndingDate.Date)
                            //    {
                            //        BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAccountDefinationInformtaion, i, pconst_grdAccountDefinationInformtaion_EffectiveFrom, true);
                            //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_FinacialYearDateViolation]["Description"].ToString());
                            //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //    }
                            //}

                        }
                    }

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["FI_ACC_MSalaryheadAccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["FI_ACC_MSalaryheadAccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                //Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());


                throw ex;
            }
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtSalaryheadcode, txtSalaryheadcode.ID, imgbtnSalaryhead.ID, "", 0, "");
        }
        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varSalaryHeadID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (varFromClearScreen == true || varSalaryHeadID == 0)
                {
                    (Session["FI_ACC_MSalaryheadAccountdefination"] as DataSet).Tables[0].Rows.Clear();
                    Session["FI_ACC_MSalaryheadAccountdefination_Original"] = (Session["FI_ACC_MSalaryheadAccountdefination"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    SQL_MyDataSet_Detail_Information = objWS_Account.FI_ACC_MSalaryheadAccountDefination_Search_Detail_Information(Convert.ToInt32(hdfSalaryheadID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryheadID.Value));

                    Session["FI_ACC_MSalaryheadAccountdefination"] = SQL_MyDataSet_Detail_Information;
                    Session["FI_ACC_MSalaryheadAccountdefination_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varSalaryHeadID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varSalaryHeadID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdAccountDefinationInformtaion);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryheadcode);

                    grdAccountDefinationInformtaion.DataSource = (DataSet)Session["FI_ACC_MSalaryheadAccountdefination"];
                    grdAccountDefinationInformtaion.DataBind();

                    if (((DataSet)Session["FI_ACC_MSalaryheadAccountdefination"] != null) && ((Session["FI_ACC_MSalaryheadAccountdefination"] as DataSet).Tables[0].Rows.Count != 0) && (((DataSet)Session["FI_ACC_MSalaryheadAccountdefination"]).IsInitialized != false))
                    {
                        ViewState["ScreenInEditMode"] = true;
                        Set_Operation_Button();
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                        Set_Operation_Button();
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion


        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                txtSalaryheadcode.Text = "";
                txtSalaryheaddescription.Text = "";
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["SalaryHeadAccountDefinationID"] = 0;
                ViewState["Set_Edit_Delete_Column"] = true;

                BL_Common.Grid_Common_Function.Clear_Grid(grdAccountDefinationInformtaion);
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSalaryheadID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryheadID.Value), true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryheadcode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {

            }
        }

        #endregion

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead, txtSalaryheadcode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtSalaryheadcode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            hdfSalaryheadID.Value = My_DataRow["ID"].ToString();
            txtSalaryheadcode.Text = My_DataRow["Code"].ToString();
            txtSalaryheaddescription.Text = My_DataRow["Description"].ToString();

            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSalaryheadID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryheadID.Value), false);


        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Set_Grid_Value_From_DataSet_FirstTime()
        {
            DataSet SQL_My_DataSet;
            try
            {
                SQL_My_DataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAccountDefinationInformtaion);
                Session["FI_ACC_MSalaryheadAccountdefination"] = SQL_My_DataSet;
                grdAccountDefinationInformtaion.DataSource = (DataSet)Session["FI_ACC_MSalaryheadAccountdefination"];
                grdAccountDefinationInformtaion.DataBind();
            }
            catch  
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_My_DataSet = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MSalaryheadAccountDefination, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["FI_ACC_MSalaryheadAccountdefination_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MSalaryheadAccountDefination, hlnkHelp);
                    
                    {
                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMSalaryheadAccountDefination);
                    }

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SalaryHeadAccountDefinationID"] = 0;

                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet_FirstTime();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountDefinationInformtaion, null);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryheadcode);
                    Set_Operation_Button();

                    if (objLogin_Information.MultiLanguageSupported == false)
                    {
                        grdAccountDefinationInformtaion.Columns[pconst_grdAccountDefinationInformtaion_ColIndex_Grade].HeaderStyle.Font.Bold = false;
                    }
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //jxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                //Grid New Code
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    int varError_Number = 0;
                    try
                    {

                        //*** Screen wise changes for parameters
                        varError_Number = objWS_Account.FI_ACC_MSalaryheadAccountDefination_Save_Detail_Information(Convert.ToInt32(hdfSalaryheadID.Value == "" ? "" : hdfSalaryheadID.Value), (Session["FI_ACC_MSalaryheadAccountdefination"] as DataSet));

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            //Grid New Code
                            //$$$ If update suceesful then search for detail information again.
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSalaryheadID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryheadID.Value), false);
                            //Grid New Code

                            //change msg as save successful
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
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ajxmngr.Alert(ex.Message);
                        //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_Account = null;

                    }
                }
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
                //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
                objWS_Account = new WS_DentaSoft.WS_Account();

                int varError_Number = 0;

                try
                {
                    //*** Screen wise changes for parameter
                    varError_Number = objWS_Account.FI_ACC_MSalaryheadAccountDefination_Delete(Convert.ToInt32(hdfSalaryheadID.Value));

                    //$$$ If delete from database is successful
                    if (varError_Number == 0)
                    {
                        //$$$ If only one record was present and that was deleted suceessfully.

                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                    }
                    //$$$ If delete from database is not successful
                    else
                    {
                        if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        }
                    }

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_Account = null;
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
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {

                DataSet Sql_MyDataSet = new DataSet();


                try
                {
                    Sql_MyDataSet = (DataSet)Session["FI_ACC_MSalaryheadAccountdefination"];

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_SalaryHeadAccountDefinationDetail].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSalaryheadID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfSalaryheadID.Value), false);
                        //Set_Grid_Value_From_DataSet(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_UsageAccountDefinition].Rows[0]["AccountDefinationUsageTypeID"]), false);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
                }
                finally
                {
                    Sql_MyDataSet = null;

                }
            }
            //$$$ If Screen in insert mode
            else
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
        }

        protected void grdAccountDefinationInformtaion_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["Set_Edit_Delete_Column"]) == true)
            {
                for (int i = 0; i < grdAccountDefinationInformtaion.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column( grdAccountDefinationInformtaion, (Session["FI_ACC_MSalaryheadAccountdefination"] as DataSet).Tables[pconstDataSet_Table_SalaryHeadAccountDefinationDetail], pconst_grdAccountDefinationInformtaion_Edit, pconst_grdAccountDefinationInformtaion_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        //Grid New Code
        protected void grdAccountDefinationInformtaion_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAccountDefinationInformtaion.DataSource = (DataSet)Session["FI_ACC_MSalaryheadAccountdefination"];
            }
        }

        //Grid New Code
        //$$$ Sets edit grid row controls style property as per requirement.
        protected void grdAccountDefinationInformtaion_ItemDataBound(object sender, GridItemEventArgs e)
        {
            //BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAccountDefinationInformtaion, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAccountDefinationInformtaion, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdAccountDefinationInformtaion);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                if ((item[pconst_grdAccountDefinationInformtaion_ChartofAccountCode].Controls[0] as TextBox).Text == "")
                {
                    (item[pconst_grdAccountDefinationInformtaion_ChartofAccountID].Controls[0] as RadNumericTextBox).Text = objLogin_Information.LoginCompanyChartOfAccountID.ToString();
                    (item[pconst_grdAccountDefinationInformtaion_ChartofAccountCode].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyChartOfAccountCode.ToString();
                    (item[pconst_grdAccountDefinationInformtaion_ChartofAccount].Controls[0] as TextBox).Text = objLogin_Information.LoginCompanyChartOfAccount.ToString();
                }

                RadComboBox cmbCurrency = (item[pconst_grdAccountDefinationInformtaion_CurrencyID].Controls[0] as RadComboBox);
                if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountDefinationInformtaion, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAccountDefinationInformtaion_GradeCode].Controls[0] as TextBox), (item[pconst_grdAccountDefinationInformtaion_EffectiveTo].Controls[0] as RadDatePicker));

                    (item[pconst_grdAccountDefinationInformtaion_Grade].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdAccountDefinationInformtaion_Grade].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (item[pconst_grdAccountDefinationInformtaion_ChartofAccount].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdAccountDefinationInformtaion_ChartofAccount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAccountDefinationInformtaion, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdAccountDefinationInformtaion_Grade].Controls[0] as TextBox), (item[pconst_grdAccountDefinationInformtaion_EffectiveTo].Controls[0] as RadDatePicker));
                    grdAccountDefinationInformtaion.Columns[pconst_grdAccountDefinationInformtaion_ColIndex_Grade].HeaderStyle.Font.Bold = false;
                }
            }
            if (e.Item is GridCommandItem)
            {
                hdfFixedColumnText1.Value = pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        //Grid New Code
        //$$$ binds dropdown columns combo with event.
        protected void grdAccountDefinationInformtaion_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["AccountDefinationInformationCommon"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {


                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartofAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartofAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartofAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformtaion_ChartofAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformtaion.ID);




                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GradeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GradeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGradeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GradeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformtaion_GradeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformtaion.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartofAccount].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartofAccount].Controls[0] as TextBox).TextChanged += new EventHandler(txtChartOfAccountCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartofAccount].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformtaion_ChartofAccount.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformtaion.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_Grade].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_Grade].Controls[0] as TextBox).TextChanged += new EventHandler(txtGradeCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_Grade].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformtaion_Grade.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformtaion.ID);
                }

                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtGeneralLedgerAccountCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, ((e.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAccountDefinationInformtaion.ID);

            }
        }



        //Grid New Code
        protected void grdAccountDefinationInformtaion_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                // to store data in grid salary head is mandatory as based on salary head search is getting called and grid is agIN set... 
                if (txtSalaryheadcode.Text == "")
                {
                    ajxmngr.Alert((Session["FI_ACC_MSalaryheadAccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryheadcode);
                    e.Canceled = true;
                }
            }

            //$$$ If New row or exiting row information confirmed by user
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
                Session["FI_ACC_MSalaryheadAccountdefination"] = null;
                Session["FI_ACC_MSalaryheadAccountdefination"] = (Session["FI_ACC_MSalaryheadAccountdefination_Original"] as DataSet).Copy();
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
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (grdAccountDefinationInformtaion.EditItems.Count != 0 || grdAccountDefinationInformtaion.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdAccountDefinationInformtaion_ChartofAccountID)
                {

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformtaion, varItemIndex, pconst_grdAccountDefinationInformtaion_ChartofAccountCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformtaion, varItemIndex, pconst_grdAccountDefinationInformtaion_ChartofAccount, false);
                    }

                    ajxmngr.Alert((Session["FI_ACC_MSalaryheadAccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                }
                if (varColumnUniqueName == pconst_grdAccountDefinationInformation_GeneralLedgerAccountID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformtaion, varItemIndex, pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode, false);
                    ajxmngr.Alert((Session["FI_ACC_MSalaryheadAccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                }

                if (varColumnUniqueName == pconst_grdAccountDefinationInformtaion_CreditDebitID)
                {

                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformtaion, varItemIndex, pconst_grdAccountDefinationInformtaion_CreditDebitID, false);
                    ajxmngr.Alert((Session["FI_ACC_MSalaryheadAccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                }

                if (varColumnUniqueName == pconst_grdAccountDefinationInformtaion_CurrencyID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformtaion, varItemIndex, pconst_grdAccountDefinationInformtaion_CurrencyID, false);
                    ajxmngr.Alert((Session["FI_ACC_MSalaryheadAccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                }
                if (varColumnUniqueName == pconst_grdAccountDefinationInformtaion_EffectiveFrom)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAccountDefinationInformtaion, varItemIndex, pconst_grdAccountDefinationInformtaion_EffectiveFrom, false);
                    ajxmngr.Alert((Session["FI_ACC_MSalaryheadAccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MSalaryheadAccountdefination"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row( e, DataSet_Row, out varCompulsary_Column_UniqueName);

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
                                // DataSet_Row[pconst_grdAccountDefinationInformtaion_Description] = 1;
                                DataSet_Row[pconst_grdAccountDefinationInformtaion_Delete] = false;
                                DataSet_Row[pconst_grdAccountDefinationInformtaion_SalaryHeadAccountDefinationID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["FI_ACC_MSalaryheadAccountdefination"] = SQL_MyDataSet_Detail_Information;
                                grdAccountDefinationInformtaion.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAccountDefinationInformtaion_Edit] = true;
                                Session["FI_ACC_MSalaryheadAccountdefination"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAccountDefinationInformtaion.Items.Count + " );", true);
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["FI_ACC_MSalaryheadAccountdefination"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformtaion_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformtaion_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAccountDefinationInformtaion_Delete].ToString()));
                    Session["FI_ACC_MSalaryheadAccountdefination"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }


        protected void txtChartOfAccountCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformtaion_ChartofAccountCode.ToString()), out My_DataRow, 0, (sender as TextBox).Text.ToString(), false, false, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartofAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartofAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartofAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartofAccountID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));

                (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartofAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartofAccount].Controls[0] as TextBox));
                }
            }

        }


        protected void txtGeneralLedgerAccountCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            int varChartOfAccountID = Convert.ToInt32((varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartofAccountID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartofAccountID].Controls[0] as RadNumericTextBox).Text);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (varChartOfAccountID != 0)
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, (sender as TextBox).Text, objLogin_Information.NullDate, varChartOfAccountID, 0, 0, 0, 0, 0, 0, 0, BL_Common.Common.Enum_SituationID.Five);

                (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                ViewState["SearchComponentButtonClicked"] = false;

                if ((varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_CurrencyID].Controls[0] as RadComboBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                }
            }
            else
            {
                ajxmngr.Alert((Session["FI_ACC_MSalaryheadAccountdefination_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartofAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartofAccount].Controls[0] as TextBox));
                }
            }

        }

        protected void txtGradeCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow = null; DataSet My_DataSet = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAccountDefinationInformtaion_GradeCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, false, false, BL_Common.Common.Enum_SituationID.Two);

            (varGridEditableItem[pconst_grdAccountDefinationInformtaion_GradeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAccountDefinationInformtaion_GradeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAccountDefinationInformtaion_Grade].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;

            if ((varGridEditableItem[pconst_grdAccountDefinationInformtaion_GradeID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartofAccountCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_ChartofAccount].Controls[0] as TextBox));
                }

            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_GradeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAccountDefinationInformtaion_Grade].Controls[0] as TextBox));
                }
            }

        }

        protected void dsCurrency_Init(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency);
            }
            catch
            {
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartofAccountCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtChartOfAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartofAccount].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                    txtGeneralLedgerAccountCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox), e);
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtGradeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GradeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtGradeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_Grade].Controls[0] as TextBox), e);
                    }
                }

            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MSalaryheadAccountDefination);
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

                            if (varSearchComponent.Length > 1)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MSalaryHead:
                                        {
                                            if (varSearchComponent[2].ToString() == txtSalaryheadcode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfSalaryheadID);
                                                varControlArrayList.Add(txtSalaryheadcode);
                                                varControlArrayList.Add(txtSalaryheaddescription);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfSalaryheadID.Value != "")
                                                {
                                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfSalaryheadID.Value), false);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtSalaryheadcode);
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.FI_MChartOfAccount:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdAccountDefinationInformtaion.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAccountDefinationInformtaion_ChartofAccountCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartofAccountID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartofAccountCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartofAccount].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        Session["AccountDefinationInformationCommon"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartofAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));

                                                            ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox).Text = "";
                                                            ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox).Text = "";
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartofAccountCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartofAccount].Controls[0] as TextBox));
                                                            }
                                                        }
                                                    }
                                                    Session["AccountDefinationInformationCommon"] = null;
                                                }
                                            }
                                        }
                                        break;
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MGeneralLedgerAccount:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdAccountDefinationInformtaion.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccount].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.None);
                                                        Session["AccountDefinationInformationCommon"] = null;
                                                        hdfSearchComponent.Value = "";


                                                        if (((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_CurrencyID].Controls[0] as RadComboBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformation_GeneralLedgerAccountCode].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    Session["AccountDefinationInformationCommon"] = null;
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MGrade:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdAccountDefinationInformtaion.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["AccountDefinationInformationCommon"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAccountDefinationInformtaion_GradeCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GradeID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GradeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_Grade].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                        Session["AccountDefinationInformationCommon"] = null;
                                                        hdfSearchComponent.Value = "";

                                                        if (((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GradeID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartofAccountCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_ChartofAccount].Controls[0] as TextBox));
                                                            }

                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_GradeCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAccountDefinationInformtaion_Grade].Controls[0] as TextBox));
                                                            }
                                                        }

                                                    }
                                                    Session["AccountDefinationInformationCommon"] = null;
                                                }
                                            }
                                        }
                                        break;

                                }

                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";

                            //Search_Component

                        }
                    }
                    break;
            }
        }


        protected void dsCreditDebit_Init(object sender, EventArgs e)
        {
            try
            {
                BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCreditDebit, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_creditdebit);
            }
            catch
            {
            }
        }

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

    }
}

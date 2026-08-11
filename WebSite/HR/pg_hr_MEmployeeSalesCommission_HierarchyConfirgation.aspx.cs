using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Telerik.Web.UI;
using System.Collections;
using System.Globalization;
using System.Threading;

namespace DentaSoft.HR
{
    public partial class pg_hr_MEmployeeSalesCommission_HierarchyConfirgation : System.Web.UI.Page
    {
        //*** Replace HR_MSalesComm_Hierarchy With the your table name
        //*** Replace WS_HR With Your Module Name
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_HR_MSalesComm_Hierarchy = 0;
        const byte pconstDataSet_Table_HR_MSalesComm_HierarchyDetail = 0;
        //*** Changes required if module is different
        WS_MetaCube.WS_HR objWS_HR;
        BL_Common.Login_Information objLogin_Information;
        int pvarDataSet_RowCounter;

        const string pconst_grdSalesComm_HierarchyInformation_Edit = "Edit";
        const string pconst_grdSalesComm_HierarchyInformation_Delete = "Delete";
        const string pconst_grdSalesComm_HierarchyInformation_HierarchyConfigurationDetailID = "HierarchyConfigurationDetailID";
        const string pconst_grdSalesComm_HierarchyInformation_EmployeeID = "EmployeeID";
        const string pconst_grdSalesComm_HierarchyInformation_AmendmentNo = "AmendmentNo";

        const string pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeID = "SeniorEmployeeID#";
        const string pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeID_notCompulsary = "SeniorEmployeeID";
        const string pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode = "SeniorEmployeeCode@";
        const string pconst_grdSalesComm_HierarchyInformation_SeniorEmployee = "SeniorEmployee$";

        const string pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCommission = "SeniorEmployeeCommission";
        const string pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCommission_compulsary = "SeniorEmployeeCommission#";


        const string pconst_grdSalesComm_HierarchyInformation_Createdby = "Createdby";
        const string pconst_grdSalesComm_HierarchyInformation_CreationDate = "CreationDate";
        const string pconst_grdSalesComm_HierarchyInformation_ModifyBy = "ModifyBy";
        const string pconst_grdSalesComm_HierarchyInformation_ModificationDate = "ModificationDate";

        const int pconst_grdSalesComm_HierarchyInformation_ColIndex_Edit = 0;
        const int pconst_grdSalesComm_HierarchyInformation_ColIndex_Delete = 1;
        const int pconst_grdSalesComm_HierarchyInformation_ColIndex_EmployeeSalesConfigurationID = 2;
        const int pconst_grdSalesComm_HierarchyInformation_ColIndex_EmployeeID = 3;
        const int pconst_grdSalesComm_HierarchyInformation_ColIndex_AmendmentNo = 4;

        const int pconst_grdSalesComm_HierarchyInformation_ColIndex_SeniorEmployeeID = 5;
        const int pconst_grdSalesComm_HierarchyInformation_ColIndex_SeniorEmployeeCode = 6;
        const int pconst_grdSalesComm_HierarchyInformation_ColIndex_SeniorEmployee = 7;
        const int pconst_grdSalesComm_HierarchyInformation_ColIndex_SeniorEmployeeCommission = 8;


        const int pconst_grdSalesComm_HierarchyInformation_ColIndex_Createdby = 9;
        const int pconst_grdSalesComm_HierarchyInformation_ColIndex_CreationDate = 10;
        const int pconst_grdSalesComm_HierarchyInformation_ColIndex_ModifyBy = 11;
        const int pconst_grdSalesComm_HierarchyInformation_ColIndex_ModificationDate = 12;

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["HR_MSalesComm_Hierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["HR_MSalesComm_Hierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["HR_MSalesComm_Hierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtCode, txtCode.ID, imgbtnSearchCode.ID, "", 0, "");

        }
        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                //*** Screen wise changes
                

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[1])) == true)
                {
                    ViewState["EmployeeID"] = 0;

                    txtCode.Text = "";
                    txtDescription.Text = "";
                    hdfEmployeeID.Value = "";
                }

                txtNetSaleCommPerc.Text = "";

                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["RecordWise_Max_Amendno"] = 0;
                ViewState["Detail_Info_Changed"] = false;
                Session["HR_MSalesComm_Hierarchy_DataAdapter"] = null;
                Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet"] = null;

                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue);

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Screen_Default_Information();
                }

                BL_Common.Grid_Common_Function.Clear_Grid(grdSalesComm_HierarchyInformation);
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["EmployeeID"]), true);
                cmbAmendmentNo.SelectedValue = "";
                cmbAmendmentNo.Items.Clear();
                
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModifyBy.Text = "";
                lblModificationDate.Text = "";
                lblActivatedBy.Text = "";
                lblActivationDate.Text = "";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varEmployeeID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdSalesComm_HierarchyInformation);
                {
                    if (varFromPageLoad == true)
                    {
                        SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSalesComm_HierarchyInformation);
                        Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] = SQL_MyDataSet_Detail_Information;
                    }
                    else
                    {
                        objWS_HR = new WS_MetaCube.WS_HR();

                        //Grid New Code
                        //*** Screen wise changes for parameter
                        SQL_MyDataSet_Detail_Information = objWS_HR.HR_MEmployeeSalesCommission_HierarchyConfirgation_Search_Detail_Information(0, varEmployeeID, Convert.ToInt16(cmbAmendmentNo.SelectedValue == "" ? Convert.ToInt16(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToInt16(cmbAmendmentNo.SelectedValue)));


                        Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] = SQL_MyDataSet_Detail_Information;
                        Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    }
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

        #region Set_Grid_Value_From_DataSet
        //Grid New Code

        private void Set_Grid_Value_From_DataSet(int varEmployeeID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varEmployeeID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdSalesComm_HierarchyInformation.DataSource = (DataSet)Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"];
                    grdSalesComm_HierarchyInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (Session["HR_MSalesComm_Hierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfStatus.ErrorMessage = (Session["HR_MSalesComm_Hierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvNetSaleCommPerc.ErrorMessage = (Session["HR_MSalesComm_Hierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }


        #endregion

        #region Set_Version_Combo

        private void Set_Version_Combo(short varAmendmentNo)
        {
            cmbAmendmentNo.Items.Clear();
            for (int i = Convert.ToByte(varAmendmentNo); i >= 0; i--)
            {
                if (varAmendmentNo == 0)
                {
                    cmbAmendmentNo.Items.Clear();
                }
                else if (i == 0)
                {
                    cmbAmendmentNo.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, BL_Common.Common.Const_Zero_Value_In_String_DataType), BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    cmbAmendmentNo.Items.Add(new RadComboBoxItem("" + BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, i.ToString()), "" + i));
                }
            }
            cmbAmendmentNo.SelectedValue = varAmendmentNo.ToString();
            ViewState["RecordWise_Max_AmendmentNo"] = cmbAmendmentNo.SelectedValue;
        }

        #endregion

        #region Fill combo
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSalesCommission_HierarchyConfirgation), objLogin_Information.LoginLanguageID, true);
        }
        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["EmployeeID"] = Convert.ToInt32(hdfEmployeeID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["EmployeeCode"] = txtCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["Employee"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["AmendmentNo"] = Convert.ToInt16(ViewState["RecordWise_Max_AmendmentNo"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["StatusID"] = ViewState["StatusID"].ToString();
                Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["NetSaleCommissionPercentage"] = Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetSaleCommPerc.Text));

                Sql_MyDataSet.AcceptChanges();
                Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet"] = Sql_MyDataSet;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }
        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, bool varIsRecordWise_Max_AmendmentNo)
        {

            try
            {
                ViewState["EmployeeID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();
                hdfEmployeeID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["EmployeeID"].ToString();

                txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["EmployeeCode"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["Employee"].ToString();
                cmbAmendmentNo.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["AmendmentNo"].ToString();


                cmbStatus.SelectedValue = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["StatusID"].ToString();
                txtNetSaleCommPerc.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["NetSaleCommissionPercentage"].ToString());
                ViewState["StatusID"] = Convert.ToByte(cmbStatus.SelectedValue);

                if (varIsRecordWise_Max_AmendmentNo == true)
                {
                    ViewState["RecordWise_Max_AmendmentNo"] = Convert.ToByte(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue);
                    Set_Version_Combo(Convert.ToInt16(Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["AmendmentNo"]));
                }               
                ViewState["Set_Edit_Delete_Column"] = true;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), false);
              
                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString());
                lblModificationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString());
                lblActivatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["ActivatedBy"].ToString();
                lblActivationDate.Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[pvarDataSet_RowCounter]["ActivationDate"].ToString());

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out int varEmployeeID, out string varJobCode)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
             varJobCode = "";
            varEmployeeID = 0;

            int varError_Number = 0;

            try
            {

                //*** Screen wise changes for parameters
                varError_Number = objWS_HR.HR_MEmployeeSalesCommission_HierarchyConfirgation_Insert(Convert.ToInt32(hdfEmployeeID.Value),
                    Convert.ToByte(cmbStatus.SelectedValue),
                    Convert.ToInt16(cmbAmendmentNo.SelectedValue == "" ? Convert.ToInt16(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToInt16(cmbAmendmentNo.SelectedValue) + 1), true,
                    Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetSaleCommPerc.Text)),
                    Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] as DataSet,
                    varFromAuthorized, varFromAmendment);

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    if (varFromAmendment == false)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString() + " " + varJobCode;
                    }
                    if (hdfEmployeeID.Value != "")
                    {
                        Search_Record();
                    }
                    Set_Operation_Button();
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        if (varFromAmendment == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAmendment == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);



            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(object sender, bool varFromAuthorized)
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            int varError_Number = 0;
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet"] as DataSet);
            try
            {
                varError_Number = objWS_HR.HR_MEmployeeSalesCommission_HierarchyConfirgation_Update(Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value),
                    Convert.ToInt16(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue),
                    Convert.ToDecimal(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetSaleCommPerc.Text)),
                    varFromAuthorized,
                    Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] as DataSet
                    );

                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        //Grid New Code
                        //$$$ If update suceesful then search for detail information again.
                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                        Set_Control_Value_From_DataSet((Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet"] as DataSet), true);
                        //Grid New Code
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                    }
                    //$$$ If update into dataset is not sucessful
                    else
                    {
                        Clear_Page_Control(false, true);
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                    Set_Operation_Button();
                }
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
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));


                }
            }
            catch
            {
                varError_Number = -1;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                if (varFromAuthorized == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndActivate);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            finally
            {
                objWS_HR = null;
            }
            return varError_Number;
        }
        #endregion

        #region Version_Record

        protected int Version_Record(object sender, bool varFromAuthorized, out string varJobCode)
        {
            int varEmployeeID = 0;
            int varError_Number = 0;
            varJobCode = "";
            try
            {
                if ((Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true))
                {
                    varError_Number = Insert_Record(true, varFromAuthorized, out varEmployeeID, out varJobCode);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["EmployeeID"] = varEmployeeID;
                        ViewState["RecordWise_Max_AmendmentNo"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                            Set_Control_Value_From_DataSet((Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet"] as DataSet), true);

                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Sucessful]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendedSuccessfully]["Description"].ToString();
                            }
                            Set_Operation_Button();
                        }
                        else
                        {
                            Clear_Page_Control(false, true);
                            Set_Operation_Button();
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));


                        }
                    }
                    //$$$ If amend is not sucessful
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
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                            }

                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));


                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));


                }
            }
            catch
            {
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Amend_Authorized_Fail]["Description"].ToString());
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {

            }
            return varError_Number;
        }

        #endregion

        #region Check_For_Change

        protected bool Check_For_Change()
        {
            try
            {
                if (
                    (Convert.ToDecimal(txtNetSaleCommPerc.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, false, txtNetSaleCommPerc.Text)) != Convert.ToDecimal((Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[0]["NetSaleCommissionPercentage"].ToString()))
                    )
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region cmbAmendmentNo_SelectedIndexChanged

        protected void cmbAmendmentNo_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbAmendmentNo.SelectedValue == ViewState["RecordWise_Max_AmendmentNo"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_AmendmentNo"]));
                Set_Control_Value_From_DataSet((Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet"] as DataSet), true);
                Set_Operation_Button();

            }
            else
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                try
                {
                    SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

                    SearchResult = objWS_HR.HR_MEmployeeSalesCommission_HierarchyConfirgation_Search(Convert.ToInt32(hdfEmployeeID.Value), Convert.ToInt16(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue), true, out SQL_MyDataAdapter, out Sql_MyDataSet);

                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, false);
                        Set_Operation_Button();
                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                        btnSave.Enabled = false;
                        btnSaveAndActivate.Enabled = false;
                    }
                    //$$$ If in search system not found record
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;
                    SQL_MyDataAdapter = null;
                }
            }
        }

        #endregion

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Set_Grid_Value_From_DataSet_FirstTime()
        {
            DataSet SQL_My_DataSet;
            try
            {
                SQL_My_DataSet = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdSalesComm_HierarchyInformation);
                Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] = SQL_My_DataSet;
                grdSalesComm_HierarchyInformation.DataSource = (DataSet)Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"];

                grdSalesComm_HierarchyInformation.DataBind();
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

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            objWS_HR = new WS_MetaCube.WS_HR();
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] as DataSet);

            try
            {

                if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndAuthorize ? true : false), false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["HR_MSalesComm_Hierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdSalesComm_HierarchyInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                // providing grid information is not compulsory................
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] as DataSet).Tables[pconstDataSet_Table_HR_MSalesComm_HierarchyDetail], pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeID, pconst_grdSalesComm_HierarchyInformation_Delete, false) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalesComm_HierarchyInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdSalesComm_HierarchyInformation, (Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdSalesComm_HierarchyInformation_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdSalesComm_HierarchyInformation_ColIndex_SeniorEmployeeID) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdSalesComm_HierarchyInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                // only when save or save and authorize............
                if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate))))
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSalesComm_HierarchyInformation_Delete]) == false)
                        {
                            if (Convert.ToInt32(hdfEmployeeID.Value) == Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeID_notCompulsary]))
                            {
                                ajxmngr.Alert((Session["HR_MSalesComm_Hierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                                if (objLogin_Information.MultiLanguageSupported == true)
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdSalesComm_HierarchyInformation, i, pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode);
                                }
                                else
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdSalesComm_HierarchyInformation, i, pconst_grdSalesComm_HierarchyInformation_SeniorEmployee);
                                }
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;


                            }
                        }
                    }
                }

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objLogin_Information = null;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }





        #endregion

        #region Set_Screen_Default_Information

        protected void Set_Screen_Default_Information()
        {
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);

        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_HR = new WS_MetaCube.WS_HR();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                    SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSalesCommission_HierarchyConfirgation, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                   // SQL_MyScreenInitialInformation_DataSet = objWS_HR.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSalesCommission_HierarchyConfirgation);
                    Session["HR_MSalesComm_Hierarchy_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                   // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frm_hr_MEmployeeSalesCommission_HierarchyConfirgation);

                    
                    Set_Validator_Error_Message();
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["EmployeeID"] = 0;

                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Fill_Combo();
                    Set_Screen_Default_Information();
                    ViewState["StatusID"] = cmbStatus.SelectedValue;
                    Set_Operation_Button();
                    ViewState["Detail_Info_Changed"] = false;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSalesComm_HierarchyInformation, null);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    int varEmployeeID = 0;
                    int varError_Number = 0;
                    string varJobCode = "";
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            {
                                if ((bool)ViewState["ScreenInEditMode"] == true)
                                {
                                    varError_Number = Update_Record(sender, false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));


                                    }
                                }
                                else
                                {
                                    varError_Number = Insert_Record(false, false, out varEmployeeID, out varJobCode);
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Activate:
                            {
                                Update_Record(sender, true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Succesfull]["Description"].ToString();
                                }
                                else
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Fail]["Description"].ToString();
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            {
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Amend)
                                {
                                    Update_Record(sender, false);
                                    if (varError_Number == 0)
                                    {
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());

                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));


                                    }
                                }
                                if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                                {
                                    Version_Record(sender, false, out varJobCode);
                                }
                            }
                            break;
                    }
                }

            }

        }

        protected void btnSaveAndActivate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndActivate, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    int varError_Number = 0;
                    int varEmployeeID = 0;
                    string varJobCode = "";
                    switch (Convert.ToByte(cmbStatus.SelectedValue))
                    {
                        case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            {
                                varError_Number = Update_Record(sender, true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Succesfull]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                }
                            }
                            else
                            {
                                varError_Number = Insert_Record(false, true, out varEmployeeID, out varJobCode);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Succesfull]["Description"].ToString() + varJobCode;
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                }
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                            {
                                Version_Record(sender, true, out varJobCode);
                            }
                            else
                            {
                                varError_Number = Update_Record(sender, true);
                                if (varError_Number == 0)
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Succesfull]["Description"].ToString();
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Fail]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                }
                            }
                            break;

                    }
                }
            }
        }
        
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {   //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {

                    SQL_MyDataAdapter = (SqlDataAdapter)Session["HR_memployeesalescommission_hierarchyconfirgation_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Version_Combo(Convert.ToInt16((Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet"] as DataSet).Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[(int)ViewState["DataSet_RowCounter"]]["AmendmentNo"]));
                        Set_Control_Value_From_DataSet(Sql_MyDataSet, true);
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control(true, true);
                        Set_Operation_Button();
                    }
                }

                else
                {
                    Clear_Page_Control(true, true);
                    Set_Operation_Button();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
            finally
            {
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
                objWS_HR = new WS_MetaCube.WS_HR();
                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {

                    Sql_MyDataSet = (Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] as DataSet);
                    int varDeletedEmployeeID = Convert.ToInt32(ViewState["EmployeeID"]);


                    varError_Number = objWS_HR.HR_MEmployeeSalesCommission_HierarchyConfirgation_Delete(Convert.ToInt32(hdfEmployeeID.Value), Convert.ToInt16(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue));

                    if (varError_Number == 0)
                    {
                        Sql_MyDataSet.AcceptChanges();
                        Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] = Sql_MyDataSet;
                        ViewState["EmployeeID"] = 0;
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["EmployeeID"]), true);
                        ViewState["ScreenInEditMode"] = false;
                        Clear_Page_Control(false, true);
                        Set_Operation_Button();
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
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    Sql_MyDataSet.RejectChanges();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_HR = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control(false, true);
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalesComm_HierarchyInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtSeniorCommission_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtSeniorCommission_TextChanged(((e1.Item as GridEditableItem)[pconst_grdSalesComm_HierarchyInformation_SeniorEmployee].Controls[0] as TextBox), e);
                    }
                }


            }
        }

        #region Grid Sale Type Information

        protected void grdSalesComm_HierarchyInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdSalesComm_HierarchyInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdSalesComm_HierarchyInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, false, Session, item, true, pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCommission_compulsary, BL_Common.Common.Enum_TypeOfDecimalColumns.Percentage);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSalesComm_HierarchyInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode].Controls[0] as TextBox), (item[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCommission_compulsary].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdSalesComm_HierarchyInformation, e, BL_Common.Common.Enum_SoftwareComponent.HR, (item[pconst_grdSalesComm_HierarchyInformation_SeniorEmployee].Controls[0] as TextBox), (item[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCommission_compulsary].Controls[0] as TextBox));
                }

                (item[pconst_grdSalesComm_HierarchyInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdSalesComm_HierarchyInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdSalesComm_HierarchyInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdSalesComm_HierarchyInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, item, grdSalesComm_HierarchyInformation, pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCommission_compulsary, pconst_grdSalesComm_HierarchyInformation_CreationDate, pconst_grdSalesComm_HierarchyInformation_ModificationDate); 

            }

            if (e.Item is GridCommandItem)
            {
                //Comment by gokul
               // BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (Session["HR_MSalesComm_Hierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);
                hdfFixedColumnText1.Value = pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode + "," + pconst_grdSalesComm_HierarchyInformation_SeniorEmployee + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdSalesComm_HierarchyInformation_PreRender(object source, EventArgs e)
        {

            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdSalesComm_HierarchyInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdSalesComm_HierarchyInformation, (Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] as DataSet).Tables[pconstDataSet_Table_HR_MSalesComm_HierarchyDetail], pconst_grdSalesComm_HierarchyInformation_Edit, pconst_grdSalesComm_HierarchyInformation_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.TwoPlaces, Session, true, null, grdSalesComm_HierarchyInformation, pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCommission_compulsary, pconst_grdSalesComm_HierarchyInformation_CreationDate, pconst_grdSalesComm_HierarchyInformation_ModificationDate); 

        }

        protected void grdSalesComm_HierarchyInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdSalesComm_HierarchyInformation.DataSource = (DataSet)Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"];
            }
        }

        protected void grdSalesComm_HierarchyInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdSalesComm_HierarchyInformation_Row"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSeniorCommission_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdSalesComm_HierarchyInformation.Columns[pconst_grdSalesComm_HierarchyInformation_ColIndex_SeniorEmployee].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, ((e.Item as GridEditableItem)[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalesComm_HierarchyInformation.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdSalesComm_HierarchyInformation_SeniorEmployee].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdSalesComm_HierarchyInformation_SeniorEmployee].Controls[0] as TextBox).TextChanged += new EventHandler(txtSeniorCommission_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdSalesComm_HierarchyInformation.Columns[pconst_grdSalesComm_HierarchyInformation_ColIndex_SeniorEmployee].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.HR, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, ((e.Item as GridEditableItem)[pconst_grdSalesComm_HierarchyInformation_SeniorEmployee].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdSalesComm_HierarchyInformation.ID);
                }

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_Attribute_For_Arabic_Conversion(Session, false, (e.Item as GridEditableItem), grdSalesComm_HierarchyInformation, pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCommission_compulsary);
            }
        }

        protected void grdSalesComm_HierarchyInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            DataSet SQL_MyDataSet = new DataSet();
            SQL_MyDataSet = (DataSet)Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet"];
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset(e);

                ViewState["Enable_Edit_Delete_Column"] = true;


            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] = null;
                Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] = (Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail_Original"] as DataSet).Copy();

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
                    if ((grdSalesComm_HierarchyInformation.EditItems.Count != 0) || (grdSalesComm_HierarchyInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }

                    if (txtCode.Text == "")
                    {
                        ajxmngr.Alert((Session["HR_MSalesComm_Hierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        e.Canceled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }

            }

            if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == "RowClick"))
            {
                ViewState["Enable_Edit_Delete_Column"] = true;
            }

        }

        #endregion
        
        protected void txtSeniorCommission_TextChanged(object sender, EventArgs e)
        {
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false,
            (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode.ToString()), out My_DataRow);

            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false,
            //(short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode.ToString()), out My_DataRow,
            //objLogin_Information.LoginReferenceID, objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginWarehouseID, 0, (sender as TextBox).Text.ToString(), 0, Convert.ToInt32(hdfEmployeeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfEmployeeID.Value), objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.Eight);
            
         
            (varGridEditableItem[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdSalesComm_HierarchyInformation_SeniorEmployee].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeID].Controls[0] as RadNumericTextBox).Text == "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalesComm_HierarchyInformation_SeniorEmployee].Controls[0] as TextBox));
                }
            }

            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCommission_compulsary].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdSalesComm_HierarchyInformation, (varGridEditableItem[grdSalesComm_HierarchyInformation.Columns[pconst_grdSalesComm_HierarchyInformation_ColIndex_SeniorEmployeeCode].UniqueName].Controls[0] as TextBox).Text, (varGridEditableItem[grdSalesComm_HierarchyInformation.Columns[pconst_grdSalesComm_HierarchyInformation_ColIndex_SeniorEmployee].UniqueName].Controls[0] as TextBox).Text);
      
            }
            hdfSearchComponent.Value = "";
            ViewState["SearchComponentButtonClicked"] = false;

        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {

            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            try
            {
                if (varColumnUniqueName == pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeID)
                {
                    ajxmngr.Alert((Session["HR_MSalesComm_Hierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdSalesComm_HierarchyInformation, varItemIndex, pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdSalesComm_HierarchyInformation, varItemIndex, pconst_grdSalesComm_HierarchyInformation_SeniorEmployee);
                    }
                }

                if (varColumnUniqueName == pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCommission_compulsary)
                {
                    ajxmngr.Alert((Session["HR_MSalesComm_Hierarchy_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus( ajxmngr, grdSalesComm_HierarchyInformation, varItemIndex, pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCommission_compulsary);
                }


            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"];
                    Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail_Compare"] = (Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] as DataSet).Copy();
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MSalesComm_HierarchyDetail].NewRow();
                    }
                    else
                    {
                        // DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MSalesComm_HierarchyDetail].Rows[e.Item.ItemIndex];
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
                                ViewState["Detail_Info_Changed"] = true;
                                DataSet_Row[pconst_grdSalesComm_HierarchyInformation_Delete] = false;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MSalesComm_HierarchyDetail].Rows.Add(DataSet_Row);
                                Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] = SQL_MyDataSet_Detail_Information;

                            }
                            else
                            {
                                if (Check_For_Change_Grid(DataSet_Row, e) == true)
                                {
                                    DataSet_Row[pconst_grdSalesComm_HierarchyInformation_Edit] = true;
                                    ViewState["Detail_Info_Changed"] = true;
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdSalesComm_HierarchyInformation_Edit] = true;
                                    Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] = SQL_MyDataSet_Detail_Information;
                                }
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdSalesComm_HierarchyInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"];
                    ViewState["Item_Deleted"] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MSalesComm_HierarchyDetail].Rows[e.Item.ItemIndex][pconst_grdSalesComm_HierarchyInformation_Delete]);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MSalesComm_HierarchyDetail].Rows[e.Item.ItemIndex][pconst_grdSalesComm_HierarchyInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MSalesComm_HierarchyDetail].Rows[e.Item.ItemIndex][pconst_grdSalesComm_HierarchyInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_HR_MSalesComm_HierarchyDetail].Rows[e.Item.ItemIndex][pconst_grdSalesComm_HierarchyInformation_Delete].ToString()));
                    Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }


        }

        private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e)
        {
            if (
             (Convert.ToInt32(DataSet_Row[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeID_notCompulsary].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeID_notCompulsary]) != Convert.ToInt32((Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail_Compare"] as DataSet).Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[e.Item.ItemIndex][pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeID_notCompulsary].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail_Compare"] as DataSet).Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[e.Item.ItemIndex][pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeID_notCompulsary]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCommission].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCommission]) != Convert.ToDecimal((Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail_Compare"] as DataSet).Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[e.Item.ItemIndex][pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCommission].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet_detail_Compare"] as DataSet).Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows[e.Item.ItemIndex][pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCommission]))
             )
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #region Image Button // Component Search
        protected void imgbtnSearchCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);

        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);


            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, "", txtCode.Text, 0, objLogin_Information.NullDate, 0, 0, 0, objLogin_Information.NullDate, "", 0, objLogin_Information.NullDate, objLogin_Information.NullDate, "", "", 0, objLogin_Information.NullDate, 0, "", "", 0, 0, true);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Four, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtCode.Text.ToString(), true,Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.HR, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee, txtCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee, txtCode.Text.ToString(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);

            ViewState["ImageButtonClicked"] = false;

            hdfEmployeeID.Value = My_DataRow["ID"].ToString();
            txtCode.Text = My_DataRow["Code"].ToString();
            txtDescription.Text = My_DataRow["Description"].ToString();

            ViewState["EmployeeID"] = hdfEmployeeID.Value;

            if (hdfEmployeeID.Value != "")
            {
                Search_Record();
            }

            else
            {
                Clear_Page_Control(false, true);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        #endregion

        #region
        protected void Search_Record()
        {
            objWS_HR = new WS_MetaCube.WS_HR();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                //*** Screen wise changes for parameter
                SearchResult = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

                SearchResult = objWS_HR.HR_MEmployeeSalesCommission_HierarchyConfirgation_Search(Convert.ToInt32(hdfEmployeeID.Value), Convert.ToInt16(cmbAmendmentNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbAmendmentNo.SelectedValue), false, out SQL_MyDataAdapter, out Sql_MyDataSet);

                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["HR_memployeesalescommission_hierarchyconfirgation_DataSet"] = Sql_MyDataSet;
                    Session["HR_memployeesalescommission_hierarchyconfirgation_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet(Sql_MyDataSet, true);
                    Set_Operation_Button();

                    //lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_HR_MSalesComm_Hierarchy].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    Clear_Page_Control(false, false);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_HR = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }

        }

        #endregion

        //#region Set_Amend_Combo

        //private void Set_Amend_Combo(short varAmendno)
        //{
        //    cmbAmendmentNo.Items.Clear();
        //    for (int i = Convert.ToByte(varAmendno); i >= 0; i--)
        //    {
        //        if (varAmendno == 0)
        //        {
        //            cmbAmendmentNo.Items.Clear();
        //        }
        //        else if (i == 0)
        //        {
        //            cmbAmendmentNo.Items.Add(new RadComboBoxItem("" + BL_Common.Common.Const_Zero_Value_In_String_DataType, BL_Common.Common.Const_Zero_Value_In_String_DataType));
        //        }
        //        else
        //        {
        //            cmbAmendmentNo.Items.Add(new RadComboBoxItem("" + i, "" + i));
        //        }
        //    }
        //    cmbAmendmentNo.SelectedValue = varAmendno.ToString();
        //    ViewState["RecordWise_Max_Amendno"] = cmbAmendmentNo.SelectedValue;
        //}

        //#endregion

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {

            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            switch (Convert.ToByte(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                //Exit
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployeeSalesCommission_HierarchyConfirgation);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.HR_MEmployee:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MEmployee:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfEmployeeID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);

                                            ViewState["EmployeeID"] = hdfEmployeeID.Value;

                                            if (hdfEmployeeID.Value != "")
                                            {
                                                Search_Record();
                                            }
                                            else
                                            {
                                                Clear_Page_Control(false, true);
                                            }

                                        }
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdSalesComm_HierarchyInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdSalesComm_HierarchyInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdSalesComm_HierarchyInformation_SeniorEmployee].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";


                                                    if (((e1.Item as GridEditableItem)[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeID].Controls[0] as RadNumericTextBox).Text == "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalesComm_HierarchyInformation_SeniorEmployee].Controls[0] as TextBox));
                                                        }
                                                    }

                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdSalesComm_HierarchyInformation_SeniorEmployeeCommission_compulsary].Controls[0] as TextBox));
                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdSalesComm_HierarchyInformation, ((e1.Item as GridEditableItem)[grdSalesComm_HierarchyInformation.Columns[pconst_grdSalesComm_HierarchyInformation_ColIndex_SeniorEmployeeCode].UniqueName].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[grdSalesComm_HierarchyInformation.Columns[pconst_grdSalesComm_HierarchyInformation_ColIndex_SeniorEmployee].UniqueName].Controls[0] as TextBox).Text);

                                                    }
                                                }
                                                Session["grdSalesComm_HierarchyInformation_Row"] = null;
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

    }
}

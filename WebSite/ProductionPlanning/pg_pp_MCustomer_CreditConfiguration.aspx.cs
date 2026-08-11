using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Collections;
using Telerik.Web.UI;

namespace DentaSoft.SalesDistribution
{
    public partial class pg_pp_MCustomer_CreditConfiguration : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_SD_MCustomer_Identification_Lang = 0;
        const byte pconstDataSet_Table_SD_MCustomer_IdentificationDetail = 0;
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;

        const string pconst_grdConfigurationDetail_Edit = "Edit";
        const string pconst_grdConfigurationDetail_Delete = "Delete";
        const string pconst_grdConfigurationDetail_CustomerCreditConfigurationID = "CustomerCreditConfigurationID";
        const string pconst_grdConfigurationDetail_CustomerID = "CustomerID";
        const string pconst_grdConfigurationDetail_CustomerBranchID = "CustomerBranchID";
        const string pconst_grdConfigurationDetail_CustomerBranchCode = "CustomerBranchCode@";
        const string pconst_grdConfigurationDetail_CustomerBranch = "CustomerBranch$";
        const string pconst_grdConfigurationDetail_CompanyID = "CompanyID#";
        const string pconst_grdConfigurationDetail_CompanyID_Not_Compulsory = "CompanyID";
        const string pconst_grdConfigurationDetail_CompanyCode = "CompanyCode@";
        const string pconst_grdConfigurationDetail_Company = "Company$";
        const string pconst_grdConfigurationDetail_SalesOrganizationID = "SalesOrganizationID";
        const string pconst_grdConfigurationDetail_SalesOrganizationCode = "SalesOrganizationCode@";
        const string pconst_grdConfigurationDetail_SalesOrganization = "SalesOrganization$";
        const string pconst_grdConfigurationDetail_DistributionChannelID = "DistributionChannelID";
        const string pconst_grdConfigurationDetail_DistributionChannelCode = "DistributionChannelCode@";
        const string pconst_grdConfigurationDetail_DistributionChannel = "DistributionChannel$";
        const string pconst_grdConfigurationDetail_CurrencyID = "CurrencyID#";
        const string pconst_grdConfigurationDetail_CreditLimit = "CreditLimit#";
        const string pconst_grdConfigurationDetail_Createdby = "Createdby";
        const string pconst_grdConfigurationDetail_CreationDate = "CreationDate";
        const string pconst_grdConfigurationDetail_ModifyBy = "ModifyBy";
        const string pconst_grdConfigurationDetail_ModificationDate = "ModificationDate";

        const int pconst_grdConfigurationDetail_ColIndex_Edit = 0;
        const int pconst_grdConfigurationDetail_ColIndex_Delete = 1;
        const int pconst_grdConfigurationDetail_ColIndex_CustomerCreditConfigurationID = 2;
        const int pconst_grdConfigurationDetail_ColIndex_CustomerID = 3;
        const int pconst_grdConfigurationDetail_ColIndex_CustomerBranchID = 4;
        const int pconst_grdConfigurationDetail_ColIndex_CustomerBranchCode = 5;
        const int pconst_grdConfigurationDetail_ColIndex_CustomerBranch = 6;
        const int pconst_grdConfigurationDetail_ColIndex_CompanyID = 7;
        const int pconst_grdConfigurationDetail_ColIndex_CompanyCode = 8;
        const int pconst_grdConfigurationDetail_ColIndex_Company = 9;
        const int pconst_grdConfigurationDetail_ColIndex_SalesOrganizationID = 10;
        const int pconst_grdConfigurationDetail_ColIndex_SalesOrganizationCode = 11;
        const int pconst_grdConfigurationDetail_ColIndex_SalesOrganization = 12;
        const int pconst_grdConfigurationDetail_ColIndex_DistributionChannelID = 13;
        const int pconst_grdConfigurationDetail_ColIndex_DistributionChannelCode = 14;
        const int pconst_grdConfigurationDetail_ColIndex_DistributionChannel = 15;
        const int pconst_grdConfigurationDetail_ColIndex_CurrencyID = 16;
        const int pconst_grdConfigurationDetail_ColIndex_Currency = 17;
        const int pconst_grdConfigurationDetail_ColIndex_CreditLimit = 18;
        const int pconst_grdConfigurationDetail_ColIndex_Createdby = 19;
        const int pconst_grdConfigurationDetail_ColIndex_CreationDate = 20;
        const int pconst_grdConfigurationDetail_ColIndex_ModifyBy = 21;
        const int pconst_grdConfigurationDetail_ColIndex_ModificationDate = 22;


        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_MCustomer_CreditConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_MCustomer_CreditConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvCustomerCode.ErrorMessage = (ViewState["SD_MCustomer_CreditConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                DataSet Sql_MyDataSet = (Session["SD_MCustomer_CreditConfiguration_Detail_DataSet"] as DataSet);
                int varCompanyID;
                int varCustomerBranchID;
                int varSalesOrganizationID;
                int varDistChannelID;

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdConfigurationDetail, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information(Sql_MyDataSet.Tables[0], pconst_grdConfigurationDetail_CustomerCreditConfigurationID, pconst_grdConfigurationDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdConfigurationDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdConfigurationDetail, Sql_MyDataSet.Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdConfigurationDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdConfigurationDetail_ColIndex_CustomerBranchID, pconst_grdConfigurationDetail_ColIndex_CompanyID, pconst_grdConfigurationDetail_ColIndex_SalesOrganizationID, pconst_grdConfigurationDetail_ColIndex_DistributionChannelID, pconst_grdConfigurationDetail_ColIndex_CurrencyID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdConfigurationDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                for (int i = 0; i < Sql_MyDataSet.Tables[0].Rows.Count; i++)
                {
                    varCompanyID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdConfigurationDetail_CompanyID_Not_Compulsory]);
                    varCustomerBranchID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdConfigurationDetail_CustomerBranchID]);
                    varSalesOrganizationID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdConfigurationDetail_SalesOrganizationID]);
                    varDistChannelID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdConfigurationDetail_DistributionChannelID]);

                    if (varCompanyID != 0 && Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[i][pconst_grdConfigurationDetail_Delete]) == false)
                    {
                        if (varCustomerBranchID == 0 && varSalesOrganizationID == 0 && varDistChannelID == 0)
                        {
                            // when only company provided check with customer only...
                            if (Check_Credit_Limit(true, false, false, false, false, i) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                        if (varCustomerBranchID != 0 && varSalesOrganizationID == 0 && varDistChannelID == 0)
                        {
                            // when branch provided check its limit should be less than company...
                            if (Check_Credit_Limit(true, true, false, false, false, i) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if (varCustomerBranchID == 0 && varSalesOrganizationID != 0 && varDistChannelID == 0)
                        {
                            // when so provided check its limit should be less than company...
                            if (Check_Credit_Limit(true, true, false, false, false, i) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        if (varCustomerBranchID == 0 && varSalesOrganizationID == 0 && varDistChannelID != 0)
                        {
                            // when dist channel provided check its limit should be less than company...
                            if (Check_Credit_Limit(true, true, false, false, false, i) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                        if (varCustomerBranchID != 0 && varSalesOrganizationID != 0 && varDistChannelID == 0)
                        {
                            // when so and branch provided check its limit should be less than company, branch  and so...

                            if (Check_Credit_Limit(true, true, true, true, false, i) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                        if (varCustomerBranchID != 0 && varSalesOrganizationID == 0 && varDistChannelID != 0)
                        {
                            // when dc and branch provided check its limit should be less than company, branch  and dc...
                            if (Check_Credit_Limit(true, true, true, false, true, i) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                        if (varCustomerBranchID == 0 && varSalesOrganizationID != 0 && varDistChannelID != 0)
                        {
                            // when dc and so provided check its limit should be less than company, dc  and so...
                            if (Check_Credit_Limit(true, true, false, true, true, i) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }

                        if (varCustomerBranchID != 0 && varSalesOrganizationID != 0 && varDistChannelID != 0)
                        {
                            // when branch, dc and so provided check its limit should be less than company, branch ,dc and so...
                            if (Check_Credit_Limit(true, true, true, true, true, i) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }

        #endregion

        #region Check_Credit_Limit
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Check_Credit_Limit(bool varForCustomer, bool varForCompany, bool varForBranch, bool varForSaleOrganization, bool varForDist_Channel, int varRowIndex)
        {
            try
            {
                DataSet Sql_MyDataSet = (Session["SD_MCustomer_CreditConfiguration_Detail_DataSet"] as DataSet);

                decimal varCreditLimit = Convert.ToDecimal(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdConfigurationDetail_CreditLimit.Remove(pconst_grdConfigurationDetail_CreditLimit.IndexOf("#"))]);
                int varCompanyID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdConfigurationDetail_CompanyID_Not_Compulsory]);

                if (varForCustomer)
                {
                    if (Convert.ToBoolean(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdConfigurationDetail_Delete]) == false)
                    {
                        // company credit limit cannot be greater than customer
                        if (varCreditLimit > Convert.ToDecimal(ViewState["CustomerCreditLimit"]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdConfigurationDetail, varRowIndex, pconst_grdConfigurationDetail_CreditLimit, true);
                            ajxmngr.Alert((ViewState["SD_MCustomer_CreditConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
                if (varForCompany == true)
                {
                    // provided company's credit limit check If Exists
                    DataRow[] Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdConfigurationDetail_CompanyID_Not_Compulsory + "=" + varCompanyID + " and " + pconst_grdConfigurationDetail_CustomerBranchID + "= 0  and " + pconst_grdConfigurationDetail_SalesOrganizationID + "= 0  and " + pconst_grdConfigurationDetail_DistributionChannelID + "= 0 and " + pconst_grdConfigurationDetail_Delete + " = False");

                    if (Sql_MyDataRow.Count() > 0)
                    {
                        if (varCreditLimit > Convert.ToDecimal(Sql_MyDataRow[0][pconst_grdConfigurationDetail_ColIndex_CreditLimit]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdConfigurationDetail, varRowIndex, pconst_grdConfigurationDetail_CreditLimit, true);
                            ajxmngr.Alert((ViewState["SD_MCustomer_CreditConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (varForBranch == true)
                {
                    // privided branch's credit limit check If Exists
                    int varCustomerBranchID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdConfigurationDetail_CustomerBranchID]);
                    DataRow[] Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdConfigurationDetail_CompanyID_Not_Compulsory + "=" + varCompanyID + " and " + pconst_grdConfigurationDetail_CustomerBranchID + "=" + varCustomerBranchID + "and " + pconst_grdConfigurationDetail_SalesOrganizationID + "= 0  and " + pconst_grdConfigurationDetail_DistributionChannelID + "= 0 and " + pconst_grdConfigurationDetail_Delete + " = False");

                    if (Sql_MyDataRow.Count() > 0)
                    {
                        if (varCreditLimit > Convert.ToDecimal(Sql_MyDataRow[0][pconst_grdConfigurationDetail_ColIndex_CreditLimit]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdConfigurationDetail, varRowIndex, pconst_grdConfigurationDetail_CreditLimit, true);
                            ajxmngr.Alert((ViewState["SD_MCustomer_CreditConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (varForSaleOrganization == true)
                {
                    // provided sales organization credit limit check If Exists
                    int varSalesOrganizationID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdConfigurationDetail_SalesOrganizationID]);
                    DataRow[] Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdConfigurationDetail_CompanyID_Not_Compulsory + "=" + varCompanyID + " and " + pconst_grdConfigurationDetail_CustomerBranchID + "= 0 and " + pconst_grdConfigurationDetail_SalesOrganizationID + "=" + varSalesOrganizationID + "and " + pconst_grdConfigurationDetail_DistributionChannelID + "= 0 and " + pconst_grdConfigurationDetail_Delete + " = False");

                    if (Sql_MyDataRow.Count() > 0)
                    {
                        if (varCreditLimit > Convert.ToDecimal(Sql_MyDataRow[0][pconst_grdConfigurationDetail_ColIndex_CreditLimit]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdConfigurationDetail, varRowIndex, pconst_grdConfigurationDetail_CreditLimit, true);
                            ajxmngr.Alert((ViewState["SD_MCustomer_CreditConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }

                if (varForDist_Channel == true)
                {
                    // provided dist channel credit limit check If Exists
                    int varDist_ChannelID = Convert.ToInt32(Sql_MyDataSet.Tables[0].Rows[varRowIndex][pconst_grdConfigurationDetail_DistributionChannelID]);
                    DataRow[] Sql_MyDataRow = Sql_MyDataSet.Tables[0].Select(pconst_grdConfigurationDetail_CompanyID_Not_Compulsory + "=" + varCompanyID + " and " + pconst_grdConfigurationDetail_CustomerBranchID + "= 0 and " + pconst_grdConfigurationDetail_SalesOrganizationID + "= 0 and " + pconst_grdConfigurationDetail_DistributionChannelID + "=" + varDist_ChannelID + " and " + pconst_grdConfigurationDetail_Delete + " = False");

                    if (Sql_MyDataRow.Count() > 0)
                    {
                        if (varCreditLimit > Convert.ToDecimal(Sql_MyDataRow[0][pconst_grdConfigurationDetail_ColIndex_CreditLimit]))
                        {
                            BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdConfigurationDetail, varRowIndex, pconst_grdConfigurationDetail_CreditLimit, true);
                            ajxmngr.Alert((ViewState["SD_MCustomer_CreditConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }
        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varCustomerID)
        {

            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                SQL_MyDataSet_Detail_Information = objWS_SalesDistribution.SD_MCustomer_CreditConfiguration_Search((short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_CreditConfiguration, 0, varCustomerID);
                Session["SD_MCustomer_CreditConfiguration_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                Session["SD_MCustomer_CreditConfiguration_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varCustomerID)
        {
            try
            {
                if (Search_Detail_Information(varCustomerID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdConfigurationDetail);

                    grdConfigurationDetail.DataSource = (Session["SD_MCustomer_CreditConfiguration_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer_IdentificationDetail];
                    grdConfigurationDetail.DataBind();

                    if (grdConfigurationDetail.Items.Count != 0)
                    {
                        ViewState["ScreenInEditMode"] = true;
                    }
                    else
                    {
                        ViewState["ScreenInEditMode"] = false;
                        lblMessage.Text = "";
                    }
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        protected void dsCurrency_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency);        
        }

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
        }

        #endregion

        protected void imgbtnCustomerCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, 
                    //objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtCustomerCode.Text.Trim(), 0, 0, 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;

            if (My_DataRow["Code"].ToString() != "")
            {
                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomer.Text = My_DataRow["Description"].ToString();
                hdfCustomerCreditLimit.Value = My_DataRow["CreditLimit"].ToString();

                ViewState["CustomerCreditLimit"] = Convert.ToDecimal(hdfCustomerCreditLimit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerCreditLimit.Value);


                if (hdfCustomerID.Value != "")
                {
                    ViewState["CustomerID"] = hdfCustomerID.Value;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerID"]));
                }
                else
                {
                    hdfCustomerID.Value = "";
                    txtCustomerCode.Text = "";
                    txtCustomer.Text = "";

                    ViewState["CustomerID"] = 0;
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerID"]));
                }
            }
            else
            {
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomer.Text = "";

                ViewState["CustomerID"] = 0;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerID"]));

                
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
        }

        protected void txtCompany_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Finance, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), pconst_grdConfigurationDetail_CompanyCode.ToString(), out My_DataRow, 
              //  objLogin_Information.LoginPurchaseOrganizationID, objLogin_Information.LoginWarehouseID, (sender as TextBox).Text.ToString(), false, true, 0, 0, BL_Common.Common.Enum_SituationID.None);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdConfigurationDetail_CompanyCode.ToString()), out My_DataRow);
            
            (varGridEditableItem[pconst_grdConfigurationDetail_CompanyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdConfigurationDetail_CompanyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            (varGridEditableItem[pconst_grdConfigurationDetail_CurrencyID].Controls[0] as RadComboBox).SelectedValue = My_DataRow["CurrencyID"].ToString();

            if ((varGridEditableItem[pconst_grdConfigurationDetail_CompanyID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_SalesOrganizationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_SalesOrganization].Controls[0] as TextBox));
                }

                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdConfigurationDetail, (varGridEditableItem[pconst_grdConfigurationDetail_CompanyCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox).Text);

            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_CompanyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox));
                }
            }

            ViewState["SearchComponentButtonClicked"] = false;

        }

        protected void txtCustomerBranchCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdConfigurationDetail_CustomerBranchCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), 0, "", (sender as TextBox).Text.Trim(), 0, false, 0, true);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdConfigurationDetail_CustomerBranchCode.ToString()), out My_DataRow, 
              //  Convert.ToInt32(hdfCustomerID.Value), 0, (sender as TextBox).Text.ToString(), objLogin_Information.NullDate, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdConfigurationDetail_CustomerBranchID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdConfigurationDetail_CustomerBranchCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdConfigurationDetail_CustomerBranch].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdConfigurationDetail_CustomerBranchID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_CompanyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_CustomerBranchCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_CustomerBranch].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }
        
        protected void txtSalesOrganization_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[pconst_grdConfigurationDetail_CompanyID].Controls[0] as RadNumericTextBox).Text != "")
            {
                DataRow My_DataRow;
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), pconst_grdConfigurationDetail_SalesOrganizationCode.ToString(), out My_DataRow, 
                    objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, (sender as TextBox).Text.ToString(), false, true, BL_Common.Common.Enum_SituationID.None);

                (varGridEditableItem[pconst_grdConfigurationDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdConfigurationDetail_SalesOrganizationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdConfigurationDetail_SalesOrganization].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                if ((varGridEditableItem[pconst_grdConfigurationDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_DistributionChannelCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_DistributionChannel].Controls[0] as TextBox));
                    }
                }
                else
                {
                    (varGridEditableItem[pconst_grdConfigurationDetail_DistributionChannelID].Controls[0] as RadNumericTextBox).Text = "";
                    (varGridEditableItem[pconst_grdConfigurationDetail_DistributionChannelCode].Controls[0] as TextBox).Text = "";
                    (varGridEditableItem[pconst_grdConfigurationDetail_DistributionChannel].Controls[0] as TextBox).Text = "";

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_SalesOrganizationCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_SalesOrganization].Controls[0] as TextBox));
                    }
                }

                ViewState["SearchComponentButtonClicked"] = false;
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_MCustomer_CreditConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_CompanyCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox));
                }
            }
        }

        protected void txtDistributionChannel_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), pconst_grdConfigurationDetail_DistributionChannelCode.ToString(), out My_DataRow,
                (sender as TextBox).Text.Trim(), 0, Convert.ToInt32((varGridEditableItem[pconst_grdConfigurationDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdConfigurationDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdConfigurationDetail_DistributionChannelID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdConfigurationDetail_DistributionChannelCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdConfigurationDetail_DistributionChannel].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdConfigurationDetail_DistributionChannelID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_CreditLimit].Controls[0] as RadNumericTextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_DistributionChannelCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdConfigurationDetail_DistributionChannel].Controls[0] as TextBox));
                }
            }
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }   

        #region Page_Load

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_CreditConfiguration, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SD_MCustomer_CreditConfiguration_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_CreditConfiguration, hlnkHelp);
                    {
                        //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMCustomer_CreditConfiguration);
                    }
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["SetReadOnlyColumn"] = true;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                    if (Request.QueryString["ModuleID"] != null)
                    {
                        ViewState["CustomerID"] = Request.QueryString["ModuleID"];
                        hdfCustomerID.Value = Request.QueryString["ModuleID"];
                        txtCustomerCode.Text = Server.UrlDecode(Request.QueryString["Code"]);
                        txtCustomer.Text = Server.UrlDecode(Request.QueryString["Description"]);

                        hdfCustomerCreditLimit.Value = Request.QueryString["CreditLimit"];
                        ViewState["CustomerCreditLimit"] = Convert.ToDecimal(hdfCustomerCreditLimit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerCreditLimit.Value);

                    }
                    else
                    {
                        ViewState["CustomerID"] = 0;
                    }

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerID"]));
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdConfigurationDetail, null);

                    if (objLogin_Information.MultiLanguageSupported == false || objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        grdConfigurationDetail.Columns[pconst_grdConfigurationDetail_ColIndex_SalesOrganization].HeaderStyle.Font.Bold = false;
                        grdConfigurationDetail.Columns[pconst_grdConfigurationDetail_ColIndex_CustomerBranch].HeaderStyle.Font.Bold = false;
                        grdConfigurationDetail.Columns[pconst_grdConfigurationDetail_ColIndex_DistributionChannel].HeaderStyle.Font.Bold = false;
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }
                finally
                {
                    objWS_SalesDistribution = null;
                    objLogin_Information = null;
                }
            }
        }

        #endregion

        #region btnSave_Click

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                    int varError_Number = 0;
                    try
                    {
                        varError_Number = objWS_SalesDistribution.SD_MCustomer_CreditConfiguration_Insert((short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_CreditConfiguration,
                            Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value),
                            (Session["SD_MCustomer_CreditConfiguration_Detail_DataSet"] as DataSet));


                        if (varError_Number == 0)
                        {
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                            ViewState["ScreenInEditMode"] = true;
                            Set_Operation_Button();
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        }
                        else
                        {
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            }
                            ViewState["ScreenInEditMode"] = false;
                            Set_Operation_Button();
                        }
                    }
                    //$$$ If update into database is not sucessful
                    catch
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
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_SalesDistribution = null;
                        objLogin_Information = null;
                    }
                }
            }
        }

        #endregion

        #region btnDelete_Click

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
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (Session["SD_MCustomer_CreditConfiguration_Detail_DataSet"] as DataSet);

                    varError_Number = objWS_SalesDistribution.SD_MCustomer_CreditConfiguration_Delete(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));


                    if (varError_Number == 0)
                    {
                        Sql_MyDataSet.AcceptChanges();
                        Session["SD_MCustomer_CreditConfiguration_Detail_DataSet"] = Sql_MyDataSet;
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));

                        ViewState["ScreenInEditMode"] = false;
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    }
                    //$$$ If delete from database is not successful
                    else
                    {
                        Sql_MyDataSet.RejectChanges();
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
                //$$$ If delete from dataset is not successful
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnDelete);
                }
                finally
                {
                    objWS_SalesDistribution = null;
                    Sql_MyDataSet = null;
                }
            }
        }

        #endregion

        #region btnRefresh_Click

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        #endregion

        #region grdConfigurationDetail
        protected void grdConfigurationDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn"] == true)
            {
                for (int i = 0; i < grdConfigurationDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdConfigurationDetail, (Session["SD_MCustomer_CreditConfiguration_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer_IdentificationDetail], pconst_grdConfigurationDetail_Edit, pconst_grdConfigurationDetail_Delete, i);
                }
                ViewState["SetReadOnlyColumn"] = false;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdConfigurationDetail,
                    pconst_grdConfigurationDetail_CreditLimit,
                    pconst_grdConfigurationDetail_CreationDate,
                    pconst_grdConfigurationDetail_ModificationDate);
            }
        }

        protected void grdConfigurationDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdConfigurationDetail.DataSource = (Session["SD_MCustomer_CreditConfiguration_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_SD_MCustomer_IdentificationDetail];
            }
        }
        protected void grdConfigurationDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdConfigurationDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            // BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdConfigurationDetail, e);
            //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdConfigurationDetail);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdConfigurationDetail_CreditLimit].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                (item[pconst_grdConfigurationDetail_CreditLimit].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdConfigurationDetail_CreditLimit].Controls[0] as RadNumericTextBox).MaxValue = 922337203685477.5807;
                (item[pconst_grdConfigurationDetail_CreditLimit].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdConfigurationDetail_CreditLimit].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                RadComboBox cmbCurrency = (item[pconst_grdConfigurationDetail_CurrencyID].Controls[0] as RadComboBox);
                cmbCurrency.Enabled = false;
                if (cmbCurrency.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    cmbCurrency.SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdConfigurationDetail, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdConfigurationDetail_CustomerBranchCode].Controls[0] as TextBox), (item[pconst_grdConfigurationDetail_CreditLimit].Controls[0] as RadNumericTextBox));

                    (item[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdConfigurationDetail_SalesOrganization].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdConfigurationDetail_DistributionChannel].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdConfigurationDetail_CustomerBranch].Controls[0] as TextBox).ReadOnly = true;

                    (item[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdConfigurationDetail_SalesOrganization].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdConfigurationDetail_DistributionChannel].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdConfigurationDetail_CustomerBranch].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdConfigurationDetail, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdConfigurationDetail_CustomerBranch].Controls[0] as TextBox), (item[pconst_grdConfigurationDetail_CreditLimit].Controls[0] as RadNumericTextBox));
                    grdConfigurationDetail.Columns[pconst_grdConfigurationDetail_ColIndex_SalesOrganization].HeaderStyle.Font.Bold = false;
                    grdConfigurationDetail.Columns[pconst_grdConfigurationDetail_ColIndex_CustomerBranch].HeaderStyle.Font.Bold = false;
                    grdConfigurationDetail.Columns[pconst_grdConfigurationDetail_ColIndex_DistributionChannel].HeaderStyle.Font.Bold = false;

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        (item[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdConfigurationDetail_SalesOrganization].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdConfigurationDetail_DistributionChannel].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdConfigurationDetail_CustomerBranch].Controls[0] as TextBox).ReadOnly = true;
                    }
                }

            //    BL_Common.Grid_Common_Function.SetNumberFormat_New(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, false, Session, item, true, pconst_grdConfigurationDetail_CreditLimit, BL_Common.Common.Enum_TypeOfDecimalColumns.Units);

                (item[pconst_grdConfigurationDetail_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdConfigurationDetail_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                (item[pconst_grdConfigurationDetail_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdConfigurationDetail_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdConfigurationDetail,
                    pconst_grdConfigurationDetail_CreditLimit,
                    pconst_grdConfigurationDetail_CreationDate,
                    pconst_grdConfigurationDetail_ModificationDate);

            }
            if (e.Item is GridCommandItem)
            {
                ///hdfFixedColumnText1.Value = pconst_grdConfigurationDetail_CompanyCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                hdfFixedColumnText1.Value = pconst_grdConfigurationDetail_CompanyCode + "," + pconst_grdConfigurationDetail_Company + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdConfigurationDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdConfigurationDetail_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_CompanyCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_CompanyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompany_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdConfigurationDetail.Columns[pconst_grdConfigurationDetail_ColIndex_Company].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_CompanyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdConfigurationDetail_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdConfigurationDetail.ID);


                    ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_CustomerBranchCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_CustomerBranchCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerBranchCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_CustomerBranchCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdConfigurationDetail_CustomerBranchCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdConfigurationDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganizationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganizationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesOrganization_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganizationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdConfigurationDetail_SalesOrganizationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdConfigurationDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_DistributionChannelCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_DistributionChannelCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtDistributionChannel_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_DistributionChannelCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdConfigurationDetail_DistributionChannelCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdConfigurationDetail.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox).TextChanged += new EventHandler(txtCompany_TextChanged);
                    //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New(((e.Item as GridEditableItem)[grdConfigurationDetail.Columns[pconst_grdConfigurationDetail_ColIndex_Company].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Finance, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdConfigurationDetail_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdConfigurationDetail.ID);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany, ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdConfigurationDetail_CompanyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdConfigurationDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_CustomerBranch].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_CustomerBranch].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomerBranchCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info, ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_CustomerBranch].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdConfigurationDetail_CustomerBranch.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdConfigurationDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganization].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganization].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesOrganization_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganization].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdConfigurationDetail_SalesOrganization.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdConfigurationDetail.ID);

                    ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_DistributionChannel].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_DistributionChannel].Controls[0] as TextBox).TextChanged += new EventHandler(txtDistributionChannel_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, ((e.Item as GridEditableItem)[pconst_grdConfigurationDetail_DistributionChannel].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdConfigurationDetail_DistributionChannel.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdConfigurationDetail.ID);

                }
            }
        }

        protected void grdConfigurationDetail_ItemCommand(object source, GridCommandEventArgs e)
        {

            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                // as to store data in grid Customer type Is mandatory as on text change of it grid is again set....

                if (hdfCustomerID.Value == "")
                {
                    ajxmngr.Alert((ViewState["SD_MCustomer_CreditConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    e.Canceled = true;
                }
            }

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
                Session["SD_MCustomer_CreditConfiguration_Detail_DataSet"] = null;
                Session["SD_MCustomer_CreditConfiguration_Detail_DataSet"] = (Session["SD_MCustomer_CreditConfiguration_Detail_DataSet_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdConfigurationDetail, true) == false)
                    {
                        e.Canceled = true;
                    }
                }
            }

        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_MCustomer_CreditConfiguration_Detail_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_MCustomer_IdentificationDetail].NewRow();
                    }

                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_MCustomer_IdentificationDetail].Rows[e.Item.ItemIndex];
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
                                DataSet_Row[pconst_grdConfigurationDetail_Delete] = false;
                                DataSet_Row[pconst_grdConfigurationDetail_CustomerCreditConfigurationID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_MCustomer_IdentificationDetail].Rows.Add(DataSet_Row);
                                Session["SD_MCustomer_CreditConfiguration_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdConfigurationDetail_Edit] = true;
                                Session["SD_MCustomer_CreditConfiguration_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }

                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdConfigurationDetail.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_MCustomer_CreditConfiguration_Detail_DataSet"];
                    if (e.Item.OwnerGridID == grdConfigurationDetail.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_MCustomer_IdentificationDetail].Rows[e.Item.ItemIndex][pconst_grdConfigurationDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_MCustomer_IdentificationDetail].Rows[e.Item.ItemIndex][pconst_grdConfigurationDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_SD_MCustomer_IdentificationDetail].Rows[e.Item.ItemIndex][pconst_grdConfigurationDetail_Delete].ToString()));
                    }
                    Session["SD_MCustomer_CreditConfiguration_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdConfigurationDetail_CompanyID)
                {
                    ajxmngr.Alert((ViewState["SD_MCustomer_CreditConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdConfigurationDetail, varItemIndex, pconst_grdConfigurationDetail_CompanyCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdConfigurationDetail, varItemIndex, pconst_grdConfigurationDetail_Company, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdConfigurationDetail_CreditLimit)
                {
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdConfigurationDetail, varItemIndex, pconst_grdConfigurationDetail_CreditLimit, false);
                    ajxmngr.Alert((ViewState["SD_MCustomer_CreditConfiguration_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
            }
        }
        #endregion

        #region btnrdwinclose // btnSearchComponent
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_CreditConfiguration);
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
                                
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomer);
                                            //varControlArrayList.Add(hdfCustomerCreditLimit);

                                            //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
                                            ViewState["CustomerCreditLimit"] = Convert.ToDecimal(hdfCustomerCreditLimit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerCreditLimit.Value);
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdConfigurationDetail.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdConfigurationDetail_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdConfigurationDetail_CompanyCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CompanyID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CompanyCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox);
                                                     varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CurrencyID].Controls[0] as RadComboBox);
                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CompanyID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganizationCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganization].Controls[0] as TextBox));
                                                        }

                                                        BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdConfigurationDetail,((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CompanyCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox).Text);
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CompanyCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdConfigurationDetail_Row"] = null;
                                            }

                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Branch_Info:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdConfigurationDetail.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdConfigurationDetail_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdConfigurationDetail_CustomerBranchCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CustomerBranchID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CustomerBranchCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CustomerBranch].Controls[0] as TextBox);

                                                    //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    Session["grdConfigurationDetail_Row"] = null;
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CustomerBranchID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CompanyCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CustomerBranchCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CustomerBranch].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdConfigurationDetail_Row"] = null;
                                            }

                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdConfigurationDetail.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdConfigurationDetail_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdConfigurationDetail_SalesOrganizationCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganizationCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganization].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    Session["grdConfigurationDetail_Row"] = null;
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_DistributionChannelCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_DistributionChannel].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganizationCode].Controls[0] as TextBox).Text = "";
                                                        ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganization].Controls[0] as TextBox).Text = "";

                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganizationCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganization].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdConfigurationDetail_Row"] = null;
                                            }

                                        }

                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel:
                                    {
                                        if (hdfSearchComponent.Value != "")
                                        {
                                            if (varSearchComponent_Grid[2] == grdConfigurationDetail.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdConfigurationDetail_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdConfigurationDetail_DistributionChannelCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_DistributionChannelID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_DistributionChannelCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_DistributionChannel].Controls[0] as TextBox);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    Session["grdConfigurationDetail_Row"] = null;
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_DistributionChannelID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CreditLimit].Controls[0] as RadNumericTextBox));
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_DistributionChannelCode].Controls[0] as TextBox));
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_DistributionChannel].Controls[0] as TextBox));
                                                        }
                                                    }
                                                }
                                                Session["grdConfigurationDetail_Row"] = null;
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
            }
        }
        
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                ViewState["SearchComponentButtonClicked"] = true;
                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdConfigurationDetail_Row"];

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MCompany))
                {
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                    {
                        txtCompany_TextChanged(((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CompanyCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCompany_TextChanged(((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_Company].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer_Branch_Info))
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCustomerBranchCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CustomerBranchCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCustomerBranchCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_CustomerBranch].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization))
                {
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                    {
                        txtSalesOrganization_TextChanged(((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganizationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtSalesOrganization_TextChanged(((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_SalesOrganization].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel))
                {
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                    {
                        txtDistributionChannel_TextChanged(((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_DistributionChannelCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtDistributionChannel_TextChanged(((e1.Item as GridEditableItem)[pconst_grdConfigurationDetail_DistributionChannel].Controls[0] as TextBox), e);
                    }
                }
            }
        }
        #endregion
    }
}

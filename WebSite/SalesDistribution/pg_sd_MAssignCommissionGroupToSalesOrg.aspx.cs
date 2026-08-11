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
using AjaxControlToolkit;

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_MAssignCommissionGroupToSalesOrg : System.Web.UI.Page
    {   //*** Replace SD_MAssignCommissionGroupToSalesOrg With the your table name
        //*** Replace WS_SalesDistribution With Your Module Name 
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_SD_MAssignCommissionGroupToSalesOrg = 0;

        //*** Changes required if module is different
        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdAssignCommissionGroupToSO_Edit = "Edit";
        const string pconst_grdAssignCommissionGroupToSO_Delete = "Delete";
        const string pconst_grdAssignCommissionGroupToSO_SDConfigID = "AssignCommissionGroupToSalesOrganizationID";
        const string pconst_grdAssignCommissionGroupToSO_CompanyID = "CompanyID";
        const string pconst_grdAssignCommissionGroupToSO_SalesOrganizationID = "SalesOrganizationID#";
        const string pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode = "SalesOrganizationCode@";
        const string pconst_grdAssignCommissionGroupToSO_SalesOrganization = "SalesOrganization$";
        const string pconst_grdAssignCommissionGroupToSO_DistributionChannelID = "DistributionChannelID#";
        const string pconst_grdAssignCommissionGroupToSO_DistributionChannelCode = "DistributionChannelCode@";
        const string pconst_grdAssignCommissionGroupToSO_DistributionChannel = "DistributionChannel$";
        const string pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupID = "ParentCommissionGroupID#";
        const string pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode = "CommissionGroupCode@";
        const string pconst_grdAssignCommissionGroupToSO_ParentCommissionGroup = "CommissionGroup$";
        const string pconst_grdAssignCommissionGroupToSO_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdAssignCommissionGroupToSO_EffectiveTo = "EffectiveTo";
        const string pconst_grdAssignCommissionGroupToSO_Remark = "Remark";
        const string pconst_grdAssignCommissionGroupToSO_Remark1 = "Remark1";
        const string pconst_grdAssignCommissionGroupToSO_Createdby = "Createdby";
        const string pconst_grdAssignCommissionGroupToSO_CreationDate = "CreationDate";
        const string pconst_grdAssignCommissionGroupToSO_ModifyBy = "ModifyBy";
        const string pconst_grdAssignCommissionGroupToSO_ModificationDate = "ModificationDate";

        const string pconst_grdAssignCommissionGroupToSO_EffectiveFrom_TextBoxID = "txtEffectiveFrom";
        const string pconst_grdAssignCommissionGroupToSO_EffectiveFrom_CalenderID = "calEffectiveFrom";

        const string pconst_grdAssignCommissionGroupToSO_EffectiveTo_TextBoxID = "txtEffectiveTo";
        const string pconst_grdAssignCommissionGroupToSO_EffectiveTo_CalenderID = "calEffectiveTo";

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_Edit = 0;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_Delete = 1;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_SDConfigID = 2;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_CompanyID = 3;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_SalesOrganizationID = 4;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_SalesOrganizationCode = 5;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_SalesOrganization = 6;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_DistributionChannelID = 7;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_DistributionChannelCode = 8;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_DistributionChannel = 9;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_ParentCommissionGroupID = 10;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_ParentCommissionGroupCode = 11;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_ParentCommissionGroup = 12;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_EffectiveFrom = 13;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_EffectiveTo = 14;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_Remark = 15;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_Remark1 = 16;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_Createdby = 17;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_CreationDate = 18;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_ModifyBy = 19;
        const int pconst_grdAssignCommissionGroupToSO_ColIndex_ModificationDate = 20;

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

            int varReturnValue = 0;
            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdAssignCommissionGroupToSO, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                DataSet Sql_MYDatatable = new DataSet();
                Sql_MYDatatable = (ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet);

                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();


                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0], pconst_grdAssignCommissionGroupToSO_SalesOrganizationID, pconst_grdAssignCommissionGroupToSO_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssignCommissionGroupToSO);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(grdItemInformation, (ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdAssignCommissionGroupToSO_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAssignCommissionGroupToSO_ColIndex_CompanyID, pconst_grdAssignCommissionGroupToSO_ColIndex_SalesOrganizationID, pconst_grdAssignCommissionGroupToSO_ColIndex_DistributionChannelID, pconst_grdAssignCommissionGroupToSO_ColIndex_DistributionChannelID) == false)
                //{
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssignCommissionGroupToSO);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}


                if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdAssignCommissionGroupToSO, (ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[pconstDataSet_Table_SD_MAssignCommissionGroupToSalesOrg], pconst_grdAssignCommissionGroupToSO_ColIndex_EffectiveFrom, pconst_grdAssignCommissionGroupToSO_EffectiveFrom, pconst_grdAssignCommissionGroupToSO_ColIndex_EffectiveTo, pconst_grdAssignCommissionGroupToSO_EffectiveTo, pconst_grdAssignCommissionGroupToSO_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAssignCommissionGroupToSO_ColIndex_CompanyID, pconst_grdAssignCommissionGroupToSO_ColIndex_SalesOrganizationID, pconst_grdAssignCommissionGroupToSO_ColIndex_DistributionChannelID) == false)
                {
                    ViewState["Set_Edit_Delete_Column"] = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssignCommissionGroupToSO);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //Convert.ToInt32((ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows[i]["AssignCommissionGroupToSalesOrganizationID"]),
                //Convert.ToDateTime((ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows[i]["EffectiveTo"].ToString() == "" ? objLogin_Information.NullDate : (ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows[i]["EffectiveTo"]),
                //Convert.ToByte(BL_Common.Common.Enum_SituationID.Two))
                for (int i = 0; i < Sql_MYDatatable.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdAssignCommissionGroupToSO_Delete]) == false)
                    {
                        varReturnValue = (objWS_SalesDistribution.SD_MAssignCommissionGroupToSalesOrg_SavingValidations_Detail(
                                                    Convert.ToInt32(ViewState["CompanyID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CompanyID"]),
                                                    Convert.ToInt32((ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows[i]["SalesOrganizationID"]),
                                                    Convert.ToInt32((ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows[i]["DistributionChannelID"]),
                                                    Convert.ToInt32((ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows[i]["ParentCommissionGroupID"])));
                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven:
                                {
                                    ajxmngr.Alert((ViewState["SD_MAssignCommissionGroupToSalesOrg_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssignCommissionGroupToSO, i, pconst_grdAssignCommissionGroupToSO_EffectiveTo, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Company:
                                {
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssignCommissionGroupToSO, i, pconst_grdAssignCommissionGroupToSO_CompanyID, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Sales_Organization]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssignCommissionGroupToSO, i, pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssignCommissionGroupToSO, i, pconst_grdAssignCommissionGroupToSO_SalesOrganization, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }

                            case (byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Commission_Group:
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Deactivated_Commission_Group]["Description"].ToString());
                                    if (objLogin_Information.MultiLanguageSupported == true)
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssignCommissionGroupToSO, i, pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode, true);
                                    }
                                    else
                                    {
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssignCommissionGroupToSO, i, pconst_grdAssignCommissionGroupToSO_ParentCommissionGroup, true);
                                    }
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }
                        byte varSituationID = 0;
                        if (Convert.ToInt32((ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows[i]["AssignCommissionGroupToSalesOrganizationID"]) != 0)
                        {
                            if (Convert.ToBoolean(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdAssignCommissionGroupToSO_Edit]) == true)
                            {
                                varSituationID = Convert.ToByte(BL_Common.Common.Enum_SituationID.Two);
                            }
                        }
                        else if (Convert.ToBoolean(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdAssignCommissionGroupToSO_Delete]) == true && Convert.ToInt32((ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows[i]["AssignCommissionGroupToSalesOrganizationID"]) != 0)
                        {
                            varSituationID = Convert.ToByte(BL_Common.Common.Enum_SituationID.One);
                        }

                        varReturnValue = (objWS_SalesDistribution.Check_SD_MAssignCommissionGroupToSalesOrg
                           (
                                Convert.ToInt32((ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows[i]["AssignCommissionGroupToSalesOrganizationID"]),
                                Convert.ToDateTime((ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows[i]["EffectiveTo"].ToString() == "" ? objLogin_Information.NullDate : (ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows[i]["EffectiveTo"]),
                                varSituationID)
                            );
                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven:
                                {
                                    ajxmngr.Alert((ViewState["SD_MAssignCommissionGroupToSalesOrg_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssignCommissionGroupToSO, i, pconst_grdAssignCommissionGroupToSO_EffectiveTo, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                        }

                        //}
                        //if ((Convert.ToDateTime((ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows[i]["EffectiveTo"]).Date != null || (ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows[i]["EffectiveTo"] != DBNull.Value)
                        //    && Convert.ToDateTime((ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows[i]["EffectiveFrom"]).Date > Convert.ToDateTime((ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows[i]["EffectiveTo"]).Date)
                        //{
                        //    ajxmngr.Alert((ViewState["SD_MAssignCommissionGroupToSalesOrg_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        //    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAssignCommissionGroupToSO, i, pconst_grdAssignCommissionGroupToSO_EffectiveFrom, true);
                        //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //}

                        //if (Convert.ToString(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdAssignCommissionGroupToSO_CreationDate]) != "")
                        //{
                        //    if (Convert.ToBoolean(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdAssignCommissionGroupToSO_Delete]) == true)
                        //    {
                        //        ajxmngr.Alert((ViewState["SD_MAssignCommissionGroupToSalesOrg_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                        //        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        //    }
                        //}
                    }
                    if (Convert.ToBoolean(Sql_MYDatatable.Tables[0].Rows[i][pconst_grdAssignCommissionGroupToSO_Delete]) == true)
                    {
                        varReturnValue = 0;
                        switch (varReturnValue)
                        {
                            case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven:
                                {
                                    ajxmngr.Alert((ViewState["SD_MAssignCommissionGroupToSalesOrg_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssignCommissionGroupToSO, i, pconst_grdAssignCommissionGroupToSO_EffectiveTo, true);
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
                objWS_SalesDistribution = null;
                objLogin_Information = null;
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet()
        {
            if (Search_Detail_Information() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                grdAssignCommissionGroupToSO.DataSource = (DataSet)ViewState["SD_MAssignCommissionGroupToSalesOrg"];
                grdAssignCommissionGroupToSO.VirtualItemCount = (ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows.Count;
                grdAssignCommissionGroupToSO.DataBind();
            }

        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_SalesDistribution.SD_MAssignCommissionGroupToSalesOrg_Search_Detail_Information(0, Convert.ToInt32(ViewState["CompanyID"]));
                ViewState["SD_MAssignCommissionGroupToSalesOrg"] = SQL_MyDataSet_Detail_Information;
                ViewState["SD_MAssignCommissionGroupToSalesOrg_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                ViewState["Set_Edit_Delete_Column"] = true;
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

        #region Update_Single_Row_In_Dataset

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SD_MAssignCommissionGroupToSalesOrg"];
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
                                DataSet_Row[pconst_grdAssignCommissionGroupToSO_Delete] = false;
                                DataSet_Row[pconst_grdAssignCommissionGroupToSO_SDConfigID] = 0;
                                //DataSet_Row[pconst_grdAssignCommissionGroupToSO_ActualRate] = grdAssignCommissionGroupToSO.Items[e.Item.ItemIndex][pconst_grdAssignCommissionGroupToSO_ActualRate].ToString();

                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                ViewState["SD_MAssignCommissionGroupToSalesOrg"] = SQL_MyDataSet_Detail_Information;
                                grdAssignCommissionGroupToSO.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAssignCommissionGroupToSO_Edit] = true;
                                ViewState["SD_MAssignCommissionGroupToSalesOrg"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdAssignCommissionGroupToSO.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SD_MAssignCommissionGroupToSalesOrg"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAssignCommissionGroupToSO_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAssignCommissionGroupToSO_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdAssignCommissionGroupToSO_Delete].ToString()));
                    ViewState["SD_MAssignCommissionGroupToSalesOrg"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssignCommissionGroupToSO);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssignCommissionGroupToSO);
            }
        }
        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            BL_Common.Form_Common_Method.Set_Date_In_Other_Language(Session, this);
            if (!Page.IsPostBack)
            {
                objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_MAssignCommissionGroupToSalesOrg, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SD_MAssignCommissionGroupToSalesOrg_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    //Grid New Code
                    
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["CompanyID"] = Request.QueryString["CompanyID"];
                    ViewState["Set_Edit_Delete_Column"] = true;
                    Set_Grid_Value_From_DataSet();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAssignCommissionGroupToSO, null);

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID))
                    {
                        grdAssignCommissionGroupToSO.Columns[pconst_grdAssignCommissionGroupToSO_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdAssignCommissionGroupToSO.Columns[pconst_grdAssignCommissionGroupToSO_ColIndex_Remark1].Visible = false;
                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
                finally
                {
                    objWS_SalesDistribution = null;
                    objLogin_Information = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                    int varError_Number = 0;

                    try
                    {
                        //*** Screen wise changes for parameters
                        varError_Number = objWS_SalesDistribution.Save_Detail_Information(Convert.ToInt32(ViewState["CompanyID"]), (DataSet)ViewState["SD_MAssignCommissionGroupToSalesOrg"]);

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            //Grid New Code
                            Set_Grid_Value_From_DataSet();
                            //Grid New Code
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAssignCommissionGroupToSO);
                        }
                        //$$$ If insert into database is not sucessful
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }

                    }
                    catch
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                    finally
                    {
                        objWS_SalesDistribution = null;
                    }
                }
            }
        }

        #region grdAssignCommissionGroupToSO

        protected void grdAssignCommissionGroupToSO_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdAssignCommissionGroupToSO.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column( grdAssignCommissionGroupToSO, (ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[pconstDataSet_Table_SD_MAssignCommissionGroupToSalesOrg], pconst_grdAssignCommissionGroupToSO_Edit, pconst_grdAssignCommissionGroupToSO_Delete, i);
                    for (int j = 0; j < (grdAssignCommissionGroupToSO.Items[i][pconst_grdAssignCommissionGroupToSO_EffectiveFrom].Controls.Count); j++)
                    {
                        if ((grdAssignCommissionGroupToSO.Items[i][pconst_grdAssignCommissionGroupToSO_EffectiveFrom].Controls[j] is TextBox))
                        {
                            if ((grdAssignCommissionGroupToSO.Items[i][pconst_grdAssignCommissionGroupToSO_EffectiveFrom].Controls[j] as TextBox).Text != "")
                            {
                                (grdAssignCommissionGroupToSO.Items[i][pconst_grdAssignCommissionGroupToSO_EffectiveFrom].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, (grdAssignCommissionGroupToSO.Items[i][pconst_grdAssignCommissionGroupToSO_EffectiveFrom].Controls[j] as TextBox).Text)).ToShortDateString());
                            }
                        }
                    }
                    for (int j = 0; j < (grdAssignCommissionGroupToSO.Items[i][pconst_grdAssignCommissionGroupToSO_EffectiveTo].Controls.Count); j++)
                    {
                        if ((grdAssignCommissionGroupToSO.Items[i][pconst_grdAssignCommissionGroupToSO_EffectiveTo].Controls[j] is TextBox))
                        {
                            if ((grdAssignCommissionGroupToSO.Items[i][pconst_grdAssignCommissionGroupToSO_EffectiveTo].Controls[j] as TextBox).Text != "")
                            {
                                (grdAssignCommissionGroupToSO.Items[i][pconst_grdAssignCommissionGroupToSO_EffectiveTo].Controls[j] as TextBox).Text = BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   true, Convert.ToDateTime(BL_Common.Form_Common_Method.TranslateNumerals(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces, Session,   false, (grdAssignCommissionGroupToSO.Items[i][pconst_grdAssignCommissionGroupToSO_EffectiveTo].Controls[j] as TextBox).Text)).ToShortDateString());
                            }
                        }
                    }
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }

            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdAssignCommissionGroupToSO,
                    pconst_grdAssignCommissionGroupToSO_CreationDate,
                    pconst_grdAssignCommissionGroupToSO_ModificationDate);

            //for (int i = 0; i < grdAssignCommissionGroupToSO.Items.Count; i++)
            //{
            //    if (ViewState["SD_MAssignCommissionGroupToSalesOrg"] != null)
            //    {
            //        if ((ViewState["SD_MAssignCommissionGroupToSalesOrg"] as DataSet).Tables[0].Rows[i][pconst_grdAssignCommissionGroupToSO_CreatedDate].ToString() != "")
            //        {
            //            grdAssignCommissionGroupToSO.Items[i].BackColor = System.Drawing.ColorTranslator.FromHtml(BL_Common.Common.Const_BackColor_Of_MappedRow);
            //        }
            //    }
            //}
        }

        protected void grdAssignCommissionGroupToSO_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAssignCommissionGroupToSO.DataSource = (DataSet)ViewState["SD_MAssignCommissionGroupToSalesOrg"];
            }
        }

        protected void grdAssignCommissionGroupToSO_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["SD_MAssignCommissionGroupToSalesOrg_Row"] = e;
                //Multilanguage
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesOrganizationCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssignCommissionGroupToSO.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannelCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannelCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtDistributionChannelCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannelCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssignCommissionGroupToSO_DistributionChannelCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssignCommissionGroupToSO.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCommissionGroupCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup, ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssignCommissionGroupToSO.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_SalesOrganization].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_SalesOrganization].Controls[0] as TextBox).TextChanged += new EventHandler(txtSalesOrganizationCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_SalesOrganization].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssignCommissionGroupToSO_SalesOrganization.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssignCommissionGroupToSO.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannel].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannel].Controls[0] as TextBox).TextChanged += new EventHandler(txtDistributionChannelCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannel].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssignCommissionGroupToSO_DistributionChannel.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssignCommissionGroupToSO.ID);

                    ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroup].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroup].Controls[0] as TextBox).TextChanged += new EventHandler(txtCommissionGroupCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup, ((e.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroup].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAssignCommissionGroupToSO_ParentCommissionGroup.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAssignCommissionGroupToSO.ID);
                }

            }
        }

        protected void grdAssignCommissionGroupToSO_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAssignCommissionGroupToSO, e, BL_Common.Common.Enum_SoftwareComponent.Material_Management);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAssignCommissionGroupToSO, e);
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (((item[pconst_grdAssignCommissionGroupToSO_SDConfigID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAssignCommissionGroupToSO_SDConfigID].Controls[0] as RadNumericTextBox).Text) != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {

                        (item[pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdAssignCommissionGroupToSO_DistributionChannelCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdAssignCommissionGroupToSO_DistributionChannelCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    }
                    else
                    {
                        (item[pconst_grdAssignCommissionGroupToSO_SalesOrganization].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdAssignCommissionGroupToSO_SalesOrganization].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdAssignCommissionGroupToSO_DistributionChannel].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdAssignCommissionGroupToSO_DistributionChannel].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                        (item[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroup].Controls[0] as TextBox).ReadOnly = true;
                        (item[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroup].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    }

                }

                //(item[pconst_grdAssignCommissionGroupToSO_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAssignCommissionGroupToSO_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //(item[pconst_grdAssignCommissionGroupToSO_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                //(item[pconst_grdAssignCommissionGroupToSO_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdAssignCommissionGroupToSO, pconst_grdAssignCommissionGroupToSO_EffectiveFrom, pconst_grdAssignCommissionGroupToSO_EffectiveFrom_TextBoxID, pconst_grdAssignCommissionGroupToSO_EffectiveFrom_CalenderID);
                //BL_Common.Grid_Common_Function.Set_Grid_Calender_Property(Session, item, grdAssignCommissionGroupToSO, pconst_grdAssignCommissionGroupToSO_EffectiveTo, pconst_grdAssignCommissionGroupToSO_EffectiveTo_TextBoxID, pconst_grdAssignCommissionGroupToSO_EffectiveTo_CalenderID);

                BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdAssignCommissionGroupToSO,
                                    pconst_grdAssignCommissionGroupToSO_EffectiveFrom,
                                    pconst_grdAssignCommissionGroupToSO_EffectiveTo,
                                    pconst_grdAssignCommissionGroupToSO_CreationDate,
                                    pconst_grdAssignCommissionGroupToSO_ModificationDate);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAssignCommissionGroupToSO, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode].Controls[0] as TextBox), (item[pconst_grdAssignCommissionGroupToSO_Remark].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAssignCommissionGroupToSO, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode].Controls[0] as TextBox), (item[pconst_grdAssignCommissionGroupToSO_Remark1].Controls[0] as TextBox));
                    }
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAssignCommissionGroupToSO, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdAssignCommissionGroupToSO_SalesOrganization].Controls[0] as TextBox), (item[pconst_grdAssignCommissionGroupToSO_Remark].Controls[0] as TextBox));
                }
            }

            if (e.Item is GridCommandItem)
            {
                hdfFixedColumnText1.Value = pconst_grdAssignCommissionGroupToSO_SalesOrganization + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdAssignCommissionGroupToSO_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            //$$$ If New row or exiting row information confirmed by user

            if ((e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName))
            {
                Update_Single_Row_In_Dataset(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["SD_MAssignCommissionGroupToSalesOrg"] = null;
                ViewState["SD_MAssignCommissionGroupToSalesOrg"] = (ViewState["SD_MAssignCommissionGroupToSalesOrg_Original"] as DataSet).Copy();
            }
            if (
                    (e.CommandName == RadGrid.EditCommandName)
                    || (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                    || (e.CommandName == RadGrid.InitInsertCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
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
                    if (grdAssignCommissionGroupToSO.EditItems.Count != 0 || grdAssignCommissionGroupToSO.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }

                }

                if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
                {
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["SD_MAssignCommissionGroupToSalesOrg"];
                    ViewState["SD_MAssignCommissionGroupToSalesOrg"] = SQL_MyDataSet_Detail_Information;
                }
            }
        }

        #endregion

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["SD_MAssignCommissionGroupToSalesOrg_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtSalesOrganizationCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtSalesOrganizationCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_SalesOrganization].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["SD_MAssignCommissionGroupToSalesOrg_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtDistributionChannelCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannelCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtDistributionChannelCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannel].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["SD_MAssignCommissionGroupToSalesOrg_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtCommissionGroupCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtCommissionGroupCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroup].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdAssignCommissionGroupToSO_SalesOrganizationID)
                {
                    ajxmngr.Alert((ViewState["SD_MAssignCommissionGroupToSalesOrg_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssignCommissionGroupToSO, varItemIndex, pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssignCommissionGroupToSO, varItemIndex, pconst_grdAssignCommissionGroupToSO_SalesOrganization, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdAssignCommissionGroupToSO_DistributionChannelID)
                {
                    ajxmngr.Alert((ViewState["SD_MAssignCommissionGroupToSalesOrg_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssignCommissionGroupToSO, varItemIndex, pconst_grdAssignCommissionGroupToSO_DistributionChannelCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssignCommissionGroupToSO, varItemIndex, pconst_grdAssignCommissionGroupToSO_DistributionChannel, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupID)
                {
                    ajxmngr.Alert((ViewState["SD_MAssignCommissionGroupToSalesOrg_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssignCommissionGroupToSO, varItemIndex, pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode, false);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdAssignCommissionGroupToSO, varItemIndex, pconst_grdAssignCommissionGroupToSO_ParentCommissionGroup, false);
                    }
                }

                if (varColumnUniqueName == pconst_grdAssignCommissionGroupToSO_EffectiveFrom)
                {
                    ajxmngr.Alert((ViewState["SD_MAssignCommissionGroupToSalesOrg_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    //BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAssignCommissionGroupToSO, varItemIndex, pconst_grdAssignCommissionGroupToSO_EffectiveFrom, false);
                    BL_Common.Grid_Common_Function.Set_Focus_GridDateColumn(false, ajxmngr, grdAssignCommissionGroupToSO, varItemIndex, pconst_grdAssignCommissionGroupToSO_EffectiveFrom, "txtEffectiveFrom", false);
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

        protected void txtSalesOrganizationCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode.ToString()), out My_DataRow, objLogin_Information.LoginCompanyID, 0, 0, (sender as TextBox).Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_SalesOrganization].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_DistributionChannelID].Controls[0] as RadNumericTextBox).Text = My_DataRow["DistributionChannelID"].ToString();
            (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_DistributionChannelCode].Controls[0] as TextBox).Text = My_DataRow["DistributionChannelCode"].ToString();
            (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_DistributionChannel].Controls[0] as TextBox).Text = My_DataRow["DistributionChannel"].ToString();

            hdfSearchComponent.Value = "";

            if ((varGridEditableItem[pconst_grdAssignCommissionGroupToSO_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text != "")
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_DistributionChannelCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_DistributionChannel].Controls[0] as TextBox));
                }
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_SalesOrganization].Controls[0] as TextBox));
                }
            }

            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtDistributionChannelCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            if ((varGridEditableItem[pconst_grdAssignCommissionGroupToSO_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text != "" && (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAssignCommissionGroupToSO_DistributionChannelCode.ToString()), out My_DataRow, (sender as TextBox).Text.Trim(), 0, Convert.ToInt32((varGridEditableItem[pconst_grdAssignCommissionGroupToSO_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text), BL_Common.Common.Enum_SituationID.None);

                (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_DistributionChannelID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
                (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_DistributionChannelCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
                (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_DistributionChannel].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

                hdfSearchComponent.Value = "";

                if ((varGridEditableItem[pconst_grdAssignCommissionGroupToSO_DistributionChannelID].Controls[0] as RadNumericTextBox).Text != "")
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroup].Controls[0] as TextBox));
                    }
                }
                else
                {
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_DistributionChannelCode].Controls[0] as TextBox));
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_DistributionChannel].Controls[0] as TextBox));
                    }
                }
            }
            else
            {
                ajxmngr.Alert((ViewState["SD_MAssignCommissionGroupToSalesOrg_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_SalesOrganization].Controls[0] as TextBox));
                }
            }

            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtCommissionGroupCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode.ToString()), out My_DataRow, 0, 0, (sender as TextBox).Text.Trim(), objLogin_Information.NullDate, 0, false, false, BL_Common.Common.Enum_SituationID.Two);

            (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroup].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            hdfSearchComponent.Value = "";

            if ((varGridEditableItem[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_EffectiveFrom].FindControl("txtEffectiveFrom") as TextBox));
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroup].Controls[0] as TextBox));
                }
            }

            ViewState["SearchComponentButtonClicked"] = false;
        }

        //protected bool Check_For_Grid_Company_Mapping(DataTable Grid_DataTable, int varPurchasing_Org_Index, int varDelete_Column_ColumnIndex, int varPurchasingOrgType)
        //{
        //    DataTable Grid_DataTable_Copy = new DataTable();
        //    Grid_DataTable_Copy = Grid_DataTable.Copy();
        //    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
        //    objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

        //    int varTotalColumnCount = Grid_DataTable.Columns.Count;
        //    for (int varLoop1 = 0; varLoop1 < Grid_DataTable.Rows.Count; varLoop1++)
        //    {
        //        for (int varLoop2 = varLoop1 + 1; varLoop2 < Grid_DataTable.Rows.Count; varLoop2++)
        //        {
        //            if (Convert.ToInt32(Grid_DataTable_Copy.Rows[varLoop2][varPurchasing_Org_Index].ToString()) == Convert.ToInt32(Grid_DataTable_Copy.Rows[varLoop1][varPurchasing_Org_Index].ToString()) && Convert.ToInt32(Grid_DataTable_Copy.Rows[varLoop2][varPurchasingOrgType].ToString()) == Convert.ToInt32(BL_Common.Common.Enum_Auto_mm_purchaseorganizationtype.Purchasing_At_Company_Level))
        //            {
        //                if (objLogin_Information.MultiLanguageSupported == true)
        //                {
        //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAssignCommissionGroupToSO, varLoop2, pconst_grdAssignCommissionGroupToSO_PurchasingOrganizationCode, true);
        //                }
        //                else
        //                {
        //                    BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr, grdAssignCommissionGroupToSO, varLoop2, pconst_grdAssignCommissionGroupToSO_PurchasingOrganization, true);
        //                }
        //                ajxmngr.Alert((ViewState["SD_MAssignCommissionGroupToSalesOrg_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
        //                return false;
        //            }
        //        }
        //    }
        //    return true;
        //}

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
                        BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MAssignCommissionGroupToSalesOrg);
                        hdfSearchComponent.Value = "";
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MSalesOrganization:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdAssignCommissionGroupToSO.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["SD_MAssignCommissionGroupToSalesOrg_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_SalesOrganizationID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_SalesOrganization].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannelID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannelCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannel].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);

                                                        if (((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_SalesOrganizationID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannelCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannel].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_SalesOrganizationCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_SalesOrganization].Controls[0] as TextBox));
                                                            }
                                                        }

                                                        Session["SD_MAssignCommissionGroupToSalesOrg_Row"] = null;
                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    Session["SD_MAssignCommissionGroupToSalesOrg_Row"] = null;
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MDistributionChannel:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdAssignCommissionGroupToSO.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["SD_MAssignCommissionGroupToSalesOrg_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAssignCommissionGroupToSO_DistributionChannelCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannelID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannelCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannel].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_6, varSearchComponent.Length);

                                                        if (((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannelID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroup].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannelCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_DistributionChannel].Controls[0] as TextBox));
                                                            }
                                                        }

                                                        Session["SD_MAssignCommissionGroupToSalesOrg_Row"] = null;
                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    Session["SD_MAssignCommissionGroupToSalesOrg_Row"] = null;
                                                }
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCommissionGroup:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdAssignCommissionGroupToSO.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["SD_MAssignCommissionGroupToSalesOrg_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroup].Controls[0] as TextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                        if (((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupID].Controls[0] as RadNumericTextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_EffectiveFrom].FindControl("txtEffectiveFrom") as TextBox));
                                                        }
                                                        else
                                                        {
                                                            if (objLogin_Information.MultiLanguageSupported == true)
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroupCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdAssignCommissionGroupToSO_ParentCommissionGroup].Controls[0] as TextBox));
                                                            }
                                                        }
                                                        Session["SD_MAssignCommissionGroupToSalesOrg_Row"] = null;
                                                        hdfSearchComponent.Value = "";
                                                    }
                                                    Session["SD_MAssignCommissionGroupToSalesOrg_Row"] = null;
                                                }
                                            }
                                        }
                                        break;
                                }
                            }
                        }
                        break;
                    }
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

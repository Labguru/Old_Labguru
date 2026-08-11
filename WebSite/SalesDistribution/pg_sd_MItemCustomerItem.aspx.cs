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
using Telerik.Web.UI.Grid;
using System.Collections;

namespace DentaSoft.SalesDistribution
{
    public partial class pg_sd_MItemCustomerItem : System.Web.UI.Page
    {
        //*** Replace SD_MCustomerItemInformation With the your table name
        //*** Replace WS_MaterialManagement With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_CustomerItemInformation = 0;

        WS_MetaCube.WS_SalesDistribution objWS_SalesDistribution;
        int pvarDataSet_RowCounter;

        #region grdItemInformation
        const string pconst_grdItemInformation_Edit = "Edit";
        const string pconst_grdItemInformation_Delete = "Delete";
        const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_CustomerItemInformationID = "CustomerItemInformationID";
        const string pconst_grdItemInformation_LanguageID = "LanguageID";
        //const string pconst_grdItemInformation_CustomerID = "CustomerID#";
        //const string pconst_grdItemInformation_CustomerCode = "CustomerCode@";
        //const string pconst_grdItemInformation_Customer = "Customer$";
        const string pconst_grdItemInformation_ItemID = "ItemID#";
        const string pconst_grdItemInformation_ItemCode = "ItemCode";
        const string pconst_grdItemInformation_Item = "Item";
        const string pconst_grdItemInformation_CustomerItemNumber = "CustomerItemNumber";
        const string pconst_grdItemInformation_CustomerItemNumber1 = "CustomerItemNumber1";
        const string pconst_grdItemInformation_CustomerItemName = "CustomerItemName#";
        const string pconst_grdItemInformation_CustomerItemName1 = "CustomerItemName1#";
        const string pconst_grdItemInformation_CustomerGroup = "CustomerGroup";
        const string pconst_grdItemInformation_CustomerGroup1 = "CustomerGroup1";
        const string pconst_grdItemInformation_CustomerSubRange = "CustomerSubRange";
        const string pconst_grdItemInformation_CustomerSubRange1 = "CustomerSubRange1";
        const string pconst_grdItemInformation_Language = "Language";
        //const string pconst_grdItemInformation_StrictlyFollowedPermission = "StrictlyFollowedPermission";
        //const string pconst_grdItemInformation_SerialNo = "SerialNo";
        const string pconst_grdItemInformation_Createdby = "Createdby";
        const string pconst_grdItemInformation_CreationDate = "CreationDate";
        const string pconst_grdItemInformation_ModifyBy = "ModifyBy";
        const string pconst_grdItemInformation_ModificationDate = "ModificationDate";
        const string pconst_grdItemInformation_Mapped = "Mapped";

        const int pconst_grdItemInformation_ColIndex_Edit = 0;
        const int pconst_grdItemInformation_ColIndex_Delete = 1;
        const int pconst_grdItemInformation_ColIndex_SerialNo = 2;
        const int pconst_grdItemInformation_ColIndex_CustomerItemInformationID = 3;
        const int pconst_grdItemInformation_ColIndex_LanguageID = 4;
        //const int pconst_grdItemInformation_ColIndex_CustomerID = 4;
        //const int pconst_grdItemInformation_ColIndex_CustomerCode = 4;
        //const int pconst_grdItemInformation_ColIndex_Customer = 5;
        const int pconst_grdItemInformation_ColIndex_ItemID = 5;
        const int pconst_grdItemInformation_ColIndex_ItemCode = 6;
        const int pconst_grdItemInformation_ColIndex_Item = 7;
        const int pconst_grdItemInformation_ColIndex_CustomerItemNumber = 8;
        const int pconst_grdItemInformation_ColIndex_CustomerItemNumber1 = 9;
        const int pconst_grdItemInformation_ColIndex_CustomerItemName = 10;
        const int pconst_grdItemInformation_ColIndex_CustomerItemName1 = 11;
        const int pconst_grdItemInformation_ColIndex_CustomerGroup = 12;
        const int pconst_grdItemInformation_ColIndex_CustomerGroup1 = 13;
        const int pconst_grdItemInformation_ColIndex_CustomerSubRange = 14;
        const int pconst_grdItemInformation_ColIndex_CustomerSubRange1 = 15;
        const int pconst_grdItemInformation_ColIndex_Language = 16;
        //const int pconst_grdItemInformation_ColIndex_StrictlyFollowedPermission = 16;
        //const int pconst_grdItemInformation_ColIndex_SerialNo = 17;
        const int pconst_grdItemInformation_ColIndex_Createdby = 17;
        const int pconst_grdItemInformation_ColIndex_CreationDate = 18;
        const int pconst_grdItemInformation_ColIndex_ModifyBy = 19;
        const int pconst_grdItemInformation_ColIndex_ModificationDate = 20;
        const int pconst_grdItemInformation_ColIndex_Mapped = 21;
        #endregion

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvCustomer.ErrorMessage = (ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvCustomerGetDetail.ErrorMessage = (ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //rqfvItemCategory.ErrorMessage = (ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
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
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdItemInformation, false) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (objWS_SalesDistribution.Check_SD_MCustomer_Deactivate(Convert.ToInt32(hdfCustomerID.Value==""?"0":hdfCustomerID.Value),(objLogin_Information.LoginCompanyID))== true)
                //{
                //    ajxmngr.Alert((ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_ItemCode, pconst_grdItemInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < (Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToBoolean((Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == false) //&& Convert.ToBoolean((Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_GroupItem]) == false)
                    {
                        for (int j = i + 1; j < (Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0].Rows.Count; j++)
                        {
                            if ((Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_ItemID] == (Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0].Rows[j][pconst_grdItemInformation_ColIndex_ItemID])
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, true, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_ItemID) == false)
                {
                    //ajxmngr.Alert((ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(grdItemInformation, (Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, true, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_CustomerItemNumber) == false)
                //{
                //    //ajxmngr.Alert((ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdItemInformation, (Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdItemInformation_ColIndex_Delete, true, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdItemInformation_ColIndex_CustomerItemName) == false)
                {
                    //ajxmngr.Alert((ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdItemInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //byte retVal = objWS_SalesDistribution.SD_MCustomerItemInformation_SavingValidations(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(objLogin_Information.LoginCompanyID));

                //switch (retVal)
                //{
                //    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen:
                //        {
                //            ajxmngr.Alert((ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                //            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                //            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //        }
                //        break;
                //    case (byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One:
                //        {

                //        }
                //        break;
                //}
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch 
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                objLogin_Information = null;
            }
        }

        #endregion

        #region CheckForRepeatedItemsContstituent
        private void CheckForRepeatedItemsContstituent()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session["SD_MCustomerItemInformation_Detail"] as DataSet);
            try
            {

                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                    {
                        for (int j = i + 1; j < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; j++)
                        {
                            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][(pconst_grdItemInformation_ColIndex_ItemID)].ToString() == SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_ItemID].ToString())
                            {
                                //SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_ColIndex_Delete] = true;
                                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_ColIndex_Mapped]) == true)
                                {
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_Delete] = true;
                                }
                                else
                                {
                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[j][pconst_grdItemInformation_ColIndex_Delete] = true;
                                }
                            }
                        }
                    }
                    Session["SD_MCustomerItemInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                    DataSet SQL_MyDataSet_Detail_Information_updated = new DataSet();
                    SQL_MyDataSet_Detail_Information_updated = (Session["SD_MCustomerItemInformation_Detail"] as DataSet).Copy();

                    for (int i = 0; i < SQL_MyDataSet_Detail_Information_updated.Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information_updated.Tables[0].Rows[i][pconst_grdItemInformation_Delete]) == true)
                        {
                            (Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0].Rows[i].Delete();
                        }
                    }                    

                    (Session["SD_MCustomerItemInformation_Detail"] as DataSet).AcceptChanges();
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }

        }
        #endregion

        #region Search_Detail_Information

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varCustomerItemInformationID, bool varFromPageLoad, byte varMapUnmapID)
        {
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;

            try
            {
                if (varCustomerItemInformationID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdItemInformation);
                    Session["SD_MCustomerItemInformation_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["SD_MCustomerItemInformation_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else if (varCustomerItemInformationID == 0 && varFromPageLoad == false)
                {
                    (Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_CustomerItemInformation].Rows.Clear();
                    Session["SD_MCustomerItemInformation_Detail_Original"] = (Session["SD_MCustomerItemInformation_Detail"] as DataSet).Copy();
                    returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                }
                else
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();
                    returnVal = objWS_SalesDistribution.SD_MCustomerItemInformation_Search_Detail_Information(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), "", Convert.ToInt32(hdfItemCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemCategoryID.Value), Convert.ToInt32(hdfItemGroupID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemGroupID.Value), Convert.ToInt32(hdfItemTypeID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfItemTypeID.Value), varMapUnmapID, out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);
                    if (returnVal == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        (Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                        Session["SD_MCustomerItemInformation_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        Session["SD_MCustomerItemInformation_DataAdapter"] = SQL_MyDataAdapter;
                        CheckForRepeatedItemsContstituent();
                        if ((Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0].Rows.Count > 0)
                        {
                            ViewState["ScreenInEditMode"] = true;
                        }
                        else
                        {
                            ViewState["ScreenInEditMode"] = false;
                        }

                        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
                    }
                    else
                    {                        
                        returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }                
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

        private void Set_Grid_Value_From_DataSet(int varCustomerItemInformationID, bool varFromPageLoad, byte varMapUnmapID)
        {
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdItemInformation);
                if (Search_Detail_Information(varCustomerItemInformationID, varFromPageLoad, varMapUnmapID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdItemInformation.DataSource = (DataSet)Session["SD_MCustomerItemInformation_Detail"];
                    grdItemInformation.Rebind();
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
                else
                {
                    (Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0].Rows.Clear();
                    (Session["SD_MCustomerItemInformation_Detail_Original"] as DataSet).Tables[0].Rows.Clear();

                    grdItemInformation.DataSource = (DataSet)Session["SD_MCustomerItemInformation_Detail"];
                    grdItemInformation.Rebind();
                    Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation) + Convert.ToByte(BL_Common.Common.Enum_SituationID.None)] = null;
                    ViewState["Set_Edit_Delete_Column"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Clear Rows of Grid-Session

        private void Clear_Rows_of_Grid_Session()
        {
            (Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0].Rows.Clear();
        }
        #endregion

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_CustomerItemInformation].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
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
                ViewState["CustomerItemInformationID"] = 0;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["Set_Edit_Delete_Column"] = true;
                ViewState["Set_Edit_Delete_Column_Item"] = true;
                ViewState["pconst_grdItemInformation_DetailSerialNo"] = 0;

                txtCustomerCode.Text = "";
                txtCustomer.Text = "";
                hdfCustomerID.Value = "";
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                txtItemCategoryCode.Text = "";
                txtItemCategory.Text = "";
                hdfItemCategoryID.Value = "";

                txtItemTypeCode.Text = "";
                txtItemType.Text = "";
                hdfItemTypeID.Value = "";

                txtItemGroupCode.Text = "";
                txtItemGroup.Text = "";
                hdfItemGroupID.Value = "";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerItemInformationID"]), true, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue));

                ViewState["grdCustomerItemInformation_ItemsCount"] = 0;

                Session["SD_MCustomerItemInformation_DataAdapter"] = null;
                Session["SD_MCustomerItemInformation_DataSet"] = null;
                Session["grdItemInformationDetail_Row"] = null;
                Session["grdItemInformation_Row"] = null;

                Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation) + Convert.ToByte(BL_Common.Common.Enum_SituationID.None)] = null;

                ViewState["ItemID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                //ViewState["CustomerID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo
        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session,  cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_mapunmap, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, false, true);
        }
        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window
        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomer.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New ("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode, txtItemCategoryCode.ID, imgbtnItemCategory.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New ("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode, txtItemGroupCode.ID, imgbtnItemGroup.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New ("", false, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode, txtItemTypeCode.ID, imgbtnItemType.ID, "", 0, "");

        }
        #endregion

        //ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] = null;
        //Session["SD_MCustomerItemInformation_DataAdapter"] = null;
        //Session["SD_MCustomerItemInformation_DataSet"] = null;

        //Session["SD_MCustomerItemInformation_Detail_Original"] = null;
        //Session["SD_MCustomerItemInformation_Detail"] = null;

        //Session["grdItemInformationDetail_Row"] = null;
        //Session["grdItemInformation_Row"] = null;        
        //Session[BL_Common.Common.Const_Search_Component_Result_Session] = null;
        //Session[BL_Common.Common.Const_Search_Component_Session] = null;
        //Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation)] = null;        
        
        #region Page Load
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

                    SQL_MyScreenInitialInformation_DataSet = objWS_SalesDistribution.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    // BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmCustomerItemInformation);
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                   // BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation, HyperLinkScreen_Help);
                    ViewState["ItemID"] = 0;
                    //ViewState["CustomerID"] = 0;
                    ViewState["CustomerItemInformationID"] = 0;
                    ViewState["grdCustomerItemInformation_ItemsCount"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Set_Edit_Delete_Column_Item"] = true;
                    ViewState["pconst_grdItemInformation_DetailSerialNo"] = 0;

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Fill_Combo();
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerItemInformationID"]), true, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue));

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, null);

                    Set_Operation_Button();

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerItemName1].Visible = true;
                        //grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerItemNumber1].Visible = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerSubRange1].Visible = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerGroup1].Visible = true;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Language].Visible = false;
                    }
                    else
                    {
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerItemName1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerItemNumber1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerSubRange1].Visible = false;
                        grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_CustomerGroup1].Visible = false;
                        if (objLogin_Information.MultiLanguageSupported == true)
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Language].Visible = true;
                        }
                        else
                        {
                            grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Language].Visible = false;
                        }
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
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

        #region Operation Button
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_SalesDistribution = new WS_MetaCube.WS_SalesDistribution();

                    int varError_Number = 0;
                    //int varError_Number_Item_Detail = 0;
                    try
                    {
                        varError_Number = objWS_SalesDistribution.SD_MCustomerItemInformation_Save_Detail_Information(Convert.ToInt32(hdfCustomerID.Value.ToString()), (Session["SD_MCustomerItemInformation_Detail"] as DataSet), ((Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation) + Convert.ToByte(BL_Common.Common.Enum_SituationID.None)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation) + Convert.ToByte(BL_Common.Common.Enum_SituationID.None)] as DataSet)));

                        //detail save
                        //if (varError_Number == 0)
                        //{ 
                        //    //varError_Number_Item_Detail = objWS_SalesDistribution.SD_MCustomerItemInformation_Save_Item_Detail_Information(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), Convert.ToInt32(ViewState["ItemID"]), objLogin_Information.LoginUserID, (Session["SD_MCustomerItemInformation_Detail"] as DataSet));
                        //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString());
                        //}

                        if (varError_Number == 0) //&& varError_Number_Item_Detail == 0)
                        {
                            Clear_Rows_of_Grid_Session();
                            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), false, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue));
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        }
                        else
                        {

                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            }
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

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["SD_MCustomerItemInformation_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_CustomerItemInformation].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["SD_MCustomerItemInformation_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_CustomerItemInformation].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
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
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }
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

        #region Get Detail
        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            try
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), false, Convert.ToByte(cmbStatus.SelectedValue == "" ? "" : cmbStatus.SelectedValue));
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
            }
        }
        #endregion

        #region grid ItemInformation

        protected void grdItemInformation_PreRender(object source, EventArgs e)
        {
            for (int i = 0; i < grdItemInformation.Items.Count; i++)
            {
                if (((grdItemInformation.Items[i][pconst_grdItemInformation_Mapped].Controls[0]) as CheckBox).Checked == Convert.ToBoolean(BL_Common.Common.Enum_Auto_common_MappedUnmapped.Mapped))
                {
                    grdItemInformation.Items[i].BackColor = System.Drawing.Color.FromName("#F7F9DF");
                }
                else
                {
                    grdItemInformation.Items[i].BackColor = System.Drawing.Color.White;
                }
            }
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdItemInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdItemInformation, ((Session["SD_MCustomerItemInformation_Detail"] as DataSet)).Tables[pconstDataSet_Table_CustomerItemInformation], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
            BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, null, grdItemInformation,
                    pconst_grdItemInformation_CreationDate,
                    pconst_grdItemInformation_ModificationDate);
        }

        protected void grdItemInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdItemInformation.DataSource = (DataSet)Session["SD_MCustomerItemInformation_Detail"];
            }
        }

        protected void grdItemInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdItemInformation, e);
                BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution);
                //BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdItemInformation);

                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    int varModuleDetailID;
                    GridEditableItem item = (GridEditableItem)e.Item;

                    varModuleDetailID = Convert.ToInt32((item[pconst_grdItemInformation_CustomerItemInformationID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdItemInformation_CustomerItemInformationID].Controls[0] as RadNumericTextBox).Text);
                    ImageButton imgbtnLanguage = (ImageButton)item[pconst_grdItemInformation_Language].FindControl("imgbtnLanguage");
                    if (Convert.ToInt32(varModuleDetailID) != 0)
                    {
                        ViewState["grdItemInformation_ItemsCount"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                    }
                    else
                    {
                        ViewState["grdItemInformation_ItemsCount"] = grdItemInformation.Items.Count;
                    }
                    imgbtnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + (byte)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation) + ",'" + varModuleDetailID + "'," + 0 + ", " + grdItemInformation.Items.Count + ", false, " + Convert.ToInt16(BL_Common.Common.Enum_SituationID.None) + ")");

                    (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdItemInformation_Item].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).ReadOnly = true;
                    //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).ReadOnly = true;
                    //
                    //(item[pconst_grdItemInformation_CreationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    //(item[pconst_grdItemInformation_ModificationDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    BL_Common.Grid_Common_Function.Set_Numeric_Fields_In_Arabic_format(BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_Decimal_Number_Rounding_UpTo.FourPlaces,Session, false, (e.Item as GridEditableItem), grdItemInformation,
                            pconst_grdItemInformation_CreationDate,
                            pconst_grdItemInformation_ModificationDate);

                    ViewState["pconst_grdItemInformation_DetailSerialNo"] = grdItemInformation.Items.Count + 1;
                    
                    
                    if (e.Item is GridCommandItem)
                    {
                        Session["grdItemInformation_CommandItem"] = e;
                        hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                    }

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        if (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID)
                        {
                            BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_CustomerSubRange].Controls[0] as TextBox));
                        }
                        else
                        {
                            BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), (item[pconst_grdItemInformation_CustomerSubRange1].Controls[0] as TextBox));
                        }
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdItemInformation, e, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (item[pconst_grdItemInformation_Item].Controls[0] as TextBox), (item[pconst_grdItemInformation_CustomerSubRange].Controls[0] as TextBox));
                    }
                }
                if (e.Item is GridCommandItem)
                {

                   // BL_Common.MultiLanguage.Get_OtherLanguage_DetailText(Session, (ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], (e.Item as GridCommandItem), (byte)BL_Common.Common.Auto_Commom_ControlState.Zero);

                    Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                    //hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                    hdfFixedColumnText1.Value = pconst_grdItemInformation_ItemCode + "," + pconst_grdItemInformation_Item + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }

        }

        protected void grdItemInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    Session["grdItemInformation_Row"] = e;
                    
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtItem_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New (((e.Item as GridEditableItem)[grdItemInformation.Columns[pconst_grdItemInformation_ColIndex_Item].UniqueName].Controls[0] as TextBox), true, Session, "False", "", BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, ((e.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdItemInformation.ID);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        protected void grdItemInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            try
            {
                //$$$ If New row or exiting row information confirmed by user
                if ((e.CommandName == RadGrid.PerformInsertCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.DeleteCommandName)
                   )
                {
                    ViewState["Set_Edit_Delete_Column_Item"] = true;

                    Update_Single_Row_In_Dataset(e);
                    if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                    {
                        BL_Common.Grid_Common_Function.Set_Serial_Number((Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_CustomerItemInformation], pconst_grdItemInformation_Edit, pconst_grdItemInformation_Delete, pconst_grdItemInformation_SerialNo);
                    }
                    ViewState["Enable_Edit_Delete_Column"] = true;
                    if (e.CommandName != RadGrid.PerformInsertCommandName)
                    {
                        ViewState["pconst_grdItemInformation_DetailSerialNo"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SerialNo].Text;
                    }

                    if (e.CommandName == RadGrid.UpdateCommandName)
                    {
                        ViewState["CustomerItemInformationID"] = (grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_CustomerItemInformationID].Controls[0] as RadNumericTextBox).Text;
                    }

                    if (e.CommandName == RadGrid.DeleteCommandName)
                    {
                        ViewState["CustomerItemInformationID"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_CustomerItemInformationID].Text;
                        if (Convert.ToInt32(ViewState["CustomerItemInformationID"]) != 0)
                        {
                            ViewState["CustomerItemInformationID"] = 0.ToString();
                        }
                        else
                        {
                            //ViewState["CustomerItemInformationID"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SerialNo].Text;
                        }
                    }

                    //
                    if (e.CommandName == RadGrid.InitInsertCommandName)
                    {
                        if (grdItemInformation.EditItems.Count > 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                        {
                            ajxmngr.Alert((ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                            e.Canceled = true;
                            return;
                        }
                    }                    
                }
                else if (e.CommandName == RadGrid.RebindGridCommandName)
                {
                    Session["SD_MCustomerItemInformation_Detail"] = null;
                    Session["SD_MCustomerItemInformation_Detail"] = (Session["SD_MCustomerItemInformation_Detail_Original"] as DataSet).Copy();
                    ViewState["Set_Edit_Delete_Column_Item"] = true;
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
                        else
                        {
                            ViewState["Set_Edit_Delete_Column"] = true;
                            grdItemInformation.Rebind();
                        }

                        ViewState["ItemID"] = (grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_ItemID]).Text;
                    }

                    if (e.CommandName == RadGrid.InitInsertCommandName)
                    {
                        if (grdItemInformation.EditItems.Count != 0 || grdItemInformation.MasterTableView.IsItemInserted == true)
                        {
                            e.Canceled = true;
                        }
                        if (hdfCustomerID.Value == "")
                        {
                            ajxmngr.Alert((ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                            e.Canceled = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                        }

                    }
                    if (
                    (e.CommandName == RadGrid.CancelCommandName)
                   )
                    {
                        DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                        SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_MCustomerItemInformation_Detail"];
                        Session["SD_MCustomerItemInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                    }
                }
                if ((e.CommandName == RadGrid.CancelCommandName) || (e.CommandName == RadGrid.InitInsertCommandName))
                {
                    ViewState["pconst_grdItemInformation_DetailSerialNo"] = 0;
                }
                if ((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == "RowClick"))
                {
                    ViewState["Enable_Edit_Delete_Column"] = true;
                    ViewState["pconst_grdItemInformation_DetailSerialNo"] = grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_SerialNo].Text;
                }

                //if (e.CommandName == "RowClick")
                //{

                //    if (grdItemInformation.Items.Count != 0)
                //    {
                //        ViewState["Set_Edit_Delete_Column"] = true;
                //        ViewState["ItemID"] = (grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_ItemID]).Text;
                //    }
                //    if (e.Item.IsInEditMode == false)
                //    {
                //        ViewState["ItemID"] = (grdItemInformation.Items[e.Item.ItemIndex][pconst_grdItemInformation_ItemID]).Text;
                //    }


                //    if (
                //        (e.CommandName == RadGrid.CancelCommandName)
                //        || (e.CommandName == RadGrid.UpdateCommandName)
                //        || (e.CommandName == RadGrid.PerformInsertCommandName)
                //    )
                //    {
                //        ViewState["Enable_Edit_Delete_Column"] = false;
                //    }
                //}
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, GridCommandEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdItemInformation_ItemID)
                {
                    ajxmngr.Alert((ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_ItemCode, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_CustomerItemName)
                {
                    ajxmngr.Alert((ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_CustomerItemName, false);
                }
                if (varColumnUniqueName == pconst_grdItemInformation_CustomerItemNumber)
                {
                    ajxmngr.Alert((ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_CustomerItemNumber, false);
                }
                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    if (varColumnUniqueName == pconst_grdItemInformation_CustomerItemName1)
                    {
                        ajxmngr.Alert((ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_CustomerItemName1, false);
                    }
                    if (varColumnUniqueName == pconst_grdItemInformation_CustomerItemNumber1)
                    {
                        ajxmngr.Alert((ViewState["SD_MCustomerItemInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdItemInformation, e.Item.ItemIndex, pconst_grdItemInformation_CustomerItemNumber1, false);
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if ((e.Item is GridEditableItem && e.Item.IsInEditMode) || e.CommandName == "RowClick")
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_MCustomerItemInformation_Detail"];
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


                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            ViewState["ItemID"] = Convert.ToInt32(DataSet_Row[pconst_grdItemInformation_ColIndex_ItemID]);

                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdItemInformation_Delete] = false;
                                DataSet_Row[pconst_grdItemInformation_CustomerItemInformationID] = 0;
                                DataSet_Row[pconst_grdItemInformation_SerialNo] = grdItemInformation.Items.Count + 1;
                                ViewState["pconst_grdItemInformation_DetailSerialNo"] = grdItemInformation.Items.Count + 1;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);
                                Session["SD_MCustomerItemInformation_Detail"] = SQL_MyDataSet_Detail_Information;                                
                            }
                            else
                            {
                                DataSet_Row[pconst_grdItemInformation_Edit] = true;
                                Session["SD_MCustomerItemInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdItemInformation.Items.Count + " );", true);
                    }
                }

                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["SD_MCustomerItemInformation_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdItemInformation_Delete].ToString()));
                    Session["SD_MCustomerItemInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                    Check_Group_Row_Delete(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex], (DataTable)SQL_MyDataSet_Detail_Information.Tables[0], pconst_grdItemInformation_ColIndex_ItemID, pconst_grdItemInformation_ColIndex_Delete);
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

        #endregion

        #region grid TextChange
        protected void txtItem_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.Activated, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdItemInformation_ItemCode.ToString()), out My_DataRow);
                //objLogin_Information.LoginCompanyID, objLogin_Information.LoginWarehouseID, objLogin_Information.LoginOrganizationUnitID, 0, 0, 0, (sender as TextBox).Text.ToString(), false, true, BL_Common.Common.Enum_SituationID.None);

            (varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
            if (((varGridEditableItem[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdItemInformation_CustomerItemNumber].Controls[0] as TextBox));
                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, (varGridEditableItem[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text, (varGridEditableItem[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text);
            }
        }
        #endregion

        #region Text Changed

        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
           //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None,  false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);
            //Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Sales_Distribution, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow);
            //objLogin_Information.LoginCompanyID, objLogin_Information.LoginOrganizationUnitID, 0, txtCustomerCode.Text.Trim(), 0, 0, false, true, BL_Common.Common.Enum_SituationID.None);
           Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
            hdfCustomerID.Value = My_DataRow["ID"].ToString();
            txtCustomerCode.Text = My_DataRow["Code"].ToString();
            txtCustomer.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            ViewState["ItemID"] = "";
            if ( hdfCustomerID.Value != "")
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), false, Convert.ToByte(BL_Common.Common.Enum_Auto_common_MappedUnmapped.Mapped));
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
            else
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), true, Convert.ToByte(BL_Common.Common.Enum_Auto_common_MappedUnmapped.Mapped));
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            }
          
            //Clear_Rows_of_Grid_Session();
            //if (My_DataRow["ID"].ToString() == "")
            //{
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            //    Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation)] = null;
            //    Set_Grid_Value_From_DataSet(0, true, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue));


            //}
            //else
            //{                
            //    Session[BL_Common.Common.Const_Languagewise_Data_Session_Detail + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation)] = null;
            //    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), false, Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue));
            //    if ((Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0].Rows.Count > 0)
            //    {
            //        ViewState["ScreenInEditMode"] = true;
            //    }
            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
            //}
        }

        protected void txtItemCategory_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory, txtItemCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemCategoryCode.ID, out My_DataRow);
                //txtItemCategoryCode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);

            hdfItemCategoryID.Value = My_DataRow["ID"].ToString();
            ViewState["ItemID"] = My_DataRow["ID"].ToString();
            txtItemCategoryCode.Text = My_DataRow["Code"].ToString();
            txtItemCategory.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
            }

        }

        protected void txtItemGroupCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.None, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup, txtItemGroupCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemGroupCode.ID, out My_DataRow);                
                //txtItemGroupCode.Text.Trim(), 0, BL_Common.Common.Enum_SituationID.None);
            hdfItemGroupID.Value = My_DataRow["ID"].ToString();
            txtItemGroupCode.Text = My_DataRow["Code"].ToString();
            txtItemGroup.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }

        }

        protected void txtItemTypeCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.Two, false, (short)BL_Common.Common.Enum_SoftwareComponent.Material_Management, (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType, txtItemTypeCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtItemTypeCode.ID, out My_DataRow);
                //0, txtItemTypeCode.Text.Trim(), false, true, BL_Common.Common.Enum_SituationID.Two);
            hdfItemTypeID.Value = My_DataRow["ID"].ToString();
            txtItemTypeCode.Text = My_DataRow["Code"].ToString();
            txtItemType.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
            }

        }

        #endregion

        #region imgbutton_onclick
        protected void imgbtnCustomer_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void imgbtnItemCategory_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemCategory_TextChanged(sender, e);
        }
        protected void imgbtnItemGroup_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemGroupCode_TextChanged(sender, e);
        }
        protected void imgbtnItemType_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtItemTypeCode_TextChanged(sender, e);
        }
        #endregion

        #region btnrdwincolse & SearchComponent
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (varSearchComponent.Length > 1)
                {
                    switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                    {
                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForConfirmationMessage:
                            {

                            }
                            break;

                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                            {
                                BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                                hdfSoftwareSubComponentID.Value = "";
                            }
                            break;
                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                            {
                                BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomerItemInformation);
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
                                        #region cases


                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                            {
                                                varControlArrayList.Add(hdfCustomerID);
                                                varControlArrayList.Add(txtCustomerCode);
                                                varControlArrayList.Add(txtCustomer);
                                              //BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                                Clear_Rows_of_Grid_Session();
                                                if (hdfCustomerID.Value != "")
                                                {
                                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), false, Convert.ToByte(BL_Common.Common.Enum_Auto_common_MappedUnmapped.Mapped));
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                                }
                                                else
                                                {
                                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value), true, Convert.ToByte(BL_Common.Common.Enum_Auto_common_MappedUnmapped.Mapped));
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                                }
                                             
                                            } break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemCategory:
                                            {
                                                varControlArrayList.Add(hdfItemCategoryID);
                                                varControlArrayList.Add(txtItemCategoryCode);
                                                varControlArrayList.Add(txtItemCategory);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfItemCategoryID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemCategoryCode);
                                                }
                                            } break;


                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemGroup:
                                            {
                                                varControlArrayList.Add(hdfItemGroupID);
                                                varControlArrayList.Add(txtItemGroupCode);
                                                varControlArrayList.Add(txtItemGroup);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfItemGroupID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemGroupCode);
                                                }
                                            } break;

                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItemType:
                                            {
                                                varControlArrayList.Add(hdfItemTypeID);
                                                varControlArrayList.Add(txtItemTypeCode);
                                                varControlArrayList.Add(txtItemType);
                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_5, varSearchComponent.Length);
                                                if (hdfItemTypeID.Value != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtItemTypeCode);
                                                }
                                            } break;


                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                                    if (varSearchComponent_Grid[2] == grdItemInformation.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdItemInformation_ItemCode)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox);
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New (Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            ViewState["ItemID"] = ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text;
                                                            if ((((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemID].Controls[0] as RadNumericTextBox).Text) == "")
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox));
                                                            }
                                                            else
                                                            {
                                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_CustomerItemNumber].Controls[0] as TextBox));
                                                                BL_Common.Grid_Common_Function.ShowColumnValueInHeader(Session,grdItemInformation, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox).Text, ((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox).Text);
                                                            }
                                                        }
                                                    }
                                                }
                                            } break;
                                        #endregion
                                    }
                                }
                                Session[BL_Common.Common.Const_Search_Component_Result_Session] = null;
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                            }
                            break;
                    }
                }
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.MM_MItem))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdItemInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_ItemCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtItem_TextChanged(((e1.Item as GridEditableItem)[pconst_grdItemInformation_Item].Controls[0] as TextBox), e);
                    }
                }
            }
        }
        #endregion

        protected void Check_Group_Row_Delete(DataRow Grid_DataRow, DataTable Grid_DataTable, int varItemID_ColumnIndex, int varDelete_Column_ColumnIndex)
        {
            DataTable Grid_DataTable_Copy = new DataTable();
            Grid_DataTable_Copy = Grid_DataTable.Copy();

            int ItemCount = 0;
            int DeleteItemCount = 0;
            for (int varLoop2 = 0; varLoop2 < Grid_DataTable.Rows.Count; varLoop2++)
            {

                if (Grid_DataTable_Copy.Rows[varLoop2][varItemID_ColumnIndex].ToString() == Grid_DataRow[varItemID_ColumnIndex].ToString())
                {
                    ItemCount = ItemCount + 1;
                    if (Convert.ToBoolean(Grid_DataTable_Copy.Rows[varLoop2][varDelete_Column_ColumnIndex].ToString()) == true)
                    {
                        DeleteItemCount++;
                    }
                }
            }
            DataTable SQL_MyDataTable;
            SQL_MyDataTable = (Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0];

            if (ItemCount == DeleteItemCount)
            {
                for (int i = 0; i < SQL_MyDataTable.Rows.Count; i++)
                {
                    if (Grid_DataRow[pconst_grdItemInformation_ColIndex_ItemID].ToString() == SQL_MyDataTable.Rows[i][pconst_grdItemInformation_ColIndex_ItemID].ToString())
                    {
                        (Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_Delete] = true;
                        ((grdItemInformation.Items[i][pconst_grdItemInformation_Mapped].Controls[0]) as CheckBox).Checked = true;
                    }
                }

            }
            else
            {
                for (int i = 0; i < SQL_MyDataTable.Rows.Count; i++)
                {
                    if (Grid_DataRow[pconst_grdItemInformation_ColIndex_ItemID].ToString() == SQL_MyDataTable.Rows[i][pconst_grdItemInformation_ColIndex_ItemID].ToString())
                    {
                        (Session["SD_MCustomerItemInformation_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdItemInformation_ColIndex_Delete] = false;
                    }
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

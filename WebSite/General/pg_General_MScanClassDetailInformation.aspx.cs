using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Telerik.Web.UI;
using System.Collections;
using System.IO;

namespace DentaSoft.General
{
    public partial class pg_General_MScanClassDetailInformation : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_Admin_MScanClassDetailInformation = 0;

        WS_DentaSoft.WS_General objWS_General;

        const string pconst_grdScanDocumentInformation_Edit = "Edit";
        const string pconst_grdScanDocumentInformation_Delete = "Delete";
        const string pconst_grdScanDocumentInformation_ScanClassDetailInformationID = "ScanClassDetailInformationID";
        const string pconst_grdScanDocumentInformation_SoftwaresubcomponentID = "SoftwaresubcomponentID";
        const string pconst_grdScanDocumentInformation_LanguageID = "LanguageID";
        const string pconst_grdScanDocumentInformation_ClassManagementID = "ClassManagementID";
        const string pconst_grdScanDocumentInformation_ModuleID = "ModuleID";
        const string pconst_grdScanDocumentInformation_ModuleReferenceID = "ModuleReferenceID";
        const string pconst_grdScanDocumentInformation_ClassAttributeID = "ClassAttributeID";
        const string pconst_grdScanDocumentInformation_AttributeID = "AttributeID#";
        const string pconst_grdScanDocumentInformation_AttributeCode = "AttributeCode@";
        const string pconst_grdScanDocumentInformation_Attribute = "Attribute$";
        const string pconst_grdScanDocumentInformation_Attribute1 = "Attribute1";

        const string pconst_grdScanDocumentInformation_PageSideID = "PageSideID";
        const string pconst_grdScanDocumentInformation_PageSide = "PageSide";
        const string pconst_grdScanDocumentInformation_PageNumberID = "PageNumberID";
        const string pconst_grdScanDocumentInformation_PageNumber = "PageNumber";
        const string pconst_grdScanDocumentInformation_ConsiderFieldValueID = "ConsiderFieldValueID";
        const string pconst_grdScanDocumentInformation_ConsiderFieldValue = "ConsiderFieldValue";

        const string pconst_grdScanDocumentInformation_ImageAvailable = "ImageAvailable";
        const string pconst_grdScanDocumentInformation_ScanImage = "ScanImage";
        const string pconst_grdScanDocumentInformation_ImageName = "ImageName";
        const string pconst_grdScanDocumentInformation_ImageName1 = "ImageName1$";
        const string pconst_grdScanDocumentInformation_Remark = "Remark";
        const string pconst_grdScanDocumentInformation_Remark1 = "Remark1";
        const string pconst_grdScanDocumentInformation_Createdby = "Createdby";
        const string pconst_grdScanDocumentInformation_CreationDate = "CreationDate";
        const string pconst_grdScanDocumentInformation_ModifyBy = "ModifyBy";
        const string pconst_grdScanDocumentInformation_ModificationDate = "ModificationDate";
        const string pconst_grdScanDocumentInformation_View = "View";
        const string pconst_grdScanDocumentInformation_ClassManagementCode = "ClassManagementCode";
        const string pconst_grdScanDocumentInformation_ClassManagement = "ClassManagement";
        const string pconst_grdScanDocumentInformation_Compulsory = "Compulsory";
        const string pconst_grdScanDocumentInformation_MultiSite = "MultiSite";
        const string pconst_grdScanDocumentInformation_MultiPage = "MultiPage";


        const int pconst_grdScanDocumentInformation_ColIndex_Edit = 0;
        const int pconst_grdScanDocumentInformation_ColIndex_Delete = 1;
        const int pconst_grdScanDocumentInformation_ColIndex_ScanClassDetailInformationID = 2;
        const int pconst_grdScanDocumentInformation_ColIndex_SoftwaresubcomponentID = 3;
        const int pconst_grdScanDocumentInformation_ColIndex_LanguageID = 4;
        const int pconst_grdScanDocumentInformation_ColIndex_ClassManagementID = 5;
        const int pconst_grdScanDocumentInformation_ColIndex_ModuleID = 6;
        const int pconst_grdScanDocumentInformation_ColIndex_ModuleReferenceID = 7;
        const int pconst_grdScanDocumentInformation_ColIndex_ClassAttributeID = 8;
        const int pconst_grdScanDocumentInformation_ColIndex_AttributeID = 9;
        const int pconst_grdScanDocumentInformation_ColIndex_AttributeCode = 10;
        const int pconst_grdScanDocumentInformation_ColIndex_Attribute = 11;
        const int pconst_grdScanDocumentInformation_ColIndex_Attribute1 = 12;

        const int pconst_grdScanDocumentInformation_ColIndex_PageSideID = 13;
        const int pconst_grdScanDocumentInformation_ColIndex_PageSide = 14;
        const int pconst_grdScanDocumentInformation_ColIndex_PageNumberID = 15;
        const int pconst_grdScanDocumentInformation_ColIndex_PageNumber = 16;
        const int pconst_grdScanDocumentInformation_ColIndex_ConsiderFieldValueID = 17;
        const int pconst_grdScanDocumentInformation_ColIndex_ConsiderFieldValue = 18;

        const int pconst_grdScanDocumentInformation_ColIndex_ImageAvailable = 19;
        const int pconst_grdScanDocumentInformation_ColIndex_ScanImage = 21;
        const int pconst_grdScanDocumentInformation_ColIndex_ImageName = 22;
        const int pconst_grdScanDocumentInformation_ColIndex_ImageName1 = 23;
        const int pconst_grdScanDocumentInformation_ColIndex_Remark = 24;
        const int pconst_grdScanDocumentInformation_ColIndex_Remark1 = 25;
        const int pconst_grdScanDocumentInformation_ColIndex_Createdby = 26;
        const int pconst_grdScanDocumentInformation_ColIndex_CreationDate = 27;
        const int pconst_grdScanDocumentInformation_ColIndex_ModifyBy = 28;
        const int pconst_grdScanDocumentInformation_ColIndex_ModificationDate = 29;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
            try
            {
                SQL_MyScreenInitialInformation_DataSet = (DataSet)Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"];

                //*** Screen wise changes
                rqfvDocumentClass.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();



            }
            catch
            {
                DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
                Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

                lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString();
                Sql_MyCommonErrorMessage_DataSet = null;
            }
            finally
            {
                SQL_MyScreenInitialInformation_DataSet = null;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);
            }
            catch
            {
                DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
                Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

                lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString();

                Sql_MyCommonErrorMessage_DataSet = null;
            }
        }

        #endregion

        #region DataSource

        protected void dsPageSide_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPageSide, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_PageSide);
        }

        protected void dsPageNumber_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsPageNumber, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_PageNumber);
        }

        protected void dsConsiderFieldValue_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsConsiderFieldValue, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ConsiderFieldValue);
        }

        #endregion

        #region Set_Control_value_From_Dataset
        protected void Set_Control_value_From_Dataset()
        {
            // to set code and description of class when data exist for the record from which this page is opened-------

            if (Session["General_MScanClassDetailInformation"] != null)
            {
                if ((Session["General_MScanClassDetailInformation"] as DataSet).Tables[pconstDataSet_Table_Admin_MScanClassDetailInformation].Rows.Count > 0)
                {
                    //cmbDocument.SelectedValue = (Session["General_MScanClassDetailInformation"] as DataSet).Tables[pconstDataSet_Table_Admin_MScanClassDetailInformation].Rows[pconstDataSet_Table_Admin_MScanClassDetailInformation][pconst_grdScanDocumentInformation_ClassManagementID].ToString();
                    //txtDocumentClass.Text = (Session["General_MScanClassDetailInformation"] as DataSet).Tables[pconstDataSet_Table_Admin_MScanClassDetailInformation].Rows[pconstDataSet_Table_Admin_MScanClassDetailInformation][pconst_grdScanDocumentInformation_ClassManagement].ToString();
                }
                else
                {
                    // when selected value of Document combo is blank...
                    txtDocumentClass.Text = "";
                }
            }
        }
        #endregion

        #region Update_Into_Detail_DataSet //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                SQL_MyDataSet_Detail_Information = (DataSet)Session["General_MScanClassDetailInformation"];

                for (int i = 0; i < grdScanDocumentInformation.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdScanDocumentInformation.CurrentPageIndex * grdScanDocumentInformation.PageSize) + i][pconst_grdScanDocumentInformation_ImageName] = (grdScanDocumentInformation.Items[i][pconst_grdScanDocumentInformation_ImageName].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdScanDocumentInformation.CurrentPageIndex * grdScanDocumentInformation.PageSize) + i][pconst_grdScanDocumentInformation_ImageName1] = (grdScanDocumentInformation.Items[i][pconst_grdScanDocumentInformation_ImageName1].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdScanDocumentInformation.CurrentPageIndex * grdScanDocumentInformation.PageSize) + i][pconst_grdScanDocumentInformation_Remark] = (grdScanDocumentInformation.Items[i][pconst_grdScanDocumentInformation_Remark].Controls[0] as TextBox).Text;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdScanDocumentInformation.CurrentPageIndex * grdScanDocumentInformation.PageSize) + i][pconst_grdScanDocumentInformation_Remark1] = (grdScanDocumentInformation.Items[i][pconst_grdScanDocumentInformation_Remark1].Controls[0] as TextBox).Text;
                }
                Session["General_MScanClassDetailInformation"] = SQL_MyDataSet_Detail_Information;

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

        #region Saving_Validation //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            int varNumber_OF_Files = 0;

            SQL_MyDataSet_Detail_Information = (DataSet)Session["General_MScanClassDetailInformation"];

            if ((grdScanDocumentInformation.EditItems.Count != 0) || (grdScanDocumentInformation.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                grdScanDocumentInformation.Focus();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["General_MScanClassDetailInformation"] as DataSet).Tables[0], pconst_grdScanDocumentInformation_ScanClassDetailInformationID, pconst_grdScanDocumentInformation_Delete, false) == false)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                grdScanDocumentInformation.Focus();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdScanDocumentInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["General_MScanClassDetailInformation"] as DataSet).Tables[0], pconst_grdScanDocumentInformation_ColIndex_ScanClassDetailInformationID, pconst_grdScanDocumentInformation_ColIndex_Delete, false, pconst_grdScanDocumentInformation_ColIndex_AttributeID, pconst_grdScanDocumentInformation_ColIndex_PageSideID, pconst_grdScanDocumentInformation_ColIndex_PageNumberID) == false)
            {
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                grdScanDocumentInformation.Focus();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {

                // a rare case where image available is true but image is not provided....
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_ImageAvailable]) == true
                    && SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_ScanImage] == DBNull.Value)
                {
                    ajxmngr.Alert((Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdScanDocumentInformation, i, pconst_grdScanDocumentInformation_ImageAvailable);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                // attribute is multipage true but user not have not specified page number.....
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MultiPage"]) == true &&
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_ScanImage] != DBNull.Value)
                {
                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageNumberID"]) == 0)
                    {
                        ajxmngr.Alert((Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdScanDocumentInformation, i, pconst_grdScanDocumentInformation_PageNumberID);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }


                // attribute is multiside true but user not have not specified side.....
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MultiSite"]) == true &&
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_ScanImage] != DBNull.Value)
                {
                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["PageSideID"]) == 0)
                    {
                        ajxmngr.Alert((Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdScanDocumentInformation, i, pconst_grdScanDocumentInformation_PageSideID);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                }

                // if consider field value is not provided....
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_ScanImage] != DBNull.Value)
                {
                    if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MultiPage"]) == true ||
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["MultiSite"]) == true)
                    {
                        if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["ConsiderFieldValueID"]) == 0)
                        {
                            ajxmngr.Alert((Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                            BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdScanDocumentInformation, i, pconst_grdScanDocumentInformation_ConsiderFieldValueID);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }

                    }
                }

                // if user directly presses save button .....
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_ImageAvailable]) == true)
                {
                    varNumber_OF_Files++;

                }

                // If Any attribute is compulsory and user have not provided image...
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_ScanImage] == DBNull.Value
                    && Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdScanDocumentInformation_Compulsory]) == true)
                {
                    ajxmngr.Alert((Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdScanDocumentInformation, i, pconst_grdScanDocumentInformation_View);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;

                }


            }
            if (varNumber_OF_Files == 0)
            {
                ajxmngr.Alert((Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                grdScanDocumentInformation.Focus();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varScanClassDetailInformationID, int varClassManagementID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varScanClassDetailInformationID == 0 && varFromPageLoad == true)
                {

                    if (varClassManagementID != 0)
                    {
                        objWS_General = new WS_DentaSoft.WS_General();
                        SQL_MyDataSet_Detail_Information = objWS_General.General_MScanClassDetailInformation_Search_Detail_Information(objLogin_Information.OrganizationLanguageID,
                            objLogin_Information.LoginLanguageID,
                            varScanClassDetailInformationID,
                            Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]),
                            varClassManagementID,
                            Convert.ToInt32(ViewState["ModuleID"]),
                            Convert.ToInt32(ViewState["ModuleReferenceID"]),
                            ""
                            );

                        foreach (DataRow drow in SQL_MyDataSet_Detail_Information.Tables[0].Rows)
                        {
                            if (drow["ImageFile"].ToString() != "")
                            {
                                string path = Convert.ToString(drow["ImageFile"]);
                                byte[] byteImage = new BL_Common.AzureStorage().GetBytesFromFilePath(path);
                                drow["ScanImage"] = byteImage;
                                //  drow["ScanImageNew"] = byteImage;
                            }
                        }

                        Session["General_MScanClassDetailInformation"] = SQL_MyDataSet_Detail_Information;
                        Session["General_MScanClassDetailInformation_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                        //cmbDocument.Enabled = false;
                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdScanDocumentInformation);
                        Session["General_MScanClassDetailInformation"] = SQL_MyDataSet_Detail_Information;
                        Session["General_MScanClassDetailInformation_Original"] = (Session["General_MScanClassDetailInformation"] as DataSet).Copy();
                    }
                }
                else
                {
                    objWS_General = new WS_DentaSoft.WS_General();
                    SQL_MyDataSet_Detail_Information = objWS_General.General_MScanClassDetailInformation_Search_Detail_Information(objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        varScanClassDetailInformationID,
                        Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]),
                        varClassManagementID,
                        Convert.ToInt32(ViewState["ModuleID"]),
                        Convert.ToInt32(ViewState["ModuleReferenceID"]),
                        ""
                        );

                    DataRow[] drHasAttributes = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_Admin_MScanClassDetailInformation].Select("PageSideID <> 0 or PageNumberID <> 0 or ConsiderFieldValueID <> 0 or ImageAvailable <> 0");
                    //if (drHasAttributes.Length > 0)
                    //{
                    //    int varHasRow = drHasAttributes.Length;
                    Session["General_MScanClassDetailInformation"] = SQL_MyDataSet_Detail_Information;
                    Session["General_MScanClassDetailInformation_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                    //}
                    //else
                    //{
                    //    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdScanDocumentInformation);
                    //    Session["General_MScanClassDetailInformation"] = SQL_MyDataSet_Detail_Information;
                    //    Session["General_MScanClassDetailInformation_Original"] = (Session["General_MScanClassDetailInformation"] as DataSet).Copy();
                    //}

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

        //private byte[] GetBytesFromImage(string Path)
        //{
        //    byte[] photo = { 1, 2, 3 }; ;
        //    //string path = HttpContext.Current.Server.MapPath("~/image/noimage.jpg");
        //    FileInfo myfile = new FileInfo(Path);
        //    if (myfile.Exists)
        //    {
        //        photo = File.ReadAllBytes(Path);
        //        return photo;
        //    }
        //    return photo;
        //}

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varScanClassDetailInformationID, int varClassManagementID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varScanClassDetailInformationID, varClassManagementID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdScanDocumentInformation.DataSource = (DataSet)Session["General_MScanClassDetailInformation"];
                    grdScanDocumentInformation.VirtualItemCount = (Session["General_MScanClassDetailInformation"] as DataSet).Tables[0].Rows.Count;

                    grdScanDocumentInformation.CurrentPageIndex = 0;
                    grdScanDocumentInformation.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());

            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDocument, BL_Common.Common.Enum_SoftwareComponent.Administrator,
                 BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassManagement,
                 BL_Common.Common.Enum_ComboListType.Clt_Codeboundid,
                 BL_Common.Common.Enum_Auto_admin_infotype.Document,
                 BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                 objLogin_Information.LoginLanguageID,
                 Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]),
                 false, true, false, true);


        }


        #endregion

        //private void SetDefault_GridValueFor_InfoType_Document()
        //{
        //    hdfDocumentClassID.Value = cmbDocument.SelectedValue;
        //    txtDocumentClass.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblDescription") as Label).Text;

        //    if (hdfDocumentClassID.Value != "")
        //    {
        //        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ScanClassDetailInformationID"]),
        //                                        Convert.ToInt32(hdfDocumentClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDocumentClassID.Value),
        //                                         false);
        //    }

        //}

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_General = new WS_DentaSoft.WS_General();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_General.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MScanClassDetailInformation, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MScanClassDetailInformation, hlnkHelp);
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    Set_Validator_Error_Message();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["ScanClassDetailInformationID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    ViewState["ModuleID"] = Request.QueryString["ModuleID"];
                    ViewState["ModuleReferenceID"] = Request.QueryString["ModuleReferenceID"];
                    ViewState["ModuleSoftwareSubComponentID"] = Request.QueryString["ModuleSoftwareSubComponentID"];
                    ViewState["OrganizationUnitID"] = Request.QueryString["OrganizationUnitID"];
                    Set_Operation_Button();
                    Fill_Combo();



                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ScanClassDetailInformationID"]),
                                                Convert.ToInt32(cmbDocument.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocument.SelectedValue),
                                                 true);
                    Set_Control_value_From_Dataset();



                    //multilanguage
                    if (objLogin_Information.MultiLanguageSupported == true &&
                        (objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID))
                    {
                        grdScanDocumentInformation.Columns[pconst_grdScanDocumentInformation_ColIndex_Attribute1].Visible = true;
                        grdScanDocumentInformation.Columns[pconst_grdScanDocumentInformation_ColIndex_ImageName1].Visible = true;
                        grdScanDocumentInformation.Columns[pconst_grdScanDocumentInformation_ColIndex_Remark1].Visible = true;

                    }
                    else
                    {
                        grdScanDocumentInformation.Columns[pconst_grdScanDocumentInformation_ColIndex_Attribute1].Visible = false;
                        grdScanDocumentInformation.Columns[pconst_grdScanDocumentInformation_ColIndex_ImageName1].Visible = false;
                        grdScanDocumentInformation.Columns[pconst_grdScanDocumentInformation_ColIndex_Remark1].Visible = false;
                    }

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString();
                }
                finally
                {
                    objWS_General = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            objWS_General = new WS_DentaSoft.WS_General();
            int varError_Number = 0;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                //{

                if (objWS_General.Has_Available_Class_Attribute(Convert.ToInt32(cmbDocument.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbDocument.SelectedValue), Convert.ToInt32(ViewState["OrganizationUnitID"])) == true)
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        //string varDBCode = BL_Common.Form_Common_Method.Get_FinYearCode(Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, objLogin_Information.LoginFinancialYearID);

                        SaveFilesToServer(Session["General_MScanClassDetailInformation"] as DataSet);

                        varError_Number = objWS_General.General_MScanClassDetailInformation_Save_Detail_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.LoginLanguageID,
                            Convert.ToInt32(cmbDocument.SelectedValue),
                            Convert.ToInt32(ViewState["ModuleID"]),
                            Convert.ToInt32(ViewState["ModuleReferenceID"]),
                            objLogin_Information.LoginUserID,
                            "",
                            Session["General_MScanClassDetailInformation"] as DataSet);
                        if (varError_Number == 0)
                        {
                            //Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfPurchaseTypeID.Value), false);
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                }

                //}

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
            }
            finally
            {
                objWS_General = null;
            }
        }

        private void SaveFilesToServer(DataSet AttachmentsDataSet)
        {
            //Get the Folder path
            string FolderPath;
            DataSet dsServerPath = new BL_Common.Form_Common_Method().GetServerFolderPath((int)BL_Common.Common.Enum_FolderID.RX);
            if (dsServerPath != null)
            {
                FolderPath = Convert.ToString(dsServerPath.Tables[0].Rows[0]["PhysicalFilePath"]);
                string CurrentMonth = DateTime.Now.ToString("MMMM");
                string CurrentYear = DateTime.Now.ToString("yyyy");
                FolderPath = FolderPath + CurrentYear + "/" + CurrentMonth + "/";
                if (!System.IO.Directory.Exists(FolderPath))
                {
                    System.IO.Directory.CreateDirectory(FolderPath);
                }
                AttachmentsDataSet.Tables[0].Rows.Cast<DataRow>().ToList().ForEach(r => r.SetField("PhysicalFilePath", FolderPath));
                Session["General_MScanClassDetailInformation"] = AttachmentsDataSet;


                //Save files to server
                foreach (DataRow drow in AttachmentsDataSet.Tables[0].Rows)
                {
                    if (Convert.ToBoolean(drow["Delete"]) == false)
                    {

                        //drow["Transactionnumber"] = "";
                        // drow["PhysicalFilePath"] = "";
                        byte[] imageBytes = (byte[])drow["ScanImage"];
                        string FileType = Convert.ToString(drow["FileType"]);
                        string FileName = Convert.ToString(drow["ImageName"]);

                        drow["FileSize"] = imageBytes.Length;
                        drow["FileType"] = FileName.Substring(FileName.IndexOf(".") + 1);

                        if (imageBytes != null)
                        {
                            System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;

                            using (System.IO.MemoryStream ms = new System.IO.MemoryStream(imageBytes))
                            {
                                if (FileType.ToUpper() == "GIF" ||
                                    FileType.ToUpper() == "PNG" ||
                                    FileType.ToUpper() == "JPG" ||
                                    FileType.ToUpper() == "JPEG")
                                {
                                    if (FileType.ToUpper().Equals("JPG") || FileType.ToUpper().Equals("JPEG"))
                                        format = System.Drawing.Imaging.ImageFormat.Jpeg;
                                    if (FileType.ToUpper().Equals("PNG"))
                                        format = System.Drawing.Imaging.ImageFormat.Png;
                                    if (FileType.ToUpper().Equals("GIF"))
                                        format = System.Drawing.Imaging.ImageFormat.Gif;

                                    System.Drawing.Image img = System.Drawing.Image.FromStream(ms);
                                    if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                        img.Save(FolderPath + FileName + "." + FileType, format);
                                }
                                else
                                {
                                    if (FileType.ToUpper().Equals("PDF"))
                                    {
                                        if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                            File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                    }
                                    if (FileType.ToUpper().Equals("DOC") || FileType.ToUpper().Equals("DOCX"))
                                    {
                                        if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                        {
                                            byte[] wordContent = imageBytes;

                                            var tmpFile = FolderPath + FileName + "." + FileType;
                                            var tmpFileStream = File.OpenWrite(tmpFile);
                                            tmpFileStream.Write(wordContent, 0, wordContent.Length);
                                            tmpFileStream.Close();
                                        }
                                    }
                                    if (FileType.ToUpper().Equals("XLS") || FileType.ToUpper().Equals("XLSX"))
                                    {
                                        if (!System.IO.File.Exists(FolderPath + FileName + "." + FileType))
                                            File.WriteAllBytes(FolderPath + FileName + "." + FileType, imageBytes);
                                    }
                                }
                            }

                        }
                    }
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            //Clear_Page_Control();
            //Set_Operation_Button();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            if (hdfDocumentClassID.Value != "")
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ScanClassDetailInformationID"]),
                                               Convert.ToInt32(hdfDocumentClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDocumentClassID.Value),
                                                false);
                Set_Control_value_From_Dataset();

            }
            else
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ScanClassDetailInformationID"]),
                                               Convert.ToInt32(hdfDocumentClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDocumentClassID.Value),
                                                true);
                Set_Control_value_From_Dataset();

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
                objWS_General = new WS_DentaSoft.WS_General();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (cmbDocument.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    DataRow[] MyDataRow = (Session["General_MScanClassDetailInformation"] as DataSet).Tables[0].Select("ClassManagementID = " + cmbDocument.SelectedValue + " ");
                    for (int i = 0; i < MyDataRow.Length; i++)
                    {
                        MyDataRow[i][pconst_grdScanDocumentInformation_PageSideID] = 0;
                        MyDataRow[i][pconst_grdScanDocumentInformation_PageNumberID] = 0;
                        MyDataRow[i][pconst_grdScanDocumentInformation_ConsiderFieldValueID] = 0;
                        MyDataRow[i][pconst_grdScanDocumentInformation_PageSide] = "";
                        MyDataRow[i][pconst_grdScanDocumentInformation_PageNumber] = "";
                        MyDataRow[i][pconst_grdScanDocumentInformation_ConsiderFieldValue] = "";
                        MyDataRow[i][pconst_grdScanDocumentInformation_ImageName] = "";
                        MyDataRow[i][pconst_grdScanDocumentInformation_ImageAvailable] = false;
                        MyDataRow[i][pconst_grdScanDocumentInformation_ClassAttributeID] = 0;
                        MyDataRow[i][pconst_grdScanDocumentInformation_ScanImage] = null;
                        MyDataRow[i][pconst_grdScanDocumentInformation_Remark] = "";
                    }
                    // string varDBCode = BL_Common.Form_Common_Method.Get_FinYearCode(Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), 0, objLogin_Information.LoginFinancialYearID);

                    int varError_Number = objWS_General.General_MScanClassDetailInformation_Save_Detail_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.LoginLanguageID,
                            Convert.ToInt32(cmbDocument.SelectedValue),
                            Convert.ToInt32(ViewState["ModuleID"]),
                            Convert.ToInt32(ViewState["ModuleReferenceID"]),
                            objLogin_Information.LoginUserID,
                            "",
                            Session["General_MScanClassDetailInformation"] as DataSet);
                    grdScanDocumentInformation.Rebind();

                    if (varError_Number == 0)
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    }
                }
            }
        }

        protected void grdScanDocumentInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdScanDocumentInformation.DataSource = (DataSet)Session["General_MScanClassDetailInformation"];
            }
        }

        protected void grdScanDocumentInformation_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdScanDocumentInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdScanDocumentInformation, (Session["General_MScanClassDetailInformation"] as DataSet).Tables[pconstDataSet_Table_Admin_MScanClassDetailInformation], pconst_grdScanDocumentInformation_Edit, pconst_grdScanDocumentInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }

        }

        protected void grdScanDocumentInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdScanDocumentInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdScanDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdScanDocumentInformation);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Button btnView = (Button)item["View"].FindControl("btnView");
                btnView.Attributes.Add("onclick", "Open_ImageDetailWindow(" + e.Item.ItemIndex + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MScanClassDetailInformation) + ")");


                if ((item[pconst_grdScanDocumentInformation_ImageAvailable].Controls[0] as CheckBox).Checked)
                {
                    (item[pconst_grdScanDocumentInformation_ImageAvailable].Controls[0] as CheckBox).Enabled = true;
                }
                else
                {
                    (item[pconst_grdScanDocumentInformation_ImageAvailable].Controls[0] as CheckBox).Enabled = false;
                }

                if (!(item[pconst_grdScanDocumentInformation_MultiPage].Controls[0] as CheckBox).Checked)
                {
                    (item[pconst_grdScanDocumentInformation_PageNumberID].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdScanDocumentInformation_ConsiderFieldValueID].Controls[0] as RadComboBox).Enabled = false;
                }

                if (!(item[pconst_grdScanDocumentInformation_MultiSite].Controls[0] as CheckBox).Checked)
                {
                    (item[pconst_grdScanDocumentInformation_PageSideID].Controls[0] as RadComboBox).Enabled = false;
                    (item[pconst_grdScanDocumentInformation_ConsiderFieldValueID].Controls[0] as RadComboBox).Enabled = false;
                }
                if ((item[pconst_grdScanDocumentInformation_MultiPage].Controls[0] as CheckBox).Checked || (item[pconst_grdScanDocumentInformation_MultiSite].Controls[0] as CheckBox).Checked)
                {
                    (item[pconst_grdScanDocumentInformation_ConsiderFieldValueID].Controls[0] as RadComboBox).Enabled = true;
                }

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdScanDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator, (item[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox), (item[pconst_grdScanDocumentInformation_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdScanDocumentInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator, (item[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox), (item[pconst_grdScanDocumentInformation_Remark].Controls[0] as TextBox));
                }
            }
            if (e.Item is GridCommandItem)
            {
                Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                hdfItemCommandLabelName.Value = pconst_grdScanDocumentInformation_Attribute + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdScanDocumentInformationDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdAttributeInformation_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_ImageAvailable].Controls[0] as CheckBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_ImageAvailable].Controls[0] as CheckBox).CheckedChanged += new EventHandler(SetImage);

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAttributeCode_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdScanDocumentInformation.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute, ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdScanDocumentInformation_AttributeCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdScanDocumentInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox).TextChanged += new EventHandler(txtAttributeCode_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdScanDocumentInformation.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute, ((e.Item as GridEditableItem)[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdScanDocumentInformation_Attribute.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdScanDocumentInformation.ID);
                }


            }
        }

        protected void grdScanDocumentInformation_PageIndexChanged(object source, Telerik.Web.UI.GridPageChangedEventArgs e)
        {
            if ((grdScanDocumentInformation.EditItems.Count != 0) || (grdScanDocumentInformation.MasterTableView.IsItemInserted == true))
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString();
                e.Canceled = true;
                return;
            }
            grdScanDocumentInformation.Rebind();
        }



        //Grid New Code

        protected void SetImage(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as CheckBox).NamingContainer as GridEditableItem;
            DataSet SQL_MyDataSet_Detail_Information = (DataSet)Session["General_MScanClassDetailInformation"];

            try
            {
                if (SQL_MyDataSet_Detail_Information != null)
                {
                    if ((varGridEditableItem[pconst_grdScanDocumentInformation_ImageAvailable].Controls[0] as CheckBox).Checked == false)
                    {
                        if ((varGridEditableItem[pconst_grdScanDocumentInformation_Compulsory].Controls[0] as CheckBox).Checked == false)
                        {
                            Session["ScanImage"] = null;
                            Session["ImageName"] = null;
                        }
                        else
                        {
                            ajxmngr.Alert((Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                            (varGridEditableItem[pconst_grdScanDocumentInformation_ImageAvailable].Controls[0] as CheckBox).Checked = true;
                        }
                    }
                }
            }
            catch
            {
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void txtAttributeCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            DataSet My_DataSet = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdScanDocumentInformation_AttributeCode.ToString()), out My_DataRow, cmbDocument.SelectedValue, BL_Common.Common.Enum_Auto_admin_infotype.Document,
                    objLogin_Information.LoginLanguageID,
                    objLogin_Information.OrganizationLanguageID,
                    (sender as TextBox).Text.ToString(), false, false);

            (varGridEditableItem[pconst_grdScanDocumentInformation_ClassAttributeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ClassAttributeID"].ToString();
            (varGridEditableItem[pconst_grdScanDocumentInformation_AttributeID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();


            if (My_DataRow["MultiSite"].ToString() != "")
            {
                (varGridEditableItem[pconst_grdScanDocumentInformation_MultiSite].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["MultiSite"]);

                if (Convert.ToBoolean(My_DataRow["MultiSite"]) == false)
                {
                    (varGridEditableItem[pconst_grdScanDocumentInformation_PageSideID].Controls[0] as RadComboBox).Enabled = false;
                }
                else
                {
                    (varGridEditableItem[pconst_grdScanDocumentInformation_PageSideID].Controls[0] as RadComboBox).Enabled = true;
                    (varGridEditableItem[pconst_grdScanDocumentInformation_ConsiderFieldValueID].Controls[0] as RadComboBox).Enabled = true;
                }
            }

            if (My_DataRow["Multipage"].ToString() != "")
            {
                (varGridEditableItem[pconst_grdScanDocumentInformation_MultiPage].Controls[0] as CheckBox).Checked = Convert.ToBoolean(My_DataRow["Multipage"]);
                if (Convert.ToBoolean(My_DataRow["Multipage"]) == false)
                {
                    (varGridEditableItem[pconst_grdScanDocumentInformation_PageNumberID].Controls[0] as RadComboBox).Enabled = false;
                }
                else
                {
                    (varGridEditableItem[pconst_grdScanDocumentInformation_PageNumberID].Controls[0] as RadComboBox).Enabled = true;
                    (varGridEditableItem[pconst_grdScanDocumentInformation_ConsiderFieldValueID].Controls[0] as RadComboBox).Enabled = true;
                }

            }

        }

        protected void cmbDocument_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDocument.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {

                hdfDocumentClassID.Value = cmbDocument.SelectedValue;
                cmbDocument.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblCode") as Label).Text;
                txtDocumentClass.Text = (cmbDocument.Items[cmbDocument.SelectedIndex].FindControl("lblDescription") as Label).Text;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ScanClassDetailInformationID"]),
                                                Convert.ToInt32(hdfDocumentClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDocumentClassID.Value),
                                                 false);

                //SetDefault_GridValueFor_InfoType_Document();
            }
            else
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ScanClassDetailInformationID"]),
                                                Convert.ToInt32(hdfDocumentClassID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfDocumentClassID.Value),
                                                 true);
                Set_Control_value_From_Dataset();


            }

        }

        protected void imgbtnDocumentClassCancel_OnClick(object sender, EventArgs e)
        {
            if (cmbDocument.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                DataRow[] MyDataRow = (Session["General_MScanClassDetailInformation"] as DataSet).Tables[0].Select("ClassManagementID = " + cmbDocument.SelectedValue + " ");
                for (int i = 0; i < MyDataRow.Length; i++)
                {
                    MyDataRow[i][pconst_grdScanDocumentInformation_PageSideID] = 0;
                    MyDataRow[i][pconst_grdScanDocumentInformation_PageNumberID] = 0;
                    MyDataRow[i][pconst_grdScanDocumentInformation_ConsiderFieldValueID] = 0;
                    MyDataRow[i][pconst_grdScanDocumentInformation_PageSide] = "";
                    MyDataRow[i][pconst_grdScanDocumentInformation_PageNumber] = "";
                    MyDataRow[i][pconst_grdScanDocumentInformation_ConsiderFieldValue] = "";
                    MyDataRow[i][pconst_grdScanDocumentInformation_ImageName] = "";
                    MyDataRow[i][pconst_grdScanDocumentInformation_ImageAvailable] = false;
                }
                grdScanDocumentInformation.Rebind();
                //BL_Common.Common_Admin_ClassDetailInformation.Select_For_Repeated_Infosubtype(cmbDocument);
            }
        }

        protected void imgbtnDocumentClassConfirm_OnClick(object sender, EventArgs e)
        {
            if (cmbDocument.SelectedValue != BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                //Check_And_Update_Address_Contact_Information(BL_Common.Common.Enum_Auto_admin_infotype.Address);
            }
        }


        protected void grdScanDocumentInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                if (cmbDocument.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    ajxmngr.Alert((Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                    cmbDocument.Focus();
                    e.Canceled = true;

                }
            }

            if (e.CommandName == RadGrid.PerformInsertCommandName)
            {
                if (Session["ScanImage"] == null || Session["ImageName"] == null)
                {
                    ajxmngr.Alert((Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                    cmbDocument.Focus();
                    e.Canceled = true;
                }
            }


            if (e.CommandName == RadGrid.CancelCommandName)
            {
                Session["ScanImage"] = null;
                Session["ImageName"] = null;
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
                Session["General_MScanClassDetailInformation"] = null;
                Session["General_MScanClassDetailInformation"] = (Session["General_MScanClassDetailInformation_Original"] as DataSet).Copy();
            }

            if (e.CommandName == RadGrid.EditCommandName)
            {
                Session["ScanImage"] = (Session["General_MScanClassDetailInformation"] as DataSet).Tables[pconstDataSet_Table_Admin_MScanClassDetailInformation].Rows[e.Item.ItemIndex][pconst_grdScanDocumentInformation_ScanImage] as byte[];
                Session["ImageName"] = (Session["General_MScanClassDetailInformation"] as DataSet).Tables[pconstDataSet_Table_Admin_MScanClassDetailInformation].Rows[e.Item.ItemIndex][pconst_grdScanDocumentInformation_ColIndex_ImageName];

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
                    if (grdScanDocumentInformation.EditItems.Count != 0 || grdScanDocumentInformation.MasterTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
            }
        }

        //Grid New Code
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdScanDocumentInformation_AttributeID)
                {
                    ajxmngr.Alert((Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdScanDocumentInformation, 0, pconst_grdScanDocumentInformation_AttributeCode);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                throw ex;
            }
        }

        //multilanguage
        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["General_MScanClassDetailInformation"];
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
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            ViewState["Detail_Info_Changed"] = true;
                            if (Session["ScanImage"] != null && Session["ImageName"] != null)
                            {

                                DataSet_Row[pconst_grdScanDocumentInformation_ColIndex_ScanImage] = Session["ScanImage"];
                                DataSet_Row[pconst_grdScanDocumentInformation_ColIndex_ImageName] = Session["ImageName"];

                                //  DataSet_Row["FileSize"] = "";
                                // DataSet_Row["FileType"] = "";
                                // DataSet_Row["Transactionnumber"] = "";
                                // DataSet_Row["PhysicalFilePath"] = "";
                                DataSet_Row[pconst_grdScanDocumentInformation_ImageAvailable] = true;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdScanDocumentInformation_ColIndex_ScanImage] = Session["ScanImage"];
                                DataSet_Row[pconst_grdScanDocumentInformation_ColIndex_ImageName] = "";
                                DataSet_Row[pconst_grdScanDocumentInformation_ImageAvailable] = false;
                                DataSet_Row["FileSize"] = "";
                                DataSet_Row["FileType"] = "";
                                DataSet_Row["Transactionnumber"] = "";
                                DataSet_Row["PhysicalFilePath"] = "";
                                if (Convert.ToBoolean(DataSet_Row[pconst_grdScanDocumentInformation_Compulsory]) == true)
                                {
                                    e.Canceled = true;
                                    ajxmngr.Alert((Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                                }
                            }

                            if (e.Canceled == false)
                            {
                                if (e.Item.OwnerTableView.IsItemInserted)
                                {
                                    DataSet_Row[pconst_grdScanDocumentInformation_Delete] = false;
                                    DataSet_Row[pconst_grdScanDocumentInformation_ScanClassDetailInformationID] = 0;

                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                    Session["General_MScanClassDetailInformation"] = SQL_MyDataSet_Detail_Information;
                                    Session["ScanImage"] = null;
                                    Session["ImageName"] = null;
                                    grdScanDocumentInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdScanDocumentInformation_Edit] = true;
                                    Session["General_MScanClassDetailInformation"] = SQL_MyDataSet_Detail_Information;
                                    Session["ScanImage"] = null;
                                    Session["ImageName"] = null;
                                }
                            }
                        }
                    }
                }
                else
                {
                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["General_MScanClassDetailInformation"];

                    if (
                        (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdScanDocumentInformation_MultiSite]) == false &&
                        Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdScanDocumentInformation_MultiPage]) == false)
                        || Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdScanDocumentInformation_Compulsory]) == true)
                    {
                        ajxmngr.Alert((Session["Admin_MScanClassDetailInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                        (Session["General_MScanClassDetailInformation"] as DataSet).Tables[0].Rows[e.Item.ItemIndex][pconst_grdScanDocumentInformation_Delete] = false;
                        e.Canceled = true;
                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdScanDocumentInformation.CurrentPageIndex * grdScanDocumentInformation.PageSize) + e.Item.ItemIndex][pconst_grdScanDocumentInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdScanDocumentInformation.CurrentPageIndex * grdScanDocumentInformation.PageSize) + e.Item.ItemIndex][pconst_grdScanDocumentInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdScanDocumentInformation.CurrentPageIndex * grdScanDocumentInformation.PageSize) + e.Item.ItemIndex][pconst_grdScanDocumentInformation_Delete].ToString()));
                        Session["General_MScanClassDetailInformation"] = SQL_MyDataSet_Detail_Information;
                    }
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

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAttributeInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtAttributeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtAttributeCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            //if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
            //{
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            if (varSearchComponent.Length > 1)
            {

                switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                {
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                        {
                            BL_Common.Form_Common_Method.Open_Global_Page(Session, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        break;
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                        {
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut);
                            hdfSoftwareSubComponentID.Value = "";
                            return;
                        }
                    case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                        {
                            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                            {
                                switch (Convert.ToInt16(varSearchComponent[1]))
                                {
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MClassAttribute:
                                        {
                                            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                            if (varSearchComponent_Grid[2] == grdScanDocumentInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAttributeInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdScanDocumentInformation_AttributeCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_AttributeID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_AttributeCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_Attribute].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_Attribute1].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_ClassAttributeID].Controls[0] as TextBox);
                                                    varControlArrayList.Add(hdfMultisite);
                                                    varControlArrayList.Add(hdfMultipage);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_7, varSearchComponent.Length);
                                                    hdfSearchComponent.Value = "";
                                                    if (hdfMultisite.Value != "")
                                                    {
                                                        if (Convert.ToBoolean(hdfMultisite.Value) == true)
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_PageSideID].Controls[0] as RadComboBox).Enabled = true;
                                                            ((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_ConsiderFieldValueID].Controls[0] as RadComboBox).Enabled = true;
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_PageSideID].Controls[0] as RadComboBox).Enabled = false;
                                                        }
                                                    }
                                                    if (hdfMultipage.Value != "")
                                                    {
                                                        if (Convert.ToBoolean(hdfMultipage.Value) == true)
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_PageNumberID].Controls[0] as RadComboBox).Enabled = true;
                                                        }
                                                        else
                                                        {
                                                            ((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_PageNumberID].Controls[0] as RadComboBox).Enabled = false;
                                                            ((e1.Item as GridEditableItem)[pconst_grdScanDocumentInformation_ConsiderFieldValueID].Controls[0] as RadComboBox).Enabled = false;
                                                        }
                                                    }
                                                }
                                                Session["grdAttributeInformation_Row"] = null;
                                            }
                                        }
                                        break;
                                }
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                        }
                        break;

                }

            }
        }


    }
}

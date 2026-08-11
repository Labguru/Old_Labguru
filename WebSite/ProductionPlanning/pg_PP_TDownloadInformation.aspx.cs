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
using System.Net;

namespace DentaSoft.ProductionPlanning
{
    public partial class PP_TDownloadInformation : System.Web.UI.Page
    {
            //*** Replace PP_MDownloadInformationDetail With the your table name
            //*** Replace WS_ProductionPlanning With Your Module Name
            //*** Add Form related Message In Table.
        #region Varibles_Declaration

            const byte pconstDataSet_Table_PP_MDownloadInformationDetail = 0;
            //*** Changes required if module is different
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            int pvarDataSet_RowCounter;

            const string pconst_grdFilesInformation_Edit = "Edit";
            const string pconst_grdFilesInformation_Delete = "Delete";
            const string pconst_grdFilesInformation_DownloadInformationDetailID = "DownloadInformationDetailID";
            const string pconst_grdFilesInformation_DownloadInformationID = "DownloadInformationID";
            const string pconst_grdFilesInformation_FileName = "FileName#";
            const string pconst_grdFilesInformation_FileDescription = "FileDescription#";
            const string pconst_grdFilesInformation_FileDescription1 = "FileDescription1";
            const string pconst_grdFilesInformation_ImageAvailable = "ImageAvailable";
            const string pconst_grdFilesInformation_ScanImage = "ScanImage";
            const string pconst_grdFilesInformation_Upload = "Upload";
            const string pconst_grdFilesInformation_View = "View";
            const string pconst_grdFilesInformation_FileSize = "FileSize";
            const string pconst_grdFilesInformation_Createdby = "Createdby";
            const string pconst_grdFilesInformation_CreationDate = "CreationDate";
            const string pconst_grdFilesInformation_ModifyBy = "ModifyBy";
            const string pconst_grdFilesInformation_ModificationDate = "ModificationDate";

            const int pconst_grdFilesInformation_ColIndex_Edit = 0;
            const int pconst_grdFilesInformation_ColIndex_Delete = 1;
            const int pconst_grdFilesInformation_ColIndex_DownloadInformationDetailID = 2;
            const int pconst_grdFilesInformation_ColIndex_DownloadInformationID = 3;
            const int pconst_grdFilesInformation_ColIndex_FileName = 4;
            const int pconst_grdFilesInformation_ColIndex_FileDescription = 5;
            const int pconst_grdFilesInformation_ColIndex_FileDescription1 = 6;
            const int pconst_grdFilesInformation_ColIndex_ImageAvailable = 7;
            const int pconst_grdFilesInformation_ColIndex_ScanImage = 8;
            const int pconst_grdFilesInformation_ColIndex_Createdby = 9;
            const int pconst_grdFilesInformation_ColIndex_CreationDate = 10;
            const int pconst_grdFilesInformation_ColIndex_ModifyBy = 11;
            const int pconst_grdFilesInformation_ColIndex_ModificationDate = 12;

            #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
            try
            {
                SQL_MyScreenInitialInformation_DataSet = (DataSet)Session["PP_MDownloadInformation_Screen_Initial_Information_Session"];
                
                rqfvCode.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                

            }
            catch
            {
                DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
                Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

                ajxmngr.Alert(Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                Sql_MyCommonErrorMessage_DataSet = null;
            }
            finally
            {
                SQL_MyScreenInitialInformation_DataSet = null;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["PP_MDownloadInformation_DataSet"] == null ? null : (Session["PP_MDownloadInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDownloadInformationDetail]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NavigationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["PP_MDownloadInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["PP_MDownloadInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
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
                ViewState["DownloadInformationID"] = (Session["PP_MDownloadInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[pvarDataSet_RowCounter]["DownloadInformationID"].ToString();
                txtCode.Text = (Session["PP_MDownloadInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (Session["PP_MDownloadInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DownloadInformationID"]), false);

                //*** Screen wise changes
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);

                lblCreatedBy.Text = (Session["PP_MDownloadInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["PP_MDownloadInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (Session["PP_MDownloadInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (Session["PP_MDownloadInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["PP_MDownloadInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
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
                Sql_MyDataSet = (DataSet)Session["PP_MDownloadInformation_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
             
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                ////*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["PP_MDownloadInformation_DataSet"] = Sql_MyDataSet;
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

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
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
                txtCode.Text = "";
                txtDescription.Text = "";
                ViewState["DownloadInformationID"] = 0;
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DownloadInformationID"]), false);

                Session["PP_MDownloadInformation_DataAdapter"] = null;
                Session["PP_MDownloadInformation_DataSet"] = null;

                
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MDownloadInformation_Detail"];

            if ((grdFilesInformation.EditItems.Count != 0) || (grdFilesInformation.MasterTableView.IsItemInserted == true))
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                grdFilesInformation.Focus();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PP_MDownloadInformation_Detail"] as DataSet).Tables[0], pconst_grdFilesInformation_DownloadInformationDetailID, pconst_grdFilesInformation_Delete, false) == false)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                grdFilesInformation.Focus();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdFilesInformation,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_MDownloadInformation_Detail"] as DataSet).Tables[0], pconst_grdFilesInformation_ColIndex_DownloadInformationDetailID , pconst_grdFilesInformation_ColIndex_Delete, false, pconst_grdFilesInformation_ColIndex_FileName) == false)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFilesInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdFilesInformation,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_MDownloadInformation_Detail"] as DataSet).Tables[0], pconst_grdFilesInformation_ColIndex_DownloadInformationDetailID, pconst_grdFilesInformation_ColIndex_Delete, false, pconst_grdFilesInformation_ColIndex_FileDescription) == false)
            {
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdFilesInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                if (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdFilesInformation_ColIndex_FileName].ToString() == ""
                                     && SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdFilesInformation_ColIndex_ScanImage] == DBNull.Value)
                {
                    ajxmngr.Alert((Session["PP_MDownloadInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdFilesInformation, i, pconst_grdFilesInformation_View);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varDownloadInformationID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdFilesInformation);
                if (varDownloadInformationID == 0 && varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdFilesInformation);
                    Session["PP_MDownloadInformation_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["PP_MDownloadInformation_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varDownloadInformationID == 0 && varFromPageLoad == false)
                {
                    (Session["PP_MDownloadInformation_Detail"] as DataSet).Tables[0].Rows.Clear();
                    Session["PP_MDownloadInformation_Detail_Original"] = (Session["PP_MDownloadInformation_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                   
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MDownloadInformation_Search_Detail_Information( (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation ,objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, varDownloadInformationID);
                    Session["PP_MDownloadInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_MDownloadInformation_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varDownloadInformationID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varDownloadInformationID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdFilesInformation.DataSource = (DataSet)Session["PP_MDownloadInformation_Detail"];
                    grdFilesInformation.VirtualItemCount = (Session["PP_MDownloadInformation_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdFilesInformation.CurrentPageIndex = 0;
                    grdFilesInformation.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation, hlnkHelp);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["PP_MDownloadInformation_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["DownloadInformationID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["DownloadInformationID"]), true);
                    (Session["PP_MDownloadInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Columns[pconst_grdFilesInformation_ColIndex_ScanImage].DataType = typeof(byte[]);
                    Set_Operation_Button();

                    //*** Screen wise changes set focus on first control of page.
                    //$$$ If code generation setting is automatic.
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
                   
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch
                {
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString();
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

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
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
       
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            {
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MDownloadInformation_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_MDownloadInformation_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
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
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    string varDownloadInformationCode;
                    int varError_Number = 0;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                           
                            varError_Number = objWS_ProductionPlanning.PP_MDownloadInformation_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation,
                                Convert.ToInt32((Session["PP_MDownloadInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[pvarDataSet_RowCounter]["DownloadInformationID"].ToString()), objLogin_Information.LoginReferenceID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], (Session["PP_MDownloadInformation_Detail"]) as DataSet);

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
                            varError_Number = objWS_ProductionPlanning.PP_MDownloadInformation_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation, objLogin_Information.LoginReferenceID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], (Session["PP_MDownloadInformation_Detail"]) as DataSet, out varDownloadInformationCode);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varDownloadInformationCode;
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
                    catch
                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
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
                    SearchResult  = objWS_ProductionPlanning.PP_MDownloadInformation_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation, objLogin_Information.LoginReferenceID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_MDownloadInformation_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation, objLogin_Information.LoginReferenceID, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_MDownloadInformation_DataSet"] = Sql_MyDataSet;
                    Session["PP_MDownloadInformation_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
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
                    Sql_MyDataSet = (DataSet)Session["PP_MDownloadInformation_DataSet"];

                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows.Count;
                    int varDeletedDownloadInformationID = Convert.ToInt32(Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[(int)ViewState["DataSet_RowCounter"]]["DownloadInformationID"].ToString());

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_MDownloadInformation_Delete(varDeletedDownloadInformationID, objLogin_Information.LoginReferenceID);

                        //$$$ If delete from databaseLH is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["PP_MDownloadInformation_DataSet"] = Sql_MyDataSet;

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
                catch
                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
                if (((varMoveToRecordCounter + 1) <= (Session["PP_MDownloadInformation_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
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
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }


        #region Grid Related code

        protected void grdFilesInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MDownloadInformation_Detail"];

                for (int i = 0; i < grdFilesInformation.Items.Count; i++)
                {
                    BL_Common.Form_Common_Method.Set_Edit_Delete_Column(grdFilesInformation, (Session["PP_MDownloadInformation_Detail"] as DataSet).Tables[0], pconst_grdFilesInformation_Edit, pconst_grdFilesInformation_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdFilesInformation_PageIndexChanged(object source, Telerik.Web.UI.GridPageChangedEventArgs e)
        {
            if ((grdFilesInformation.EditItems.Count != 0) || (grdFilesInformation.MasterTableView.IsItemInserted == true))
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString();
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdFilesInformation.Rebind();
        }

        protected void grdFilesInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdFilesInformation.DataSource = (DataSet)Session["PP_MDownloadInformation_Detail"];
            }
        }

        protected void grdFilesInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdFilesInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdFilesInformation, e, BL_Common.Common.Enum_SoftwareComponent.Administrator);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdFilesInformation);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Button btnUpload = (Button)item[pconst_grdFilesInformation_Upload].FindControl("btnUpload");
                btnUpload.Attributes.Add("onclick", "Open_ImageDetailWindow(" + e.Item.ItemIndex + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation)+ ")");

                if ((item[pconst_grdFilesInformation_ImageAvailable].Controls[0] as CheckBox).Checked)
                {
                    (item[pconst_grdFilesInformation_ImageAvailable].Controls[0] as CheckBox).Enabled = true;
                }
                else
                {
                    (item[pconst_grdFilesInformation_ImageAvailable].Controls[0] as CheckBox).Enabled = false;
                }
                (item[pconst_grdFilesInformation_FileSize].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdFilesInformation_FileSize].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

               
            }

            if (e.Item is GridCommandItem)
            {
                 hdfItemCommandLabelName.Value = pconst_grdFilesInformation_FileName + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void btnView_Click(object sender, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["PP_MDownloadInformation_Detail"] as DataSet;
            
            int varRowIndex = Convert.ToInt32(ViewState["grdFiles_RowIndex"]);

            if (varRowIndex != -1)
            {
                byte[] ImageArray = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[varRowIndex][pconst_grdFilesInformation_ScanImage] as byte[];
                string FileName = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[varRowIndex][pconst_grdFilesInformation_ColIndex_FileName].ToString();
                Session["ImageArray"] = ImageArray;
                //ScriptManager.RegisterStartupScript(Page, GetType(), "New Windo", "window.open('../General/pg_General_UDownloadSupport.aspx?image="+image+"')", true);                
                Response.Redirect("../General/pg_General_UDownloadSupport.aspx?image=" + ImageArray + "&filename=" + FileName + "");
            }
            else
            {
                ajxmngr.Alert((Session["PP_MDownloadInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
            }
        }
        
        protected void grdFilesInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Button btnView = (Button)item[pconst_grdFilesInformation_View].FindControl("btnView");
                btnView.Click += new EventHandler(btnView_Click);
                ViewState["grdFiles_RowIndex"] = e.Item.ItemIndex;

            }
        }
       
        protected void grdFilesInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
           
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
                Session["PP_MDownloadInformation_Detail"] = null;
                Session["PP_MDownloadInformation_Detail"] = (Session["PP_MDownloadInformation_Detail_Original"] as DataSet).Copy();
            }

            if (e.CommandName == RadGrid.EditCommandName)
            {
                Session["ScanImage"] = (Session["PP_MDownloadInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[e.Item.ItemIndex][pconst_grdFilesInformation_ScanImage] as byte[];
                Session["ImageName"] = (Session["PP_MDownloadInformation_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_MDownloadInformationDetail].Rows[e.Item.ItemIndex][pconst_grdFilesInformation_ColIndex_FileName];
               
            }

            if (e.CommandName == RadGrid.InitInsertCommandName)
            {
                Session["ScanImage"] = null;
                Session["ImageName"] = null;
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

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MDownloadInformation_Detail"];
                }

                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdFilesInformation.EditItems.Count != 0) || (grdFilesInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MDownloadInformation_Detail"];

                   
                    ViewState["IsInitInsertMode"] = true;
                }
            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdFilesInformation_FileDescription)
                {
                    ajxmngr.Alert((Session["PP_MDownloadInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdFilesInformation, varItemIndex, pconst_grdFilesInformation_FileDescription);
                }

               
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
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
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MDownloadInformation_Detail"];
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
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            //Session["ScanImage"] = (grdFilesInformation.Items[e.Item.ItemIndex][pconst_grdFilesInformation_ScanImage]).;
                           
                            ViewState["Detail_Info_Changed"] = true;
                            if (Session["ScanImage"] != null && Session["ImageName"] != null)
                            {
                                DataSet_Row[pconst_grdFilesInformation_ColIndex_ScanImage] = Session["ScanImage"] as byte[];
                                DataSet_Row[pconst_grdFilesInformation_ColIndex_FileName] = Session["ImageName"];
                                DataSet_Row[pconst_grdFilesInformation_FileSize] = (Session["ScanImage"] as byte[]).Length;
                                DataSet_Row[pconst_grdFilesInformation_ImageAvailable] = true;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdFilesInformation_ColIndex_ScanImage] = Session["ScanImage"];
                                DataSet_Row[pconst_grdFilesInformation_ColIndex_FileName] = "";
                                DataSet_Row[pconst_grdFilesInformation_FileSize] = 0;
                                DataSet_Row[pconst_grdFilesInformation_ImageAvailable] = false;
                                e.Canceled = true;
                                
                                ajxmngr.Alert((Session["PP_MDownloadInformation_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                            }
                            if (e.Canceled == false)
                            {

                                if (e.Item.OwnerTableView.IsItemInserted)
                                {
                                    DataSet_Row[pconst_grdFilesInformation_Delete] = false;
                                    DataSet_Row[pconst_grdFilesInformation_DownloadInformationDetailID] = 0;

                                    SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                    Session["PP_MDownloadInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                                    Session["ScanImage"] = null;
                                    Session["ImageName"] = null;
                                    grdFilesInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdFilesInformation_Edit] = true;
                                    Session["PP_MDownloadInformation_Detail"] = SQL_MyDataSet_Detail_Information;
                                    Session["ScanImage"] = null;
                                    Session["ImageName"] = null;
                                }
                                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdFilesInformation.Items.Count + " );", true);
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {

                    ViewState["Detail_Info_Changed"] = true;
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MDownloadInformation_Detail"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdFilesInformation.CurrentPageIndex * grdFilesInformation.PageSize) + e.Item.ItemIndex][pconst_grdFilesInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdFilesInformation.CurrentPageIndex * grdFilesInformation.PageSize) + e.Item.ItemIndex][pconst_grdFilesInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdFilesInformation.CurrentPageIndex * grdFilesInformation.PageSize) + e.Item.ItemIndex][pconst_grdFilesInformation_Delete].ToString()));
                    Session["PP_MDownloadInformation_Detail"] = SQL_MyDataSet_Detail_Information;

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


        //protected void btnAttach_Click(object sender, EventArgs e)
        //{
        //    int varRowIndex = Convert.ToInt32(ViewState["grdFiles_RowIndex"]);

        //    Session["ScanImage"] = (grdFilesInformation.Items[varRowIndex]["view1"].Controls[0].FindControl("fuFile") as RadUpload).UploadedFiles[0];
        //    //Session["ImageName"] = (grdFilesInformation.Items[varRowIndex]["view1"].Controls[0].FindControl("fuFile") as RadUpload).FileName;
        //}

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MDownloadInformation:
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
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

    }
}

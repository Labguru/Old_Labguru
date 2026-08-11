using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using Telerik.Web.UI;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TComments : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TComments = 0;
                
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        const string pconst_grdCommentsDetail_Edit = "Edit";
        const string pconst_grdCommentsDetail_Delete = "Delete";
        const string pconst_grdCommentsDetail_CommentID = "CommentID";
        const string pconst_grdCommentsDetail_ModuleReferenceID = "ModuleReferenceID";
        const string pconst_grdCommentsDetail_ModuleID = "ModuleID";
        const string pconst_grdCommentsDetail_ModuleSoftwareSubComponentID = "ModuleSoftwareSubComponentID";
        const string pconst_grdCommentsDetail_JobEntryID = "JobEntryID";
        const string pconst_grdCommentsDetail_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdCommentsDetail_JobEntryNo = "JobEntryNo";
        const string pconst_grdCommentsDetail_ProductID = "ProductID";
        const string pconst_grdCommentsDetail_ProductCode = "ProductCode";
        const string pconst_grdCommentsDetail_Product = "Product";
        const string pconst_grdCommentsDetail_JobDesignID = "JobDesignID";
        const string pconst_grdCommentsDetail_JobDesignCode = "JobDesignCode@";
        const string pconst_grdCommentsDetail_JobDesign = "JobDesign";
        const string pconst_grdCommentsDetail_Comment = "Comment#";
        const string pconst_grdCommentsDetail_Comment1 = "Comment1";
        const string pconst_grdCommentsDetail_CommentDate = "CommentDate#";
        const string pconst_grdCommentsDetail_Createdby = "Createdby";
        const string pconst_grdCommentsDetail_CreationDate = "CreationDate";
        const string pconst_grdCommentsDetail_ModifyBy = "ModifyBy";
        const string pconst_grdCommentsDetail_ModificationDate = "ModificationDate";

        const string pconst_grdCommentsDetail_Comm = "Comment";
        const string pconst_grdCommentsDetail_Comm1 = "Comment1";
        const string pconst_grdCommentsDetail_JobDesignCd = "JobDesignCode";
        const string pconst_grdCommentsDetail_ProductCd = "ProductCode";

        const int pconst_grdCommentsDetail_ColIndex_Edit = 0;
        const int pconst_grdCommentsDetail_ColIndex_Delete = 1;
        const int pconst_grdCommentsDetail_ColIndex_CommentID = 2;
        const int pconst_grdCommentsDetail_ColIndex_ModuleReferenceID = 3;
        const int pconst_grdCommentsDetail_ColIndex_ModuleID = 4;
        const int pconst_grdCommentsDetail_ColIndex_ModuleSoftwareSubComponentID = 5;
        const int pconst_grdCommentsDetail_ColIndex_JobEntryID = 6;
        const int pconst_grdCommentsDetail_ColIndex_JobEntryReferenceID = 7;
        const int pconst_grdCommentsDetail_ColIndex_JobEntryNo = 8;
        const int pconst_grdCommentsDetail_ColIndex_CommentDate = 9;
        const int pconst_grdCommentsDetail_ColIndex_Comment = 10;
        const int pconst_grdCommentsDetail_ColIndex_Comment1 = 11;
        const int pconst_grdCommentsDetail_ColIndex_ProductID = 12;
        const int pconst_grdCommentsDetail_ColIndex_ProductCode = 13;
        const int pconst_grdCommentsDetail_ColIndex_Product = 14;
        const int pconst_grdCommentsDetail_ColIndex_JobDesignID = 15;
        const int pconst_grdCommentsDetail_ColIndex_JobDesignCode = 16;
        const int pconst_grdCommentsDetail_ColIndex_JobDesign = 17;
        
        
        const int pconst_grdCommentsDetail_ColIndex_Createdby = 18;
        const int pconst_grdCommentsDetail_ColIndex_CreationDate = 19;
        const int pconst_grdCommentsDetail_ColIndex_ModifyBy = 20;
        const int pconst_grdCommentsDetail_ColIndex_ModificationDate = 21;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvImpressionNo.ErrorMessage = ((ViewState["Comments_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());                
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                Session["PP_TComments_DataAdapter"] = null;
                Session["PP_TComments_Detail"] = null;
                cmbImpressionNo.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["OrganizationUnitID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                ViewState["CommentID"] = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["CommentID"]), true);
                hdfCustomer.Value = "";
                txtCustomer.Text = "";
                txtCustomerDescription.Text = "";
                ajxmngr.FocusControl(cmbImpressionNo.ClientID+"_Input");
                cmbImpressionNo.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                hdfSearchComponent.Value = "";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion                        

        #region Fill_Combo
        private void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbImpressionNo, BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Common_Material_Info, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, Convert.ToInt32(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToString(ViewState["JobEntryID"]),true);
        }

        #endregion  

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)(Session["PP_TComments_Detail"]);

            try
            {
                if ((grdCommentsDetail.EditItems.Count != 0) || (grdCommentsDetail.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    grdCommentsDetail.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["PP_TComments_Detail"] as DataSet).Tables[0], pconst_grdCommentsDetail_CommentID, pconst_grdCommentsDetail_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    grdCommentsDetail.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdCommentsDetail,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["PP_TComments_Detail"] as DataSet).Tables[0], pconst_grdCommentsDetail_ColIndex_ModuleReferenceID, pconst_grdCommentsDetail_ColIndex_Delete, false, pconst_grdCommentsDetail_ColIndex_ProductID, pconst_grdCommentsDetail_ColIndex_JobDesignID, pconst_grdCommentsDetail_ColIndex_Comment, pconst_grdCommentsDetail_ColIndex_CommentDate) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    grdCommentsDetail.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }                
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                ajxmngr.FocusControl(cmbImpressionNo.ClientID + "_Input");
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion        

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["Comments_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["Comments_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, true);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString()); ;
                throw ex;
            }
        }

        #endregion        

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet
           (
               int varReferenceID,
               int varCommentID,
               bool varFromClearScreen
           )
        {
            try
            {
                if (Search_Detail_Information(varReferenceID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdCommentsDetail.DataSource = (DataSet)Session["PP_TComments_Detail"];
                    grdCommentsDetail.VirtualItemCount = (Session["PP_TComments_Detail"] as DataSet).Tables[0].Rows.Count;

                    grdCommentsDetail.CurrentPageIndex = 0;
                    grdCommentsDetail.DataBind();
                }
            }
            catch
            {
                ajxmngr.FocusControl(cmbImpressionNo.ClientID + "_Input");
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information
            (
                int varReferenceID,
                bool varFromClearScreen
            )
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdCommentsDetail);
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdCommentsDetail);
                    Session["PP_TComments_Detail"] = SQL_MyDataSet_Detail_Information.Copy();
                    Session["PP_TComments_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning= new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TComments_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(cmbImpressionNo.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType ? "" : cmbImpressionNo.SelectedValue), Convert.ToInt32(ViewState["JobEntryReferenceID"]), 0, 0,"",out SQL_MyDataAdapter);
                    Session["PP_TComments_DataAdapter"] = SQL_MyDataAdapter;
                    Session["PP_TComments_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TComments_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch
            {
                ajxmngr.FocusControl(cmbImpressionNo.ClientID + "_Input");
                returnVal = BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
            return returnVal;
        }

        #endregion

        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TComments_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[e.Item.ItemIndex];
                    }

                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(e.Item.ItemIndex, varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdCommentsDetail_Delete] = false;
                                DataSet_Row[pconst_grdCommentsDetail_CommentID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows.Add(DataSet_Row);

                                Session["PP_TComments_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdCommentsDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdCommentsDetail_Edit] = true;
                                Session["PP_TComments_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCommentsDetail.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_TComments_Detail"];
                    ViewState["Item_Deleted"] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[(grdCommentsDetail.CurrentPageIndex * grdCommentsDetail.PageSize) + e.Item.ItemIndex][pconst_grdCommentsDetail_Delete]);
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[(grdCommentsDetail.CurrentPageIndex * grdCommentsDetail.PageSize) + e.Item.ItemIndex][pconst_grdCommentsDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[(grdCommentsDetail.CurrentPageIndex * grdCommentsDetail.PageSize) + e.Item.ItemIndex][pconst_grdCommentsDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TComments].Rows[(grdCommentsDetail.CurrentPageIndex * grdCommentsDetail.PageSize) + e.Item.ItemIndex][pconst_grdCommentsDetail_Delete].ToString()));
                    Session["PP_TComments_Detail"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch
            {
                ajxmngr.FocusControl(cmbImpressionNo.ClientID + "_Input");
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column(int varItemIndex, string varColumnUniqueName)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (varColumnUniqueName == pconst_grdCommentsDetail_Comment1)
                    {
                        ajxmngr.Alert((ViewState["Comments_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCommentsDetail, varItemIndex, pconst_grdCommentsDetail_Comment);
                    }
                }
                else
                {
                    if (varColumnUniqueName == pconst_grdCommentsDetail_Comment)
                    {
                        ajxmngr.Alert((ViewState["Comments_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCommentsDetail, varItemIndex, pconst_grdCommentsDetail_Comment);
                    }
                }

                
                if (varColumnUniqueName == pconst_grdCommentsDetail_CommentDate)
                {
                    ajxmngr.Alert((ViewState["Comments_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCommentsDetail, varItemIndex, pconst_grdCommentsDetail_CommentDate);
                }
            }
            catch
            {
                ajxmngr.FocusControl(cmbImpressionNo.ClientID + "_Input");
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        private void Update_Comments_Dataset(int varJobEntryID,string varJobEntryNo)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (Session["PP_TComments_DataSet"] as DataSet);
            try
            {
                int testold = Convert.ToInt32(ViewState["OldJobEntryReferenceID"]);
                int testnew = Convert.ToInt32(ViewState["NewJobEntryReferenceID"]);
                Session["PP_TComments_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        private void Set_Values_In_Controls_From_DataSet(bool IsPageLoad)
        {
            //******** Set Value in Customer and Customer code
            ViewState["JobEntryReferenceID"] = (cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text;
            hdfCustomer.Value = (cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerID") as Label).Text;
            txtCustomer.Text = (cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerCode") as Label).Text;
            txtCustomerDescription.Text = (cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblCustomerDesc") as Label).Text;
            ViewState["ImageButtonClicked"] = false;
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["Comments_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;                    
                    ViewState["ModuleReferenceID"] = Request.QueryString["ModuleReferenceID"];                    
                    ViewState["ModuleSoftwareSubComponentID"] = Request.QueryString["ModuleSoftwareSubComponentID"];
                    ViewState["ModuleID"] = Request.QueryString["ModuleID"];
                    ViewState["JobEntryID"] = Request.QueryString["JobEntryID"];
                    ViewState["JobEntryReferenceID"] = Request.QueryString["JobEntryReferenceID"];
                    ViewState["OrganizationUnitID"] = Request.QueryString["OrganizationUnitID"];
                    string varOrganizationUnitId = Request.QueryString["OrganizationUnitID"];
                    ViewState["CommentID"] = 0;
                    ViewState["ProductID"] = "";
                    ViewState["Set_Edit_Delete_Column"] = true;

                    BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments, hlnkHelp);
                    Set_Operation_Button();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["CommentID"]), true);

                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        grdCommentsDetail.Columns[pconst_grdCommentsDetail_ColIndex_Comment1].Visible = true;
                    }
                    else
                    {
                        grdCommentsDetail.Columns[pconst_grdCommentsDetail_ColIndex_Comment1].Visible = false;
                    }

                    Fill_Combo();
                    Set_Validator_Error_Message();
                    if (cmbImpressionNo.Items.Count > 0)
                    {
                        ViewState["OldJobEntryReferenceID"] = Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text);
                        Set_Values_In_Controls_From_DataSet(true);
                    }
                    ajxmngr.FocusControl(cmbImpressionNo.ClientID + "_Input");
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    ajxmngr.FocusControl(cmbImpressionNo.ClientID + "_Input");
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;
                int varCommentID;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    //$$$ If Screen is in edit mode then update record   

                    DataSet Sql_MyDataSet = new DataSet();
                    Sql_MyDataSet = (DataSet)Session["PP_TComments_DataSet"];

                    int varJobEntryReferenceID = Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text);
                    //*** Screen wise changes for parameters                    
                    varError_Number = objWS_ProductionPlanning.PP_TComments_Save_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments, Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["ModuleID"]), Convert.ToInt16(ViewState["ModuleSoftwareSubComponentID"]), Convert.ToInt32(cmbImpressionNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbImpressionNo.SelectedValue), Convert.ToInt32(ViewState["JobEntryReferenceID"]), objLogin_Information.LoginUserID, objLogin_Information.LoginUserID,objLogin_Information.LoginRoleTypeID, out varCommentID, (Session["PP_TComments_Detail"] as DataSet), (Session["PP_TComments_Detail"] as DataSet));
                    Sql_MyDataSet = null;

                    //$$$ If update into database is sucessful
                    if (varError_Number == 0)
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["CommentID"]), false);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    ajxmngr.FocusControl(cmbImpressionNo.ClientID+ "_Input");
                }

                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }       
        }
       
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                ajxmngr.FocusControl(cmbImpressionNo.ClientID + "_Input");
            }
        }

        protected void cmbImpressionNo_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (cmbImpressionNo.SelectedValue != "" && cmbImpressionNo.SelectedValue !=BL_Common.Common.Const_Zero_Value_In_String_DataType)
            {
                ViewState["NewJobEntryReferenceID"] = Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text);
                Update_Comments_Dataset(Convert.ToInt32(e.OldValue), e.OldText);
                Set_Values_In_Controls_From_DataSet(false);
                ViewState["OldJobEntryReferenceID"] = ViewState["NewJobEntryReferenceID"];
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["ModuleReferenceID"]), Convert.ToInt32(ViewState["CommentID"]), false);
              
            }
            else
            {
                Set_Values_In_Controls_From_DataSet(false);
                Set_Grid_Value_From_DataSet(0, 0, true);
            }
        }
        
        //Search_Component
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdCommentsDetail.ID)
                                                {
                                                    if (varSearchComponent_Grid[2] == grdCommentsDetail.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCommentsDetail_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdCommentsDetail_JobEntryNo
                                                            || varSearchComponent[2].ToString() == pconst_grdCommentsDetail_ProductCode
                                                            || varSearchComponent[2].ToString() == pconst_grdCommentsDetail_JobDesignCode)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobEntryID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobEntryReferenceID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobEntryNo].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_Product].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox);
                                                            varControlArrayList.Add(null);
                                                            varControlArrayList.Add(null);

                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            Session["grdCommentsDetail_Row"] = null;
                                                            hdfSearchComponent.Value = "";
                                                        }
                                                        Session["grdCommentsDetail_Row"] = null;
                                                    }

                                                }
                                            }

                                        }
                                        break;
                                }
                               
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                                hdfSearchComponent.Value = "";
                            }
                        }
                    }
                    break;

            }
        }

        protected void grdCommentsDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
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
                Session["PP_TComments_Detail"] = null;
                Session["PP_TComments_Detail"] = (Session["PP_TComments_Detail_Original"] as DataSet).Copy();
               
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
                    if ((grdCommentsDetail.EditItems.Count != 0) || (grdCommentsDetail.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }

                    if (cmbImpressionNo.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["Comments_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbImpressionNo); 
                    }
                }

            }
        }   

        protected void grdCommentsDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCommentsDetail_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {                   
                    ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobdesign_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCommentsDetail_JobDesignCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCommentsDetail.ID);
                   
                }
                else
                {                  
                    ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobdesign_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCommentsDetail_JobDesign.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCommentsDetail.ID);                    
                }
                ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProduct_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCommentsDetail_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCommentsDetail.ID);
            }
        }

        protected void txtProduct_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCommentsDetail_ProductCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments, (byte)objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblJobEntryID") as Label).Text), Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text), 0, 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct), "", (sender as TextBox).Text, 0, false, true);
            (varGridEditableItem[pconst_grdCommentsDetail_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ProductID"].ToString();
            (varGridEditableItem[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).Text = My_DataRow["ProductCode"].ToString();
            (varGridEditableItem[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).Text = My_DataRow["Product"].ToString();
            ViewState["ProductID"] = My_DataRow["ProductID"].ToString();
        }

        protected void txtJobdesign_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.JobEntry_ModuleWise, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCommentsDetail_JobDesignCode.ToString()), out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_TComments, Convert.ToByte(objLogin_Information.OrganizationLanguageID), objLogin_Information.LoginLanguageID, objLogin_Information.LoginRoleTypeID, 0, objLogin_Information.LoginUserID, objLogin_Information.LoginReferenceID, 0, Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblJobEntryID") as Label).Text), Convert.ToInt32((cmbImpressionNo.Items[cmbImpressionNo.SelectedIndex].FindControl("lblReferenceID") as Label).Text), Convert.ToInt32((varGridEditableItem[pconst_grdCommentsDetail_ProductID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (varGridEditableItem[pconst_grdCommentsDetail_ProductID].Controls[0] as RadNumericTextBox).Text), 0, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign), "", (sender as TextBox).Text, 0, false, true);
            (varGridEditableItem[pconst_grdCommentsDetail_JobDesignID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobDesignID"].ToString();
            (varGridEditableItem[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).Text = My_DataRow["JobDesignCode"].ToString();
            (varGridEditableItem[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).Text = My_DataRow["JobDesign"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;

        }

        protected void grdCommentsDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdCommentsDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCommentsDetail, e, BL_Common.Common.Enum_SoftwareComponent.Finance);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                //multilanguage                
                if (Convert.ToInt32((item[pconst_grdCommentsDetail_CommentID].Controls[0] as RadNumericTextBox).Text == "" ? "0" : (item[pconst_grdCommentsDetail_CommentID].Controls[0] as RadNumericTextBox).Text) != 0)
                {
                    (item[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;

                    (item[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    (item[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).ReadOnly = true;
                    (item[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCommentsDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdCommentsDetail_CommentDate].Controls[0] as RadDatePicker), (item[pconst_grdCommentsDetail_Comment].Controls[0] as TextBox));
                }
                else
                {
                    (item[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.NotSet;
                    (item[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdCommentsDetail_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.NotSet;

                    (item[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox).BorderStyle = BorderStyle.NotSet;
                    (item[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).ReadOnly = false;
                    (item[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox).BorderStyle = BorderStyle.NotSet;

                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCommentsDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdCommentsDetail_CommentDate].Controls[0] as RadDatePicker), (item[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox));
                }

                if ((item[pconst_grdCommentsDetail_CommentDate].Controls[0] as RadDatePicker).SelectedDate == null)
                {
                    (item[pconst_grdCommentsDetail_CommentDate].Controls[0] as RadDatePicker).SelectedDate = objLogin_Information.ServerDate;
                }

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                {
                    grdCommentsDetail.Columns[pconst_grdCommentsDetail_ColIndex_Comment].UniqueName = pconst_grdCommentsDetail_Comment;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCommentsDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdCommentsDetail_CommentDate].Controls[0] as RadDatePicker), (item[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox));
                }
                else
                {
                    grdCommentsDetail.Columns[pconst_grdCommentsDetail_ColIndex_Comment1].UniqueName = pconst_grdCommentsDetail_Comment1;
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCommentsDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdCommentsDetail_CommentDate].Controls[0] as RadDatePicker), (item[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox));
                }
               
            }           

        }

        protected void grdCommentsDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCommentsDetail.DataSource = (DataSet)Session["PP_TComments_Detail"];
            }
        }

        protected void grdCommentsDetail_PageIndexChanged(object source, Telerik.Web.UI.GridPageChangedEventArgs e)
        {
            if ((grdCommentsDetail.EditItems.Count != 0) || (grdCommentsDetail.MasterTableView.IsItemInserted == true))
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString();
                e.Canceled = true;
                return;
            }

            ViewState["Set_Edit_Delete_Column"] = true;
            grdCommentsDetail.Rebind();
        }

        protected void grdCommentsDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdCommentsDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCommentsDetail, (Session["PP_TComments_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TComments], pconst_grdCommentsDetail_Edit, pconst_grdCommentsDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCommentsDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtProduct_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_ProductCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtProduct_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_Product].Controls[0] as TextBox), e);
                    }
                }

                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCommentsDetail_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtJobdesign_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesignCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtJobdesign_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCommentsDetail_JobDesign].Controls[0] as TextBox), e);
                    }
                }   
            }
        }
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode

                Session["PP_TComments_Detail"] = (Session["PP_TComments_Detail_Original"] as DataSet);
                grdCommentsDetail.Rebind();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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

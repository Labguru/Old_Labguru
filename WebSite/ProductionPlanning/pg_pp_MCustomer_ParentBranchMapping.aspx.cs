using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using System.Data;
using System.Collections;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MCustomer_ParentBranchMapping : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_parentbrnchmap = 0;
        const byte pconstDataSet_Table_parentbrnchmap_Detail = 0;

        //Grid New Code
        //*** Changes required grid column uniquename constants
        const string pconst_grdParentBranchMapping_Select = "Select";
        const string pconst_grdParentBranchMapping_CustomerID = "CustomerID";
        const string pconst_grdParentBranchMapping_CustomerBranchID = "CustomerBranchID";
        const string pconst_grdParentBranchMapping_CutomerBranchCode = "CustomerBranchCode";
        const string pconst_grdParentBranchMapping_CutomerBranch = "CustomerBranch";
        const string pconst_grdParentBranchMapping_CreatedBy = "CreatedBy";
        const string pconst_grdParentBranchMapping_CreationDate = "CreationDate";

        const int pconst_grdParentBranchMapping_ColIndex_Select = 0;
        const int pconst_grdParentBranchMapping_ColIndex_CustomerID = 1;
        const int pconst_grdParentBranchMapping_ColIndex_CustomerBranchID = 2;
        const int pconst_grdParentBranchMapping_ColIndex_CutomerBranchCode = 3;
        const int pconst_grdParentBranchMapping_ColIndex_CutomerBranch = 4;
        const int pconst_grdParentBranchMapping_ColIndex_CreatedBy = 5;
        const int pconst_grdParentBranchMapping_ColIndex_CreationDate = 6;

        //New Added Code

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
       
        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = (ViewState["PP_MParentBranchMapping_Initialinfo_DataSet"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MParentBranchMapping_Initialinfo_DataSet"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MParentBranchMapping_Initialinfo_DataSet"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToBoolean(ViewState["ScreenInEditMode"]), false, pnlOperationButton, false);

            }
            catch (Exception ex)
            {

                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        //#region Update_Into_DataSet

        //protected bool Update_Into_DataSet()
        //{
        //    bool varReturnVal = true;
        //    DataSet Sql_MyDataSet = new DataSet();
        //    try
        //    {
        //        Sql_MyDataSet = (DataSet)Session["PP_MParent_BranchMapping_DataSet"];
        //        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

        //        //*** Screen wise changes
        //        if ((bool)ViewState["AutomaticNumberingSystem"] == false)
        //        {
        //            Sql_MyDataSet.Tables[pconstDataSet_Table_parentbrnchmap].Rows[pvarDataSet_RowCounter]["Code"] = txtClientCode.Text.Trim();
        //        }
        //        Sql_MyDataSet.Tables[pconstDataSet_Table_parentbrnchmap].Rows[pvarDataSet_RowCounter]["Description"] = txtClientdescription.Text.Trim();
        //        //*** Screen wise changes

        //        Sql_MyDataSet.AcceptChanges();
        //        Session["PP_MParent_BranchMapping_DataSet"] = Sql_MyDataSet;
        //    }
        //    catch
        //    {
        //        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
        //        varReturnVal = false;
        //    }
        //    finally
        //    {
        //        Sql_MyDataSet = null;
        //    }

        //    return varReturnVal;
        //}

        //#endregion

        #region Search_Detail_Information

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varCustomerID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                //*** Screen wise changes for parameter
                SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MCustomer_ParentBranchMapping_Search(objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfparentcode.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfparentcode.Value), varCustomerID);
                Session["PP_MParentBranchMapping_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;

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
                    grdParentBranchMapping.DataSource = (Session["PP_MParentBranchMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_parentbrnchmap_Detail];
                    grdParentBranchMapping.VirtualItemCount = (Session["PP_MParentBranchMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_parentbrnchmap_Detail].Rows.Count;
                    
                    grdParentBranchMapping.DataBind();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    if (varCustomerID != 0 && grdParentBranchMapping.VirtualItemCount != 0)
                    {
                        if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["PP_MParentBranchMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_parentbrnchmap_Detail], pconst_grdParentBranchMapping_Select) == false)
                        {
                            ViewState["ScreenInEditMode"] = false;
                        }
                        else
                        {
                            ViewState["ScreenInEditMode"] = true;
                        }
                    }
                    ViewState["ParentBranchInformation_Edit_Row"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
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
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MParentBranchMapping_Detail_DataSet"];

                for (int i = 0; i < grdParentBranchMapping.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_parentbrnchmap_Detail].Rows[i][pconst_grdParentBranchMapping_Select] = (grdParentBranchMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                Session["PP_MParentBranchMapping_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        protected void grdParentBranchMapping_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdParentBranchMapping_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdParentBranchMapping.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdParentBranchMapping.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }

        private void SetSelectColumn()
        {
            // for applicable to 
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["PP_MParentBranchMapping_Detail_DataSet"] as DataSet;
            for (int i = 0; i < grdParentBranchMapping.MasterTableView.Items.Count; i++)
            {
                (grdParentBranchMapping.Items[i]["CheckBoxTemplateColumn"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdParentBranchMapping_Select]);

            }
        }

        #region Delete_From_DataSet

        protected bool Delete_From_DataSet(DataSet Sql_MyDataSet)
        {
            bool varReturnVal = true;
            try
            {
                Sql_MyDataSet.Tables[pconstDataSet_Table_parentbrnchmap].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])].Delete();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["PP_MParentBranchMapping_Detail_DataSet"] as DataSet).Tables[pconstDataSet_Table_parentbrnchmap_Detail], pconst_grdParentBranchMapping_Select) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdParentBranchMapping);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            try
            {
                //*** Screen wise changes
                txtClientCode.Text = "";
                txtClientdescription.Text = "";
                //*** Screen wise changes

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                Session["PP_MReason_DataAdapter"] = null;
                Session["PP_MReason_DataSet"] = null;

                int varCustomerID = 0;
                Set_Grid_Value_From_DataSet(varCustomerID);


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtClientCode, txtClientCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_ParentBranchMapping, hlnkHelp);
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
                    hdfClientcode.Value = Request.QueryString["ModuleID"].ToString();
                    hdfparentcode.Value = Request.QueryString["ParentCustomerID"].ToString();
                    txtParentCode.Text = Request.QueryString["ParentCode"].ToString();
                    txtParentDescription.Text = Request.QueryString["ParentDescription"].ToString();
                    txtClientCode.Text = Request.QueryString["CustomerCode"].ToString();
                    txtClientdescription.Text = Request.QueryString["CustomerName"].ToString();

                    ViewState["ParentBranchInformation_Edit_Row"] = true;

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_ParentBranchMapping, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MParentBranchMapping_Initialinfo_DataSet"] = SQL_MyScreenInitialInformation_DataSet;


                    ViewState["ScreenInEditMode"] = false;
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdParentBranchMapping, null);
                    Set_Validator_Error_Message();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfClientcode.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfClientcode.Value));
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtClientCode);

                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtClientCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void grdParentBranchMapping_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["ParentBranchInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdParentBranchMapping.Items.Count; i++)
                {
                    grdParentBranchMapping.Items[i].Edit = true;
                }
                grdParentBranchMapping.Rebind();
                SetSelectColumn();
                ViewState["ParentBranchInformation_Edit_Row"] = false;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if ((Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful) && (Session["PP_MParentBranchMapping_Detail_DataSet"] != null))
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                        objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        int varError_Number = 0;

                        try
                        {

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_MCustomer_ParentBranchMapping_SaveDetailInformation(Convert.ToInt32(hdfClientcode.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfClientcode.Value), objLogin_Information.LoginUserID, (Session["PP_MParentBranchMapping_Detail_DataSet"] as DataSet));

                            //$$$ If save into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If update suceesful then search for detail information again.
                                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfClientcode.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfClientcode.Value));
                                Set_Operation_Button();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtClientCode);
                            }
                            //$$$ If update into dataset is not sucessful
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
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtClientCode);
                            }
                        }
                        //$$$ If update into database is not sucessful
                        catch
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtClientCode);
                        }
                        finally
                        {
                            objWS_ProductionPlanning = null;
                        }
                    }
                }
            }
        }

        protected void txtClientCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtClientCode.Text, false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtClientCode.ID, out My_DataRow,
            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer),
            objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, "", txtClientCode.Text.Trim(), 0, Convert.ToInt32(hdfparentcode.Value.Trim() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfparentcode.Value), 0, 0, 0, 0, objLogin_Information.NullDate, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, "", "","",0, true);

            ViewState["ImageButtonClicked"] = false;
            hdfClientcode.Value = My_DataRow["ID"].ToString();
            txtClientCode.Text = My_DataRow["Code"].ToString();
            txtClientdescription.Text = My_DataRow["Description"].ToString();
            Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfClientcode.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfClientcode.Value));
            Set_Operation_Button();
            if (My_DataRow["Code"].ToString() != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdParentBranchMapping);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtClientCode);
            }
        }

        protected void imgbtnCode_Click(object sender, ImageClickEventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtClientCode_TextChanged(sender, e);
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
                int varCustomerBranchID = 0;
                try
                {

                    //*** Screen wise changes for parameter
                    varError_Number = objWS_ProductionPlanning.PP_MCustomer_ParentBranchMapping_Delete(Convert.ToInt32(hdfClientcode.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfClientcode.Value), varCustomerBranchID);

                    //$$$ If delete from database is successful
                    if (varError_Number == 0)
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();


                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtClientCode);

                    }
                    //$$$ If delete from database is not successful
                    else
                    {
                        if (varError_Number == BL_Common.Common.Const_Foreign_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteKey]["Description"].ToString());
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                        }
                    }

                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtClientCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            //Exit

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_ParentBranchMapping);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer:
                                    {
                                        if (varSearchComponent[2].ToString() == txtClientCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfClientcode);
                                            varControlArrayList.Add(txtClientCode);
                                            varControlArrayList.Add(txtClientdescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                            if (hdfClientcode.Value != "" && hdfparentcode.Value != "")
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                Set_Grid_Value_From_DataSet(Convert.ToInt32(hdfClientcode.Value));
                                            }
                                        }
                                        else
                                        {
                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtClientCode);
                                        }
                                    }
                                    break;

                            }
                        }
                        break;
                    }
            }
        }
    }
}
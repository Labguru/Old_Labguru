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

namespace DentaSoft.Account
{
    public partial class pg_fi_acc_MCreditNoteCategory : System.Web.UI.Page
    {
        //*** Replace pg_fi_acc_MCreditNoteCategory With the your table name
        //*** Replace WS_ProductionPlanning With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_fi_acc_MCreditNoteCategory = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        //WS_MetaCube.WS_Logistic objWS_Logistic;
        WS_DentaSoft.WS_Common objWS_Common;
        WS_DentaSoft.WS_Reports objWS_Report;
        WS_DentaSoft.WS_General objWS_General;
        WS_DentaSoft.WS_TicketManagement objWS_TicketManagement;
        int pvarDataSet_RowCounter;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                //*** Screen wise changes
                rqfvCode.ErrorMessage = "Please Provide Code";
                rqfvDescription.ErrorMessage = "Please Provide Description";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button((Session["fi_acc_MCreditNoteCategory_DataSet"] == null ? null : (Session["fi_acc_MCreditNoteCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["fi_acc_MCreditNoteCategory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["fi_acc_MCreditNoteCategory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                ViewState["CategoryID"] = (Session["fi_acc_MCreditNoteCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["CategoryID"].ToString();
                txtCode.Text = (Session["fi_acc_MCreditNoteCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (Session["fi_acc_MCreditNoteCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                hdfCategoryID.Value = (Session["fi_acc_MCreditNoteCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["CategoryID"].ToString();

                txtParentCategoryCode.Text = (Session["fi_acc_MCreditNoteCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["ParentCategoryCode"].ToString();
                txtParentCategory.Text = (Session["fi_acc_MCreditNoteCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["ParentCategory"].ToString();
                hdfParentCategoryID.Value = (Session["fi_acc_MCreditNoteCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["ParentCategoryID"].ToString();
                chkIsPrimary.Checked = (bool)(Session["fi_acc_MCreditNoteCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["IsPrimary"];
                chkDeactivate.Checked = (bool)(Session["fi_acc_MCreditNoteCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["Deactivate"];

                cmbSecondaryCategory.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSecondaryCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SecondaryCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                //cmbSecondaryCategory.Items.Remove(0);
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                PAgeFill((Session["fi_acc_MCreditNoteCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["SecondaryCategoryIDs"].ToString());


                if (chkIsPrimary.Checked)
                {
                    txtParentCategoryCode.ReadOnly = true;
                    imgbtnCategoryCode.Enabled = false;
                   

                }
                else
                {
                    txtParentCategoryCode.ReadOnly = false;
                    imgbtnCategoryCode.Enabled = true;
                    
                }

                //*** Screen wise changes

                lblCreatedBy.Text = (Session["fi_acc_MCreditNoteCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = (Session["fi_acc_MCreditNoteCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = (Session["fi_acc_MCreditNoteCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = (Session["fi_acc_MCreditNoteCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();
                Set_Atribute_For_Search_Component_And_Link_Window();
                //Set_Search_Component_And_Language_Attribute();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (Session["fi_acc_MCreditNoteCategory_DataSet"] as DataSet).Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows.Count.ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory)] = null;
                Set_MultiLanguage_Attribute();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion
        public void PAgeFill(string page)
        {
            string[] arrays = page.Split(',');
            for (int i = 0; i < arrays.Length; i++)
            {
                for (int j = 0; j < cmbSecondaryCategory.Items.Count; j++)
                {
                    if ((cmbSecondaryCategory.Items[j].FindControl("lblSecondaryCategoryID") as Label).Text == arrays[i].ToString())
                    {
                        (cmbSecondaryCategory.Items[j].FindControl("chkSecondaryCategory") as CheckBox).Checked = true;
                    }
                }
            }
        }

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["fi_acc_MCreditNoteCategory_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if ((bool)ViewState["AutomaticNumberingSystem"] == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["CategoryID"] = Convert.ToInt32(hdfCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCategoryID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["IsPrimary"] = chkIsPrimary.Checked;
              
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["ParentCategoryID"] = Convert.ToInt32(hdfParentCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCategoryID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["ParentCategoryCode"] = txtParentCategoryCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["ParentCategory"] = txtParentCategory.Text;
                string selectedSecondaryCategory= (string)ViewState["SecondaryCategory"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;


                cmbSecondaryCategory.Items.Clear();

                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSecondaryCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SecondaryCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
               // cmbSecondaryCategory.Items.Remove(0);
                ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                PAgeFill(selectedSecondaryCategory);

                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["fi_acc_MCreditNoteCategory_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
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
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";
                hdfCategoryID.Value = "";

                chkIsPrimary.Checked = false;
                chkDeactivate.Checked = false;

                hdfParentCategoryID.Value = "";
                txtParentCategoryCode.Text = "";
                txtParentCategory.Text = "";

                txtParentCategoryCode.ReadOnly = false;
                imgbtnCategoryCode.Enabled = true;
                
                //*** Screen wise changes
                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                cmbSecondaryCategory.SelectedValue = "0";
                cmbSecondaryCategory.Text = "";
                cmbSecondaryCategory.Items.Clear();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["pg_fi_acc_MCreditNoteCategory_DataAdapter"] = null;
                Session["fi_acc_MCreditNoteCategory_DataSet"] = null;

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory)] = null;
                Set_MultiLanguage_Attribute();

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
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                //objWS_TicketManagement = new WS_DentaSoft.WS_ProductionPlanning();

                //if (objWS_TicketManagement.PP_MProductGroup_Check_Product_Group_IsMapped(Convert.ToInt32(hdfCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCategoryID.Value)) == true)
                //{
                //    ajxmngr.Alert((ViewState["fi_acc_MCreditNoteCategory_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                if (txtCode.Text == "" || txtCode.Text == null)
                {
                    ajxmngr.Alert("Please Provide Code");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (txtDescription.Text == "" || txtDescription.Text == null)
                {
                    ajxmngr.Alert("Please Provide Description");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }


            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void Set_MultiLanguage_Attribute()
        {
            btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory) + ",'" + ViewState["CategoryID"].ToString() + "',0,0,true)");
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            // BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Ticket_Management, BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.auto_fi_Acc_Creditnotecategory, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_ParentNode, txtParentCategoryCode, txtParentCategoryCode.ID, imgbtnCategoryCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory, hlnkHelp);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_TicketManagement.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["fi_acc_MCreditNoteCategory_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    if ((objLogin_Information.MultiLanguageSupported == true) && (objLogin_Information.LoginLanguageID != (byte)BL_Common.Common.Enum_Auto_Common_Language.English))
                    {
                        BL_Common.Form_Common_Method.Set_Screen_Control_Text(SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmCategoryGroup);
                    }

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Search_From_TextChange"] = false;
                    ViewState["CategoryID"] = 0;

                    //Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Set_MultiLanguage_Attribute();
                    Set_Operation_Button();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbSecondaryCategory, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SecondaryCategory, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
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
                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_TicketManagement = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    
                    objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                    objWS_Account = new WS_DentaSoft.WS_Account();
                    int varCategoryID;
                    string varCategoryGroupCode;
                    int varError_Number = 0;

                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    if(hdfParentCategoryID.Value == "" || hdfParentCategoryID.Value == "0")
                    {
                        if(chkIsPrimary.Checked==false)
                        {
                            ajxmngr.Alert("Please Check Is Primary ");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCategoryCode);
                            return;
                        }
                       
                    }

                    string varSelectedSecondaryCategory = "";
                    string varSelectedSecondaryCategoryText = "";
                    int varSelectedSecondaryCategoryCount = 0;



                    for (int i = 0; i < cmbSecondaryCategory.Items.Count; i++)
                    {
                        if ((cmbSecondaryCategory.Items[i].FindControl("chkSecondaryCategory") as CheckBox).Checked == true)
                        {
                            varSelectedSecondaryCategory = varSelectedSecondaryCategory + "," + (cmbSecondaryCategory.Items[i].FindControl("lblSecondaryCategoryID") as Label).Text;
                            varSelectedSecondaryCategoryText = (cmbSecondaryCategory.Items[i].FindControl("lblSecondaryCategoryID") as Label).Text;
                            varSelectedSecondaryCategoryCount++;
                        }
                    }

                    if (chkIsPrimary.Checked == true && varSelectedSecondaryCategory != "")                         
                    {
                        if (varSelectedSecondaryCategory == ",0")
                        {

                        }
                        else
                        {
                            ajxmngr.Alert("Cannot be checked Secondary Category when Is Primary checked. Please Uncheck the all Secondary Category");
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCategoryCode);
                            return;
                        }
                    }
                    ViewState["SecondaryCategory"] = varSelectedSecondaryCategory;

                   
                    //if (varSelectedSecondaryCategoryCount == 0)
                    //{
                    //    ajxmngr.Alert("Please Select Secondary Category ..!");
                    //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSecondaryCategory);
                    //    return;
                    //}

                    for (int i = 0; i < varSelectedSecondaryCategory.Length; i++)
                    {
                        string[] seccondary =  varSelectedSecondaryCategory.Split(',').ToArray();
                      
                        foreach (string value in seccondary)
                        {
                            if(value =="0")
                            {
                                if (varSelectedSecondaryCategoryCount > 1)
                                {
                                    ajxmngr.Alert("Cannot be select blank secondary category if selected other secondary category.");
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbSecondaryCategory);
                                    return;
                                }
                            }
                        }
                    }
                    try
                    {
                        //$$$ If Screen is in edit mode then update record
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)Session["fi_acc_MCreditNoteCategory_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Account.fi_acc_MCreditNoteCategory_Update(BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory,
                                (int)Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["CategoryID"], txtCode.Text.Trim(),
                                txtDescription.Text.Trim(), Convert.ToInt32(hdfParentCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCategoryID.Value), 
                                chkIsPrimary.Checked, 
                                objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"],
                                ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory)] as DataSet).Copy()),
                                varSelectedSecondaryCategory, chkDeactivate.Checked);

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet())
                                {
                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                            }
                            //$$$ If update into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }
                        //$$$ If Screen is in insert mode then inseert record
                        else
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_Account.fi_acc_MCreditNoteCategory_Insert(
                                BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory, 
                                objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), 
                                txtDescription.Text.Trim(), Convert.ToInt32(hdfParentCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCategoryID.Value),
                                chkIsPrimary.Checked,
                                  objLogin_Information.LoginUserID, objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory)] as DataSet).Copy()),
                                  varSelectedSecondaryCategory, out varCategoryID, out varCategoryGroupCode, chkDeactivate.Checked);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varCategoryGroupCode;
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                if (varError_Number == BL_Common.Common.Const_Primary_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                                }
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                            }
                        }

                    }
                    catch (Exception ex)

                    {
                        //$$$ If Screen is in edit mode
                        if ((bool)ViewState["ScreenInEditMode"] == true)
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        //$$$ If Screen is in insert mode
                        else
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                    finally
                    {
                        objWS_TicketManagement = null;

                    }
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
           
            objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
            objWS_Account = new WS_DentaSoft.WS_Account();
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
                    SearchResult = objWS_Account.fi_acc_MCreditNoteCategory_Search(BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory, objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), 0, false, false, true, false, 0, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.fi_acc_MCreditNoteCategory_Search(BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory, objLogin_Information.LoginLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(),
                        Convert.ToInt32(hdfParentCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCategoryID.Value), chkIsPrimary.Checked, false, true, false, 0, chkDeactivate.Checked, out Sql_MyDataSet, out SQL_MyDataAdapter);


                    //$$$ If in search system found records
                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Session["fi_acc_MCreditNoteCategory_DataSet"] = Sql_MyDataSet;
                        Session["pg_fi_acc_MCreditNoteCategory_DataAdapter"] = SQL_MyDataAdapter;

                        pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                        ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                        ViewState["ScreenInEditMode"] = true;

                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found record
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                objWS_TicketManagement = null;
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
               
                objWS_TicketManagement = new WS_DentaSoft.WS_TicketManagement();
                objWS_Account = new WS_DentaSoft.WS_Account();
                int varError_Number = 0;
                DataSet Sql_MyDataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)Session["fi_acc_MCreditNoteCategory_DataSet"];
                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows.Count;

                    if (objWS_Account.CheckRM_acc_tcustomercreditnote_HSNCategory_Exists(
                       Convert.ToInt32(hdfCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCategoryID.Value),
                       Convert.ToInt32(hdfParentCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentCategoryID.Value),
                       0
                       )) 
                    {
                        ajxmngr.Alert("Delete not allow Category Exist in Customer Credit Note / Sale Retrn..");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        return;
                    }


                    int varDeletedCategoryID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows[pvarDataSet_RowCounter]["CategoryID"];
                   
                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                      
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_Account.fi_acc_MCreditNoteCategory_Delete(varDeletedCategoryID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            Session["fi_acc_MCreditNoteCategory_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            else
                            {
                                //$$$ If last record was deleted and that was deleted suceessfully.
                                if (varTotalCount == (pvarDataSet_RowCounter + 1))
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
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }
                }
                catch (Exception ex)

                {
                    Sql_MyDataSet.RejectChanges();
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_TicketManagement = null;
                    Sql_MyDataSet = null;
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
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
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["pg_fi_acc_MCreditNoteCategory_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["fi_acc_MCreditNoteCategory_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                //$$$ If Screen in insert mode
                else
                {
                    Clear_Page_Control();
                    Set_Operation_Button();
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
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

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["fi_acc_MCreditNoteCategory_DataSet"];
                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_fi_acc_MCreditNoteCategory].Rows.Count) && ((varMoveToRecordCounter) >= 0))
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
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }

        protected void imgbtnCategoryCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtParentCategoryCode_TextChanged(sender, e);
        }

        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
            if (My_DataRow["Code"].ToString() != "")
            {
                txtCode.Text = My_DataRow["Code"].ToString();
                txtDescription.Text = My_DataRow["Description"].ToString();
                hdfCategoryID.Value = My_DataRow["ID"].ToString();
                ViewState["Search_From_TextChange"] = true;
                btnSearch_Click(sender, e);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
            }
            ViewState["ImageButtonClicked"] = false;

        }

        protected void txtParentCategoryCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_ParentNode, txtParentCategoryCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtParentCategoryCode.ID, out My_DataRow,
            Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory), Convert.ToInt32(hdfCategoryID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCategoryID.Value), 0, Convert.ToByte(objLogin_Information.OrganizationLanguageID), Convert.ToByte(objLogin_Information.LoginLanguageID), "", txtParentCategoryCode.Text.Trim(), 0, 0, false, true);
            hdfParentCategoryID.Value = My_DataRow["ID"].ToString();
            txtParentCategoryCode.Text = My_DataRow["Code"].ToString();
            txtParentCategory.Text = My_DataRow["Description"].ToString();

            if (My_DataRow["Description"].ToString() == "")
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCategoryCode);
            }
            else
            {

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCategory);
            }
            ViewState["ImageButtonClicked"] = false;
        }

        protected void chkIsPrimary_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIsPrimary.Checked)
            {
                txtParentCategoryCode.Text = "";
                txtParentCategory.Text = "";
                hdfParentCategoryID.Value = "";
                txtParentCategoryCode.ReadOnly = true;
                imgbtnCategoryCode.Enabled = false;

            }
            else
            {
                txtParentCategoryCode.ReadOnly = false;
                imgbtnCategoryCode.Enabled = true;
            }
        }

       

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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.pg_fi_acc_MCreditNoteCategory:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCategoryID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);
                                            if ((txtCode.Text != "") && (txtDescription.Text != ""))
                                            {
                                                ViewState["Search_From_TextChange"] = true;
                                                btnSearch_Click(sender, e);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                            }
                                        }
                                    }
                                    break;

                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_ParentNode:
                                    {
                                        if (varSearchComponent[2].ToString() == txtParentCategoryCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfParentCategoryID);
                                            varControlArrayList.Add(txtParentCategoryCode);
                                            varControlArrayList.Add(txtParentCategory);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_3, varSearchComponent.Length);

                                            if (hdfParentCategoryID.ID != "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtParentCategoryCode);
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
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

       
    }
}

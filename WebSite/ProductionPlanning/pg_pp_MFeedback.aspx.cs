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


namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_MFeedback : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MFeedback = 0;
        const byte pconstDataSet_Table_PP_MFeedbackDetail = 0;
        const byte pconstDataSet_Table_PP_MQuestionChoices = 0;
        const byte pconstDataSet_Table_PP_MFeedBackDetail_ApplicableProduct = 0;

        const string pconstDataSet_Table_PP_MQuestionType_Choices = "Choices";
        const byte pconstDataSet_Table_PP_MQuestionType_ChoicesID = 2;

        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        //Grid New Code
        const string pconst_grdPreferenceHeadingInformation_Edit = "Edit";
        const string pconst_grdPreferenceHeadingInformation_Delete = "Delete";
        const string pconst_grdPreferenceHeadingInformation_FeedBackDetailID = "FeedBackDetailID";
        const string pconst_grdPreferenceHeadingInformation_FeedBackID = "FeedBackID";
        const string pconst_grdPreferenceHeadingInformation_SequenceNo = "SequenceNo#";
        const string pconst_grdPreferenceHeadingInformation_SerialNo = "SerialNo";
        const string pconst_grdPreferenceHeadingInformation_JobDesignID = "JobDesignID";
        const string pconst_grdPreferenceHeadingInformation_JobDesignCode = "JobDesignCode@";
        const string pconst_grdPreferenceHeadingInformation_JobDesign = "JobDesign$";
        const string pconst_grdPreferenceHeadingInformation_Questions = "Questions#";
        const string pconst_grdPreferenceHeadingInformation_QuestionTypeID = "QuestionTypeID#";
        //const string pconst_grdPreferenceHeadingInformation_QuestionType = "QuestionType";
        const string pconst_grdPreferenceHeadingInformation_Compulsory = "Compulsory";
        const string pconst_grdPreferenceHeadingInformation_Createdby = "Createdby";
        const string pconst_grdPreferenceHeadingInformation_CreationDate = "CreationDate";
        const string pconst_grdPreferenceHeadingInformation_ModifyBy = "ModifyBy";
        const string pconst_grdPreferenceHeadingInformation_ModificationDate = "ModificationDate";

        //*** Changes required grid column uniquename constants
        const int pconst_grdPreferenceHeadingInformation_ColIndex_Edit = 0;
        const int pconst_grdPreferenceHeadingInformation_ColIndex_Delete = 1;
        const int pconst_grdPreferenceHeadingInformation_ColIndex_FeedBackDetailID = 2;
        const int pconst_grdPreferenceHeadingInformation_ColIndex_FeedBackID = 3;
        const int pconst_grdPreferenceHeadingInformation_ColIndex_SequenceNo = 4;
        const int pconst_grdPreferenceHeadingInformation_ColIndex_SerialNo = 5;
        const int pconst_grdPreferenceHeadingInformation_ColIndex_Questions = 6;
        const int pconst_grdPreferenceHeadingInformation_ColIndex_QuestionTypeID = 7;
        const int pconst_grdPreferenceHeadingInformation_ColIndex_QuestionType = 8;
        const int pconst_grdPreferenceHeadingInformation_ColIndex_Compulsory = 9;
        const int pconst_grdPreferenceHeadingInformation_ColIndex_JobDesignID = 10;
        const int pconst_grdPreferenceHeadingInformation_ColIndex_JobDesignCode = 11;
        const int pconst_grdPreferenceHeadingInformation_ColIndex_JobDesign = 12;
        const int pconst_grdPreferenceHeadingInformation_ColIndex_Createdby = 13;
        const int pconst_grdPreferenceHeadingInformation_ColIndex_CreationDate = 14;
        const int pconst_grdPreferenceHeadingInformation_ColIndex_ModifyBy = 15;
        const int pconst_grdPreferenceHeadingInformation_ColIndex_ModificationDate = 16;

        //*** Variable Declaration for grdQuestionChoices
        const string pconst_grdQuestionChoices_Edit = "Edit";
        const string pconst_grdQuestionChoices_Delete = "Delete";
        const string pconst_grdQuestionChoices_QuestionChoicesID = "QuestionChoicesID";
        const string pconst_grdQuestionChoices_FeedBackDetailID = "FeedBackDetailID";
        const string pconst_grdQuestionChoices_Choices = "Choices#";
        const string pconst_grdQuestionChoices_Choices1 = "Choices1";
        const string pconst_grdQuestionChoices_IsDefault = "IsDefault";
        const string pconst_grdQuestionChoices_FeedbackSerialNo = "FeedbackSerialNo";
        const string pconst_grdQuestionChoices_Createdby = "Createdby";
        const string pconst_grdQuestionChoices_CreationDate = "CreationDate";
        const string pconst_grdQuestionChoices_ModifyBy = "ModifyBy";
        const string pconst_grdQuestionChoices_ModificationDate = "ModificationDate";

        const int pconst_grdQuestionChoices_ColIndex_Edit = 0;
        const int pconst_grdQuestionChoices_ColIndex_Delete = 1;
        const int pconst_grdQuestionChoices_ColIndex_QuestionChoicesID = 2;
        const int pconst_grdQuestionChoices_ColIndex_FeedBackDetailID = 3;
        const int pconst_grdQuestionChoices_ColIndex_Choices = 4;
        const int pconst_grdQuestionChoices_ColIndex_Choices1 = 5;
        const int pconst_grdQuestionChoices_ColIndex_IsDefault = 6;
        const int pconst_grdQuestionChoices_ColIndex_FeedbackSerialNo = 7;
        const int pconst_grdQuestionChoices_ColIndex_Createdby = 8;
        const int pconst_grdQuestionChoices_ColIndex_CreationDate = 9;
        const int pconst_grdQuestionChoices_ColIndex_ModifyBy = 10;
        const int pconst_grdQuestionChoices_ColIndex_ModificationDate = 11;

        //***Variable Declaratin for grdApplicableProductInformation

        const string pconst_grdApplicableProductInformation_Edit = "Edit";
        const string pconst_grdApplicableProductInformation_Delete = "Delete";
        const string pconst_grdApplicableProductInformation_FeedBackDetailID = "FeedBackDetailID";
        const string pconst_grdApplicableProductInformation_ProductID = "ProductID#";
        const string pconst_grdApplicableProductInformation_ProductCode = "ProductCode";
        const string pconst_grdApplicableProductInformation_Product = "Product";
        const string pconst_grdApplicableProductInformation_FeedbackSerialNo = "FeedbackSerialNo";
        const string pconst_grdApplicableProductInformation_Createdby = "Createdby";
        const string pconst_grdApplicableProductInformation_CreationDate = "CreationDate";
        const string pconst_grdApplicableProductInformation_OldProductID = "OldProductID";

        const int pconst_grdApplicableProductInformation_ColIndex_Edit = 0;
        const int pconst_grdApplicableProductInformation_ColIndex_Delete = 1;
        const int pconst_grdApplicableProductInformation_ColIndex_FeedBackDetailID = 2;
        const int pconst_grdApplicableProductInformation_ColIndex_ProductID = 3;
        const int pconst_grdApplicableProductInformation_ColIndex_ProductCode = 4;
        const int pconst_grdApplicableProductInformation_ColIndex_Product = 5;
        const int pconst_grdApplicableProductInformation_ColIndex_FeedbackSerialNo = 6;
        const int pconst_grdApplicableProductInformation_ColIndex_Createdby = 7;
        const int pconst_grdApplicableProductInformation_ColIndex_CreationDate = 8;
        const int pconst_grdApplicableProductInformation_ColIndex_OldProductID = 9;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
            try
            {
                SQL_MyScreenInitialInformation_DataSet = (DataSet)ViewState["PP_MFeedback_Screen_Initial_Information_Session"];
                //*** Screen wise changes
                rqfvCode.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvFeedbackType.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString();
                ////$$$ If code generation setting is automatic.
                //*** Screen wise changes
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ErrorMsgSettingProblem]["Description"].ToString());
                throw ex;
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
                BL_Common.Form_Common_Method.Set_Navigate_Button(((ViewState["PP_MFeedback_DataSet"] as DataSet) == null ? null : (ViewState["PP_MFeedback_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MFeedback]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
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
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
                Set_Navigate_Button();
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                ViewState["FeedBackID"] = (ViewState["PP_MFeedback_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MFeedback].Rows[pvarDataSet_RowCounter]["FeedBackID"].ToString();
                ViewState["FeedbackTypeID"] = (ViewState["PP_MFeedback_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MFeedback].Rows[pvarDataSet_RowCounter]["FeedbackTypeID"].ToString();
                cmbFeedbackType.SelectedValue = (ViewState["PP_MFeedback_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MFeedback].Rows[pvarDataSet_RowCounter]["FeedbackTypeID"].ToString();
                txtCode.Text = (ViewState["PP_MFeedback_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MFeedback].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = (ViewState["PP_MFeedback_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MFeedback].Rows[pvarDataSet_RowCounter]["Description"].ToString();
                //*** Screen wise changes
                lblCreatedBy.Text = (ViewState["PP_MFeedback_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MFeedback].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (ViewState["PP_MFeedback_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MFeedback].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (ViewState["PP_MFeedback_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MFeedback].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (ViewState["PP_MFeedback_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MFeedback].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                lblRecord.Text = (ViewState["PP_MFeedback_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MFeedback].Rows.Count.ToString();
                ViewState["Set_Edit_Delete_Column_ApplicableProduct"] = true;
                ViewState["Set_Edit_Delete_Column_QuestionChoices"] = true;
                //string TestFeedBackID = ViewState["FeedBackID"].ToString();                
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["FeedBackID"]), false);
                Set_Grid_Value_From_DataSet_Question_Choices(Convert.ToInt32(ViewState["FeedBackID"]), false);
                Set_Grid_Value_From_DataSet_Applicable_Product(Convert.ToInt32(ViewState["FeedBackID"]), false);
            }
            catch (Exception ex)
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString();
                throw ex;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varFeedBackID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_FeedBack(varFeedBackID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {

                    grdPreferenceHeadingInformation.DataSource = (DataSet)ViewState["PP_MFeedback_Detail"];
                    grdPreferenceHeadingInformation.VirtualItemCount = (ViewState["PP_MFeedback_Detail"] as DataSet).Tables[0].Rows.Count;
                    grdPreferenceHeadingInformation.CurrentPageIndex = 0;
                    grdPreferenceHeadingInformation.DataBind();
                    ViewState["SetReadOnlyColumn_Feedback"] = true;

                    if (grdPreferenceHeadingInformation.MasterTableView.Items.Count > 0)
                    {
                        if (grdPreferenceHeadingInformation.MasterTableView.Items[0].Edit == true)
                        {
                            //ViewState["FeedBackID"] = (grdPreferenceHeadingInformation.Items[0][pconst_grdAttributeInformation_AttributeID].Controls[0] as TextBox).Text;
                        }
                        else
                        {
                            //ViewState["FeedBackID"] = grdPreferenceHeadingInformation.MasterTableView.Items[0][pconst_grdAttributeInformation_AttributeID].Text;
                        }
                        //ViewState["SetReadOnlyColumn_Feedback_Responsibility"] = true;
                    }
                    else
                    {
                        //ViewState["FeedBackID"] = "0";
                    }
                }
            }
            catch
            {
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString();
            }
        }

        #endregion

        #region Search_Detail_Information//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_FeedBack(int varFeedBackID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true && varFeedBackID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdPreferenceHeadingInformation);
                    ViewState["PP_MFeedback_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MFeedback_Detail_Original"] = (ViewState["PP_MFeedback_Detail"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varFeedBackID == 0)
                {
                    (ViewState["PP_MFeedback_Detail"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["PP_MFeedback_Detail_Original"] = (ViewState["PP_MFeedback_Detail"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MFeedback_Search_Detail_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, 0, varFeedBackID);
                    ViewState["PP_MFeedback_Detail"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MFeedback_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();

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

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (ViewState["PP_MFeedback_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes                
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MFeedback].Rows[pvarDataSet_RowCounter]["FeedbackTypeID"] = cmbFeedbackType.SelectedValue;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MFeedback].Rows[pvarDataSet_RowCounter]["FeedbackType"] = cmbFeedbackType.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MFeedback].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MFeedback].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text;
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                ViewState["PP_MFeedback_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MFeedback].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
                //*** Screen wise changes
                //*** Screen wise changes
                txtCode.Text = "";
                txtDescription.Text = "";
                cmbFeedbackType.SelectedValue = "0";

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                //Set_Grid_Value_From_DataSet_JobOut(Convert.ToInt32(ViewState["FeedBackID"] == "" ? "0" : ViewState["FeedBackID"]), false);

                ViewState["Set_Edit_Delete_Column_QuestionChoices"] = true;
                ViewState["Set_Edit_Delete_Column_ApplicableProduct"] = true;
                //ViewState["FeedBackID"] = "";
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MFeedback_DataAdapter"] = null;
                ViewState["PP_MFeedback_DataSet"] = null;

                (ViewState["PP_MQuestionChoices"] as DataSet).Tables[0].Rows.Clear();
                (ViewState["PP_MQuestionChoices_Original"] as DataSet).Tables[0].Rows.Clear();

                grdQuestionChoices.DataSource = (ViewState["PP_MQuestionChoices"] as DataSet);
                grdQuestionChoices.DataBind();

                (ViewState["PP_MApplicableProduct"] as DataSet).Tables[0].Rows.Clear();
                (ViewState["PP_MApplicableProduct_Original"] as DataSet).Tables[0].Rows.Clear();

                grdApplicableProductInformation.DataSource = (ViewState["PP_MApplicableProduct"] as DataSet);
                grdApplicableProductInformation.DataBind();

                (ViewState["PP_MFeedback_Detail"] as DataSet).Tables[0].Rows.Clear();
                (ViewState["PP_MFeedback_Detail_Original"] as DataSet).Tables[0].Rows.Clear();

                grdPreferenceHeadingInformation.DataSource = (ViewState["PP_MFeedback_Detail"] as DataSet);
                grdPreferenceHeadingInformation.DataBind();

                hdfSearchComponent.Value = "";
                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.                

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo
        private void Fill_Combo()
        {
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFeedbackType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_FeedBackType, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobOut, objLogin_Information.LoginLanguageID, false, true, false, true);            
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbFeedbackType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_FeedBackType, BL_Common.Common.Enum_ComboListType.Clt_Codeboundid);
        }

        #endregion

        #region Set_Component_Search_Attribute

        protected void Set_Component_Search_Attribute()
        {
            imgbtnCode.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Production_Planning) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback) + ",'" + txtCode.ID.ToString() + "')");
            txtCode.Attributes.Add("onkeydown", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Production_Planning) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback) + ",'" + txtCode.ID.ToString() + "')");
        }
        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MFeedback_Detail"];

            try
            {
                if ((grdPreferenceHeadingInformation.EditItems.Count != 0) || (grdPreferenceHeadingInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    grdPreferenceHeadingInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_MFeedback_Detail"] as DataSet).Tables[0], pconst_grdPreferenceHeadingInformation_FeedBackID, pconst_grdPreferenceHeadingInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    grdPreferenceHeadingInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdPreferenceHeadingInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_MFeedback_Detail"] as DataSet).Tables[0], pconst_grdPreferenceHeadingInformation_ColIndex_FeedBackDetailID, pconst_grdPreferenceHeadingInformation_ColIndex_Delete, false, pconst_grdPreferenceHeadingInformation_ColIndex_Questions) == false)
                {
                   // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                    grdPreferenceHeadingInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdPreferenceHeadingInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_MFeedback_Detail"] as DataSet).Tables[0], pconst_grdPreferenceHeadingInformation_ColIndex_FeedBackDetailID, pconst_grdPreferenceHeadingInformation_ColIndex_Delete, false, pconst_grdPreferenceHeadingInformation_ColIndex_SequenceNo) == false)
                {
                    //ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    grdPreferenceHeadingInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //*****validate grdQuestionChoices repeated row
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdQuestionChoices, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_MQuestionChoices"] as DataSet).Tables[0], pconst_grdQuestionChoices_ColIndex_QuestionChoicesID, pconst_grdQuestionChoices_ColIndex_Delete, false, pconst_grdQuestionChoices_ColIndex_FeedBackDetailID, pconst_grdApplicableProductInformation_ColIndex_FeedbackSerialNo, pconst_grdQuestionChoices_ColIndex_Choices) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString() + " in Question Choices");
                    grdPreferenceHeadingInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //*****validate grdApplicableProduct repeated row
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdApplicableProductInformation,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_MApplicableProduct"] as DataSet).Tables[0], pconst_grdApplicableProductInformation_ColIndex_FeedbackSerialNo, pconst_grdApplicableProductInformation_ColIndex_Delete, false, pconst_grdApplicableProductInformation_ColIndex_FeedBackDetailID, pconst_grdApplicableProductInformation_ColIndex_FeedbackSerialNo, pconst_grdApplicableProductInformation_ColIndex_ProductID) == false)
                {
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString() + " in Applicable Products");
                    grdPreferenceHeadingInformation.Focus();
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //*****validate sequence numbers
                DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("Delete = true");
                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if ((Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["SequenceNo"]) > (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count - dr.Length)) && (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdPreferenceHeadingInformation_Delete]) == false))
                    {
                        ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        grdPreferenceHeadingInformation.Focus();
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }

                //*****validate grdQuestionChoice Sufficient Row by Questin Choice TYpe

                DataTable MyDataTable_FeedbackDetail = (ViewState["PP_MFeedback_Detail"] as DataSet).Tables[0];
                int varRowcountQuestionChoice = 0;
                int varRowcountApplicableProduct = 0;
                int varIsDefault = 0;
                for (int j = 0; j < (ViewState["PP_MFeedback_Detail"] as DataSet).Tables[0].Rows.Count; j++)
                {
                    if (Convert.ToBoolean((ViewState["PP_MFeedback_Detail"] as DataSet).Tables[0].Rows[j][pconst_grdPreferenceHeadingInformation_Delete]) != true)
                    {
                        varRowcountQuestionChoice = 0;
                        varRowcountApplicableProduct = 0;

                        if (Convert.ToInt32(MyDataTable_FeedbackDetail.Rows[j][pconst_grdPreferenceHeadingInformation_ColIndex_QuestionTypeID]) == pconstDataSet_Table_PP_MQuestionType_ChoicesID)
                        {
                            //SQL_MyDataSet_Question_Choices_Information = (DataSet)ViewState["PP_MQuestionChoices"];

                            for (int k = 0; k < (ViewState["PP_MQuestionChoices"] as DataSet).Tables[0].Rows.Count; k++)
                            {
                                if (Convert.ToBoolean((ViewState["PP_MQuestionChoices"] as DataSet).Tables[0].Rows[k][pconst_grdQuestionChoices_Delete]) != true)
                                {
                                    if (MyDataTable_FeedbackDetail.Rows[j][pconst_grdPreferenceHeadingInformation_SerialNo].ToString() == (ViewState["PP_MQuestionChoices"] as DataSet).Tables[0].Rows[k][pconst_grdQuestionChoices_FeedbackSerialNo].ToString())
                                    {
                                        varRowcountQuestionChoice++;
                                    }
                                }
                            }
                            if (varRowcountQuestionChoice < 2)
                            {
                                ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdQuestionChoices);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            //*** check validation for Isdefault value of choices is not greater than one
                            DataRow[] dr_QuestionChoice = (ViewState["PP_MQuestionChoices"] as DataSet).Tables[0].Select("FeedBackDetailID=" + Convert.ToInt32(MyDataTable_FeedbackDetail.Rows[j][pconst_grdPreferenceHeadingInformation_FeedBackDetailID]) + " and FeedbackSerialNo = " + Convert.ToInt32(MyDataTable_FeedbackDetail.Rows[j][pconst_grdPreferenceHeadingInformation_SerialNo]));//.Length;
                            for (int l = 0; l < dr_QuestionChoice.Length; l++)
                            {
                                if (Convert.ToBoolean(dr_QuestionChoice[l][pconst_grdQuestionChoices_IsDefault]) == true)
                                {
                                    varIsDefault++;
                                }
                            }
                            if (varIsDefault > 1)
                            {
                                ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdQuestionChoices);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (varIsDefault == 0)
                            {
                                ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdQuestionChoices);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            varIsDefault = 0;

                        }

                        for (int k = 0; k < (ViewState["PP_MApplicableProduct"] as DataSet).Tables[0].Rows.Count; k++)
                        {

                            //DataTable MyDataTable_ApplicableProduct = (ViewState["PP_MApplicableProduct"] as DataSet).Tables[0];                            
                            if (Convert.ToBoolean((ViewState["PP_MApplicableProduct"] as DataSet).Tables[0].Rows[k][pconst_grdApplicableProductInformation_Delete]) != true)
                            {
                                if (MyDataTable_FeedbackDetail.Rows[j][pconst_grdPreferenceHeadingInformation_SerialNo].ToString() == (ViewState["PP_MApplicableProduct"] as DataSet).Tables[0].Rows[k][pconst_grdApplicableProductInformation_FeedbackSerialNo].ToString())
                                {
                                    varRowcountApplicableProduct++;
                                }
                            }
                        }
                        if (varRowcountApplicableProduct == 0)
                        {
                            ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                            grdQuestionChoices.Focus();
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

        #region grdQuestionChoices Methods

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_QuestionChoices(int varFeedbackID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdQuestionChoices);
                    ViewState["PP_MQuestionChoices"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MQuestionChoices_Original"] = (ViewState["PP_MQuestionChoices"] as DataSet).Copy();
                    ViewState["PP_MQuestionChoices_Original_Empty"] = (ViewState["PP_MQuestionChoices"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varFeedbackID == 0)
                {
                    (ViewState["PP_MQuestionChoices"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["PP_MQuestionChoices_Original"] = (ViewState["PP_MQuestionChoices"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //*** Screen wise changes for parameter                    
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MFeedback_Search_Question_Choices(BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, 0, varFeedbackID);
                    ViewState["PP_MQuestionChoices"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MQuestionChoices_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet_Question_Choices(int varFeedbackID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_QuestionChoices(varFeedbackID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    DataSet SQL_MyDataSet_Question_Choices_Information = (ViewState["PP_MQuestionChoices"] as DataSet);
                    grdQuestionChoices.DataSource = SQL_MyDataSet_Question_Choices_Information.Tables[0].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"]) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"]));
                    grdQuestionChoices.VirtualItemCount = SQL_MyDataSet_Question_Choices_Information.Tables[0].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"]) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"])).Length;
                    grdQuestionChoices.CurrentPageIndex = 0;
                    ViewState["Set_Edit_Delete_Column_QuestionChoices"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void Update_Single_Row_In_Dataset_Question_Choices(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Question_Choices_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Question_Choices_Information = (DataSet)ViewState["PP_MQuestionChoices"];
                    DataRow[] dr = SQL_MyDataSet_Question_Choices_Information.Tables[0].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"]) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"]));
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Question_Choices_Information.Tables[pconstDataSet_Table_PP_MQuestionChoices].NewRow();

                    }
                    else
                    {
                        DataSet_Row = dr[e.Item.ItemIndex];
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column_Question_Choices(varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                int fbdetailidTest = Convert.ToInt32(ViewState["FeedbackDetailID"]);
                                DataSet_Row[pconst_grdQuestionChoices_Delete] = false;
                                DataSet_Row[pconst_grdQuestionChoices_Edit] = false;
                                string test = ViewState["FeedbackSerialNo"].ToString();
                                if (Convert.ToInt16(ViewState["FeedbackSerialNo"]) == 0)
                                {
                                    ViewState["FeedbackSerialNo"] = ((grdPreferenceHeadingInformation.Items.Count == 0 ? grdPreferenceHeadingInformation.Items.Count + 1 : grdPreferenceHeadingInformation.Items.Count)).ToString();
                                    DataSet_Row[pconst_grdQuestionChoices_FeedbackSerialNo] = Convert.ToInt32(ViewState["FeedbackSerialNo"]);

                                }
                                else
                                {
                                    DataSet_Row[pconst_grdQuestionChoices_FeedbackSerialNo] = Convert.ToInt32(ViewState["FeedbackSerialNo"]);
                                }
                                DataSet_Row[pconst_grdQuestionChoices_QuestionChoicesID] = 0;
                                DataSet_Row[pconst_grdQuestionChoices_FeedBackDetailID] = Convert.ToInt32(ViewState["FeedbackDetailID"]);

                                SQL_MyDataSet_Question_Choices_Information.Tables[0].Rows.Add(DataSet_Row);
                                ViewState["PP_MQuestionChoices"] = SQL_MyDataSet_Question_Choices_Information;
                                grdQuestionChoices.VirtualItemCount = SQL_MyDataSet_Question_Choices_Information.Tables[pconstDataSet_Table_PP_MQuestionChoices].Rows.Count;

                            }
                            else
                            {
                                DataSet_Row[pconst_grdQuestionChoices_FeedbackSerialNo] = ViewState["FeedbackSerialNo"];
                                DataSet_Row[pconst_grdQuestionChoices_Edit] = true;
                                ViewState["PP_MQuestionChoices"] = SQL_MyDataSet_Question_Choices_Information;

                                //if (e.Item.OwnerGridID == grdQuestionChoices.ID)
                                //{
                                //    DataSet_Row[pconst_grdQuestionChoices_Edit] = true;
                                //}
                                //ViewState["PP_MQuestionChoices"] = SQL_MyDataSet_Question_Choices_Information;
                            }
                        }
                    }
                }
                else
                {
                    DataRow[] dr;
                    SQL_MyDataSet_Question_Choices_Information = (ViewState["PP_MQuestionChoices"] as DataSet);
                    dr = SQL_MyDataSet_Question_Choices_Information.Tables[0].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"]) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"]));
                    dr[(grdQuestionChoices.CurrentPageIndex * grdQuestionChoices.PageSize) + e.Item.ItemIndex][pconst_grdQuestionChoices_Delete] = !Convert.ToBoolean(dr[(grdQuestionChoices.CurrentPageIndex * grdQuestionChoices.PageSize) + e.Item.ItemIndex][pconst_grdQuestionChoices_Delete]);
                    ViewState["PP_MQuestionChoices"] = SQL_MyDataSet_Question_Choices_Information;

                    //SQL_MyDataSet_Question_Choices_Information = (DataSet)ViewState["PP_MQuestionChoices"];
                    //if (e.Item.OwnerGridID == grdQuestionChoices.ID)
                    //{
                    //    SQL_MyDataSet_Question_Choices_Information.Tables[pconstDataSet_Table_PP_MFeedbackDetail].Rows[(grdPreferenceHeadingInformation.CurrentPageIndex * grdPreferenceHeadingInformation.PageSize) + e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Question_Choices_Information.Tables[pconstDataSet_Table_PP_MFeedbackDetail].Rows[(grdPreferenceHeadingInformation.CurrentPageIndex * grdPreferenceHeadingInformation.PageSize) + e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Question_Choices_Information.Tables[pconstDataSet_Table_PP_MFeedbackDetail].Rows[(grdPreferenceHeadingInformation.CurrentPageIndex * grdPreferenceHeadingInformation.PageSize) + e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_Delete].ToString()));
                    //}
                    //ViewState["PP_MQuestionChoices"] = SQL_MyDataSet_Question_Choices_Information;
                }

            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Question_Choices_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column_Question_Choices(string varColumnUniqueName)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdQuestionChoices_Choices)
                {
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdQuestionChoices, 0, pconst_grdQuestionChoices_Choices);
                    ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());

            }
        }

        #endregion

        #region grdApplicableProduct Methods

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information_ApplicableProduct(int varFeedbackID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromPageLoad == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdApplicableProductInformation);
                    ViewState["PP_MApplicableProduct"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MApplicableProduct_Original"] = (ViewState["PP_MApplicableProduct"] as DataSet).Copy();
                    ViewState["PP_MApplicableProduct_Original_Empty"] = (ViewState["PP_MApplicableProduct"] as DataSet).Copy();
                }
                else if (varFromPageLoad == false && varFeedbackID == 0)
                {
                    (ViewState["PP_MApplicableProduct"] as DataSet).Tables[0].Rows.Clear();
                    ViewState["PP_MApplicableProduct_Original"] = (ViewState["PP_MApplicableProduct"] as DataSet).Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    //Grid New Code
                    //*** Screen wise changes for parameter                    
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MFeedback_Search_Applicable_Product(BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, 0, varFeedbackID);
                    ViewState["PP_MApplicableProduct"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MApplicableProduct_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet_Applicable_Product(int varFeedbackID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information_ApplicableProduct(varFeedbackID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    DataSet SQL_MyDataSet_ApplicableProduct = (ViewState["PP_MApplicableProduct"] as DataSet);
                    grdApplicableProductInformation.DataSource = SQL_MyDataSet_ApplicableProduct.Tables[0].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"]) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"]));
                    grdApplicableProductInformation.VirtualItemCount = SQL_MyDataSet_ApplicableProduct.Tables[0].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"]) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"])).Length;
                    grdApplicableProductInformation.CurrentPageIndex = 0;
                    ViewState["Set_Edit_Delete_Column_ApplicableProduct"] = true;
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        protected void Update_Single_Row_In_Dataset_Applicable_Product(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Applicable_Product_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Applicable_Product_Information = (DataSet)ViewState["PP_MApplicableProduct"];
                    DataRow[] dr = SQL_MyDataSet_Applicable_Product_Information.Tables[0].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"]) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"]));
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Applicable_Product_Information.Tables[pconstDataSet_Table_PP_MFeedBackDetail_ApplicableProduct].NewRow();
                    }
                    else
                    {
                        DataSet_Row = dr[e.Item.ItemIndex];
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column_Applicable_Product(varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                int fbdetailidTest = Convert.ToInt32(ViewState["FeedbackDetailID"]);
                                DataSet_Row[pconst_grdApplicableProductInformation_Delete] = false;
                                DataSet_Row[pconst_grdApplicableProductInformation_Edit] = false;
                                string test = ViewState["FeedbackSerialNo"].ToString();
                                if (Convert.ToInt16(ViewState["FeedbackSerialNo"]) == 0)
                                {
                                    ViewState["FeedbackSerialNo"] = ((grdPreferenceHeadingInformation.Items.Count == 0 ? grdPreferenceHeadingInformation.Items.Count + 1 : grdPreferenceHeadingInformation.Items.Count)).ToString();
                                    DataSet_Row[pconst_grdApplicableProductInformation_FeedbackSerialNo] = Convert.ToInt32(ViewState["FeedbackSerialNo"]);
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdApplicableProductInformation_FeedbackSerialNo] = Convert.ToInt32(ViewState["FeedbackSerialNo"]);
                                }
                                //DataSet_Row[pconst_grdQuestionChoices_QuestionChoicesID] = 0;
                                DataSet_Row[pconst_grdApplicableProductInformation_FeedBackDetailID] = Convert.ToInt32(ViewState["FeedbackDetailID"]);

                                SQL_MyDataSet_Applicable_Product_Information.Tables[0].Rows.Add(DataSet_Row);
                                ViewState["PP_MApplicableProduct"] = SQL_MyDataSet_Applicable_Product_Information;
                                grdApplicableProductInformation.VirtualItemCount = SQL_MyDataSet_Applicable_Product_Information.Tables[pconstDataSet_Table_PP_MFeedBackDetail_ApplicableProduct].Rows.Count;
                                //}                                
                            }
                            else
                            {
                                DataSet_Row[pconst_grdApplicableProductInformation_FeedbackSerialNo] = ViewState["FeedbackSerialNo"];
                                DataSet_Row[pconst_grdApplicableProductInformation_Edit] = true;
                                ViewState["PP_MApplicableProduct"] = SQL_MyDataSet_Applicable_Product_Information;
                            }
                        }
                    }
                }
                else
                {
                    DataRow[] dr;
                    SQL_MyDataSet_Applicable_Product_Information = (ViewState["PP_MApplicableProduct"] as DataSet);
                    //dr = SQL_MyDataSet_Applicable_Product_Information.Tables[pconstDataSet_Table_PP_MFeedBackDetail_ApplicableProduct].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"]));
                    dr = SQL_MyDataSet_Applicable_Product_Information.Tables[0].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"]) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"]));
                    dr[(grdApplicableProductInformation.CurrentPageIndex * grdApplicableProductInformation.PageSize) + e.Item.ItemIndex][pconst_grdApplicableProductInformation_Delete] = !Convert.ToBoolean(dr[(grdApplicableProductInformation.CurrentPageIndex * grdApplicableProductInformation.PageSize) + e.Item.ItemIndex][pconst_grdApplicableProductInformation_Delete]);
                    ViewState["PP_MApplicableProduct"] = SQL_MyDataSet_Applicable_Product_Information;
                }

            }
            catch
            {
                e.Canceled = true;
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Applicable_Product_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column_Applicable_Product(string varColumnUniqueName)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    if (varColumnUniqueName == pconst_grdApplicableProductInformation_ProductID)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdApplicableProductInformation, 0, pconst_grdApplicableProductInformation_ProductCode);
                        ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    }
                }
                else
                {
                    if (varColumnUniqueName == pconst_grdApplicableProductInformation_ProductCode)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdApplicableProductInformation, 0, pconst_grdApplicableProductInformation_ProductCode);
                        ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());

            }
        }

        #endregion


        //Search_Component
        #region Set_Atribute_For_Search_Component_And_Link_Window

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, txtCode, txtCode.ID, imgbtnCode.ID, "", 0, "");
            //BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, txtCode, txtCode.ID,imgbtnCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, hlnkHelp);
        }
        #endregion

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName)
        {
            try
            {

                if (varColumnUniqueName == pconst_grdPreferenceHeadingInformation_SerialNo)
                {
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPreferenceHeadingInformation, 0, pconst_grdPreferenceHeadingInformation_SerialNo);
                    ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());
                }

                if (varColumnUniqueName == pconst_grdPreferenceHeadingInformation_Questions)
                {
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPreferenceHeadingInformation, 0, pconst_grdPreferenceHeadingInformation_Questions);
                    ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                }
                if (varColumnUniqueName == pconst_grdPreferenceHeadingInformation_QuestionTypeID)
                {
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdPreferenceHeadingInformation, 0, pconst_grdPreferenceHeadingInformation_QuestionTypeID);
                    ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString());
                }


            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());

            }
        }

        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MFeedback_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdPreferenceHeadingInformation.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MFeedbackDetail].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdPreferenceHeadingInformation.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MFeedbackDetail].Rows[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdPreferenceHeadingInformation.ID)
                                {
                                    DataSet_Row[pconst_grdPreferenceHeadingInformation_Delete] = false;
                                    DataSet_Row[pconst_grdPreferenceHeadingInformation_FeedBackDetailID] = 0;
                                    DataSet_Row[pconst_grdPreferenceHeadingInformation_SerialNo] = grdPreferenceHeadingInformation.Items.Count + 1;
                                    DataSet_Row[pconst_grdPreferenceHeadingInformation_FeedBackID] = Convert.ToInt32(ViewState["FeedBackID"]);
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MFeedbackDetail].Rows.Add(DataSet_Row);
                                }
                                ViewState["PP_MFeedback_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdPreferenceHeadingInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MFeedbackDetail].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdPreferenceHeadingInformation.ID)
                                {
                                    DataSet_Row[pconst_grdPreferenceHeadingInformation_Edit] = true;
                                }
                                ViewState["PP_MFeedback_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MFeedback_Detail"];
                    if (e.Item.OwnerGridID == grdPreferenceHeadingInformation.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MFeedbackDetail].Rows[(grdPreferenceHeadingInformation.CurrentPageIndex * grdPreferenceHeadingInformation.PageSize) + e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MFeedbackDetail].Rows[(grdPreferenceHeadingInformation.CurrentPageIndex * grdPreferenceHeadingInformation.PageSize) + e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MFeedbackDetail].Rows[(grdPreferenceHeadingInformation.CurrentPageIndex * grdPreferenceHeadingInformation.PageSize) + e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_Delete].ToString()));
                    }
                    ViewState["PP_MFeedback_Detail"] = SQL_MyDataSet_Detail_Information;
                }

            }
            catch
            {
                e.Canceled = true;
                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString();
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MFeedback_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["QuestionTypeChangeOnUpdate"] = "0";
                    ViewState["FeedbackSerialNo"] = 0;
                    ViewState["FeedbackDetailID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["FeedbackDetail_Edit_Flag"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column_QuestionChoices"] = true;
                    ViewState["Set_Edit_Delete_Column_ApplicableProduct"] = true;
                    ViewState["SetReadOnlyColumn_Feedback"] = true;
                    ViewState["SetReadOnlyColumn_QuestionChoices"] = true;

                    Set_Atribute_For_Search_Component_And_Link_Window();
                    Fill_Combo();
                    Set_Validator_Error_Message();

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count != 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            rqfvCode.Focus();
                            ViewState["AutomaticNumberingSystem"] = true;
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                        }
                    }
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["FeedBackID"]), true);
                    Set_Grid_Value_From_DataSet_Question_Choices(Convert.ToInt32(ViewState["FeedBackID"]), true);
                    Set_Grid_Value_From_DataSet_Applicable_Product(Convert.ToInt32(ViewState["FeedBackID"]), true);
                    Set_Operation_Button();
                    cmbFeedbackType.Focus();
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdPreferenceHeadingInformation, null);
                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID == objLogin_Information.OrganizationLanguageID)
                    {
                        //grdPreferenceHeadingInformation.Columns[pconst_grdp].Visible = false;                        
                        //grdQuestionChoices.Columns[pconst_grdValidRangeInformation_ColIndex_Value1].Visible = false;                        
                    }
                    else
                    {
                        //grdPreferenceHeadingInformation.Columns[pconst_grdAttributeInformation_ColIndex_Description1].Visible = true;                        
                        //grdQuestionChoices.Columns[pconst_grdValidRangeInformation_ColIndex_Value1].Visible = true;                        
                    }
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();

                    string varFeedbackCode = "";
                    int varFeedbackID;
                    int varError_Number = 0;

                    DataTable dtTest = ((DataSet)ViewState["PP_MQuestionChoices"]).Tables[0];
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    try
                    {
                        Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

                        //$$$ If Screen is in insert mode then inseert record
                        if ((bool)ViewState["ScreenInEditMode"] == false)
                        {
                            //*** Screen wise changes for parameters
                            varError_Number = objWS_ProductionPlanning.PP_MFeedback_Insert(BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, (byte)objLogin_Information.LoginLanguageID, Convert.ToByte(cmbFeedbackType.SelectedValue), txtCode.Text, txtDescription.Text, (short)objLogin_Information.LoginUserID, (short)objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], (DataSet)ViewState["PP_MFeedback_Detail"], (DataSet)ViewState["PP_MQuestionChoices"], (DataSet)ViewState["PP_MApplicableProduct"], out varFeedbackCode, out varFeedbackID);

                            //$$$ If insert into database is sucessful
                            if (varError_Number == 0)
                            {
                                Clear_Page_Control();
                                lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varFeedbackID;
                            }
                            //$$$ If insert into database is not sucessful
                            else
                            {
                                //$$$ If Unique Key Violation 
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                                }
                                //$$$ If Other than Unique Key Violation 
                                else
                                {
                                    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString();
                                }
                            }
                        }
                        //$$$ If Screen is in edit mode then update record
                        else
                        {
                            DataSet Sql_MyDataSet = new DataSet();
                            Sql_MyDataSet = (DataSet)ViewState["PP_MFeedback_DataSet"];

                            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                            //*** Screen wise changes for parameters
                            //varError_Number = objWS_ProductionPlanning.PP_MFeedback_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MFeedback].Rows[pvarDataSet_RowCounter]["PriceListID"], objLogin_Information.LoginLanguageID, Convert.ToByte(cmbPriceListType.SelectedValue), Convert.ToInt16(cmbCurrency.SelectedValue), txtPriceListCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToDateTime(dtpEffectiveFrom.SelectedDate), Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? "1/1/1900" : dtpEffectiveTo.SelectedDate.ToString()), objLogin_Information.LoginUserID, (Session["PP_MFeedbackDetail"] as DataSet));
                            varError_Number = objWS_ProductionPlanning.PP_MFeedback_Update(BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, (int)(ViewState["PP_MFeedback_DataSet"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["FeedBackID"], (byte)(ViewState["PP_MFeedback_DataSet"] as DataSet).Tables[0].Rows[pvarDataSet_RowCounter]["FeedBackTypeID"], txtCode.Text, txtDescription.Text, (short)objLogin_Information.LoginUserID, (bool)ViewState["AutomaticNumberingSystem"], (DataSet)ViewState["PP_MFeedback_Detail"], (DataSet)ViewState["PP_MQuestionChoices"], (DataSet)ViewState["PP_MApplicableProduct"]);

                            Sql_MyDataSet = null;

                            //$$$ If update into database is sucessful
                            if (varError_Number == 0)
                            {
                                //$$$ If insert into dataset is sucessful
                                if (Update_Into_DataSet())
                                {

                                    //for (int i = 0; i < (ViewState["PP_MApplicableProduct"] as DataSet).Tables[0].Rows.Count; i++)
                                    //{
                                    //    if(Convert.ToBoolean(grdApplicableProductInformation.Items[i]["Delete"])==true)
                                    //    {
                                    //        grdApplicableProductInformation.Items[i].
                                    //    }
                                    //}

                                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["FeedBackID"]), false);
                                    Set_Grid_Value_From_DataSet_Question_Choices(Convert.ToInt32(ViewState["FeedBackID"]), false);
                                    Set_Grid_Value_From_DataSet_Applicable_Product(Convert.ToInt32(ViewState["FeedBackID"]), false);
                                    grdApplicableProductInformation.Rebind();
                                    grdQuestionChoices.Rebind();
                                    //ViewState["Set_Edit_Delete_Column_ApplicableProduct"] = true;

                                    //grdApplicableProductInformation.Rebind();

                                    //$$$ If update suceesful then search for detail information again.                                    
                                    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                }
                                //$$$ If update into dataset is not sucessful
                                else
                                {
                                    Clear_Page_Control();
                                    Set_Operation_Button();

                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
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
                            }
                        }

                    }
                    catch
                    {
                        //$$$ If Screen is in insert mode
                        if ((bool)ViewState["ScreenInEditMode"] == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                        //$$$ If Screen is in edit mode
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                        }
                        //lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                    }
                    finally
                    {
                        objWS_ProductionPlanning = null;
                        Sql_MyCommonErrorMessage_DataSet = null;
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
                //Search_Component
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_ProductionPlanning.PP_MFeedback_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, Convert.ToInt32(hdfCode.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCode.Value), 0, txtCode.Text, "", false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    //Sql_MyDataSet = objWS_Finance.FI_MCompany_Search(BL_Common.Common.Enum_SoftwareSubComponent.FI_MCompany, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, txtCode.Text.Trim(), txtDescription.Text.Trim(), 0, 0, 0, 0, 0, 0, 0, false, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                //Search_Component
                else
                {
                    SearchResult = objWS_ProductionPlanning.PP_MFeedback_Search(BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, (byte)objLogin_Information.OrganizationLanguageID, (byte)objLogin_Information.LoginLanguageID, 0, Convert.ToByte(cmbFeedbackType.SelectedValue), txtCode.Text, txtDescription.Text, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }



                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_MFeedback_DataSet"] = Sql_MyDataSet;
                    Session["PP_MFeedback_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MFeedback].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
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
                DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();

                try
                {
                    Sql_MyDataSet = (DataSet)ViewState["PP_MFeedback_DataSet"];
                    Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

                    pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                    int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MFeedback].Rows.Count;

                    int varDeletedFeedbackID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MFeedback].Rows[pvarDataSet_RowCounter]["FeedBackID"]; ;

                    //$$$ If delete from dataset is successful
                    if (Delete_From_DataSet(Sql_MyDataSet))
                    {
                        //*** Screen wise changes for parameter
                        varError_Number = objWS_ProductionPlanning.PP_MFeedback_Delete(varDeletedFeedbackID);

                        //$$$ If delete from database is successful
                        if (varError_Number == 0)
                        {
                            Sql_MyDataSet.AcceptChanges();
                            ViewState["PP_MFeedback_DataSet"] = Sql_MyDataSet;

                            //$$$ If only one record was present and that was deleted suceessfully.
                            if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                            {
                                Clear_Page_Control();
                                Set_Operation_Button();
                            }
                            //$$$ If last record was deleted and that was deleted suceessfully.
                            else if (varTotalCount == (pvarDataSet_RowCounter + 1))
                            {
                                ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                            }

                            Set_Control_Value_From_DataSet();
                            Set_Navigate_Button();

                            lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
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
                        }
                    }
                    //$$$ If delete from dataset is not successful
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                    Sql_MyDataSet = null;
                    Sql_MyCommonErrorMessage_DataSet = null;
                }
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
            Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Control_Value_From_DataSet();

                grdQuestionChoices.DataSource = ViewState["PP_MQuestionChoices_Original_Empty"];
                grdQuestionChoices.DataBind();
                grdApplicableProductInformation.DataSource = ViewState["PP_MApplicableProduct_Original_Empty"];
                grdApplicableProductInformation.DataBind();

                Set_Navigate_Button();
                lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            }
            finally
            {
                Sql_MyCommonErrorMessage_DataSet = null;
            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
            Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Control_Value_From_DataSet();

                grdQuestionChoices.DataSource = ViewState["PP_MQuestionChoices_Original_Empty"];
                grdQuestionChoices.DataBind();
                grdApplicableProductInformation.DataSource = ViewState["PP_MApplicableProduct_Original_Empty"];
                grdApplicableProductInformation.DataBind();

                Set_Navigate_Button();
                lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            }
            finally
            {
                Sql_MyCommonErrorMessage_DataSet = null;
            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();
            DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();

            try
            {
                Sql_MyDataSet = (DataSet)ViewState["PP_MFeedback_DataSet"];
                Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];

                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MFeedback].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Control_Value_From_DataSet();

                    grdQuestionChoices.DataSource = ViewState["PP_MQuestionChoices_Original_Empty"];
                    grdQuestionChoices.DataBind();
                    grdApplicableProductInformation.DataSource = ViewState["PP_MApplicableProduct_Original_Empty"];
                    grdApplicableProductInformation.DataBind();

                    Set_Navigate_Button();

                    lblMessage.Text = Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveDesiredRecord]["Description"].ToString();
                }
                //$$$ If provided record count information is not valid.
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_TotalCountExceed]["Description"].ToString());
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
            }
            finally
            {
                Sql_MyDataSet = null;
                Sql_MyCommonErrorMessage_DataSet = null;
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
            }
        }

        protected void btnExit_Click(object sender, EventArgs e)
        {
            Response.Redirect("pg_Exit.aspx");
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {

                DataSet Sql_MyDataSet = new DataSet();
                DataSet Sql_MyCommonErrorMessage_DataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                try
                {
                    Sql_MyCommonErrorMessage_DataSet = (DataSet)Session[BL_Common.Common.Const_Application_Initial_Information];
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MFeedback_DataAdapter"];

                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MFeedback].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        ViewState["PP_MFeedback_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MFeedback].Rows.Count)
                        {
                            pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                            ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MFeedback].Rows.Count.ToString() + " " + Sql_MyCommonErrorMessage_DataSet.Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    //$$$ If in search system not found records
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                }
                finally
                {
                    Sql_MyDataSet = null;
                    Sql_MyCommonErrorMessage_DataSet = null;
                    SQL_MyDataAdapter = null;
                }
            }
            //$$$ If Screen in insert mode
            else
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
           
                                                    
            if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
            {
                string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
                string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                //Exit
                if (varSearchComponent.Length == 1)
                {
                    ViewState["PP_MFeedback_DataSet"] = null;
                    ViewState["PP_MFeedback_Detail"] = null;
                    ViewState["PP_MFeedback_Detail_Original"] = null;
                    Session["PP_MFeedback_DataAdapter"] = null;
                    ViewState["PP_MQuestionChoices"] = null;
                    ViewState["PP_MQuestionChoices_Original"] = null;
                    ViewState["PP_MApplicableProduct"] = null;
                    ViewState["PP_MApplicableProduct_Original"] = null;
                    ViewState["PP_MQuestionChoices_Original_Empty"] = null;
                    Session["grdPreferenceHeadingInformation_Row"] = null;
                    Session[BL_Common.Common.Const_Search_Component_Session] = null;
                    Session["ItemCommon"] = null;
                    Session["grdPreferenceHeadingInformation_Row"] = null;
                    return;
                }
                //Exit
                if (varSearchComponent.Length > 1)
                {
                    switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
                    {
                        case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                            {
                                BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback);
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
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback:
                                            {

                                                if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                                {
                                                    varControlArrayList.Add(hdfCode);
                                                    varControlArrayList.Add(txtCode);
                                                    varControlArrayList.Add(txtDescription);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    if ((txtCode.Text != "") && (txtDescription.Text != ""))
                                                    {
                                                        ViewState["Search_From_TextChange"] = true;
                                                        btnSearch_Click(sender, e);
                                                    }
                                                    else
                                                    {
                                                        txtCode.Focus();
                                                    }
                                                }

                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    if (varSearchComponent_Grid[2] == grdPreferenceHeadingInformation.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPreferenceHeadingInformation_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdPreferenceHeadingInformation_JobDesignCode)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesignID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesignCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesign].Controls[0] as TextBox);
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                            //if ((e1.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesignID].Controls[0] as RadNumericTextBox).Tex)
                                                            //{
                                                            //    ViewState["Search_From_TextChange"] = true;

                                                            //}
                                                            //else
                                                            //{
                                                            //    txtCode.Focus();
                                                            //}
                                                            Session["grdPreferenceHeadingInformation_Row"] = null;
                                                            hdfSearchComponent.Value = "";
                                                        }
                                                        Session["grdPreferenceHeadingInformation_Row"] = null;
                                                    }
                                                }
                                            }
                                            break;
                                        case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                            {
                                                if (hdfSearchComponent.Value != "")
                                                {
                                                    //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                                    if (varSearchComponent_Grid[2] == grdApplicableProductInformation.ID)
                                                    {
                                                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdApplicableProductInformation_Row"];
                                                        if (varSearchComponent[2].ToString() == pconst_grdApplicableProductInformation_ProductCode)
                                                        {
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdApplicableProductInformation_ProductID].Controls[0] as RadNumericTextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as TextBox);
                                                            varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdApplicableProductInformation_Product].Controls[0] as TextBox);
                                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
                                                            Session["grdApplicableProductInformation_Row"] = null;
                                                            hdfSearchComponent.Value = "";

                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as TextBox);
                                                        }
                                                        Session["grdApplicableProductInformation_Row"] = null;
                                                    }
                                                }
                                            }
                                            break;


                                    }
                                }
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                Session[BL_Common.Common.Const_Search_Component_Session] = null;
                                hdfSoftwareSubComponentID.Value = "";
                                hdfSearchComponent.Value = "";
                            }
                            break;
                    }
                }
            }
        }
        //protected void btnrdwinClose_Click(object sender, EventArgs e)
        //{
        //    ArrayList varControlArrayList = new ArrayList();
        //    string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
        //    //Exit
        //    if (varSearchComponent.Length == 1)
        //    {
        //        ViewState["PP_MFeedback_DataSet"]=null;
        //        ViewState["PP_MFeedback_Detail"]=null;
        //        Session["PP_MFeedback_Detail_Original"]=null;
        //        Session["PP_MFeedback_DataAdapter"]=null;
        //        ViewState["PP_MQuestionChoices"]=null;
        //        ViewState["PP_MQuestionChoices_Original"]=null;
        //        ViewState["PP_MApplicableProduct"]=null;
        //        ViewState["PP_MApplicableProduct_Original"]=null;
        //        ViewState["PP_MQuestionChoices_Original_Empty"]=null;
        //        Session["grdPreferenceHeadingInformation_Row"] = null;
        //        Session[BL_Common.Common.Const_Search_Component_Session] = null;
        //        Session["ItemCommon"] = null;
        //        Session["grdPreferenceHeadingInformation_Row"] = null;
        //        return;
        //    }
        //    //Exit
        //    else

        //    if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
        //    {
        //        if (varSearchComponent.Length > 1)
        //        {
        //            switch (Convert.ToInt16(varSearchComponent[0]))
        //            {
        //                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback:
        //                    {

        //                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
        //                        {
        //                            varControlArrayList.Add(hdfCode);
        //                            varControlArrayList.Add(txtCode);
        //                            varControlArrayList.Add(txtDescription);
        //                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
        //                            if ((txtCode.Text != "") && (txtDescription.Text != ""))
        //                            {
        //                                ViewState["Search_From_TextChange"] = true;
        //                                btnSearch_Click(sender, e);
        //                            }
        //                            else
        //                            {
        //                                txtCode.Focus();
        //                            }
        //                        }

        //                    }
        //                    break;
        //                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign:
        //                    {
        //                        if (hdfSearchComponent.Value != "")
        //                        {
        //                            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
        //                            if (varSearchComponent_Grid[2] ==grdPreferenceHeadingInformation.ID)
        //                            {
        //                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPreferenceHeadingInformation_Row"];
        //                                if (varSearchComponent[1].ToString() == pconst_grdPreferenceHeadingInformation_JobDesignCode)
        //                                {
        //                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesignID].Controls[0] as RadNumericTextBox);
        //                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesignCode].Controls[0] as TextBox);
        //                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesign].Controls[0] as TextBox);
        //                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[0]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
        //                                    //if ((e1.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesignID].Controls[0] as RadNumericTextBox).Tex)
        //                                    //{
        //                                    //    ViewState["Search_From_TextChange"] = true;

        //                                    //}
        //                                    //else
        //                                    //{
        //                                    //    txtCode.Focus();
        //                                    //}
        //                                    Session["grdPreferenceHeadingInformation_Row"] = null;
        //                                    hdfSearchComponent.Value = "";
        //                                }
        //                                Session["grdPreferenceHeadingInformation_Row"] = null;
        //                            }
        //                        }
        //                    }
        //                    break;
        //                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
        //                    {
        //                        if (hdfSearchComponent.Value != "")
        //                        {
        //                            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
        //                            if (varSearchComponent_Grid[2] == grdApplicableProductInformation.ID)
        //                            {
        //                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdApplicableProductInformation_Row"];
        //                                if (varSearchComponent[1].ToString() == pconst_grdApplicableProductInformation_ProductCode)
        //                                {
        //                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdApplicableProductInformation_ProductID].Controls[0] as RadNumericTextBox);
        //                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as TextBox);
        //                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdApplicableProductInformation_Product].Controls[0] as TextBox);
        //                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[0]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);
        //                                    Session["grdApplicableProductInformation_Row"] = null;
        //                                    hdfSearchComponent.Value = "";
        //                                }
        //                                Session["grdApplicableProductInformation_Row"] = null;
        //                            }
        //                        }
        //                    }
        //                    break; 
        //            }
        //        }

        //        Session[BL_Common.Common.Const_Search_Component_Session] = null;
        //        Session[BL_Common.Common.Const_Search_Component_Session] = null;
        //        hdfSoftwareSubComponentID.Value = "";
        //    }
        //}        

        protected void dsQuestionTypeID_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsQuestionTypeID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_QuestionType);
        }

        protected void grdPreferenceHeadingInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPreferenceHeadingInformation.DataSource = (ViewState["PP_MFeedback_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_MFeedback];
            }
        }

        protected void grdPreferenceHeadingInformation_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_Feedback"] == true)
            {
                for (int i = 0; i < grdPreferenceHeadingInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdPreferenceHeadingInformation, (ViewState["PP_MFeedback_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_MFeedback], pconst_grdPreferenceHeadingInformation_Edit, pconst_grdPreferenceHeadingInformation_Delete, i);
                }
                ViewState["SetReadOnlyColumn_Feedback"] = false;
            }
        }

        protected void grdPreferenceHeadingInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdPreferenceHeadingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdPreferenceHeadingInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdPreferenceHeadingInformation);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            int varModuleDetailID;
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                ViewState["FeedbackSerialNo"] = grdPreferenceHeadingInformation.Items.Count + 1;
                varModuleDetailID = Convert.ToInt32((item[pconst_grdPreferenceHeadingInformation_FeedBackDetailID].Controls[0] as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdPreferenceHeadingInformation_FeedBackDetailID].Controls[0] as RadNumericTextBox).Text);
                ViewState["QuestionTypeChoice"] = (item[pconst_grdPreferenceHeadingInformation_QuestionTypeID].Controls[0] as RadComboBox).SelectedValue;
                if ((item[pconst_grdPreferenceHeadingInformation_SerialNo].Controls[0] as RadNumericTextBox).Text != "")
                {
                    ViewState["FeedbackSerialNo"] = (item[pconst_grdPreferenceHeadingInformation_SerialNo].Controls[0] as RadNumericTextBox).Text;
                }
                //Add Auto sequence number in item InitInsert Command
                if (Convert.ToBoolean(ViewState["IsInitInsertMode"]) == true)
                {
                    if (grdPreferenceHeadingInformation.Items.Count == 0)
                    {
                        (item[pconst_grdPreferenceHeadingInformation_SequenceNo].Controls[0] as RadNumericTextBox).Text = (Convert.ToInt32((item[pconst_grdPreferenceHeadingInformation_SequenceNo].Controls[0] as RadNumericTextBox).Text) + 1).ToString();
                    }
                    else
                    {
                        (item[pconst_grdPreferenceHeadingInformation_SequenceNo].Controls[0] as RadNumericTextBox).Text = (grdPreferenceHeadingInformation.Items.Count + 1).ToString();
                    }
                    ViewState["IsInitInsertMode"] = false;
                }

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (item[pconst_grdPreferenceHeadingInformation_SequenceNo].Controls[0] as RadNumericTextBox));
                //if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                //{
                //    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPreferenceHeadingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdPreferenceHeadingInformation_SequenceNo].Controls[0] as RadNumericTextBox), (item[pconst_grdPreferenceHeadingInformation_JobDesignCode].Controls[0] as TextBox));
                //}
                //else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPreferenceHeadingInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdPreferenceHeadingInformation_SequenceNo].Controls[0] as RadNumericTextBox), (item[pconst_grdPreferenceHeadingInformation_JobDesign].Controls[0] as TextBox));
                }
            }
            if (e.Item is GridCommandItem)
            {
                Session["grdPreferenceHeadingInformation_CommandItem"] = e;
                //Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
                hdfItemCommandLabelName.Value = pconst_grdPreferenceHeadingInformation_SequenceNo + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }
        protected void grdPreferenceHeadingInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["ItemCommon"] = e;
                Session["grdPreferenceHeadingInformation_Row"] = e;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesignCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesignCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobDesign_TextChanged);
                    //((e.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesignCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdPreferenceHeadingInformation.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesignCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPreferenceHeadingInformation_JobDesignCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPreferenceHeadingInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_QuestionTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_QuestionTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbQuestionType_SelectedIndexChanged);


                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesign].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesign].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobDesign_TextChanged);
                    //((e.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesign].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdPreferenceHeadingInformation.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, ((e.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesign].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdPreferenceHeadingInformation_JobDesignCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdPreferenceHeadingInformation.ID);

                    ((e.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_QuestionTypeID].Controls[0] as RadComboBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_QuestionTypeID].Controls[0] as RadComboBox).SelectedIndexChanged += new RadComboBoxSelectedIndexChangedEventHandler(cmbQuestionType_SelectedIndexChanged);

                }
            }
        }
        protected void cmbQuestionType_SelectedIndexChanged(object sender, EventArgs args)
        {
            GridEditableItem varGridEditableItem = (sender as RadComboBox).NamingContainer as GridEditableItem;
            CheckBox chkCompulsary = varGridEditableItem[pconst_grdPreferenceHeadingInformation_Compulsory].Controls[0] as CheckBox;

            RadComboBox cmbQuestionType = (sender as RadComboBox);
            string questype = cmbQuestionType.SelectedValue.ToString();
            ViewState["QuestionTypeChangeOnUpdate"] = cmbQuestionType.SelectedValue.ToString();

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkCompulsary);
        }

        protected void grdPreferenceHeadingInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user                                   

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                ViewState["Set_Edit_Delete_Column_FeedbackDetail"] = true;
                ViewState["Set_Edit_Delete_Column_QuestionChoices"] = true;
                ViewState["Set_Edit_Delete_Column_ApplicableProduct"] = true;
                ViewState["QuestionTypeChangeOnUpdate"] = "0";

                if ((e.CommandName == RadGrid.UpdateCommandName) || (e.CommandName == RadGrid.PerformInsertCommandName))
                {
                    DataRow[] dr;
                    dr = (ViewState["PP_MQuestionChoices"] as DataSet).Tables[0].Select("Delete=false and FeedbackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackDetailID"].ToString()) + "and FeedbackSerialNo =" + Convert.ToInt32(ViewState["FeedbackSerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackSerialNo"].ToString()));
                    //dr = (ViewState["PP_MQuestionChoices"] as DataSet).Tables[0].Select("Delete=false and FeedbackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackDetailID"].ToString()));
                    if ((dr.Length == 0) && (ViewState["QuestionTypeChoice"].ToString() == pconstDataSet_Table_PP_MQuestionType_Choices))
                    {
                        e.Canceled = true;
                        return;
                    }
                    ViewState["FeedbackDetail_Edit_Flag"] = false;
                    grdQuestionChoices.Rebind();
                    grdApplicableProductInformation.Rebind();
                }

                Update_Single_Row_In_Dataset(e);
                if (e.CommandName == RadGrid.UpdateCommandName)
                {
                    if (grdQuestionChoices.EditItems.Count > 0 || grdApplicableProductInformation.EditItems.Count > 0 || grdQuestionChoices.MasterTableView.IsItemInserted == true || grdApplicableProductInformation.MasterTableView.IsItemInserted == true)
                    {
                        ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                        e.Canceled = true;
                        return;
                    }

                    ViewState["FeedbackSerialNo"] = (grdPreferenceHeadingInformation.Items[e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_SerialNo].Controls[0] as RadNumericTextBox).Text;
                    ViewState["FeedbackDetailID"] = (grdPreferenceHeadingInformation.Items[e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_FeedBackDetailID].Controls[0] as RadNumericTextBox).Text;
                    string val = ViewState["QuestionTypeChangeOnUpdate"].ToString();
                    if (Convert.ToByte(ViewState["QuestionTypeChangeOnUpdate"]) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_QuestionType.Descriptive))
                    {
                        DataRow[] dr;

                        dr = (ViewState["PP_MQuestionChoices"] as DataSet).Tables[pconstDataSet_Table_PP_MQuestionChoices].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"]) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"]));
                        if (dr.Length > 0)
                        {
                            ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                            //e.Canceled = true;
                            //return;
                        }
                        ViewState["QuestionTypeChangeOnUpdate"] = "0";
                    }

                }

                if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    ViewState["FeedbackDetailID"] = grdPreferenceHeadingInformation.Items[e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_FeedBackDetailID].Text;
                    if (Convert.ToInt32(ViewState["FeedbackDetailID"]) != 0)
                    {
                        ViewState["FeedbackSerialNo"] = 0.ToString();
                    }
                    else
                    {
                        ViewState["FeedbackSerialNo"] = grdPreferenceHeadingInformation.Items[e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_SerialNo].Text;
                    }
                    //MarkUnmarkDeleteForGrids();
                    ViewState["Set_Edit_Delete_Column_QuestionChoices"] = true;
                    ViewState["Set_Edit_Delete_Column_ApplicableProduct"] = true;
                    grdApplicableProductInformation.Rebind();
                    grdQuestionChoices.Rebind();

                }
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["PP_MFeedback_Detail"] = null;
                ViewState["PP_MFeedback_Detail"] = (ViewState["PP_MFeedback_Detail_Original"] as DataSet).Copy();
                ViewState["Set_Edit_Delete_Column_QuestionChoices"] = true;
                ViewState["Set_Edit_Delete_Column_ApplicableProduct"] = true;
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
                ViewState["Set_Edit_Delete_Column_FeedbackDetail"] = true;
                ViewState["SetReadOnlyColumn_Feedback"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                        return;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_Feedback"] = true;
                        grdPreferenceHeadingInformation.Rebind();
                    }

                    //string testVal = (e.Item.FindControl("cmbQuestionTypeID") as RadComboBox).SelectedValue.ToString();
                    ViewState["Set_Edit_Delete_Column_FeedbackDetail"] = true;
                    ViewState["FeedbackSerialNo"] = (grdPreferenceHeadingInformation.Items[e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_SerialNo]).Text;
                    ViewState["QuestionTypeChoice"] = (grdPreferenceHeadingInformation.Items[e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_QuestionTypeID]).Text;
                    ViewState["FeedbackDetailID"] = (grdPreferenceHeadingInformation.Items[e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_FeedBackDetailID]).Text;
                    ViewState["FeedbackDetail_Edit_Flag"] = true;

                    //if (Convert.ToInt16(ViewState["FeedbackDetailID"]) != 0)
                    //{
                    //    ViewState["FeedbackSerialNo"] = "0";
                    //}

                    grdQuestionChoices.Rebind();
                    grdApplicableProductInformation.Rebind();
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdPreferenceHeadingInformation.EditItems.Count != 0) || (grdPreferenceHeadingInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                    //else
                    //{
                    //    grdPreferenceHeadingInformation.Rebind();
                    //}
                    ViewState["IsInitInsertMode"] = true;

                    //ViewState["FeedbackSerialNo"] = 0;// grdPreferenceHeadingInformation.Items.Count; //grdQuestionChoices.Items.Count;
                    ViewState["FeedbackSerialNo"] = grdPreferenceHeadingInformation.Items.Count + 1; //grdQuestionChoices.Items.Count;
                    ViewState["QuestionTypeChoice"] = "";
                    ViewState["FeedbackDetailID"] = 0;
                    ViewState["FeedbackDetail_Edit_Flag"] = true;
                    //grdQuestionChoices.Rebind();
                    //grdApplicableProductInformation.Rebind();
                }
                if (e.CommandName == RadGrid.CancelCommandName)
                {
                    if (grdQuestionChoices.EditItems.Count > 0 || grdApplicableProductInformation.EditItems.Count > 0 || grdQuestionChoices.MasterTableView.IsItemInserted == true || grdApplicableProductInformation.MasterTableView.IsItemInserted == true)
                    {
                        ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                        e.Canceled = true;
                        return;
                    }
                    // question choices validations on grdPreferenceHeadingINformation Cancel command
                    DataRow[] drApplicableProducts;
                    DataSet My_DataSet_ApplicableProduct = (ViewState["PP_MApplicableProduct"] as DataSet);
                    drApplicableProducts = My_DataSet_ApplicableProduct.Tables[0].Select("Delete=false and OldProductID=0");// + Convert.ToInt32(ViewState["FeedbackDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackDetailID"].ToString()) + "and FeedbackSerialNo =" + Convert.ToInt32(ViewState["FeedbackSerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackSerialNo"].ToString()));
                    if (drApplicableProducts.Length > 0)
                    {
                        for (int i = 0; i < drApplicableProducts.Length; i++)
                        {
                            drApplicableProducts[i].Delete();
                        }
                        My_DataSet_ApplicableProduct.AcceptChanges();
                        ViewState["PP_MApplicableProduct"] = My_DataSet_ApplicableProduct;
                        grdApplicableProductInformation.Rebind();
                    }

                    // question choices validations on grdPreferenceHeadingINformation Cancel command
                    DataRow[] drQuestionChoices;
                    drQuestionChoices = (ViewState["PP_MQuestionChoices"] as DataSet).Tables[0].Select("Delete=false and FeedbackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackDetailID"].ToString()) + "and FeedbackSerialNo =" + Convert.ToInt32(ViewState["FeedbackSerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackSerialNo"].ToString()));
                    if (e.Item.ItemIndex == -1)
                    {
                        if ((drQuestionChoices.Length != 0) && (ViewState["QuestionTypeChoice"].ToString() == pconstDataSet_Table_PP_MQuestionType_Choices))
                        {
                            e.Canceled = true;
                            grdQuestionChoices.Rebind();
                            grdApplicableProductInformation.Rebind();
                            return;
                        }
                    }
                    else
                    {
                        //else part due still.........
                        //e.Canceled = true;
                        grdQuestionChoices.Rebind();
                        grdApplicableProductInformation.Rebind();
                        return;
                    }
                    ViewState["Set_Edit_Delete_Column_FeedbackDetail"] = true;
                    ViewState["FeedbackSerialNo"] = 0;
                    ViewState["QuestionTypeChoice"] = "";
                    ViewState["FeedbackDetailID"] = 0;
                    ViewState["FeedbackDetail_Edit_Flag"] = false;
                    //grdQuestionChoices.Rebind();
                    //grdApplicableProductInformation.Rebind();
                }
            }
            if (e.CommandName == "RowClick")
            {
                //if ((grdPreferenceHeadingInformation.EditItems.Count != 0) || (grdPreferenceHeadingInformation.MasterTableView.IsItemInserted == true))
                //{
                //    e.Canceled = true;
                //    return;
                //}
                if (grdPreferenceHeadingInformation.Items.Count != 0)
                {
                    ViewState["Set_Edit_Delete_Column_FeedbackDetail"] = true;
                    ViewState["FeedbackSerialNo"] = (grdPreferenceHeadingInformation.Items[e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_SerialNo]).Text;
                    ViewState["QuestionTypeChoice"] = (grdPreferenceHeadingInformation.Items[e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_QuestionTypeID]).Text;
                    ViewState["FeedbackDetailID"] = (grdPreferenceHeadingInformation.Items[e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_FeedBackDetailID]).Text;
                    ViewState["FeedbackDetail_Edit_Flag"] = true;
                }
                if (e.Item.IsInEditMode == false)
                {
                    //string testVal = (grdPreferenceHeadingInformation.Items[e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_QuestionTypeID]).Text;
                    ViewState["FeedbackSerialNo"] = (grdPreferenceHeadingInformation.Items[e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_SerialNo]).Text;
                    ViewState["QuestionTypeChoice"] = (grdPreferenceHeadingInformation.Items[e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_QuestionTypeID]).Text;
                    ViewState["FeedbackDetailID"] = (grdPreferenceHeadingInformation.Items[e.Item.ItemIndex][pconst_grdPreferenceHeadingInformation_FeedBackDetailID]).Text;
                    ViewState["FeedbackDetail_Edit_Flag"] = true;

                    grdQuestionChoices.Rebind();
                    grdApplicableProductInformation.Rebind();
                }

                if (
                    (e.CommandName == RadGrid.CancelCommandName)
                    || (e.CommandName == RadGrid.UpdateCommandName)
                    || (e.CommandName == RadGrid.PerformInsertCommandName)
                )
                {
                    ViewState["Enable_Edit_Delete_Column"] = false;
                    ViewState["FeedbackDetailID"] = 0.ToString();
                    ViewState["FeedbackSerialNo"] = 0.ToString();
                    grdQuestionChoices.Rebind();
                    grdApplicableProductInformation.Rebind();
                }

            }

        }

        BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Validation_For_QuestionChoiceType(string varQuestionChoice)
        {
            DataRow[] dr;
            dr = (ViewState["PP_MQuestionChoices"] as DataSet).Tables[pconstDataSet_Table_PP_MQuestionChoices].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"]) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"]));
            //dr = (ViewState["PP_MQuestionChoices"] as DataSet).Tables[pconstDataSet_Table_PP_MQuestionChoices].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"]));                
            if (dr.Length == 0)
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            else
            {
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
        }


        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            //System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, 0, 0, txtCode.Text, "", false);
            ViewState["ImageButtonClicked"] = false;
            if (My_DataRow["Code"].ToString() != "")
            {
                hdfCode.Value = My_DataRow["ID"].ToString();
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
        protected void txtJobDesign_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdPreferenceHeadingInformation_JobDesignCode.ToString()), out My_DataRow);
            ////Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, (sender as TextBox).Text.ToString(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);
            (varGridEditableItem[pconst_grdPreferenceHeadingInformation_JobDesignID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdPreferenceHeadingInformation_JobDesignCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdPreferenceHeadingInformation_JobDesign].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
        }

        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdApplicableProductInformation_ProductCode.ToString()), out My_DataRow);
            ////Search.Quick_Search(Session, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, (sender as TextBox).Text.ToString(), true, ref My_DataSet, out My_DataRow, out My_SqlDataAdapter);
            (varGridEditableItem[pconst_grdApplicableProductInformation_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdApplicableProductInformation_Product].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            ViewState["SearchComponentButtonClicked"] = false;

            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as TextBox);
        }

        //protected void txtCode_TextChanged(object sender, EventArgs e)
        //{
        //    DataRow My_DataRow;
        //    Search.Quick_Search1(Session,(Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedback, txtCode.Text, true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
        //    ViewState["ImageButtonClicked"] = false;
        //    if (My_DataRow["Code"].ToString() != "")
        //    {
        //        hdfCode.Value = My_DataRow["ID"].ToString();
        //        txtCode.Text = My_DataRow["Code"].ToString();
        //        txtDescription.Text = My_DataRow["Description"].ToString();
        //        ViewState["Search_From_TextChange"] = true;
        //    }
        //}



        protected void grdApplicableProductInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                DataRow[] dr;
                dr = (ViewState["PP_MApplicableProduct"] as DataSet).Tables[pconstDataSet_Table_PP_MFeedBackDetail_ApplicableProduct].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"]) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"]));
                if (dr.Length == 0)
                {
                    grdApplicableProductInformation.DataSource = (ViewState["PP_MApplicableProduct_Original_Empty"] as DataSet).Tables[pconstDataSet_Table_PP_MFeedBackDetail_ApplicableProduct];
                }
                else
                {
                    grdApplicableProductInformation.DataSource = dr;
                }
            }
        }

        protected void grdApplicableProductInformation_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_ApplicableProduct"] == true)
            {

                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MApplicableProduct"];
                DataRow[] MyDataRow_FilteredRows;
                DataRow[] SQL_MyDataRow_ApplicableProduct;

                string fbdid = ViewState["FeedbackDetailID"].ToString() + "," + ViewState["FeedbackSerialNo"].ToString();
                MyDataRow_FilteredRows = SQL_MyDataSet_Detail_Information.Tables[0].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackDetailID"].ToString()) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackSerialNo"].ToString()));

                if (MyDataRow_FilteredRows.Length > 0)
                {
                    DataTable SQL_MyDataTable_ApplicableProduct = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MFeedbackDetail].Copy();
                    SQL_MyDataTable_ApplicableProduct.TableName = "Feedback_ApplicableProduct";
                    SQL_MyDataTable_ApplicableProduct.Rows.Clear();
                    //SQL_MyDataRowQuestionChoices = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MFeedbackDetail].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackDetailID"].ToString()));
                    SQL_MyDataRow_ApplicableProduct = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MFeedbackDetail].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackDetailID"].ToString()) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackSerialNo"].ToString()));


                    for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
                    {
                        SQL_MyDataRow_ApplicableProduct[i] = SQL_MyDataTable_ApplicableProduct.NewRow();
                        for (int j = 0; j < MyDataRow_FilteredRows[i].ItemArray.Length; j++)
                        {
                            SQL_MyDataRow_ApplicableProduct[i][j] = MyDataRow_FilteredRows[i].ItemArray[j];
                        }
                        SQL_MyDataTable_ApplicableProduct.Rows.Add(SQL_MyDataRow_ApplicableProduct[i]);
                    }

                    for (int i = 0; i < grdApplicableProductInformation.Items.Count; i++)
                    {
                        grdApplicableProductInformation.Items[i][pconst_grdApplicableProductInformation_FeedbackSerialNo].Text = Convert.ToString((grdApplicableProductInformation.CurrentPageIndex * grdApplicableProductInformation.PageSize) + (i + 1));
                        BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdApplicableProductInformation, SQL_MyDataTable_ApplicableProduct, pconst_grdApplicableProductInformation_Edit, pconst_grdApplicableProductInformation_Delete, i);
                    }
                    //for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
                    //{
                    //    grdApplicableProductInformation.Items[i][pconst_grdApplicableProductInformation_FeedbackSerialNo].Text = Convert.ToString((grdApplicableProductInformation.CurrentPageIndex * grdApplicableProductInformation.PageSize) + (i + 1));
                    //    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdApplicableProductInformation, SQL_MyDataTable_ApplicableProduct, pconst_grdApplicableProductInformation_Edit, pconst_grdApplicableProductInformation_Delete, i);
                    //}                    
                    ViewState["Set_Edit_Delete_Column_ApplicableProduct"] = false;
                }
                else if (grdApplicableProductInformation.Items.Count > 0 && MyDataRow_FilteredRows.Length == 0)
                {
                    //grdApplicableProductInformation.Rebind();
                }
            }
        }

        protected void grdApplicableProductInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user  
            //
            //if (grdPreferenceHeadingInformation.MasterTableView.IsItemInserted == false && (grdPreferenceHeadingInformation.EditItems.Count == 0))
            //{
            //    ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
            //    e.Canceled = true;
            //    return;
            //}


            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_Applicable_Product(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["PP_MApplicableProduct"] = null;
                ViewState["PP_MApplicableProduct"] = (ViewState["PP_MApplicableProduct_Original"] as DataSet).Copy();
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

                ViewState["Set_Edit_Delete_Column_ApplicableProduct"] = true;


                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    if (grdApplicableProductInformation.Items[e.Item.ItemIndex][pconst_grdApplicableProductInformation_ProductID].Text == grdApplicableProductInformation.Items[e.Item.ItemIndex][pconst_grdApplicableProductInformation_OldProductID].Text)
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString());
                        return;
                    }
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (Convert.ToInt32(ViewState["FeedbackSerialNo"]) == 0)
                    {
                        ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        e.Canceled = true;
                        return;
                    }

                    if ((grdApplicableProductInformation.EditItems.Count != 0) || (grdApplicableProductInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
                ViewState["SetReadOnlyColumn_ApplicableProduct"] = true;
            }

        }
        protected void grdApplicableProductInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //Session["ItemCommon"] = e;
                Session["grdApplicableProductInformation_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    ((e.Item as GridEditableItem)[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductCode_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdApplicableProductInformation.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdApplicableProductInformation_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdApplicableProductInformation.ID);
                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductCode_TextChanged);
                    ((e.Item as GridEditableItem)[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as TextBox).Attributes.Add("onfocus", "Set_Value(" + hdfSearchComponent.ID + "," + e.Item.ItemIndex + "," + grdApplicableProductInformation.ID + ")");
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdApplicableProductInformation_ProductCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdApplicableProductInformation.ID);
                }
            }
        }
        protected void grdApplicableProductInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdApplicableProductInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdApplicableProductInformation, e);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdApplicableProductInformation);

            if (e.Item is GridCommandItem)
            {
                if (grdPreferenceHeadingInformation.Items.Count > 0)
                {
                    if (Convert.ToInt32(ViewState["FeedbackSerialNo"]) != 0)
                    {

                        ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = hdfModuleDetailID.Value;
                    }
                    else
                    {
                        ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = "";
                    }
                }
            }

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                (item[pconst_grdApplicableProductInformation_Product].Controls[0] as TextBox).ReadOnly = true;
                //if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                //{
                //    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdApplicableProductInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as RadNumericTextBox), (item[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as TextBox));
                //}
                //else
                //{
                //    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdApplicableProductInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdApplicableProductInformation_Product].Controls[0] as RadNumericTextBox), (item[pconst_grdApplicableProductInformation_Product].Controls[0] as TextBox));
                //}
            }

        }

        protected void grdQuestionChoices_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                DataRow[] dr;
                string testid = ViewState["FeedbackDetailID"].ToString() + "," + ViewState["FeedbackSerialNo"].ToString();
                dr = (ViewState["PP_MQuestionChoices"] as DataSet).Tables[pconstDataSet_Table_PP_MQuestionChoices].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"]) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"]));
                //dr = (ViewState["PP_MQuestionChoices"] as DataSet).Tables[pconstDataSet_Table_PP_MQuestionChoices].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"]));                
                if (dr.Length == 0)
                {
                    grdQuestionChoices.DataSource = (ViewState["PP_MQuestionChoices_Original_Empty"] as DataSet).Tables[pconstDataSet_Table_PP_MQuestionChoices];
                }
                else
                {
                    grdQuestionChoices.DataSource = dr;
                }
            }
        }

        protected void grdQuestionChoices_PreRender(object sender, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column_QuestionChoices"] == true)
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MQuestionChoices"];
                DataRow[] MyDataRow_FilteredRows;
                DataRow[] SQL_MyDataRowQuestionChoices;

                string fbdid = ViewState["FeedbackDetailID"].ToString() + "," + ViewState["FeedbackSerialNo"].ToString();
                MyDataRow_FilteredRows = SQL_MyDataSet_Detail_Information.Tables[0].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackDetailID"].ToString()) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackSerialNo"].ToString()));

                if (MyDataRow_FilteredRows.Length > 0)
                {
                    DataTable SQL_MyDataTableQuestionChoices = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MQuestionChoices].Copy();
                    SQL_MyDataTableQuestionChoices.TableName = "Feedback_QuestionChoices";
                    SQL_MyDataTableQuestionChoices.Rows.Clear();
                    SQL_MyDataRowQuestionChoices = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_MFeedbackDetail].Select("FeedBackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackDetailID"].ToString()) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackSerialNo"].ToString()));


                    for (int i = 0; i < MyDataRow_FilteredRows.Length; i++)
                    {
                        SQL_MyDataRowQuestionChoices[i] = SQL_MyDataTableQuestionChoices.NewRow();
                        for (int j = 0; j < MyDataRow_FilteredRows[i].ItemArray.Length; j++)
                        {
                            SQL_MyDataRowQuestionChoices[i][j] = MyDataRow_FilteredRows[i].ItemArray[j];
                        }
                        SQL_MyDataTableQuestionChoices.Rows.Add(SQL_MyDataRowQuestionChoices[i]);
                    }
                    for (int i = 0; i < grdQuestionChoices.Items.Count; i++)
                    {
                        grdQuestionChoices.Items[i][pconst_grdQuestionChoices_FeedbackSerialNo].Text = Convert.ToString((grdQuestionChoices.CurrentPageIndex * grdQuestionChoices.PageSize) + (i + 1));
                        BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdQuestionChoices, SQL_MyDataTableQuestionChoices, pconst_grdQuestionChoices_Edit, pconst_grdQuestionChoices_Delete, i);
                    }
                    ViewState["Set_Edit_Delete_Column_QuestionChoices"] = false;
                }
            }
        }

        protected void grdQuestionChoices_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user             
            //int fbsrno = Convert.ToInt32(ViewState["FeedbackSerialNo"]);
            //if (grdPreferenceHeadingInformation.MasterTableView.IsItemInserted == false && (grdPreferenceHeadingInformation.EditItems.Count == 0))
            //{
            //    ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
            //    e.Canceled = true;
            //    return;
            //}

            //grid item = grdPreferenceHeadingInformation.MasterTableView.CommandItemTemplate;
            //int countcols = grdPreferenceHeadingInformation.HeaderContextMenu.Items.Count;
            //foreach (GridColumn cols in grdPreferenceHeadingInformation.Columns)
            //{
            //    string colname = cols.HeaderText;
            //}
            //string text= (grdPreferenceHeadingInformation.HeaderContextMenu.Items[0].FindControl("lblFixedColumnValue") as Label).Text;

            //int fbsn=Convert.ToInt32(ViewState["FeedbackSerialNo"]);

            //string choice = BL_Common.Common.Enum_Auto_PP_QuestionType.Choices.ToString();
            //if (Convert.ToInt16(ViewState["QuestionTypeChangeOnUpdate"]) != pconstDataSet_Table_PP_MQuestionType_ChoicesID && (ViewState["QuestionTypeChoice"].ToString() != pconstDataSet_Table_PP_MQuestionType_Choices && Convert.ToByte(ViewState["QuestionTypeChoice"]) != Convert.ToByte(BL_Common.Common.Enum_Auto_PP_QuestionType.Choices)))
            //{
            //    ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
            //    e.Canceled = true;
            //    return;
            //}

            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_Question_Choices(e);

            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["PP_MQuestionChoices"] = null;
                ViewState["PP_MQuestionChoices"] = (ViewState["PP_MQuestionChoices_Original"] as DataSet).Copy();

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

                //ViewState["SetReadOnlyColumn_QuestionChoices"] = true;
                ViewState["Set_Edit_Delete_Column_QuestionChoices"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                }
                else if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if (Convert.ToInt32(ViewState["FeedbackSerialNo"]) == 0)
                    {
                        ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        e.Canceled = true;
                        return;
                    }
                    else if (Convert.ToByte(ViewState["QuestionTypeChangeOnUpdate"]) != Convert.ToByte(BL_Common.Common.Enum_Auto_PP_QuestionType.Choices) && (ViewState["QuestionTypeChoice"].ToString() != BL_Common.Common.Enum_Auto_PP_QuestionType.Choices.ToString()))
                    {
                        ajxmngr.Alert((ViewState["PP_MFeedback_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                        e.Canceled = true;
                        return;
                    }
                    if ((grdQuestionChoices.EditItems.Count != 0) || (grdQuestionChoices.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
                ViewState["SetReadOnlyColumn_QuestionChoices"] = true;
            }

        }
        protected void grdQuestionChoices_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                //Session["ItemCommon"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    //((e.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesignCode].Controls[0] as TextBox).AutoPostBack = true;
                    //((e.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesignCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobDesign_TextChanged);
                }
                else
                {
                    //((e.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesignCode].Controls[0] as TextBox).AutoPostBack = true;
                    //((e.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesignCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobDesign_TextChanged);
                }
            }
        }

        protected void grdQuestionChoices_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdQuestionChoices, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdQuestionChoices, e);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdQuestionChoices);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridCommandItem)
            {
                if (grdPreferenceHeadingInformation.Items.Count > 0)
                {
                    if (Convert.ToInt32(ViewState["FeedbackSerialNo"]) != 0)
                    {
                        ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = hdfModuleDetailID.Value;
                        GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPreferenceHeadingInformation_CommandItem"];
                        //string test = ((e1.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text;
                        //((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = ((e1.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text;
                    }
                    else
                    {
                        ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).Text = "";
                    }
                }
            }

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    //(e.Item.FindControl("txtChoice1") as RadTextBox).Visible = true;
                }
                else
                {
                    //(e.Item.FindControl("txtChoice") as RadTextBox).Visible = true;
                }
                string questiontypeTest = ViewState["QuestionTypeChoice"].ToString();
                //if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                //{
                //    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdQuestionChoices, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdQuestionChoices_Choices1].Controls[0] as RadNumericTextBox), (item[pconst_grdQuestionChoices_IsDefault].Controls[0] as TextBox));
                //}
                //else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdQuestionChoices, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdQuestionChoices_Choices].Controls[0] as TextBox), (item[pconst_grdQuestionChoices_IsDefault].Controls[0] as CheckBox));
                }
            }

        }

        private void Set_Question_Choices_Grid_Control_Value_From_DataSet()
        {

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MQuestionChoices"];

            DataRow[] SQL_Filtered_Rows;
            // SQL_Filtered_Rows = SQL_MyDataSet_Detail_Information.Tables[0].Select("FeedbackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackDetailID"].ToString()) + " and FeedbackSerialNo = " + Convert.ToInt32(ViewState["FeedbackSerialNo"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackSerialNo"].ToString()));
            SQL_Filtered_Rows = SQL_MyDataSet_Detail_Information.Tables[0].Select("FeedbackDetailID=" + Convert.ToInt32(ViewState["FeedbackDetailID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["FeedbackDetailID"].ToString()));

            try
            {
                for (int i = 0; i < grdQuestionChoices.Items.Count; i++)
                {
                    if (grdQuestionChoices.Items[i].IsInEditMode == true)
                    {
                        (grdQuestionChoices.Items[i][pconst_grdQuestionChoices_Choices].FindControl("txtChoices") as RadTextBox).Text = SQL_Filtered_Rows[i][pconst_grdQuestionChoices_Choices].ToString();
                        //(grdQuestionChoices.Items[i][pconst_grdQuestionChoices_Choices1].FindControl("txtChoices1") as RadTextBox).Text = SQL_Filtered_Rows[i][pconst_grdQuestionChoices_Choices1].ToString();
                    }
                    else
                    {
                        grdQuestionChoices.Items[i][pconst_grdQuestionChoices_Choices].Text = SQL_Filtered_Rows[i][pconst_grdQuestionChoices_Choices].ToString();
                    }
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
            }
            finally
            {

            }
        }
        //Search_Component
        protected void imgbtnCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }


        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdPreferenceHeadingInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtJobDesign_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesignCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtJobDesign_TextChanged(((e1.Item as GridEditableItem)[pconst_grdPreferenceHeadingInformation_JobDesignCode].Controls[0] as TextBox), e);
                    }
                }
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdApplicableProductInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdApplicableProductInformation_ProductCode].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    }
}

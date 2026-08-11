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

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TSetPreferences : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomer_JobPreference = 0;
        const byte pconstDataSet_Table_PP_MCustomer_JobPreferenceDetail = 0;        

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
        int pvarDataSet_RowCounter;

        const string pconst_CheckBox = "chk";
        const string pconst_Lable = "lbl";
        const string pconst_grdJobPreference_Select = "Select";
        const string pconst_grdJobPreference_JobPreferenceDetailID = "JobPreferenceDetailID";
        const string pconst_grdJobPreference_ReferenceID = "ReferenceID";
        const string pconst_grdJobPreference_JobPreferenceID = "JobPreferenceID";
        const string pconst_grdJobPreference_FeedBackDetailID = "FeedBackDetailID";
        const string pconst_grdJobPreference_QuestionTypeID = "QuestionTypeID";
        const string pconst_grdJobPreference_Questions = "Questions";
        const string pconst_grdJobPreference_QuestionChoicesID = "QuestionChoicesID";
        const string pconst_grdJobPreference_QuestionChoices = "QuestionChoices";
        const string pconst_grdJobPreference_Compulsory = "Compulsory";
        const string pconst_grdJobPreference_Preference = "Preference";
        const string pconst_grdJobPreference_DescriptiveAnswer = "DescriptiveAnswer";
        const string pconst_grdJobPreference_DescriptiveAnswer1 = "DescriptiveAnswer1";
        const string pconst_grdJobPreference_EffectiveFrom = "EffectiveFrom";
        const string pconst_grdJobPreference_EffectiveTo = "EffectiveTo";
        const string pconst_grdJobPreference_Createdby = "Createdby";
        const string pconst_grdJobPreference_CreationDate = "CreationDate";
        const string pconst_grdJobPreference_ModifyBy = "ModifyBy";
        const string pconst_grdJobPreference_ModificationDate = "ModificationDate";


        const int pconst_grdJobPreference_ColIndex_Select = 0;
        const int pconst_grdJobPreference_ColIndex_ReferenceID = 1;
        const int pconst_grdJobPreference_ColIndex_JobPreferenceID = 2;
        const int pconst_grdJobPreference_ColIndex_FeedBackDetailID = 3;
        const int pconst_grdJobPreference_ColIndex_QuestionTypeID = 4;
        const int pconst_grdJobPreference_ColIndex_Questions = 5;
        const int pconst_grdJobPreference_ColIndex_Compulsory = 6;
        const int pconst_grdJobPreference_ColIndex_Preference = 7;
        const int pconst_grdJobPreference_ColIndex_DescriptiveAnswer1 = 8;
        const int pconst_grdJobPreference_ColIndex_Createdby = 9;
        const int pconst_grdJobPreference_ColIndex_CreationDate = 10;
        const int pconst_grdJobPreference_ColIndex_ModifyBy = 11;
        const int pconst_grdJobPreference_ColIndex_ModificationDate = 12;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
            try
            {
                SQL_MyScreenInitialInformation_DataSet = (DataSet)ViewState["PP_MCustomer_JobPreference_Screen_Initial_Information_Session"];
                //*** Screen wise changes
                rqfvProductCode.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvTeethID.ErrorMessage = SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();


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

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MCustomer_JobPreference_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_MCustomer_JobPreference_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);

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
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes
                ViewState["CustomerJobPreferenceID"] = (Session["PP_MCustomer_JobPreference_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["JobPreferenceID"].ToString();
                ViewState["ReferenceID"] = (Session["PP_MCustomer_JobPreference_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["ReferenceID"].ToString();
                hdfProductID.Value = (Session["PP_MCustomer_JobPreference_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["ProductID"].ToString();
                txtProductCode.Text = (Session["PP_MCustomer_JobPreference_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["ProductCode"].ToString();
                txtProduct.Text = (Session["PP_MCustomer_JobPreference_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["Product"].ToString();
                hdfJobDesign.Value = (Session["PP_MCustomer_JobPreference_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["JobDesignID"].ToString();
                txtDesignCode.Text = (Session["PP_MCustomer_JobPreference_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["JobDesignCode"].ToString();
                txtDesign.Text = (Session["PP_MCustomer_JobPreference_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["JobDesign"].ToString();

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);

                //*** Screen wise changes

                lblCreatedBy.Text = (Session["PP_MCustomer_JobPreference_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblCreationDate.Text = (Session["PP_MCustomer_JobPreference_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModifyBy.Text = (Session["PP_MCustomer_JobPreference_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblModificationDate.Text = (Session["PP_MCustomer_JobPreference_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();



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
                Sql_MyDataSet = (Session["PP_MCustomer_JobPreference_DataSet"] as DataSet);
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);

                //*** Screen wise changes

                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["ProductID"] = Convert.ToInt32(hdfProductID.Value == "" ? "0" : hdfProductID.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["ProductCode"] = txtProductCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["Product"] = txtProduct.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["JobDesignID"] = Convert.ToInt32(hdfJobDesign.Value == "" ? "0" : hdfJobDesign.Value);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["JobDesignCode"] = txtDesignCode.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[pvarDataSet_RowCounter]["JobDesign"] = txtDesign.Text.Trim();

                Sql_MyDataSet.AcceptChanges();
                Session["PP_MCustomer_JobPreference_DataSet"] = Sql_MyDataSet;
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows[(int)ViewState["DataSet_RowCounter"]].Delete();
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
                ViewState["ReferenceID"] = 0;
                hdfProductID.Value = "";
                txtProductCode.Text = "";
                txtProduct.Text = "";
                hdfJobDesign.Value = "";
                txtDesignCode.Text = "";
                txtDesign.Text = "";
                cmbTeethID.SelectedValue = "";
                SelectCheckBoxes(false);
                
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerJobPreferenceID"]),
                      Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                                     Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                                     Convert.ToInt32(ViewState["ReferenceID"]), false);

                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;

                Session["PP_MCustomer_JobPreference_DataAdapter"] = null;
                Session["PP_MCustomer_JobPreference_DataSet"] = null;


            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTeethID, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_TeethID, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, (ViewState["CustomerID"].ToString() == ""?BL_Common.Common.Const_Zero_Value_In_String_DataType:ViewState["CustomerID"]), true);
        }

        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varJobPreferenceID, int varProductID, int varJobDesignID, int varReferenceID, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //if (varFromClearScreen == true)
                //{
                //    (Session["PP_MCustomer_JobPreference_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                //    Session["PP_MCustomer_JobPreference_Detail_DataSet_Original"] = (Session["PP_MCustomer_JobPreference_Detail_DataSet"] as DataSet).Copy();
                //}

                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdJobPreference);
                    Session["PP_MCustomer_JobPreference_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_MCustomer_JobPreference_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    //Grid New Code
                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_MCustomer_JobPreference_Search_Detail_Information(
                        (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_JobPreference,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        objLogin_Information.LoginFinancialYearID,
                        objLogin_Information.LoginUserID,
                        varReferenceID,
                        varJobPreferenceID,
                        varProductID,
                        varJobDesignID
                        );

                    Session["PP_MCustomer_JobPreference_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_MCustomer_JobPreference_Detail_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varJobPreferenceID, int varProductID, int varJobDesignID, int varReferenceID, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varJobPreferenceID, varProductID, varJobDesignID, varReferenceID, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdJobPreference.DataSource = (DataSet)Session["PP_MCustomer_JobPreference_Detail_DataSet_Original"];
                    grdJobPreference.VirtualItemCount = (Session["PP_MCustomer_JobPreference_Detail_DataSet_Original"] as DataSet).Tables[0].Rows.Count;

                    grdJobPreference.CurrentPageIndex = 0;
                    grdJobPreference.DataBind();
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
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
                SQL_MyDataSet_Detail_Information = (DataSet)Session["PP_MCustomer_JobPreference_Detail_DataSet"];

                for (int i = 0; i < grdJobPreference.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdJobPreference.CurrentPageIndex * grdJobPreference.PageSize) + i][pconst_grdJobPreference_Select] = (grdJobPreference.Items[i][pconst_grdJobPreference_Select].Controls[0] as CheckBox).Checked;
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdJobPreference.CurrentPageIndex * grdJobPreference.PageSize) + i][pconst_grdJobPreference_Questions] = (grdJobPreference.Items[i][pconst_grdJobPreference_Questions].Controls[0] as TextBox).Text;


                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdJobPreference.CurrentPageIndex * grdJobPreference.PageSize) + i][pconst_grdJobPreference_QuestionTypeID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_QuestionType.Descriptive))
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdJobPreference.CurrentPageIndex * grdJobPreference.PageSize) + i][pconst_grdJobPreference_DescriptiveAnswer] = (grdJobPreference.Items[i][pconst_grdJobPreference_Preference].FindControl("DescriptiveAnswer") as RadTextBox).Text;
                    }
                    else
                    {
                        SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdJobPreference.CurrentPageIndex * grdJobPreference.PageSize) + i][pconst_grdJobPreference_QuestionChoicesID] = (grdJobPreference.Items[i][pconst_grdJobPreference_Preference].FindControl("QuestionChoicesID") as RadComboBox).SelectedValue;
                    }
                }

                Session["PP_MCustomer_JobPreference_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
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

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {

            if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["PP_MCustomer_JobPreference_Detail_DataSet"] as DataSet).Tables[0], pconst_grdJobPreference_Select) == false)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());

                grdJobPreference.Focus();
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }

            for (byte i = 1; i <= 32; i++)
            {
                if (i == Convert.ToByte(cmbTeethID.SelectedValue))
                {
                    if ((FindControl(pconst_CheckBox + i) as CheckBox).Checked == true)
                    {
                        ajxmngr.Alert((ViewState["PP_MCustomer_JobPreference_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Four]["Description"].ToString());

                        grdJobPreference.Focus();
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }


            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (Session["PP_MCustomer_JobPreference_Detail_DataSet"] as DataSet);
            //GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;

            for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
            {
                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobPreference_Compulsory]) == true &&
                      Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobPreference_Select]) == false &&
                       Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobPreference_QuestionChoicesID]) == 0
                    )                    
                {

                    ajxmngr.Alert((ViewState["PP_MCustomer_JobPreference_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());

                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobPreference_QuestionTypeID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_QuestionType.Choices))
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobPreference, i, pconst_grdJobPreference_Select);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobPreference, i, pconst_grdJobPreference_Select);
                    }
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobPreference_Select]) == true &&
                    (SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobPreference_DescriptiveAnswer].ToString() == "" &&
                       Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobPreference_QuestionChoicesID]) == 0
                    )
                    )
                {

                    ajxmngr.Alert((ViewState["PP_MCustomer_JobPreference_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());

                    if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i][pconst_grdJobPreference_QuestionTypeID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_QuestionType.Choices))
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobPreference, i, pconst_grdJobPreference_Select);                        
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdJobPreference, i, pconst_grdJobPreference_Select);
                    }
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                

            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtProductCode, txtProductCode.ID, imgbtnProductCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, null, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, txtDesignCode, txtDesignCode.ID, imgbtnDesignCode.ID, "", 0, "");

            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_JobPreference, hlnkHelp);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_JobPreference, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MCustomer_JobPreference_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    if (objLogin_Information.LoginApplicationID == (byte)BL_Common.Common.Enum_Auto_MenuItem_Application.Company)
                    {
                        ViewState["CustomerID"] = Request.QueryString["ModuleID"];
                        ViewState["CustomerJobPreferenceID"] = Request.QueryString["JobPreferenceID"];
                    }
                    else
                    {
                        ViewState["CustomerID"] = objLogin_Information.LoginCustomerID;
                        ViewState["CustomerJobPreferenceID"] = objLogin_Information.LoginPreferenceFeedBackID;
                    }

                    ViewState["ReferenceID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;

                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();                    
                    
                    Fill_Combo();
                    Set_Validator_Error_Message();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    GetModuleWiseTeethNumberingSystem(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), Convert.ToInt32(ViewState["CustomerID"]));

                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerJobPreferenceID"]),
                        Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                        Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                        Convert.ToInt32(ViewState["ReferenceID"]),
                        true);
                    
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                    Set_Operation_Button();

                    if (objLogin_Information.MultiLanguageSupported == false || (objLogin_Information.OrganizationLanguageID == objLogin_Information.LoginLanguageID))
                    {
                        grdJobPreference.Columns[pconst_grdJobPreference_ColIndex_DescriptiveAnswer1].Visible = false;
                    }
                    else
                    {
                        grdJobPreference.Columns[pconst_grdJobPreference_ColIndex_DescriptiveAnswer1].Visible = true;
                    }
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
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
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            byte[] ArrayTeethID = new byte[32];
            byte varArrayIndex = 0;
            int varError_Number = 0;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        ArrayTeethID[varArrayIndex] = Convert.ToByte(cmbTeethID.SelectedValue);
                        varArrayIndex++;

                        for (byte i = 1; i <= 32; i++)
                        {
                            if ((FindControl(pconst_CheckBox + i) as CheckBox).Checked == true &&
                                    i != Convert.ToInt32(cmbTeethID.SelectedValue))
                            {
                                ArrayTeethID[varArrayIndex] = i;
                                varArrayIndex++;
                            }
                        }


                        varError_Number = objWS_ProductionPlanning.PP_MCustomer_JobPreference_Insert((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_JobPreference,
                        objLogin_Information.LoginFinancialYearID,
                        objLogin_Information.LoginReferenceID,
                        Convert.ToInt32(ViewState["CustomerID"]),
                        Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                        Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                        objLogin_Information.LoginUserID,
                        objLogin_Information.LoginUserID,
                        Session["PP_MCustomer_JobPreference_Detail_DataSet"] as DataSet,
                        ArrayTeethID as byte[]
                        );

                        //$$$ If insert into database is sucessful
                        if (varError_Number == 0)
                        {
                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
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

                        }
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
            }
            finally
            {
                objWS_ProductionPlanning = null;
            }
        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Search_Record();
        }

        protected void Search_Record()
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
                SearchResult = objWS_ProductionPlanning.PP_MCustomer_JobPreference_Search(
                            (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_JobPreference,
                            objLogin_Information.OrganizationLanguageID,
                            objLogin_Information.LoginLanguageID,
                            objLogin_Information.LoginUserID,
                            0,
                            objLogin_Information.LoginReferenceID,
                            Convert.ToInt32(ViewState["CustomerID"]),
                            Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                            Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                            Convert.ToByte(cmbTeethID.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbTeethID.SelectedValue),
                            out  Sql_MyDataSet, out SQL_MyDataAdapter);


                //$$$ If in search system found records
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["PP_MCustomer_JobPreference_DataSet"] = Sql_MyDataSet;
                    Session["PP_MCustomer_JobPreference_DataAdapter"] = SQL_MyDataAdapter;

                    ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                    ViewState["ScreenInEditMode"] = true;

                    Set_Control_Value_From_DataSet();
                    Set_Operation_Button();


                }
                //$$$ If in search system not found record
                else
                {
                    //lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString();
                    ViewState["ReferenceID"] = 0;
                    //ViewState["CustomerJobPreferenceID"] = 0;
                }
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
            }
            finally
            {
                objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }
        
        protected void btnCancel_Click(object sender, EventArgs e)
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

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            DataSet Sql_MyDataSet = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

            try
            { //$$$ If Screen in edit mode
                if ((bool)ViewState["ScreenInEditMode"] == true)
                {
                    SQL_MyDataAdapter = (SqlDataAdapter)Session["PP_MCustomer_JobPreference_DataAdapter"];
                    SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                    //$$$ If in search system found records
                    if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                    {
                        Session["PP_MCustomer_JobPreference_DataSet"] = Sql_MyDataSet;

                        if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows.Count)
                        {
                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                        }
                        Set_Control_Value_From_DataSet();
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_MCustomer_JobPreference].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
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
            }
            finally
            {
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }
        private void GetModuleWiseTeethNumberingSystem(short varModuleSoftwareSubComponentID,int varCustomerID)
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = objWS_ProductionPlanning.PP_TJobEntry_Module_TeethNumberingSystem(varModuleSoftwareSubComponentID,Convert.ToInt32(ViewState["CustomerID"]));
            setTeethNumberingLabel(Sql_MyDataSet);
        }
        private void setTeethNumberingLabel(DataSet Sql_MyDataSet)
        {
            for (int i = 1; i <= 32; i++)
            {
                if ((FindControl(pconst_Lable + i) as Label) != null && Sql_MyDataSet.Tables[0].Rows.Count > 0)
                {
                    (FindControl(pconst_Lable + i) as Label).Text = Sql_MyDataSet.Tables[0].Rows[0][i - 1].ToString();
                }
            }
        }

        protected void chkFlag_CheckedChanged(object sender, EventArgs e)  
        {
            try
            {
                SelectCheckBoxes(chkFlag.Checked);
                (FindControl(pconst_CheckBox + (cmbTeethID.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbTeethID.SelectedValue)) as CheckBox).Checked = false;
            }
            catch
            { }
        }

        protected void SelectCheckBoxes(bool varSelect)
        {
            for (int i = 1; i <= 32; i++)
            {
                if ((FindControl(pconst_CheckBox + i) as CheckBox) != null)
                {
                    if (varSelect == false)
                    {
                        (FindControl(pconst_CheckBox + i) as CheckBox).Checked = false;
                    }
                    else
                    {
                        (FindControl(pconst_CheckBox + i) as CheckBox).Checked = true;
                    }

                }

            }
        }        

        #region Grid_Events

        protected void grdJobPreference_PreRender(object source, EventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = Session["PP_MCustomer_JobPreference_Detail_DataSet"] as DataSet;

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            for (int i = 0; i < grdJobPreference.Items.Count; i++)
            {
                grdJobPreference.Items[i].Edit = true;
                
            }
            grdJobPreference.Rebind();

            for (int i = 0; i < grdJobPreference.Items.Count; i++)
            {
                if (Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdJobPreference.CurrentPageIndex * grdJobPreference.PageSize) + i][pconst_grdJobPreference_QuestionTypeID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_QuestionType.Descriptive))
                {
                    (grdJobPreference.Items[i][pconst_grdJobPreference_Preference].FindControl("DescriptiveAnswer") as RadTextBox).Text = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdJobPreference.CurrentPageIndex * grdJobPreference.PageSize) + i][pconst_grdJobPreference_DescriptiveAnswer].ToString();
                }
                else
                {
                    (grdJobPreference.Items[i][pconst_grdJobPreference_Preference].FindControl("QuestionChoicesID") as RadComboBox).SelectedValue = SQL_MyDataSet_Detail_Information.Tables[0].Rows[(grdJobPreference.CurrentPageIndex * grdJobPreference.PageSize) + i][pconst_grdJobPreference_QuestionChoicesID].ToString();
                }

                BL_Common.Form_Common_Method.Combo_Fill(Session, grdJobPreference.Items[i][pconst_grdJobPreference_QuestionTypeID].FindControl("QuestionChoicesID") as RadComboBox, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MFeedBackDetail_QuestionChoices, BL_Common.Common.Enum_ComboListType.Clt_Boundid,
                                                         objLogin_Information.OrganizationLanguageID,
                                                         objLogin_Information.LoginLanguageID,
                                                         (grdJobPreference.Items[i][pconst_grdJobPreference_FeedBackDetailID].Controls[0] as RadNumericTextBox).Text, true);

                (grdJobPreference.Items[i][pconst_grdJobPreference_QuestionTypeID].FindControl("QuestionChoicesID") as RadComboBox).SelectedIndex = 0;
            }                      
        }   

        protected void grdJobPreference_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            grdJobPreference.DataSource = Session["PP_MCustomer_JobPreference_Detail_DataSet"] as DataSet;
        }

        protected void grdJobPreference_OnItemDataBound(object source, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdJobPreference, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdJobPreference, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdJobPreference);
                        
            if (e.Item.IsInEditMode == true)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                byte varQuestionTypeID = Convert.ToByte((item[pconst_grdJobPreference_QuestionTypeID].Controls[0] as TextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdJobPreference_QuestionTypeID].Controls[0] as TextBox).Text);

                if (varQuestionTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_QuestionType.Descriptive))
                {
                    (e.Item.FindControl("DescriptiveAnswer") as RadTextBox).Visible = true;
                    (e.Item.FindControl("DescriptiveAnswer") as RadTextBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                }
                else
                {            
                    (e.Item.FindControl("QuestionChoicesID") as RadComboBox).Visible = true;
                    (e.Item.FindControl("QuestionChoicesID") as RadComboBox).Width = System.Web.UI.WebControls.Unit.Percentage(100);
                }
            }
        }

        #endregion

        protected void imgbtnProductCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtProductCode_TextChanged(sender, e);
        }

        protected void imgbtnJobDesignCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtJobDesignCode_TextChanged(sender, e);
        }


        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataRow My_DataRow;
            //Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, txtProductCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductCode.ID, out My_DataRow);
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_FeedBack, txtProductCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtProductCode.ID, out My_DataRow, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, Convert.ToInt32(ViewState["CustomerJobPreferenceID"]), txtProductCode.Text.Trim());
            hdfProductID.Value = My_DataRow["ID"].ToString();
            txtProductCode.Text = My_DataRow["Code"].ToString();
            txtProduct.Text = My_DataRow["Description"].ToString();

            ViewState["ImageButtonClicked"] = false;

            if (hdfProductID.Value != "")
            {
                Search_Record();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerJobPreferenceID"]),
                                     Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                                   Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                                   Convert.ToInt32(ViewState["ReferenceID"]), false);
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
        }

        protected void txtJobDesignCode_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign, txtDesignCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtDesignCode.ID, out My_DataRow);
            hdfJobDesign.Value = My_DataRow["ID"].ToString();
            txtDesignCode.Text = My_DataRow["Code"].ToString();
            txtDesign.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;

            if (hdfJobDesign.Value != "")
            {
                Search_Record();

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerJobPreferenceID"]),
                    Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                                   Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                                   Convert.ToInt32(ViewState["ReferenceID"]), false);
            }
            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDesignCode);
        }

        protected void cmbTeethID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTeethID.SelectedValue != "")
            {
                Search_Record();
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerJobPreferenceID"]),
                   Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                                  Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                                  Convert.ToInt32(ViewState["ReferenceID"]), false);



            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            if (varSearchComponent.Length > 1)
            {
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
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_JobPreference);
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

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct_FeedBack:
                                        {
                                            if (varSearchComponent[2].ToString() == txtProductCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfProductID);
                                                varControlArrayList.Add(txtProductCode);
                                                varControlArrayList.Add(txtProduct);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Search_Record();
                                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerJobPreferenceID"]),
                                                Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                                                Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                                                Convert.ToInt32(ViewState["ReferenceID"]), false);

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtProductCode);
                                            }
                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MJobDesign:
                                        {
                                            if (varSearchComponent[2].ToString() == txtDesignCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfJobDesign);
                                                varControlArrayList.Add(txtDesignCode);
                                                varControlArrayList.Add(txtDesign);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                Search_Record();
                                                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["CustomerJobPreferenceID"]),
                                                Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value),
                                              Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value),
                                              Convert.ToInt32(ViewState["ReferenceID"]), false);

                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDesignCode);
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

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
    }
}

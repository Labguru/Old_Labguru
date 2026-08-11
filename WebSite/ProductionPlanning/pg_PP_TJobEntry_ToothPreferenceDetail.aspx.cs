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
    public partial class pg_PP_TJobEntry_ToothPreferenceDetail : System.Web.UI.Page
    {
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_MCustomer_JobPreference = 0;
        const byte pconstDataSet_Table_PP_MCustomer_JobPreferenceDetail = 0;

        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
       
        const string pconst_grdJobPreference_JobEntryID = "JobEntryID";
        const string pconst_grdJobPreference_ModuleID = "ModuleID";
        const string pconst_grdJobPreference_ToothPreferenceDetailID = "ToothPreferenceDetailID";
        const string pconst_grdJobPreference_ToothDetailID = "ToothDetailID";
        const string pconst_grdJobPreference_ModuleReferenceID = "ModuleReferenceID";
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
               

        #endregion
       
        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TJobEntry_ToothPreference_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TJobEntry_ToothPreference_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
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
                SQL_MyDataSet_Detail_Information = (DataSet)Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session];
                DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ToothNumberSequenceID= " + Convert.ToInt32(ViewState["TeethNumber"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["TeethNumber"].ToString()) + " and ProductID = " + Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value) + " and JobDesignID =" + Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value));
                for (int i = 0; i < dr.Length; i++)
                {
                   dr[(grdJobPreference.CurrentPageIndex * grdJobPreference.PageSize) + i][pconst_grdJobPreference_Questions] = (grdJobPreference.Items[i][pconst_grdJobPreference_Questions].Controls[0] as TextBox).Text;
                    
                    if (Convert.ToByte(dr[(grdJobPreference.CurrentPageIndex * grdJobPreference.PageSize) + i][pconst_grdJobPreference_QuestionTypeID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_QuestionType.Descriptive))
                    {
                        dr[(grdJobPreference.CurrentPageIndex * grdJobPreference.PageSize) + i][pconst_grdJobPreference_DescriptiveAnswer] = (grdJobPreference.Items[i][pconst_grdJobPreference_Preference].FindControl("DescriptiveAnswer") as RadTextBox).Text;
                    }
                    else
                    {
                        dr[(grdJobPreference.CurrentPageIndex * grdJobPreference.PageSize) + i][pconst_grdJobPreference_QuestionChoicesID] = (grdJobPreference.Items[i][pconst_grdJobPreference_Preference].FindControl("QuestionChoicesID") as RadComboBox).SelectedValue;
                    }
                }

                Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] = SQL_MyDataSet_Detail_Information;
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
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet);
            DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ToothNumberSequenceID= " + Convert.ToInt32(ViewState["TeethNumber"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["TeethNumber"].ToString()) + " and ProductID = " + Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value) + " and JobDesignID =" + Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value));
            for (int i = 0; i < dr.Length; i++)
            {
                if (Convert.ToBoolean(dr[i][pconst_grdJobPreference_Compulsory]) == true &&                     
                       Convert.ToInt32(dr[i][pconst_grdJobPreference_QuestionChoicesID]) == 0
                    )                    
                {

                    ajxmngr.Alert((ViewState["PP_TJobEntry_ToothPreference_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyEight]["Description"].ToString());
                                       
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (
                    (dr[i][pconst_grdJobPreference_DescriptiveAnswer].ToString() == "" &&
                       Convert.ToInt32(dr[i][pconst_grdJobPreference_QuestionChoicesID]) == 0
                    )
                    )
                {

                    ajxmngr.Alert((ViewState["PP_TJobEntry_ToothPreference_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                                       
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                

            }

            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_TJobEntry_ToothPreference_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    txtProductCode.Text = Request.QueryString["ProductCode"];
                    txtProduct.Text = Request.QueryString["Product"];
                    hdfProductID.Value = Request.QueryString["ProductID"];
                    txtDesignCode.Text = Request.QueryString["JobDesignCode"];
                    txtDesign.Text = Request.QueryString["JobDesign"];
                    hdfJobDesign.Value = Request.QueryString["JobDesignID"];
                    ViewState["ModuleID"] = Request.QueryString["ModuleID"];
                    ViewState["ModuleReferenceID"] = Request.QueryString["ModuleReferenceID"];
                    ViewState["ToothDetailID"] = Request.QueryString["ToothDetailID"];
                    ViewState["TeethNumber"] = Request.QueryString["TeethNumber"];
                    ViewState["CustomerID"] = Request.QueryString["CustomerID"];

                    if (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] != null)
                    {
                        grdJobPreference.DataSource = (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet).Tables[0].Select("ToothNumberSequenceID = " + (ViewState["TeethNumber"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["TeethNumber"].ToString()) + " and ProductID = " + Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value) + " and JobDesignID =" + Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value));
                        grdJobPreference.DataBind();
                    }
                    Set_Operation_Button();                    
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();                                       
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdJobPreference);

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {

                if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString());
                    }
                }
            }
            catch
            {
                
            }
            finally
            {
                
            }
        }
       
        
        #region Grid_Events

        protected void grdJobPreference_PreRender(object source, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataSet SQL_MyDataSet_Detail_Information = Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet;
            DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ToothNumberSequenceID= " + Convert.ToInt32(ViewState["TeethNumber"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["TeethNumber"].ToString()) + " and ProductID = " + Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value) + " and JobDesignID =" + Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value));
            for (int i = 0; i < grdJobPreference.Items.Count; i++)
            {
                grdJobPreference.Items[i].Edit = true;
                
            }
            grdJobPreference.Rebind();

            for (int i = 0; i < grdJobPreference.Items.Count; i++)
            {
                if (Convert.ToByte(dr[(grdJobPreference.CurrentPageIndex * grdJobPreference.PageSize) + i][pconst_grdJobPreference_QuestionTypeID]) == Convert.ToByte(BL_Common.Common.Enum_Auto_PP_QuestionType.Descriptive))
                {
                    (grdJobPreference.Items[i][pconst_grdJobPreference_Preference].FindControl("DescriptiveAnswer") as RadTextBox).Text = dr[(grdJobPreference.CurrentPageIndex * grdJobPreference.PageSize) + i][pconst_grdJobPreference_DescriptiveAnswer].ToString();
                }
                else
                {
                    (grdJobPreference.Items[i][pconst_grdJobPreference_Preference].FindControl("QuestionChoicesID") as RadComboBox).SelectedValue = dr[(grdJobPreference.CurrentPageIndex * grdJobPreference.PageSize) + i][pconst_grdJobPreference_QuestionChoicesID].ToString();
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
            grdJobPreference.DataSource = (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet).Tables[0].Select("ToothNumberSequenceID= " + Convert.ToInt32(ViewState["TeethNumber"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["TeethNumber"].ToString()) + " and ProductID = " + Convert.ToInt32(hdfProductID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfProductID.Value) + " and JobDesignID =" + Convert.ToInt32(hdfJobDesign.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfJobDesign.Value));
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

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
        }

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_JobPreferenceDetail_Information(int varModuleReferenceID, int varModuleID, int varProductID, int varJobDesignID, int varCustomerID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] == null)
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_ToothPreferenceDetail(
                        BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                        objLogin_Information.OrganizationLanguageID,
                        objLogin_Information.LoginLanguageID,
                        varModuleReferenceID,
                        varModuleID,
                        varProductID,
                        varJobDesignID,
                        varCustomerID
                        );
                    Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] = SQL_MyDataSet_Detail_Information;
                 }
                else
                {
                    if (CheckForExistingProductDesign(0, varProductID, varJobDesignID) == false)
                    {
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TJobEntry_Search_ToothPreferenceDetail(
                            BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry,
                            objLogin_Information.OrganizationLanguageID,
                            objLogin_Information.LoginLanguageID,
                            varModuleReferenceID,
                            varModuleID,
                            varProductID,
                            varJobDesignID,
                            varCustomerID
                            );
                        (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet).Tables[0].Merge(SQL_MyDataSet_Detail_Information.Tables[0]);
                    }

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

        private bool CheckForExistingProductDesign(int varToothNumberSequenceID, int varProductID, int varJobDesignID)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            if (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] == null)
            {
                return false;
            }
            else
            {
                SQL_MyDataSet_Detail_Information = (Session[BL_Common.Common.Const_JobEntry_ToothPreference_Session] as DataSet);
                DataRow[] dr = SQL_MyDataSet_Detail_Information.Tables[0].Select("ProductID = " + varProductID + " and JobDesignID =" + varJobDesignID);

                if (dr.Length > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
        }
     
    }
}

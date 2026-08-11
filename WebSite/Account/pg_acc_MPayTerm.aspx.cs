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


namespace DentaSoft.Account
{
    public partial class pg_acc_MPayTerm : System.Web.UI.Page
    {
        //*** Replace Acc_MPayTerm With the your table name
        //*** Replace WS_Account With Your Module Name 
        //*** Add Form related Message In Table.

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PayTerm = 0;

        //*** Changes required if module is different
        WS_DentaSoft.WS_Account objWS_Account;
        int pvarDataSet_RowCounter;
        double pvarTotalDuePercentage = 0;

        const string pconst_grdPayTermDetail_Edit = "Edit";
        const string pconst_grdPayTermDetail_Delete = "Delete";
        const string pconst_grdPayTermDetail_PayTermDetailID = "PayTermDetailID";
        const string pconst_grdPayTermDetail_LanguageID = "LanguageID";
        const string pconst_grdPayTermDetail_PayTermID = "PayTermID";
        const string pconst_grdPayTermDetail_PayTermCode = "PayTermCode@";
        const string pconst_grdPayTermDetail_PayTerm = "PayTerm$";
        const string pconst_grdPayTermDetail_DueDays = "DueDays#";
        const string pconst_grdPayTermDetail_DuePercentage = "DuePercentage#";
        const string pconst_grdPayTermDetail_DiscountDays = "DiscountDays";
        const string pconst_grdPayTermDetail_DiscountPercentage = "DiscountPercentage";
        const string pconst_grdPayTermDetail_PenaltyPercentage = "PenaltyPercentage";
        const string pconst_grdPayTermDetail_SerialNo = "SerialNo";
        const string pconst_grdPayTermDetail_Createdby = "Createdby";
        const string pconst_grdPayTermDetail_CreationDate = "CreationDate";
        const string pconst_grdPayTermDetail_ModifyBy = "ModifyBy";
        const string pconst_grdPayTermDetail_ModificationDate = "ModificationDate";


        const int pconst_grdPayTermDetail_ColIndex_Edit = 0;
        const int pconst_grdPayTermDetail_ColIndex_Delete = 1;
        const int pconst_grdPayTermDetail_ColIndex_SerialNo = 2;
        const int pconst_grdPayTermDetail_ColIndex_PayTermDetailID = 3;
        //const int pconst_grdPayTermDetail_ColIndex_LanguageID = 4;
        const int pconst_grdPayTermDetail_ColIndex_PayTermID = 4;
        const int pconst_grdPayTermDetail_ColIndex_PayTermCode = 5;
        const int pconst_grdPayTermDetail_ColIndex_PayTerm = 6;
        const int pconst_grdPayTermDetail_ColIndex_DueDays = 7;
        const int pconst_grdPayTermDetail_ColIndex_DuePercentage = 8;
        const int pconst_grdPayTermDetail_ColIndex_DiscountDays = 9;
        const int pconst_grdPayTermDetail_ColIndex_DiscountPercentage = 10;
        const int pconst_grdPayTermDetail_ColIndex_PenaltyPercentage = 11;
        const int pconst_grdPayTermDetail_ColIndex_Createdby = 12;
        const int pconst_grdPayTermDetail_ColIndex_CreationDate = 13;
        const int pconst_grdPayTermDetail_ColIndex_ModifyBy = 14;
        const int pconst_grdPayTermDetail_ColIndex_ModificationDate = 15;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvCode.ErrorMessage = (Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString();
                rqfvDescription.ErrorMessage = (Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString();
                rqfvStatusID.ErrorMessage = (Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seventeen]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Navigate_Button

        protected void Set_Navigate_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Navigate_Button(((Session["Acc_MPayTerm_DataSet"] as DataSet) == null ? null : (Session["Acc_MPayTerm_DataSet"] as DataSet).Tables[pconstDataSet_Table_PayTerm]), (int)ViewState["DataSet_RowCounter"], pnlNavigationButton);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, true);
                Set_Navigate_Button();
                BL_Common.Form_Common_Method.Set_Operation_Button_Record_Wise_New(pnlOperationButton, (Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], Convert.ToBoolean(ViewState["ScreenInEditMode"]), cmbStatus, Convert.ToByte(ViewState["StatusID"]));
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());

                throw ex;
            }
        }

        #endregion

        #region Set_Control_Value_From_DataSet

        private void Set_Control_Value_From_DataSet(DataSet Sql_MyDataSet, int varRowCounter, bool Max_Amendment_No)
        {
            //DataSet Sql_MyDataSet = new DataSet();
            try
            {
                //Sql_MyDataSet = (DataSet)Session["Acc_MPayTerm_DataSet"];
                //pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                pvarDataSet_RowCounter = varRowCounter;

                hdfParentPayTermID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["ParentPayTermID"].ToString();
                ViewState["PayTermID"] = Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();
                hdfPayTermID.Value = Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["PayTermID"].ToString();

                txtCode.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["Code"].ToString();
                txtDescription.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["Description"].ToString();

                chkDeactivate.Enabled = true;
                chkDeactivate.Checked = (bool)(Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["Deactivate"]);
                ChkSupplier.Checked = (bool)(Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["IsForSupplier"]);
                ChkCustomer.Checked = (bool)(Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["IsForCustomer"]);
                ChkCustomer.Enabled = false;
                ChkSupplier.Enabled = false;

                cmbStatus.SelectedValue = (Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["StatusID"]).ToString();
                ViewState["StatusID"] = (Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["StatusID"]).ToString();


                lblCreatedBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["Createdby"].ToString();
                lblModifyBy.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                lblCreationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["CreationDate"].ToString();
                lblModificationDate.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                //txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                //lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows.Count.ToString();

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm)] = null;
                //Set_MultiLanguage_Attribute();

                //Grid New Code
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PayTermID"]), false);
                if (Max_Amendment_No == true)
                {
                    ViewState["AmendmentNo"] = Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["AmendmentNo"]);

                    //Cmb_VersionNo.Items.Clear();
                    //for (int i = Convert.ToByte(ViewState["AmendmentNo"]); i >= 0; i--)
                    //{
                    //    if (i == 0)
                    //    {
                    //        Cmb_VersionNo.Items.Add(new RadComboBoxItem("", BL_Common.Common.Const_Zero_Value_In_String_DataType));
                    //    }
                    //    else
                    //    {
                    //        Cmb_VersionNo.Items.Add(new RadComboBoxItem("" + i, "" + i));
                    //    }
                    //}
                    //Cmb_VersionNo.SelectedValue = Convert.ToByte(ViewState["AmendmentNo"]).ToString();
                    txtRecord.Text = (pvarDataSet_RowCounter + 1).ToString();
                    lblRecord.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows.Count.ToString();


                }
                if (chkDeactivate.Checked == true || Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) || Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Revised))
                {
                    btnDelete.Enabled = false;
                    if (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate))
                    {
                        //btnSave.Enabled = false;
                    }
                }
                else
                {
                    btnDelete.Enabled = true;
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SetControlValueProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {
                Sql_MyDataSet = null;
            }
        }

        #endregion

        #region Set_Grid_Value_From_DataSet//Grid New Code

        private void Set_Grid_Value_From_DataSet(int varPayTermID, bool varFromPageLoad)
        {
            try
            {
                if (Search_Detail_Information(varPayTermID, varFromPageLoad) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    grdPayTermDetail.DataSource = (DataSet)Session["Acc_MPayTerm_Mapping_DataSet"];
                    grdPayTermDetail.VirtualItemCount = (Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0].Rows.Count;

                    grdPayTermDetail.CurrentPageIndex = 0;
                    grdPayTermDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationDisplayProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Search_Detail_Information

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varPayTermID, bool varFromPageLoad)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                BL_Common.Grid_Common_Function.Clear_Grid(grdPayTermDetail);
                if (varFromPageLoad == true && varPayTermID == 0)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdPayTermDetail);
                    Session["Acc_MPayTerm_Mapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["Acc_MPayTerm_Mapping_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varPayTermID == 0 && varFromPageLoad == false)
                {
                    (Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0].Rows.Clear();
                    Session["Acc_MPayTerm_Mapping_DataSet_Original"] = (Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Copy();
                }
                else
                {
                    objWS_Account = new WS_DentaSoft.WS_Account();

                    //*** Screen wise changes for parameter
                    SQL_MyDataSet_Detail_Information = objWS_Account.Acc_MPayTerm_Search_Detail_Information(0, Convert.ToInt32(ViewState["PayTermID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["PayTermID"]));
                    Session["Acc_MPayTerm_Mapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                    Session["Acc_MPayTerm_Mapping_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        #region Set_Search_Component_And_Language_Attribute

        protected void Set_Search_Component_And_Language_Attribute()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window_New("", false, Session, "False",null, BL_Common.Common.Enum_SituationID.None, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, txtCode, txtCode.ID + "," + (short)BL_Common.Common.Enum_SoftwareSubComponent_Functions.Self, imgbtnCode.ID, "", 0, "");
            //imgbtnLanguageSetting.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm) + "," + hdfPayTermID.ClientID + "," + 0 + ",'" + hdfColIndex.Value + "')");
            //imgbtnCode.Attributes.Add("onclick", "Open_Search_Component_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm) + ",'" + txtCode.ID.ToString() + "')");

            //ChkCustomer.Attributes.Add("OnCheckedChanged", "function_CheckedUnChecked(" + ChkCustomer.ClientID + "," + ChkSupplier.ClientID + ")");
            //ChkSupplier.Attributes.Add("OnCheckedChanged", "function_CheckedUnChecked(" + ChkCustomer.ClientID + "," + ChkSupplier.ClientID + ")");                
        }

        #endregion

        #region Update_Into_DataSet

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)Session["Acc_MPayTerm_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

                //*** Screen wise changes
                if (Convert.ToBoolean(ViewState["AutomaticNumberingSystem"]) == false)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["Code"] = txtCode.Text.Trim();
                }
                //ViewState["PayTermID"] = 0;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["PayTermID"] = Convert.ToInt32(ViewState["PayTermID"].ToString() == "" ? "0" : ViewState["PayTermID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["Description"] = txtDescription.Text.Trim();
                Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["Deactivate"] = chkDeactivate.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["IsForSupplier"] = ChkSupplier.Checked;
                Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["IsForCustomer"] = ChkCustomer.Checked;

                Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["StatusID"] = Convert.ToByte(ViewState["StatusID"]);
                Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["AmendmentNo"] = Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]);
                //*** Screen wise changes

                Sql_MyDataSet.AcceptChanges();
                Session["Acc_MPayTerm_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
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
                Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter].Delete();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());

                varReturnVal = false;
            }
            return varReturnVal;
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {

            try
            {
                ViewState["PayTermID"] = 0;
                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["AmendmentNo"] = 0;
                ViewState["StatusID"] = 0;
                ViewState["Detail_Info_Changed"] = false;

                hdfParentPayTermID.Value = "";
                hdfPayTermID.Value = "";
                txtCode.Text = "";
                txtDescription.Text = "";
                //chkDeactivate.Enabled = false;
                chkDeactivate.Checked = false;
                ChkSupplier.Checked = false;
                ChkCustomer.Checked = false;
                ChkCustomer.Enabled = true;
                ChkSupplier.Enabled = true;
                cmbStatus.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;

                Cmb_VersionNo.SelectedValue = "";
                Cmb_VersionNo.Items.Clear();

                lblCreatedBy.Text = "";
                lblCreationDate.Text = "";
                lblModificationDate.Text = "";
                lblModifyBy.Text = "";

                lblRecord.Text = "";
                txtRecord.Text = "";

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();


                Session["Acc_MPayTerm_DataAdapter"] = null;
                Session["Acc_MPayTerm_DataSet"] = null;
                Session["Acc_MPayTerm_Mapping_DataSet"] = null;

                if ((arrArgumentClearPage.GetUpperBound(0) != -1) && (Convert.ToBoolean(arrArgumentClearPage[0])) == true)
                {
                    Set_Default_Values();
                }

                Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm)] = null;
                //Set_MultiLanguage_Attribute();

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PayTermID"]), true);

                //*** Screen wise changes set focus on first control of page.
                //$$$ If code generation setting is automatic.
                if ((bool)ViewState["AutomaticNumberingSystem"] == true)
                {
                    rqfvCode.Enabled = false;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }
                else
                {
                    rqfvCode.Enabled = true;
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
            finally
            {

            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbStatus, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status, BL_Common.Common.Enum_ComboListType.Clt_Boundid, Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm), objLogin_Information.LoginLanguageID, true);
        }

        #endregion

        #region Set_Version_Combo

        private void Set_Version_Combo(byte varVersionno)
        {
            Cmb_VersionNo.Items.Clear();
            for (int i = Convert.ToByte(varVersionno); i >= 0; i--)
            {
                if (varVersionno == 0)
                {
                    Cmb_VersionNo.Items.Clear();
                }
                else if (i == 0)
                {
                    Cmb_VersionNo.Items.Add(new RadComboBoxItem("" + BL_Common.Common.Const_Zero_Value_In_String_DataType, BL_Common.Common.Const_Zero_Value_In_String_DataType));
                }
                else
                {
                    Cmb_VersionNo.Items.Add(new RadComboBoxItem("" + i, "" + i));
                }
            }
            Cmb_VersionNo.SelectedValue = varVersionno.ToString();
            ViewState["RecordWise_Max_Amendmentno"] = Cmb_VersionNo.SelectedValue;
        }

        #endregion

        #region Saving_Validation_For_Multilanguage
        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation_For_Multilanguage()
        {
            DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm)] as DataSet);
            if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm), Convert.ToInt32(ViewState["AccountGroupID"]), 0, (byte)BL_Common.Common.Enum_SoftwareSubComponent_Functions.I18nParent_Description) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm)] = SQL_MyDataSet_MultiLanguage_Information;
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion

        #region saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation(BL_Common.Common.Enum_Operation_Button enum_Operation_Button, object sender)
        {

            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)Session["Acc_MPayTerm_DataSet"];
            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            try
            {
                if (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete)
                {
                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Delete && Convert.ToByte(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PayTerm].Rows[(int)ViewState["DataSet_RowCounter"]]["StatusID"]) != Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh)))
                    {
                        ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twenty]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
                else
                {
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        if ((((bool)(Session["Acc_MPayTerm_DataSet"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == true) || ((bool)(Session["Acc_MPayTerm_DataSet"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == false)) || enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate)
                        {
                            if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                        else if ((((bool)(Session["Acc_MPayTerm_DataSet"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == false) || ((bool)(Session["Acc_MPayTerm_DataSet"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == true)) && (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == (byte)BL_Common.Common.Enum_Common_Status.Activate)))
                        {
                            if (Convert.ToBoolean((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege].Rows[(byte)BL_Common.Common.Enum_ScreenPrivilege.Prv_Update]["Hasprivilege"]) == true)
                            {
                                if (Check_For_Change() == true || (bool)ViewState["Detail_Info_Changed"] == true)
                                {
                                    ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyOne]["Description"].ToString());
                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Privilege_Fail_Update]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (sender as Control));
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                    else
                    {
                        if (BL_Common.Form_Common_Method.Check_For_Valid_Status_And_Privilege_New(ajxmngr, Convert.ToByte(ViewState["StatusID"].ToString()), Convert.ToByte(cmbStatus.SelectedValue), (bool)ViewState["ScreenInEditMode"], false, (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate ? true : false), (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege]) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                        {
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbStatus);
                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }


                    if (ChkCustomer.Checked == false && ChkSupplier.Checked == false)
                    {
                        ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ChkSupplier);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (Convert.ToBoolean(ViewState["ScreenInEditMode"]) == false && chkDeactivate.Checked == true)
                    {
                        ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nineteen]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, chkDeactivate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdPayTermDetail, false) == false)
                    {
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0], pconst_grdPayTermDetail_DueDays, pconst_grdPayTermDetail_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPayTermDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information_New(grdPayTermDetail, (Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0], BL_Common.Common.Enum_Column_DataType.String, pconst_grdPayTermDetail_ColIndex_Delete, false, false, ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdPayTermDetail_ColIndex_DueDays) == false)
                    {
                        //ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPayTermDetail);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }


                    //$$$Validate on Authorize or Activated
                    if ((cmbStatus.SelectedValue == Convert.ToString(Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate)))
                    if ((enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.SaveAndActivate) || (enum_Operation_Button == BL_Common.Common.Enum_Operation_Button.Save && (Convert.ToByte(cmbStatus.SelectedValue) == Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate))))
                    {
                        //$$$$Test File Validations
                        for (int i = 0; i < grdPayTermDetail.Items.Count; i++)
                        {
                            if (Convert.ToInt32((Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdPayTermDetail_ColIndex_DiscountDays]) > Convert.ToInt32((Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdPayTermDetail_ColIndex_DueDays]))
                            {
                                ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Twelve]["Description"].ToString());
                                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPayTermDetail, i, pconst_grdPayTermDetail_DiscountDays, true);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if ((i - 1) >= 0)
                            {
                                if (Convert.ToInt32((Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdPayTermDetail_ColIndex_DiscountDays]) != 0)
                                {
                                    if (Convert.ToInt32((Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdPayTermDetail_ColIndex_DiscountDays]) <= Convert.ToInt32((Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0].Rows[i - 1][pconst_grdPayTermDetail_ColIndex_DueDays]))
                                    {
                                        ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyTwo]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPayTermDetail, i, pconst_grdPayTermDetail_DiscountDays, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                    if (Convert.ToInt32((Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdPayTermDetail_ColIndex_DiscountDays]) <= Convert.ToInt32((Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0].Rows[i - 1][pconst_grdPayTermDetail_ColIndex_DiscountDays]))
                                    {
                                        ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_TwentyThree]["Description"].ToString());
                                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPayTermDetail, i, pconst_grdPayTermDetail_DiscountDays, true);
                                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                    }
                                }
                                if (Convert.ToInt32((Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdPayTermDetail_ColIndex_DueDays]) <= Convert.ToInt32((Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0].Rows[(i - 1)][pconst_grdPayTermDetail_ColIndex_DueDays]))
                                {
                                    ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Thirteen]["Description"].ToString());
                                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPayTermDetail, i, pconst_grdPayTermDetail_DueDays, true);
                                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                                }
                            }

                            //if (Convert.ToInt32((Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0].Rows[j][pconst_grdPayTermDetail_ColIndex_DueDays]) >= Convert.ToInt32((Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0].Rows[j + 1][pconst_grdPayTermDetail_ColIndex_DueDays]))
                            //{
                            //    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                            //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdPayTermDetail);
                            //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            //}

                        }

                        pvarTotalDuePercentage = 0;
                        for (int i = 0; i < grdPayTermDetail.Items.Count; i++)
                        {
                            if (!Convert.ToBoolean((Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0].Rows[i][pconst_grdPayTermDetail_ColIndex_Delete]))
                            {
                                pvarTotalDuePercentage = pvarTotalDuePercentage + Convert.ToDouble(grdPayTermDetail.Items[i].Cells[pconst_grdPayTermDetail_ColIndex_DiscountPercentage].Text);
                            }
                        }

                        if (pvarTotalDuePercentage != 100)
                        {
                            ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());

                            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                        }
                    }
                    DataSet SQL_MyDataSet_MultiLanguage_Information = Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm)] == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm)] as DataSet);

                    if (BL_Common.MultiLanguage.Other_Language_Saving_Validation(Session, ajxmngr, ref SQL_MyDataSet_MultiLanguage_Information, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account), Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm), Convert.ToInt32(ViewState["PayTermID"]), 0, 0) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnLanguage);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                    Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm)] = SQL_MyDataSet_MultiLanguage_Information;
                }
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ValidationFailed]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
        }


        #endregion

        #region Insert_Record

        private int Insert_Record(bool varFromAmendment, bool varFromAuthorized, out int varPayTermID, out string varPayTermCode)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            varPayTermCode = "";
            varPayTermID = 0;
            //int varParentPayTermID = 0;
            int varError_Number = 0;
            try
            {
                //*** Screen wise changes for parameters
                //varError_Number = objWS_Account.Acc_MPayTerm_Insert(Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToInt32(hdfParentPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPayTermID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, Convert.ToByte(Cmb_VersionNo.SelectedValue == "" ? Convert.ToByte(BL_Common.Common.Const_Zero_Value_In_String_DataType) : Convert.ToByte(Cmb_VersionNo.SelectedValue) + 1), ChkSupplier.Checked, ChkCustomer.Checked, (bool)ViewState["AutomaticNumberingSystem"], out varPayTermCode, out varPayTermID, out varParentPayTermID, (DataSet)Session["Acc_MPayTerm_Mapping_DataSet"], ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm)] as DataSet).Copy()), varFromAmendment, varFromAuthorized);
                //$$$ If insert into database is sucessful
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                        Set_Operation_Button();
                    }
                    if (varFromAmendment == false)
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        Set_Default_Values();
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertSuceessful]["Description"].ToString() + " " + varPayTermCode;
                    }
                }
                //$$$ If insert into database is not sucessful
                else
                {
                    //$$$ If Unique Key Violation 
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        if (varFromAmendment == false)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
               
                
                varError_Number = -1;
                if (varFromAmendment == false)
                { 
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                }
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        #region Update_Record

        private int Update_Record(bool varFromAuthorized)
        {
            DataSet Sql_MyDataSet = new DataSet();
            Sql_MyDataSet = (DataSet)Session["Acc_MPayTerm_DataSet"];

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];

            int varError_Number = 0;
            try
            {
                //varError_Number = objWS_Account.Acc_MPayTerm_Update(Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value), Convert.ToInt32(hdfParentPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPayTermID.Value), txtCode.Text.Trim(), txtDescription.Text.Trim(), chkDeactivate.Checked, (bool)ViewState["AutomaticNumberingSystem"], (DataSet)Session["Acc_MPayTerm_Mapping_DataSet"], ((Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm)] as DataSet) == null ? null : (Session[BL_Common.Common.Const_Languagewise_Data_Session + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm)] as DataSet).Copy()), varFromAuthorized);
                if (varError_Number == 0)
                {
                    if (varFromAuthorized)
                    {
                        cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                        ViewState["StatusID"] = cmbStatus.SelectedValue;
                    }
                    //$$$ If insert into dataset is sucessful
                    if (Update_Into_DataSet())
                    {
                        //$$$ If update suceesful then search for detail information again.
                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PayTermID"]), false);
                        Set_Control_Value_From_DataSet((Session["Acc_MPayTerm_DataSet"] as DataSet), pvarDataSet_RowCounter, true);
                        Set_Operation_Button();

                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                    }
                    else
                    {
                        Clear_Page_Control();
                        Set_Operation_Button();
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                    }
                }
                else
                {
                    if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                    }
                    //BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                Sql_MyDataSet = null;
            }
            catch (Exception ex)
            {
                
                varError_Number = -1;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
            }
            finally
            {
                objWS_Account = null;
            }
            return varError_Number;
        }
        #endregion

        #region Cancel_Record

        protected void Cancel_Record(object Sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Canceled), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet())
                {
                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelSuccessful]["Description"].ToString();
                }
                else
                {
                    Set_Operation_Button();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                }
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_CancelFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (Sender as Control));
            }
        }

        #endregion

        #region Activate_Record

        protected void Activate_Record(object Sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate), 0, false, 0, null, null) == 0)
            {
                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet())
                {
                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Succesfull]["Description"].ToString();
                }
                else
                {
                    Set_Operation_Button();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                }
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (Sender as Control));
            }
        }

        #endregion

        #region Deactivate_Record

        protected void Deactivate_Record(object Sender)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            if (BL_Common.Form_Common_Method.Update_Record_Status_New(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, Convert.ToInt32(hdfPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfPayTermID.Value), 0, Convert.ToByte(BL_Common.Common.Enum_Common_Status.Deactivate), 0, false, 0, null, null) == 0)
            {

                ViewState["StatusID"] = cmbStatus.SelectedValue;
                if (Update_Into_DataSet())
                {
                    Set_Operation_Button();
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Succesfull]["Description"].ToString();
                }
                else
                {
                    Set_Operation_Button();
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetUpdateFail]["Description"].ToString());
                }
            }
            else
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Activated_Fail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (Sender as Control));
            }
        }

        #endregion

        #region Code_For_Amendment

        #region Check_For_Change

        protected bool Check_For_Change()
        {
            try
            {
                //txtCode.Text != Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["Code"].ToString() ||
                //txtDescription.Text != Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["Description"].ToString() ||


                if (
                    Convert.ToBoolean(ViewState["Detail_Info_Changed"]) ||
                    ChkCustomer.Checked != Convert.ToBoolean((Session["Acc_MPayTerm_DataSet"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["IsForCustomer"]) ||
                    ChkSupplier.Checked != Convert.ToBoolean((Session["Acc_MPayTerm_DataSet"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[Convert.ToInt32(ViewState["DataSet_RowCounter"])]["IsForSupplier"])
                   )
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Amend_Record

        protected int Amend_Record(bool varFromAuthorized, object Sender)
        {
            int varPayTermID = 0;
            int varError_Number = 0;
            string varPayTermCode = "";

            try
            {
                if (Check_For_Change() == true) //|| (bool)ViewState["Detail_Info_Changed"] == true)
                {
                    varError_Number = Insert_Record(true, varFromAuthorized, out varPayTermID, out varPayTermCode);

                    //$$$ If amendment is sucessful
                    if (varError_Number == 0)
                    {
                        ViewState["PayTermID"] = varPayTermID;
                        ViewState["RecordWise_Max_Amendmentno"] = Convert.ToByte(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]) + 1);
                        ViewState["StatusID"] = varFromAuthorized ? Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate) : Convert.ToByte(BL_Common.Common.Enum_Common_Status.Fresh);
                        if (Update_Into_DataSet() == true)
                        {
                            Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
                            Set_Control_Value_From_DataSet((Session["Acc_MPayTerm_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);

                            if (varFromAuthorized)
                            {
                                cmbStatus.SelectedValue = (Convert.ToByte(BL_Common.Common.Enum_Common_Status.Activate)).ToString();
                                ViewState["StatusID"] = cmbStatus.SelectedValue;
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Activate_Successful]["Description"].ToString();
                            }
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Created_Successfully]["Description"].ToString();
                            }
                            Set_Operation_Button();
                        }
                        //$$$ If update into dataset is not sucessful
                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Activate_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Created_Fail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (Sender as Control));
                        }
                    }
                    //$$$ If amend is not sucessful
                    else
                    {
                        //$$$ If Unique Key Violation 
                        if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                        }
                        //$$$ If Other than Unique Key Violation
                        else
                        {
                            if (varFromAuthorized == true)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Activated_Created_Fail]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Created_Fail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (Sender as Control));
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UnChangedRecord]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (Sender as Control));
                }
            }
            catch (Exception ex)
            {
               
                
                varError_Number = -1;
                if (varFromAuthorized == true)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Activated_Created_Fail]["Description"].ToString());
                }
                else
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Created_Fail]["Description"].ToString());
                }
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (Sender as Control));
            }
            finally
            {

            }
            return varError_Number;

        }

        #endregion

        #endregion

        #region Set_Default_Values

        protected void Set_Default_Values()
        {
            cmbStatus.SelectedValue = BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_common_Status);
        }

        #endregion

        //protected void Set_MultiLanguage_Attribute()
        //{
        //    btnLanguage.Attributes.Add("onclick", "Open_Language_Setting_Window(" + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm) + ",'" + Convert.ToInt32(hdfParentPayTermID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfParentPayTermID.Value).ToString() + "',0,0,true,'')");
        //}

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                objWS_Account = new WS_DentaSoft.WS_Account();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                try
                {
                    DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_Account.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["Acc_MPayTerm_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    //BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareComponent.Account, BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, hlnkHelp);
                    //BL_Common.Form_Common_Method.Set_Screen_Control_Text(Session, SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_ScreenLabelInformation], frmMPayTerm);


                    ViewState["PayTermID"] = 0;
                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["Set_Edit_Delete_Column"] = false;
                    ViewState["AmendmentNo"] = 0;
                    ViewState["StatusID"] = 0;

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    Fill_Combo();
                    Set_Validator_Error_Message();
                    Set_Search_Component_And_Language_Attribute();
                    Set_Default_Values();
                    //Set_MultiLanguage_Attribute();
                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["PayTermID"]), true);
                    Set_Operation_Button();

                    if (SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows.Count > 0)
                    {
                        if (((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtype"] == false) && ((bool)SQL_MyScreenInitialInformation_DataSet.Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem].Rows[0]["ManualNumberingtypeIsDefault"] == false))
                        {
                            ViewState["AutomaticNumberingSystem"] = true;
                            rqfvCode.Enabled = false;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                        }
                        else
                        {
                            ViewState["AutomaticNumberingSystem"] = false;
                            rqfvCode.Enabled = true;
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                        }
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    }

                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PagePropertiesSettingProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                }
                finally
                {
                    objWS_Account = null;

                }
            }
        }

        protected void Cmb_VersionNo_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            if (Cmb_VersionNo.SelectedValue == ViewState["AmendmentNo"].ToString())
            {
                Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
                Set_Control_Value_From_DataSet((Session["Acc_MPayTerm_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();
            }
            else
            {
                objWS_Account = new WS_DentaSoft.WS_Account();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                DataSet Sql_MyDataSet = new DataSet();
                BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
                try
                {

                    SearchResult = objWS_Account.Acc_MPayTerm_Search(txtCode.Text, txtDescription.Text, 0, Convert.ToByte(Cmb_VersionNo.SelectedValue), true, false, true, out Sql_MyDataSet, out SQL_MyDataAdapter);

                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {

                        Set_Control_Value_From_DataSet(Sql_MyDataSet, BL_Common.Common.Const_On_First_Record, false);
                        Set_Operation_Button();

                        lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;

                    SQL_MyDataAdapter = null;
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (ChkCustomer.Checked != false || ChkSupplier.Checked != false)
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Save, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        objWS_Account = new WS_DentaSoft.WS_Account();

                        //string varPayTermCode;
                        int varPayTermID = 0;
                        int varError_Number = 0;
                        string varPayTermCode = "";

                        try
                        {
                            if (Saving_Validation_For_Multilanguage() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                #region NEW
                                switch (Convert.ToByte(cmbStatus.SelectedValue))
                                {
                                    case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                        {
                                            if ((bool)ViewState["ScreenInEditMode"] == true)
                                            {
                                                varError_Number = Update_Record(false);
                                                if (varError_Number == 0)
                                                {
                                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                                }
                                                else
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                }
                                            }
                                            else
                                            {
                                                varError_Number = Insert_Record(false, false, out varPayTermID, out varPayTermCode);
                                            }
                                        }
                                        break;
                                    case (byte)BL_Common.Common.Enum_Common_Status.Activate:
                                        {
                                            if ((bool)(Session["Acc_MPayTerm_DataSet"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == false && chkDeactivate.Checked == true || (bool)(Session["Acc_MPayTerm_DataSet"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[(int)ViewState["DataSet_RowCounter"]]["Deactivate"] == true && chkDeactivate.Checked == false)
                                            {
                                                Update_Record(false);
                                                if (varError_Number == 0)
                                                {
                                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Successful]["Description"].ToString();
                                                }
                                                else
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Fail]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                }
                                            }
                                            else
                                            {
                                                Update_Record(true);
                                                if (varError_Number == 0)
                                                {
                                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Successful]["Description"].ToString();
                                                }
                                                else
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Version_Activate_Fail]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                }
                                            }
                                        }
                                        break;
                                    case (byte)BL_Common.Common.Enum_Common_Status.Deactivate:
                                        {
                                            Deactivate_Record(sender);
                                        }
                                        break;
                                    case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                                        {
                                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Amend)
                                            {
                                                Update_Record(false);
                                                if (varError_Number == 0)
                                                {
                                                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                                                }
                                                else
                                                {
                                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                                }
                                            }
                                            if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                                            {
                                                Amend_Record(false, sender);
                                            }
                                        }
                                        break;
                                    case (byte)BL_Common.Common.Enum_Common_Status.Canceled:
                                        {
                                            Cancel_Record(sender);
                                        }
                                        break;
                                }
                                #endregion
                            }
                        }
                        catch (Exception ex)
                        {
                           
                            //$$$ If Screen is in edit mode
                            if ((bool)ViewState["ScreenInEditMode"] == true)
                            { 
                                ajxmngr.Alert(ex.Message);
                            
                                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                            //$$$ If Screen is in insert mode
                            else
                            {
                                ajxmngr.Alert(ex.Message);
                                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsertFail]["Description"].ToString());
                            }
                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                        }
                        finally
                        {
                            objWS_Account = null;
                        }
                    }
                }
                else
                {
                    ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ChkSupplier);
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objWS_Account = new WS_DentaSoft.WS_Account();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

            try
            {
                if (Convert.ToBoolean(ViewState["Search_From_TextChange"]) == true)
                {
                    SearchResult = objWS_Account.Acc_MPayTerm_Search(txtCode.Text.Trim(), "", 0, 0, false, false, true, out Sql_MyDataSet, out SQL_MyDataAdapter);
                    ViewState["Search_From_TextChange"] = false;
                }
                else
                {
                    SearchResult = objWS_Account.Acc_MPayTerm_Search(txtCode.Text.Trim(), txtDescription.Text.Trim(), Convert.ToByte(cmbStatus.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbStatus.SelectedValue), Convert.ToByte(Cmb_VersionNo.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : Cmb_VersionNo.SelectedValue), false, chkDeactivate.Checked, false, out Sql_MyDataSet, out SQL_MyDataAdapter);
                }
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    Session["Acc_MPayTerm_DataSet"] = Sql_MyDataSet;
                    Session["Acc_MPayTerm_DataAdapter"] = SQL_MyDataAdapter;

                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;

                    ViewState["ScreenInEditMode"] = true;
                    //Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
                    Set_Version_Combo(Convert.ToByte(Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["Amendmentno"]));
                    Set_Control_Value_From_DataSet((Session["Acc_MPayTerm_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();

                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                else
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSearch);
            }
            finally
            {
                objWS_Account = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }
        }

        protected void btnLanguage_Click(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;
            ScriptManager.RegisterStartupScript(page, page.GetType(), "CloseWindow", "Open_Language_Setting_Window(" + Convert.ToByte(BL_Common.Common.Enum_SoftwareComponent.Account) + "," + Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm) + ",'" + ViewState["PayTermID"].ToString() + "',0,0,true,0)", true);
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
                //objWS_Account = new MetaCube.WebRef_Admin.WS_Account();
                hdfSoftwareSubComponentID.Value = "";
                objWS_Account = new WS_DentaSoft.WS_Account();

                int varError_Number = 0;

                DataSet Sql_MyDataSet = new DataSet();


                try
                {
                    if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.Delete, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        Sql_MyDataSet = (DataSet)Session["Acc_MPayTerm_DataSet"];


                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        int varTotalCount = Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows.Count;

                        int varDeletedPayTermID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["PayTermID"];
                        int varParentPayTermID = (int)Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows[pvarDataSet_RowCounter]["ParentPayTermID"];
                        //$$$ If delete from dataset is successful
                        if (Delete_From_DataSet(Sql_MyDataSet))
                        {
                            //*** Screen wise changes for parameter
                            varError_Number = objWS_Account.Acc_MPayTerm_Delete(varDeletedPayTermID, varParentPayTermID);

                            //$$$ If delete from database is successful
                            if (varError_Number == 0)
                            {
                                Sql_MyDataSet.AcceptChanges();
                                Session["Acc_MPayTerm_DataSet"] = Sql_MyDataSet;

                                if (Cmb_VersionNo.Items.Count == 0)
                                {

                                    if ((varTotalCount == 1) && (pvarDataSet_RowCounter == BL_Common.Common.Const_On_First_Record))
                                    {
                                        Clear_Page_Control();
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        //$$$ If last record was deleted and that was deleted suceessfully.
                                        if (varTotalCount == (pvarDataSet_RowCounter + 1))
                                        {
                                            ViewState["DataSet_RowCounter"] = BL_Common.Common.Const_On_First_Record;
                                        }
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet, (int)ViewState["DataSet_RowCounter"], true);
                                        Set_Operation_Button();

                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                }
                                else
                                {
                                    ViewState["RecordWise_Max_Amendmentno"] = (Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]) - 1).ToString();
                                    if (ViewState["RecordWise_Max_Amendmentno"].ToString() == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                                    {
                                        Cmb_VersionNo.Items.Clear();
                                        Cmb_VersionNo.SelectedValue = "";
                                    }
                                    else
                                    {
                                        Set_Version_Combo(Convert.ToByte(ViewState["RecordWise_Max_Amendmentno"]));
                                    }

                                    SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
                                    DataSet Sql_MyDataSet_Temp = new DataSet();
                                    BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;

                                    SearchResult = objWS_Account.Acc_MPayTerm_Search(txtCode.Text, "", 0, 0, false, false, true, out Sql_MyDataSet_Temp, out SQL_MyDataAdapter);
                                    if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                                    {
                                        Set_Control_Value_From_DataSet(Sql_MyDataSet_Temp, BL_Common.Common.Const_On_First_Record, false);
                                        Set_Operation_Button();
                                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteSuccessful]["Description"].ToString();
                                    }
                                    else
                                    {
                                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                    }
                                }
                            }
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
                            }
                        }
                        else
                        {
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DatasetDeleteFail]["Description"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DeleteFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                    Sql_MyDataSet.RejectChanges();
                }
                finally
                {
                    objWS_Account = null;
                    Sql_MyDataSet = null;

                }
            }
        }

        protected void lnkbtnPrevious_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] - 1);
                Set_Version_Combo(Convert.ToByte((Session["Acc_MPayTerm_DataSet"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                Set_Control_Value_From_DataSet((DataSet)Session["Acc_MPayTerm_DataSet"], (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MovePrevious]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnPrevious);
            }
            finally
            {

            }
        }

        protected void lnkbtnNext_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["DataSet_RowCounter"] = ((int)ViewState["DataSet_RowCounter"] + 1);
                Set_Version_Combo(Convert.ToByte((Session["Acc_MPayTerm_DataSet"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                Set_Control_Value_From_DataSet((DataSet)Session["Acc_MPayTerm_DataSet"], (int)ViewState["DataSet_RowCounter"], true);
                Set_Operation_Button();

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_MoveNext]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnNext);
            }
            finally
            {

            }
        }

        protected void lnkbtnGo_Click(object sender, EventArgs e)
        {
            int varMoveToRecordCounter;
            DataSet Sql_MyDataSet = new DataSet();


            try
            {
                Sql_MyDataSet = (DataSet)Session["Acc_MPayTerm_DataSet"];


                varMoveToRecordCounter = Convert.ToInt32(txtRecord.Text) - 1;

                //$$$ If provided record count information valid.
                if (((varMoveToRecordCounter + 1) <= Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows.Count) && ((varMoveToRecordCounter) >= 0))
                {
                    ViewState["DataSet_RowCounter"] = Convert.ToInt32(txtRecord.Text) - 1;
                    Set_Version_Combo(Convert.ToByte((Session["Acc_MPayTerm_DataSet"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                    Set_Control_Value_From_DataSet((Session["Acc_MPayTerm_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                    Set_Operation_Button();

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
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordMoveFail]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, lnkbtnGo);
            }
            finally
            {
                Sql_MyDataSet = null;

            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear_Page_Control();
            Set_Operation_Button();
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            //$$$ If Screen in edit mode
            if ((bool)ViewState["ScreenInEditMode"] == true)
            {
                DataSet Sql_MyDataSet = new DataSet();
                SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();

                try
                {
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        SQL_MyDataAdapter = (SqlDataAdapter)Session["Acc_MPayTerm_DataAdapter"];
                        SQL_MyDataAdapter.Fill(Sql_MyDataSet);

                        if ((Sql_MyDataSet != null) && (Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows.Count != 0) && (Sql_MyDataSet.IsInitialized != false))
                        {
                            Session["Acc_MPayTerm_DataSet"] = Sql_MyDataSet;

                            if ((int)ViewState["DataSet_RowCounter"] >= Sql_MyDataSet.Tables[pconstDataSet_Table_PayTerm].Rows.Count)
                            {
                                pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                                ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                            }
                            Set_Version_Combo(Convert.ToByte((Session["Acc_MPayTerm_DataSet"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[(int)ViewState["DataSet_RowCounter"]]["Amendmentno"]));
                            Set_Control_Value_From_DataSet((Session["Acc_MPayTerm_DataSet"] as DataSet), (int)ViewState["DataSet_RowCounter"], true);
                            Set_Operation_Button();

                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshSuccessful]["Description"].ToString();
                        }
                        else
                        {
                            Clear_Page_Control();
                            Set_Operation_Button();
                            ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                        }
                    }
                    else
                    {
                        Clear_Page_Control(true);
                        Set_Operation_Button();
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RefreshFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);
                }
                finally
                {
                    Sql_MyDataSet = null;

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

        protected void btnSaveAndActivate_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                //string varTransactionCode = "";
                int varPayTermID = 0;
                int varError_Number = 0;
                string varPayTermCode = "";
                DataSet Sql_MyDataSet = new DataSet();
                Sql_MyDataSet = (DataSet)Session["Acc_MPayTerm_DataSet"];

                try
                {
                    if (ChkCustomer.Checked != false || ChkSupplier.Checked != false)
                    {
                        if (Saving_Validation(BL_Common.Common.Enum_Operation_Button.SaveAndActivate, sender) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                        {
                            if (Saving_Validation_For_Multilanguage() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                            {
                                objWS_Account = new WS_DentaSoft.WS_Account();
                                switch (Convert.ToByte(cmbStatus.SelectedValue))
                                {
                                    case (byte)BL_Common.Common.Enum_Common_Status.Fresh:
                                        if ((bool)ViewState["ScreenInEditMode"] == true)
                                        {
                                            varError_Number = Update_Record(true);
                                            if (varError_Number == 0)
                                            {
                                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Successful]["Description"].ToString();
                                            }
                                            else
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Fail]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                            }
                                        }
                                        else
                                        {
                                            varError_Number = Insert_Record(false, true, out varPayTermID, out varPayTermCode);
                                            if (varError_Number == 0)
                                            {
                                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Activate_Successful]["Description"].ToString() + " " + varPayTermCode;
                                            }
                                            else
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Insert_Activate_Fail]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                            }
                                        }
                                        break;
                                    case (byte)BL_Common.Common.Enum_Common_Status.Amend:
                                        if (Convert.ToByte(ViewState["StatusID"]) == (byte)BL_Common.Common.Enum_Common_Status.Activate)
                                        {
                                            Amend_Record(true, sender);
                                        }
                                        else
                                        {
                                            varError_Number = Update_Record(true);
                                            if (varError_Number == 0)
                                            {
                                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Successful]["Description"].ToString();
                                            }
                                            else
                                            {
                                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Update_Activate_Fail]["Description"].ToString());
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
                                            }
                                        }
                                        break;
                                }
                            }
                        }

                    }
                    else
                    {
                        ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ChkSupplier);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_AmendmentFail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSaveAndActivate);
                }
                finally
                {
                    objWS_Account = null;
                }

            }
        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });

            switch (Convert.ToInt16(varSearchComponent[0] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varSearchComponent[0]))
            {
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.GlobalKeyPress:
                    {
                        BL_Common.Form_Common_Method.Open_Global_Page(Session,ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], Convert.ToInt16(varSearchComponent[1]));
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.ForExit:
                    {
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }
                case (byte)BL_Common.Common.Enum_CallingServerSideCodeFromClientSide.FromSarchComponent:
                    {
                        //if (varSearchComponent_Grid.Length == 1)
                        //{
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent[2].ToString(), false);
                        //}
                        //else
                        //{
                        //    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, varSearchComponent_Grid[2].ToString(), false);
                        //}

                        if (Session[BL_Common.Common.Const_Search_Component_Session] != null)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfPayTermID);
                                            varControlArrayList.Add(txtCode);
                                            varControlArrayList.Add(txtDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control_New(Session, Convert.ToByte(varSearchComponent[3]), Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length, BL_Common.Common.Enum_SoftwareSubComponent_Functions.Self);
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
                            }
                        }
                        //BL_Common.Form_Common_Method.Get_Search_Component_Value((Session[BL_Common.Common.Const_Search_Component_Result_Session] as DataSet).Tables[0], arr, Convert.ToInt16(split[0].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : split[0].ToString()));
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                        Session[BL_Common.Common.Const_Search_Component_Result_Session] = null;
                        Session[BL_Common.Common.Const_Search_Component_Session] = null;
                        hdfSoftwareSubComponentID.Value = "";
                    }
                    break;
            }
        }

        protected void imgbtnSearchCode_Click(object sender, ImageClickEventArgs e)
        {
            string sSearchText = string.Empty;
            string windowsize = string.Empty;
            //if (this.ddlHospitals.SelectedValue != GeneralConstants.SELECT)
            //{
            //    sSearchText = this.ddlHospitals.SelectedItem.Text;
            //}

            windowsize = "width=632,height=386";
            //BL_Common.Common.PopUpWindow(this, txtCode.Text, "1", sSearchText, windowsize, "YES", "NO");
        }

        #region Grid PayTermDetail
        protected void grdPayTermDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdPayTermDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdPayTermDetail, (Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[pconstDataSet_Table_PayTerm], pconst_grdPayTermDetail_Edit, pconst_grdPayTermDetail_Delete, i);
                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }
        }

        protected void grdPayTermDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdPayTermDetail.DataSource = (DataSet)Session["Acc_MPayTerm_Mapping_DataSet"];
            }
        }

        protected void grdPayTermDetail_CustomAggregate(object sender, GridCustomAggregateEventArgs e)
        {
            double varTotalDuePercentage = 0;
            if ((Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables.Count > 0)
            {
                foreach (DataRow row in (Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0].Rows)
                {
                    if (Convert.ToBoolean(row[pconst_grdPayTermDetail_Delete]) == false)
                    {
                        varTotalDuePercentage = varTotalDuePercentage + Convert.ToDouble(row[pconst_grdPayTermDetail_DuePercentage.Remove(pconst_grdPayTermDetail_DuePercentage.Length - 1)]);
                    }
                }

            }
            if (e.Column.UniqueName == pconst_grdPayTermDetail_DuePercentage)
            {
                e.Result = varTotalDuePercentage;
            }
        }

        protected void grdPayTermDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (e.CommandName == RadGrid.PerformInsertCommandName)
            {
                e.Canceled = true;
            }

            //$$$ If New row or exiting row information confirmed by user
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_ItemGrid(e);
                if (e.CommandName == RadGrid.DeleteCommandName || e.CommandName == RadGrid.PerformInsertCommandName)
                {
                    BL_Common.Grid_Common_Function.Set_Serial_Number((Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Tables[0], pconst_grdPayTermDetail_Edit, pconst_grdPayTermDetail_Delete, pconst_grdPayTermDetail_SerialNo);
                }
            }

            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                Session["Acc_MPayTerm_Mapping_DataSet"] = null;
                Session["Acc_MPayTerm_Mapping_DataSet"] = (Session["Acc_MPayTerm_Mapping_DataSet_Original"] as DataSet).Copy();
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
                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Row_Status(ajxmngr, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], grdPayTermDetail, true) == false)
                    {
                        e.Canceled = true;
                    }
                    //BL_Common.Grid_Common_Function.Set_Focus(false, ajxmngr,grdPayTermDetail, e.Item.ItemIndex, pconst_grdPayTermDetail_DueDays);   
                }
            }
            if (
                (e.CommandName == RadGrid.CancelCommandName)
               )
            {
                DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                SQL_MyDataSet_Detail_Information = (DataSet)Session["Acc_MPayTerm_Mapping_DataSet"];
                Session["Acc_MPayTerm_Mapping_DataSet"] = SQL_MyDataSet_Detail_Information;
            }
        }

        protected void grdPayTermDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdPayTermDetail, e);
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdPayTermDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdPayTermDetail_DueDays].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdPayTermDetail_DueDays].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                (item[pconst_grdPayTermDetail_DueDays].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                (item[pconst_grdPayTermDetail_DueDays].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdPayTermDetail_DueDays].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdPayTermDetail_DuePercentage].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdPayTermDetail_DuePercentage].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                (item[pconst_grdPayTermDetail_DuePercentage].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdPayTermDetail_DuePercentage].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;


                (item[pconst_grdPayTermDetail_DiscountDays].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdPayTermDetail_DiscountDays].Controls[0] as RadNumericTextBox).NumberFormat.AllowRounding = true;
                (item[pconst_grdPayTermDetail_DiscountDays].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 0;
                (item[pconst_grdPayTermDetail_DiscountDays].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdPayTermDetail_DiscountDays].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdPayTermDetail_DiscountPercentage].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdPayTermDetail_DiscountPercentage].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdPayTermDetail_DiscountPercentage].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                (item[pconst_grdPayTermDetail_DiscountPercentage].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;

                (item[pconst_grdPayTermDetail_PenaltyPercentage].Controls[0] as RadNumericTextBox).MinValue = 0;
                (item[pconst_grdPayTermDetail_PenaltyPercentage].Controls[0] as RadNumericTextBox).NumberFormat.DecimalDigits = 2;
                (item[pconst_grdPayTermDetail_PenaltyPercentage].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptArrowKeys = false;
                (item[pconst_grdPayTermDetail_PenaltyPercentage].Controls[0] as RadNumericTextBox).IncrementSettings.InterceptMouseWheel = false;


                //(item[pconst_grdPayTermDetail_SerialNo].Controls[0] as TextBox).Width = item.OwnerTableView.Columns[pconst_grd_PayTermDetail_ColIndex_SerialNo].HeaderStyle.Width;
                //(item[pconst_grdPayTermDetail_DueDays].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grdPayTermDetail_ColIndex_DueDays].HeaderStyle.Width;
                //(item[pconst_grdPayTermDetail_DuePercentage].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grdPayTermDetail_ColIndex_DuePercentage].HeaderStyle.Width;
                //(item[pconst_grdPayTermDetail_DiscountDays].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grdPayTermDetail_ColIndex_DiscountDays].HeaderStyle.Width;
                //(item[pconst_grdPayTermDetail_DiscountPercentage].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grdPayTermDetail_ColIndex_DiscountPercentage].HeaderStyle.Width;
                //(item[pconst_grdPayTermDetail_PenaltyPercentage].Controls[0] as RadNumericTextBox).Width = item.OwnerTableView.Columns[pconst_grd_PayTermDetail_ColIndex_PenaltyPercentage].HeaderStyle.Width;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdPayTermDetail, e, BL_Common.Common.Enum_SoftwareComponent.Account, (item[pconst_grdPayTermDetail_DueDays].Controls[0] as RadNumericTextBox), (item[pconst_grdPayTermDetail_PenaltyPercentage].Controls[0] as RadNumericTextBox));

            }
            //if (e.Item is GridCommandItem)
            //{
            //    //Session["Code"] = (e.Item as GridCommandItem).FindControl("lblFixedColumnValue");
            //    //hdfFixedColumnText1.Value = pconst_grdPayTermDetail_DueDays + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            //}
        }

        private bool Check_For_Change_Grid(DataRow DataSet_Row, GridCommandEventArgs e)
        {
            if (
                //(Convert.ToInt32(DataSet_Row[pconst_grdPayTermDetail_PayTermID.Remove(pconst_grdPayTermDetail_PayTermID.Length - 1)]) != Convert.ToInt32((Session["Acc_MPayTerm_Mapping_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[e.Item.ItemIndex][pconst_grdPayTermDetail_PayTermID.Remove(pconst_grdPayTermDetail_PayTermID.Length - 1)]))
            (Convert.ToDecimal(DataSet_Row[pconst_grdPayTermDetail_DiscountDays].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdPayTermDetail_DiscountDays]) != Convert.ToDecimal((Session["Acc_MPayTerm_Mapping_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[e.Item.ItemIndex][pconst_grdPayTermDetail_DiscountDays].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["Acc_MPayTerm_Mapping_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[e.Item.ItemIndex][pconst_grdPayTermDetail_DiscountDays]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdPayTermDetail_DiscountPercentage].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdPayTermDetail_DiscountPercentage]) != Convert.ToDecimal((Session["Acc_MPayTerm_Mapping_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[e.Item.ItemIndex][pconst_grdPayTermDetail_DiscountPercentage].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["Acc_MPayTerm_Mapping_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[e.Item.ItemIndex][pconst_grdPayTermDetail_DiscountPercentage]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdPayTermDetail_DueDays.Remove(pconst_grdPayTermDetail_DueDays.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdPayTermDetail_DueDays.Remove(pconst_grdPayTermDetail_DueDays.Length - 1)]) != Convert.ToDecimal((Session["Acc_MPayTerm_Mapping_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[e.Item.ItemIndex][pconst_grdPayTermDetail_DueDays.Remove(pconst_grdPayTermDetail_DueDays.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["Acc_MPayTerm_Mapping_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[e.Item.ItemIndex][pconst_grdPayTermDetail_DueDays.Remove(pconst_grdPayTermDetail_DueDays.Length - 1)]))
            || (Convert.ToDecimal(DataSet_Row[pconst_grdPayTermDetail_DuePercentage.Remove(pconst_grdPayTermDetail_DuePercentage.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdPayTermDetail_DuePercentage.Remove(pconst_grdPayTermDetail_DuePercentage.Length - 1)]) != Convert.ToDecimal((Session["Acc_MPayTerm_Mapping_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[e.Item.ItemIndex][pconst_grdPayTermDetail_DuePercentage.Remove(pconst_grdPayTermDetail_DuePercentage.Length - 1)].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["Acc_MPayTerm_Mapping_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[e.Item.ItemIndex][pconst_grdPayTermDetail_DuePercentage.Remove(pconst_grdPayTermDetail_DuePercentage.Length - 1)]))
            || (Convert.ToByte(DataSet_Row[pconst_grdPayTermDetail_PenaltyPercentage].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : DataSet_Row[pconst_grdPayTermDetail_PenaltyPercentage]) != Convert.ToByte((Session["Acc_MPayTerm_Mapping_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[e.Item.ItemIndex][pconst_grdPayTermDetail_PenaltyPercentage].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (Session["Acc_MPayTerm_Mapping_DataSet_Compare"] as DataSet).Tables[pconstDataSet_Table_PayTerm].Rows[e.Item.ItemIndex][pconst_grdPayTermDetail_PenaltyPercentage]))
                )
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void Validation_On_Row_Confirm(GridCommandEventArgs e)
        {
            if (
                (((e.Item as GridEditableItem)[pconst_grdPayTermDetail_DiscountDays].Controls[0]) as RadNumericTextBox).Text != ""
                || (((e.Item as GridEditableItem)[pconst_grdPayTermDetail_DiscountPercentage].Controls[0]) as RadNumericTextBox).Text != ""
                )
            {
                if (
                    (((e.Item as GridEditableItem)[pconst_grdPayTermDetail_DiscountDays].Controls[0]) as RadNumericTextBox).Text != ""
                    && (((e.Item as GridEditableItem)[pconst_grdPayTermDetail_DiscountDays].Controls[0]) as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType
                    )
                {
                    if (
                        (((e.Item as GridEditableItem)[pconst_grdPayTermDetail_DiscountPercentage].Controls[0]) as RadNumericTextBox).Text == ""
                        || (((e.Item as GridEditableItem)[pconst_grdPayTermDetail_DiscountPercentage].Controls[0]) as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType
                        )
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eleven]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPayTermDetail, e.Item.ItemIndex, pconst_grdPayTermDetail_DiscountPercentage, false);
                    }
                }
                if (
                    (((e.Item as GridEditableItem)[pconst_grdPayTermDetail_DiscountPercentage].Controls[0]) as RadNumericTextBox).Text != ""
                    && (((e.Item as GridEditableItem)[pconst_grdPayTermDetail_DiscountPercentage].Controls[0]) as RadNumericTextBox).Text != BL_Common.Common.Const_Zero_Value_In_String_DataType
                    )
                {
                    if (
                        (((e.Item as GridEditableItem)[pconst_grdPayTermDetail_DiscountDays].Controls[0]) as RadNumericTextBox).Text == ""
                        || (((e.Item as GridEditableItem)[pconst_grdPayTermDetail_DiscountDays].Controls[0]) as RadNumericTextBox).Text == BL_Common.Common.Const_Zero_Value_In_String_DataType
                        )
                    {
                        e.Canceled = true;
                        ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPayTermDetail, e.Item.ItemIndex, pconst_grdPayTermDetail_DiscountDays, false);
                    }
                }
                //due Days can not be less than zero
                if (Convert.ToInt32((((e.Item as GridEditableItem)[pconst_grdPayTermDetail_DueDays].Controls[0]) as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (((e.Item as GridEditableItem)[pconst_grdPayTermDetail_DueDays].Controls[0]) as RadNumericTextBox).Text) < 0)
                {
                    e.Canceled = true;
                    ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Forteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPayTermDetail, e.Item.ItemIndex, pconst_grdPayTermDetail_DueDays, false);
                }
                //discount Days can not be less than zero
                if (Convert.ToInt32((((e.Item as GridEditableItem)[pconst_grdPayTermDetail_DiscountDays].Controls[0]) as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (((e.Item as GridEditableItem)[pconst_grdPayTermDetail_DiscountDays].Controls[0]) as RadNumericTextBox).Text) < 0)
                {
                    e.Canceled = true;
                    ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Fifteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPayTermDetail, e.Item.ItemIndex, pconst_grdPayTermDetail_DiscountDays, false);
                }
                //discount percentage can not be less than zero
                if (Convert.ToDecimal((((e.Item as GridEditableItem)[pconst_grdPayTermDetail_DiscountPercentage].Controls[0]) as RadNumericTextBox).Text == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (((e.Item as GridEditableItem)[pconst_grdPayTermDetail_DiscountPercentage].Controls[0]) as RadNumericTextBox).Text) < 0)
                {
                    e.Canceled = true;
                    ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Sixteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPayTermDetail, e.Item.ItemIndex, pconst_grdPayTermDetail_DiscountPercentage, false);
                }

            }
        }

        private void Update_Single_Row_In_Dataset_ItemGrid(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Acc_MPayTerm_Mapping_DataSet"];
                    Session["Acc_MPayTerm_Mapping_DataSet_Compare"] = (Session["Acc_MPayTerm_Mapping_DataSet"] as DataSet).Copy();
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
                        Display_Message_For_Compulsary_Column_ItemGrid(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        Validation_On_Row_Confirm(e);
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                ViewState["Detail_Info_Changed"] = true;
                                DataSet_Row[pconst_grdPayTermDetail_Delete] = false;
                                DataSet_Row[pconst_grdPayTermDetail_PayTermID] = 0;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["Acc_MPayTerm_Mapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdPayTermDetail.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count;
                            }
                            else
                            {
                                if (Check_For_Change_Grid(DataSet_Row, e) == true)
                                {
                                    DataSet_Row[pconst_grdPayTermDetail_Edit] = true;
                                    ViewState["Detail_Info_Changed"] = true;
                                }
                                else
                                {
                                    DataSet_Row[pconst_grdPayTermDetail_Edit] = false;
                                    ViewState["Detail_Info_Changed"] = false;
                                }
                                Session["Acc_MPayTerm_Mapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                        }
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdPayTermDetail.Items.Count + " );", true);
                    }

                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Acc_MPayTerm_Mapping_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPayTermDetail_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPayTermDetail_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdPayTermDetail_Delete].ToString()));
                    Session["Acc_MPayTerm_Mapping_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        private void Display_Message_For_Compulsary_Column_ItemGrid(string varColumnUniqueName, int varIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdPayTermDetail_DueDays)
                {
                    ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eighteen]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPayTermDetail, varIndex, pconst_grdPayTermDetail_DueDays, false);
                }
                if (varColumnUniqueName == pconst_grdPayTermDetail_DuePercentage)
                {
                    ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Ten]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPayTermDetail, varIndex, pconst_grdPayTermDetail_DuePercentage, false);
                }
                if (varColumnUniqueName == pconst_grdPayTermDetail_DiscountDays)
                {
                    ajxmngr.Alert((Session["Acc_MPayTerm_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdPayTermDetail, varIndex, pconst_grdPayTermDetail_DiscountDays, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
            }
        }

        #endregion

        #region Text Change
        protected void txtCode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (Convert.ToBoolean(ViewState["ImageButtonClicked"]) == true)
                {
                    DataRow My_DataRow;
                    Search.Quick_Search(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, BL_Common.Common.Enum_Filteration_Based_ON.None, BL_Common.Common.Enum_SituationID.One, false, (short)BL_Common.Common.Enum_SoftwareComponent.Account, (short)BL_Common.Common.Enum_SoftwareSubComponent.Acc_MPayTerm, txtCode.Text.Trim(), true, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCode.ID, out My_DataRow);
                    //0, 0, txtCode.Text.Trim(), 0, 0, false, false, false, true, BL_Common.Common.Enum_SituationID.One);
                    ViewState["ImageButtonClicked"] = false;
                    if (My_DataRow["Code"].ToString() == "")
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                    }
                    else
                    {
                        hdfPayTermID.Value = My_DataRow["ID"].ToString();
                        txtCode.Text = My_DataRow["Code"].ToString();
                        txtDescription.Text = My_DataRow["Description"].ToString();
                        ViewState["Search_From_TextChange"] = true;
                        btnSearch_Click(sender, e);
                    }
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDescription);
                }

            }
            catch
            {
                hdfPayTermID.Value = "";
                txtCode.Text = "";
                txtDescription.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCode);
            }

        }
        #endregion

        #region Component Search // Image Button Click
        protected void imgbtnCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCode_TextChanged(sender, e);
        }
        #endregion

    }
}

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
    public partial class pg_pp_MAlloyRate : System.Web.UI.Page
    {
        //*** Replace PP_TAlloyRate With the your table name
        //*** Replace WS_PP With Your Module Name
        //*** Add Form related Message In Table.
        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TAlloyRate = 0;
        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        const string pconst_grdAlloyRateInformation_Edit = "Edit";
        const string pconst_grdAlloyRateInformation_Delete = "Delete";
        const string pconst_grdAlloyRateInformation_AlloyRateID = "AlloyRateID";
        const string pconst_grdAlloyRateInformation_ReferenceID = "ReferenceID";
        const string pconst_grdAlloyRateInformation_LanguageID = "LanguageID";
        const string pconst_grdAlloyRateInformation_AlloyID = "AlloyID#";
        const string pconst_grdAlloyRateInformation_AlloyCode = "AlloyCode@";
        const string pconst_grdAlloyRateInformation_Alloy = "Alloy$";
        const string pconst_grdAlloyRateInformation_CurrencyID = "CurrencyID#";
        const string pconst_grdAlloyRateInformation_Currency = "Currency";
        const string pconst_grdAlloyRateInformation_Rate = "Rate#";
        const string pconst_grdAlloyRateInformation_Rate_Usa = "Rate_Usa#";
        const string pconst_grdAlloyRateInformation_EffectiveFrom = "EffectiveFrom#";
        const string pconst_grdAlloyRateInformation_EffectiveTo = "EffectiveTo";
        const string pconst_grdAlloyRateInformation_Remark = "Remark";
        const string pconst_grdAlloyRateInformation_Remark1 = "Remark1";
        const string pconst_grdAlloyRateInformation_Createdby = "Createdby";
        const string pconst_grdAlloyRateInformation_CreationDate = "CreationDate";
        const string pconst_grdAlloyRateInformation_ModifyBy = "ModifyBy";
        const string pconst_grdAlloyRateInformation_ModificationDate = "ModificationDate";

        const int pconst_grdAlloyRateInformation_ColIndex_Edit = 0;
        const int pconst_grdAlloyRateInformation_ColIndex_Delete = 1;
        const int pconst_grdAlloyRateInformation_ColIndex_AlloyRateID = 2;
        const int pconst_grdAlloyRateInformation_ColIndex_ReferenceID = 3;
        const int pconst_grdAlloyRateInformation_ColIndex_LanguageID = 4;
        const int pconst_grdAlloyRateInformation_ColIndex_AlloyID = 5;
        const int pconst_grdAlloyRateInformation_ColIndex_AlloyCode = 6;
        const int pconst_grdAlloyRateInformation_ColIndex_Alloy = 7;
        const int pconst_grdAlloyRateInformation_ColIndex_CurrencyID = 8;
        const int pconst_grdAlloyRateInformation_ColIndex_Currency = 9;
        const int pconst_grdAlloyRateInformation_ColIndex_Rate = 10;
        const int pconst_grdAlloyRateInformation_ColIndex_Rate_Usa = 11;
        const int pconst_grdAlloyRateInformation_ColIndex_EffectiveFrom = 12;
        const int pconst_grdAlloyRateInformation_ColIndex_EffectiveTo = 13;
        const int pconst_grdAlloyRateInformation_ColIndex_Remark = 14;
        const int pconst_grdAlloyRateInformation_ColIndex_Remark1 = 15;
        const int pconst_grdAlloyRateInformation_ColIndex_Createdby = 16;
        const int pconst_grdAlloyRateInformation_ColIndex_CreationDate = 17;
        const int pconst_grdAlloyRateInformation_ColIndex_ModifyBy = 18;
        const int pconst_grdAlloyRateInformation_ColIndex_ModificationDate = 19;

        #endregion

        #region Set_Validator_Message

        private void Set_Validator_Error_Message()
        {
            try
            {
                rqfvEffectiveFrom.ErrorMessage = (ViewState["PP_MAlloyRate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Six]["Description"].ToString();
                rqfvEffectiveTo.ErrorMessage = (ViewState["PP_MAlloyRate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Seven]["Description"].ToString();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Activate_Validator

        public void Activate_Validator()
        {
            if (optShowHistory.Checked)
            {
                rqfvEffectiveFrom.Enabled = true;
                rqfvEffectiveTo.Enabled = true;

                dtpEffectiveFrom.EnableTyping = true;
                dtpEffectiveFrom.DatePopupButton.Enabled = true;
                dtpEffectiveTo.EnableTyping = true;
                dtpEffectiveTo.DatePopupButton.Enabled = true;
            }
            else
            {
                rqfvEffectiveFrom.Enabled = false;
                rqfvEffectiveTo.Enabled = false;
                dtpEffectiveFrom.SelectedDate = null;
                dtpEffectiveTo.SelectedDate = null;
                dtpEffectiveFrom.EnableTyping = false;
                dtpEffectiveFrom.DatePopupButton.Enabled = false;
                dtpEffectiveTo.EnableTyping = false;
                dtpEffectiveTo.DatePopupButton.Enabled = false;
            }

        }
        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_MAlloyRate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], false, pnlOperationButton, false);

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Clear_Page_Control

        private void Clear_Page_Control()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes
                ViewState["AlloyRateID"] = 0;
                ViewState["AlloyID"] = 0;
                //*** Screen wise changes


                txtAlloyCode.Text = "";
                txtAlloy.Text = "";
                cmbCurrency.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
                dtpEffectiveFrom.SelectedDate = null;
                dtpEffectiveTo.SelectedDate = null;

                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();

                ViewState["ScreenInEditMode"] = false;
                ViewState["DataSet_RowCounter"] = -1;
                ViewState["Set_Edit_Delete_Column"] = true;

                //Session["PP_MAlloyRate_DataAdapter"] = null;
                //ViewState["PP_MAlloyRate_DataSet"] = null;

                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AlloyRateID"].ToString() == "" ? 0.ToString() : ViewState["AlloyRateID"]),
                                                Convert.ToInt32(ViewState["AlloyID"].ToString() == "" ? 0.ToString() : ViewState["AlloyID"]),
                                                0, objLogin_Information.NullDate, objLogin_Information.NullDate, false, true);

                BL_Common.Grid_Common_Function.Clear_Grid(grdAlloyRateInformation);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlloyCode);
                hdfSearchComponent.Value = "";
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        protected void Fill_Combo()
        {
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
        }
        #endregion

        #region Search_Detail_Information //Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varAlloyRateID, int varAlloyID, byte varCurrencyID, DateTime varEffectiveFrom, DateTime varEffectiveTo, bool varShowPresentPriceWithHistory, bool varFromClearScreen)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varFromClearScreen == true)
                {
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdAlloyRateInformation);
                    ViewState["PP_MAlloyRate_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MAlloyRate_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else
                {
                    objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

                    SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TAlloyRate_Search_Detail_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloyRate, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID,
                        objLogin_Information.LoginUserID, varAlloyRateID,
                        objLogin_Information.LoginReferenceID, varAlloyID, varCurrencyID, varEffectiveFrom, varEffectiveTo,
                        varShowPresentPriceWithHistory);
                    ViewState["PP_MAlloyRate_DataSet"] = SQL_MyDataSet_Detail_Information;
                    ViewState["PP_MAlloyRate_DataSet_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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

        private void Set_Grid_Value_From_DataSet(int varAlloyRateID, int varAlloyID, byte varCurrencyID, DateTime varEffectiveFrom, DateTime varEffectiveTo, bool varShowPresentPriceWithHistory, bool varFromClearScreen)
        {
            try
            {
                if (Search_Detail_Information(varAlloyRateID, varAlloyID, varCurrencyID, varEffectiveFrom, varEffectiveTo, varShowPresentPriceWithHistory, varFromClearScreen) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    BL_Common.Grid_Common_Function.Clear_Grid(grdAlloyRateInformation);
                    grdAlloyRateInformation.DataSource = (DataSet)ViewState["PP_MAlloyRate_DataSet"];
                    grdAlloyRateInformation.VirtualItemCount = (ViewState["PP_MAlloyRate_DataSet"] as DataSet).Tables[0].Rows.Count;

                    grdAlloyRateInformation.CurrentPageIndex = 0;
                    grdAlloyRateInformation.DataBind();
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            DataSet SQL_MyDataSet_Detail_Information;
            SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MAlloyRate_DataSet"];

            try
            {
                if ((grdAlloyRateInformation.EditItems.Count != 0) || (grdAlloyRateInformation.MasterTableView.IsItemInserted == true))
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAlloyRateInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_MAlloyRate_DataSet"] as DataSet).Tables[0], pconst_grdAlloyRateInformation_AlloyRateID, pconst_grdAlloyRateInformation_Delete, false) == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAlloyRateInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                //if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr,grdJobIssueForProcessing,  (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_MAlloyRate_DataSet"] as DataSet).Tables[0], pconst_grdAlloyRateInformation_ColIndex_AlloyRateID, pconst_grdAlloyRateInformation_ColIndex_Delete, false, pconst_grdAlloyRateInformation_ColIndex_AlloyID, pconst_grdAlloyRateInformation_ColIndex_CurrencyID, pconst_grdAlloyRateInformation_ColIndex_Rate, pconst_grdAlloyRateInformation_ColIndex_EffectiveFrom, pconst_grdAlloyRateInformation_ColIndex_EffectiveTo) == false)
                //{
                //    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RepeatedRowExists]["Description"].ToString());
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdAlloyRateInformation);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                //pconst_grdAlloyRateInformation_EffectiveFrom.Remove(pconst_grdAlloyRateInformation_EffectiveFrom.IndexOf("#"))
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Date_Information_With_Repeated_Column(Session, ajxmngr, grdAlloyRateInformation, (ViewState["PP_MAlloyRate_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TAlloyRate], pconst_grdAlloyRateInformation_ColIndex_EffectiveFrom, pconst_grdAlloyRateInformation_EffectiveFrom, pconst_grdAlloyRateInformation_ColIndex_EffectiveTo, pconst_grdAlloyRateInformation_EffectiveTo, pconst_grdAlloyRateInformation_ColIndex_Delete, false, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], pconst_grdAlloyRateInformation_ColIndex_AlloyID, pconst_grdAlloyRateInformation_ColIndex_CurrencyID) == false)
                {
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                for (int i = 0; i < SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count; i++)
                {
                    if (Convert.ToInt32(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Rate"]) <= 0)
                    {
                        ajxmngr.Alert((ViewState["PP_MAlloyRate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAlloyRateInformation, i, pconst_grdAlloyRateInformation_Rate);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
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

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloyRate);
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
                        if (varSearchComponent.Length > 1)
                        {
                            switch (Convert.ToInt16(varSearchComponent[1]))
                            {
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy:
                                    {

                                        if (hdfSearchComponent.Value != "")
                                        {

                                            //string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
                                            if (varSearchComponent_Grid[2] == grdAlloyRateInformation.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAlloyRateInformation_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdAlloyRateInformation_AlloyCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAlloyRateInformation_AlloyID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAlloyRateInformation_AlloyCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdAlloyRateInformation_Alloy].Controls[0] as TextBox);
                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[0]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                    Session["grdAlloyRateInformation_Row"] = null;
                                                    hdfSearchComponent.Value = "";

                                                    if (((e1.Item as GridEditableItem)[pconst_grdAlloyRateInformation_AlloyID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdAlloyRateInformation_CurrencyID].Controls[0] as RadComboBox);
                                                    }
                                                    else
                                                    {
                                                        if (objLogin_Information.MultiLanguageSupported == true)
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdAlloyRateInformation_AlloyCode].Controls[0] as TextBox);
                                                        }
                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (e1.Item as GridEditableItem)[pconst_grdAlloyRateInformation_Alloy].Controls[0] as TextBox);
                                                        }
                                                    }

                                                }
                                                Session["grdAlloyRateInformation_Row"] = null;
                                            }
                                        }
                                        else
                                        {

                                            if (varSearchComponent[2].ToString() == txtAlloyCode.ID.ToString())
                                            {
                                                varControlArrayList.Add(hdfAlloyID);
                                                varControlArrayList.Add(txtAlloyCode);
                                                varControlArrayList.Add(txtAlloy);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[0]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                if (hdfAlloyID.Value == "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlloyCode);
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optShowHistory);
                                                }
                                            }
                                        }
                                    }
                                    break;
                            }
                        }

                    }
                    break;

            }
            Session[BL_Common.Common.Const_Search_Component_Session] = null;
            hdfSoftwareSubComponentID.Value = "";
            hdfSearchComponent.Value = "";
        }

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdAlloyRateInformation_Row"];
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        txtAlloyCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAlloyRateInformation_AlloyCode].Controls[0] as TextBox), e);
                    }
                    else
                    {
                        txtAlloyCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdAlloyRateInformation_Alloy].Controls[0] as TextBox), e);
                    }
                }
            }
        }

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, txtAlloyCode, txtAlloyCode.ID, imgbtnAlloyCode.ID, "", 0, "");
            BL_Common.Form_Common_Method.Set_Attribute_For_Help(BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, hlnkHelp);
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
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloyRate, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    ViewState["PP_MAlloyRate_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;

                    ViewState["ScreenInEditMode"] = false;
                    ViewState["DataSet_RowCounter"] = -1;
                    ViewState["AlloyRateID"] = 0;
                    ViewState["AlloyID"] = 0;
                    ViewState["Set_Edit_Delete_Column"] = true;
                    ViewState["Search_From_TextChange"] = false;

                    Set_Validator_Error_Message();


                    Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AlloyRateID"].ToString() == "" ? 0.ToString() : ViewState["AlloyRateID"]),
                                                Convert.ToInt32(ViewState["AlloyID"].ToString() == "" ? 0.ToString() : ViewState["AlloyID"]),
                                                0, objLogin_Information.NullDate, objLogin_Information.NullDate, false, true);
                    BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAlloyRateInformation, null);
                    Set_Operation_Button();
                    cmbCurrency.SelectedValue = Convert.ToByte(objLogin_Information.LocalCurrencyID).ToString();
                    Activate_Validator();
                    Fill_Combo();
                    Set_Atribute_For_Search_Component_And_Link_Window();

                    if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.LoginLanguageID != objLogin_Information.OrganizationLanguageID)
                    {
                        grdAlloyRateInformation.Columns[pconst_grdAlloyRateInformation_ColIndex_Remark1].Visible = true;
                    }
                    else
                    {
                        grdAlloyRateInformation.Columns[pconst_grdAlloyRateInformation_ColIndex_Remark1].Visible = false;
                    }

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlloyCode);
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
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
            if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                int varError_Number = 0;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {
                    varError_Number = objWS_ProductionPlanning.PP_TAlloyRate_Save_Detail_Information((short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloyRate,
                         objLogin_Information.LoginReferenceID,
                         objLogin_Information.LoginLanguageID,
                         objLogin_Information.LoginUserID,
                        (ViewState["PP_MAlloyRate_DataSet"] as DataSet));
                    if (varError_Number == 0)
                    {
                        Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AlloyRateID"].ToString() == "" ? 0.ToString() : ViewState["AlloyRateID"]),
                                              Convert.ToInt32(ViewState["AlloyID"].ToString() == "" ? 0.ToString() : ViewState["AlloyID"]),
                                              Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                                              Convert.ToDateTime(dtpEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEffectiveFrom.SelectedDate)),
                                              Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : Convert.ToDateTime(dtpEffectiveTo.SelectedDate)),
                                              optShowHistory.Checked, false);
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                    }
                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    }

                }
                catch (Exception ex)

                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlloyCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void optShowHistory_OnCheckedChanged(object sender, EventArgs e)
        {
            Activate_Validator();
        }

        protected void OptOnlyPresent_OnCheckedChanged(object sender, EventArgs e)
        {
            Activate_Validator();
        }

        protected void btnGetDetail_OnClick(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (optShowHistory.Checked && (Convert.ToDateTime(dtpEffectiveFrom.SelectedDate) > Convert.ToDateTime(dtpEffectiveTo.SelectedDate)))
            {
                ajxmngr.Alert((ViewState["PP_MAlloyRate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Nine]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, dtpEffectiveFrom);
            }
            else
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(ViewState["AlloyRateID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["AlloyRateID"]),
                    Convert.ToInt32(hdfAlloyID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfAlloyID.Value),
                    Convert.ToByte(cmbCurrency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbCurrency.SelectedValue),
                    Convert.ToDateTime(dtpEffectiveFrom.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveFrom.SelectedDate),
                    Convert.ToDateTime(dtpEffectiveTo.SelectedDate == null ? objLogin_Information.NullDate : dtpEffectiveTo.SelectedDate),
                    optShowHistory.Checked,
                    false);
            }

        }


        protected void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                Set_Operation_Button();
            }
            catch (Exception ex)
            {

                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlloyCode);
            }
        }

        protected void txtAlloyCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            DataRow My_DataRow; DataSet My_DataSet = new DataSet();
            //SqlDataAdapter My_SqlDataAdapter;
            System.Text.StringBuilder strModalWin = new System.Text.StringBuilder();

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdAlloyRateInformation_AlloyCode.ToString()), out My_DataRow);

            (varGridEditableItem[pconst_grdAlloyRateInformation_AlloyID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdAlloyRateInformation_AlloyCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdAlloyRateInformation_Alloy].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();
            ViewState["SearchComponentButtonClicked"] = false;
            if ((varGridEditableItem[pconst_grdAlloyRateInformation_AlloyID].Controls[0] as RadNumericTextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAlloyRateInformation_CurrencyID].Controls[0] as RadComboBox);
            }
            else
            {
                if (objLogin_Information.MultiLanguageSupported == true)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAlloyRateInformation_AlloyCode].Controls[0] as TextBox);
                }
                else
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, varGridEditableItem[pconst_grdAlloyRateInformation_Alloy].Controls[0] as TextBox);
                }
            }
        }

        protected void txtAlloyCode1_TextChanged(object sender, EventArgs e)
        {
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, txtAlloyCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtAlloyCode.ID, out My_DataRow);

            hdfAlloyID.Value = My_DataRow["ID"].ToString();
            txtAlloyCode.Text = My_DataRow["Code"].ToString();
            txtAlloy.Text = My_DataRow["Description"].ToString();
            ViewState["ImageButtonClicked"] = false;
            if (hdfAlloyID.Value != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, optShowHistory);
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtAlloyCode);
            }
        }

        protected void imgbtnAlloyCode_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtAlloyCode1_TextChanged(sender, e);
        }

        protected void dsCurrency_Init(object sender, EventArgs e)
        {
            BL_Common.Grid_Common_Function.Combo_Fill_For_Grid(Session, dsCurrency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Currency);
        }

        // GRID RELATED CODING -----------------------------------

        protected void grdAlloyRateInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdAlloyRateInformation.DataSource = (DataSet)ViewState["PP_MAlloyRate_DataSet"];
            }
        }

        protected void grdAlloyRateInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdAlloyRateInformation, e);
            //BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdAlloyRateInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdAlloyRateInformation);

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                BL_Common.Grid_Common_Function.SetNumberFormat(item, true, pconst_grdAlloyRateInformation_Rate, BL_Common.Common.Enum_TypeOfDecimalColumns.Rate);


                (item[pconst_grdAlloyRateInformation_EffectiveFrom].Controls[0] as RadDatePicker).DateInput.DateFormat = "dd-MM-yyyy";
                (item[pconst_grdAlloyRateInformation_EffectiveFrom].Controls[0] as RadDatePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy";
                (item[pconst_grdAlloyRateInformation_EffectiveFrom].Controls[0] as RadDatePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);

                (item[pconst_grdAlloyRateInformation_EffectiveTo].Controls[0] as RadDatePicker).DateInput.DateFormat = "dd-MM-yyyy";
                (item[pconst_grdAlloyRateInformation_EffectiveTo].Controls[0] as RadDatePicker).DateInput.DisplayDateFormat = "dd-MM-yyyy";
                (item[pconst_grdAlloyRateInformation_EffectiveTo].Controls[0] as RadDatePicker).Width = System.Web.UI.WebControls.Unit.Percentage(99);


                (item[pconst_grdAlloyRateInformation_AlloyCode].Controls[0] as TextBox).Width = System.Web.UI.WebControls.Unit.Percentage(99);
                (item[pconst_grdAlloyRateInformation_Alloy].Controls[0] as TextBox).Width = System.Web.UI.WebControls.Unit.Percentage(99);
                (item[pconst_grdAlloyRateInformation_CurrencyID].Controls[0] as RadComboBox).Width = System.Web.UI.WebControls.Unit.Percentage(99);
                (item[pconst_grdAlloyRateInformation_Rate].Controls[0] as RadNumericTextBox).Width = System.Web.UI.WebControls.Unit.Percentage(99);
                (item[pconst_grdAlloyRateInformation_Rate_Usa].Controls[0] as RadNumericTextBox).Width = System.Web.UI.WebControls.Unit.Percentage(99);
                (item[pconst_grdAlloyRateInformation_Remark].Controls[0] as TextBox).Width = System.Web.UI.WebControls.Unit.Percentage(99);

                if (objLogin_Information.MultiLanguageSupported == true && objLogin_Information.OrganizationLanguageID != objLogin_Information.LoginLanguageID)
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAlloyRateInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdAlloyRateInformation_AlloyCode].Controls[0] as TextBox), (item[pconst_grdAlloyRateInformation_Remark1].Controls[0] as TextBox));
                }
                else
                {
                    BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdAlloyRateInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdAlloyRateInformation_Alloy].Controls[0] as TextBox), (item[pconst_grdAlloyRateInformation_Remark].Controls[0] as TextBox));
                }

                if (Convert.ToByte((item[pconst_grdAlloyRateInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : (item[pconst_grdAlloyRateInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue) == 0)
                {
                    (item[pconst_grdAlloyRateInformation_CurrencyID].Controls[0] as RadComboBox).SelectedValue = objLogin_Information.LocalCurrencyID.ToString();
                }
            }
            if (e.Item is GridCommandItem)
            {
                hdfItemCommandLabelName.Value = pconst_grdAlloyRateInformation_Alloy + "," + ((e.Item as GridCommandItem).FindControl("lblFixedColumnValue") as Label).ClientID;
            }
        }

        protected void grdAlloyRateInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdAlloyRateInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdAlloyRateInformation, (ViewState["PP_MAlloyRate_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TAlloyRate], pconst_grdAlloyRateInformation_Edit, pconst_grdAlloyRateInformation_Delete, i);

                }
                ViewState["Set_Edit_Delete_Column"] = false;
            }

        }

        protected void grdAlloyRateInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdAlloyRateInformation_Row"] = e;
                if (objLogin_Information.MultiLanguageSupported == true)
                {

                    ((e.Item as GridEditableItem)[pconst_grdAlloyRateInformation_AlloyCode].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAlloyRateInformation_AlloyCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtAlloyCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, ((e.Item as GridEditableItem)[pconst_grdAlloyRateInformation_AlloyCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAlloyRateInformation_AlloyCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAlloyRateInformation.ID);

                }
                else
                {
                    ((e.Item as GridEditableItem)[pconst_grdAlloyRateInformation_Alloy].Controls[0] as TextBox).AutoPostBack = true;
                    ((e.Item as GridEditableItem)[pconst_grdAlloyRateInformation_Alloy].Controls[0] as TextBox).TextChanged += new EventHandler(txtAlloyCode_TextChanged);
                    BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MAlloy, ((e.Item as GridEditableItem)[pconst_grdAlloyRateInformation_Alloy].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdAlloyRateInformation_Alloy.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdAlloyRateInformation.ID);

                }
            }
        }

        protected void grdAlloyRateInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            //$$$ If New row or exiting row information confirmed by user
            hdfSearchComponent.Value = "";
            if (((e.CommandName == RadGrid.EditCommandName) || (e.CommandName == RadGrid.DeleteCommandName)) &&
                (Convert.IsDBNull((ViewState["PP_MAlloyRate_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TAlloyRate].Rows[e.Item.ItemIndex][pconst_grdAlloyRateInformation_EffectiveTo]) &&
                (Convert.ToInt32((ViewState["PP_MAlloyRate_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_TAlloyRate].Rows[e.Item.ItemIndex][pconst_grdAlloyRateInformation_AlloyRateID]) != 0)
                ))
            {
                e.Canceled = true;
                ViewState["Set_Edit_Delete_Column"] = false;
                ajxmngr.Alert((ViewState["PP_MAlloyRate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                return;

            }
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
                ViewState["PP_MAlloyRate_DataSet"] = null;
                ViewState["PP_MAlloyRate_DataSet"] = (ViewState["PP_MAlloyRate_DataSet_Original"] as DataSet).Copy();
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
                    if ((grdAlloyRateInformation.EditItems.Count != 0) || (grdAlloyRateInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }

                }

            }
        }

        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdAlloyRateInformation_AlloyID)
                {
                    ajxmngr.Alert((ViewState["PP_MAlloyRate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_One]["Description"].ToString());
                    if (objLogin_Information.MultiLanguageSupported == true)
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAlloyRateInformation, varItemIndex, pconst_grdAlloyRateInformation_AlloyCode);
                    }
                    else
                    {
                        BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAlloyRateInformation, varItemIndex, pconst_grdAlloyRateInformation_Alloy);
                    }
                }
                if (varColumnUniqueName == pconst_grdAlloyRateInformation_CurrencyID)
                {
                    ajxmngr.Alert((ViewState["PP_MAlloyRate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Two]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAlloyRateInformation, varItemIndex, pconst_grdAlloyRateInformation_CurrencyID);
                }
                if (varColumnUniqueName == pconst_grdAlloyRateInformation_Rate)
                {
                    ajxmngr.Alert((ViewState["PP_MAlloyRate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Three]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAlloyRateInformation, varItemIndex, pconst_grdAlloyRateInformation_Rate);
                }
                if (varColumnUniqueName == pconst_grdAlloyRateInformation_EffectiveFrom)
                {
                    ajxmngr.Alert((ViewState["PP_MAlloyRate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Five]["Description"].ToString());
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAlloyRateInformation, varItemIndex, pconst_grdAlloyRateInformation_EffectiveFrom);
                }
                if (varColumnUniqueName == pconst_grdAlloyRateInformation_Rate_Usa)
                {
                    ajxmngr.Alert("Please Provide Rate USA");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdAlloyRateInformation, varItemIndex, pconst_grdAlloyRateInformation_Rate_Usa);
                }
            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
            }
        }

        //Grid New Code
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MAlloyRate_DataSet"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TAlloyRate].NewRow();
                    }
                    else
                    {
                        DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TAlloyRate].Rows[e.Item.ItemIndex];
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
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdAlloyRateInformation_Delete] = false;
                                DataSet_Row[pconst_grdAlloyRateInformation_AlloyRateID] = 0;

                                SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TAlloyRate].Rows.Add(DataSet_Row);

                                ViewState["PP_MAlloyRate_DataSet"] = SQL_MyDataSet_Detail_Information;
                                grdAlloyRateInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TAlloyRate].Rows.Count;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdAlloyRateInformation_Edit] = true;
                                ViewState["PP_MAlloyRate_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                        }

                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem(" + e.Item.ItemIndex + ", " + grdAlloyRateInformation.Items.Count + " );", true);
                    }
                }

                else
                {

                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_MAlloyRate_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TAlloyRate].Rows[e.Item.ItemIndex][pconst_grdAlloyRateInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TAlloyRate].Rows[e.Item.ItemIndex][pconst_grdAlloyRateInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TAlloyRate].Rows[e.Item.ItemIndex][pconst_grdAlloyRateInformation_Delete].ToString()));
                    ViewState["PP_MAlloyRate_DataSet"] = SQL_MyDataSet_Detail_Information;
                    //ajxmngr.Alert((ViewState["PP_MAlloyRate_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenErrorMessage].Rows[(byte)BL_Common.Error_Message.Enum_ErrorMessage.Err_Msg_Eight]["Description"].ToString());
                }

            }
            catch (Exception ex)

            {
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

    }
}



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
using System.Web.UI.HtmlControls;
using System.Collections;

namespace DentaSoft.ProductionPlanning
{
    public partial class pg_pp_TCreditCases : System.Web.UI.Page
    {

        #region Varibles_Declaration

        const byte pconstDataSet_Table_PP_TCreditCases = 0;
        const byte pconstDataSet_Table_PP_TCreditCasesDetail = 0;

        //*** Changes required if module is different

        const string pconst_grdCreditCasesInformation_Edit = "Edit";
        const string pconst_grdCreditCasesInformation_Delete = "Delete";
        const string pconst_grdCreditCasesInformation_JobEntryID = "JobEntryID";
        const string pconst_grdCreditCasesInformation_JobEntryReferenceID = "JobEntryReferenceID";
        const string pconst_grdCreditCasesInformation_JobEntryNo = "JobEntryNo#";
        const string pconst_grdCreditCasesInformation_ProductID = "ProductID";
        const string pconst_grdCreditCasesInformation_ProductCode = "ProductCode";
        const string pconst_grdCreditCasesInformation_Product = "Product";
        const string pconst_grdCreditCasesInformation_JobDesignID = "JobDesignID";
        const string pconst_grdCreditCasesInformation_Design = "Design";
        const string pconst_grdCreditCasesInformation_CustomerCode = "CustomerCode";
        const string pconst_grdCreditCasesInformation_Customer = "Customer";
        const string pconst_grdCreditCasesInformation_OfficeCode = "OfficeCode";
        const string pconst_grdCreditCasesInformation_Office = "Office";
        const string pconst_grdCreditCasesInformation_AltNo = "AltNo";
        const string pconst_grdCreditCasesInformation_Patient = "Patient";
        const string pconst_grdCreditCasesInformation_Doctor = "Doctor";
        const string pconst_grdCreditCasesInformation_CSINo = "CSINo";
        const string pconst_grdCreditCasesInformation_CSIDate = "CSIDate";
        const string pconst_grdCreditCasesInformation_ToothNo = "ToothNo";
        const string pconst_grdCreditCasesInformation_Units = "Units";
        const string pconst_grdCreditCasesInformation_Rate = "Rate";
        const string pconst_grdCreditCasesInformation_Amount = "Amount";
        const string pconst_grdCreditCasesInformation_CreditToothNo = "CreditToothNo#";
        const string pconst_grdCreditCasesInformation_CreditUnits = "CreditUnits";
        const string pconst_grdCreditCasesInformation_CreditRate = "CreditRate#";
        const string pconst_grdCreditCasesInformation_CreditAmount = "CreditAmount";
        const string pconst_grdCreditCasesInformation_Approved = "Approved";
        const string pconst_grdCreditCasesInformation_Remark = "Remark";
        const string pconst_grdCreditCasesInformation_Createdby = "Createdby";
        const string pconst_grdCreditCasesInformation_CreationDate = "CreationDate";
        const string pconst_grdCreditCasesInformation_ModifyBy = "ModifyBy";
        const string pconst_grdCreditCasesInformation_ModificationDate = "ModificationDate";
        const string pconst_grdCreditCasesInformation_SerialNo = "SerialNo";
        const string pconst_grdCreditCasesInformation_CreditCaseID = "CreditCaseID";
        const string pconst_grdCreditCasesInformation_CSIDetailID = "CSIDetailID";
        const string pconst_grdCreditCasesInformation_CSIReferenceID = "CSIReferenceID";
        const string pconst_grdCreditCasesInformation_CSIID = "CSIID";

        const string pconst_grdLateFee_Edit = "Edit";
        const string pconst_grdLateFee_Delete = "Delete";
        const string pconst_grdLateFee_CustomerID = "CustomerID#";
        const string pconst_grdLateFee_CustomerCode = "CustomerCode";
        const string pconst_grdLateFee_Customer = "Customer";
        const string pconst_grdLateFee_Amount = "Amount#";
        const string pconst_grdLateFee_Remark = "Remark";
        const string pconst_grdLateFee_Createdby = "Createdby";
        const string pconst_grdLateFee_CreationDate = "CreationDate";
        const string pconst_grdLateFee_ModifyBy = "ModifyBy";
        const string pconst_grdLateFee_ModificationDate = "ModificationDate";
        const string pconst_grdLateFee_LateFeeChargesID = "LateFeeChargesID";


        //*** Changes required if module is different
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;

        #endregion

        #region Set_Operation_Button

        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (ViewState["PP_TCreditCases_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (ViewState["PP_TCreditCases_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (bool)ViewState["ScreenInEditMode"], true, pnlOperationButton, true);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        #endregion
        #region Set_Grid_Value_From_DataSet

        private void Set_Grid_Value_From_DataSet(int varTypeID)
        {
            try
            {
                if (Search_Detail_Information(varTypeID) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    if (varTypeID == 1)
                    {
                        grdCreditCasesInformation.DataSource = (DataSet)ViewState["PP_TCreditCases_Detail"];
                        grdCreditCasesInformation.VirtualItemCount = (ViewState["PP_TCreditCases_Detail"] as DataSet).Tables[0].Rows.Count;
                        grdCreditCasesInformation.DataBind();
                        ViewState["SetReadOnlyColumn_CreditCase"] = true;
                        dvCreditCase.Visible = true;
                        dvLateFee.Visible = false;
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdCreditCasesInformation.ID, false);
                    }
                    else if (varTypeID == 2)
                    {
                        grdLateFee.DataSource = (DataSet)ViewState["PP_TCreditCases_LateFee"];
                        grdLateFee.VirtualItemCount = (ViewState["PP_TCreditCases_LateFee"] as DataSet).Tables[0].Rows.Count;
                        grdLateFee.DataBind();
                        ViewState["SetReadOnlyColumn_LateFee"] = true;
                        dvCreditCase.Visible = false;
                        dvLateFee.Visible = true;
                        BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdLateFee.ID, false);
                    }

                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        #endregion
        #region Search_Detail_Information//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information(int varTypeID)
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            try
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                if (varTypeID == 1)
                {
                    returnVal = objWS_ProductionPlanning.PP_TCreditCases_Search_Information(Session, "", 0, Convert.ToDateTime(cmbMonth.SelectedValue), out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);
                    ViewState["PP_TCreditCases_Detail"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TCreditCases_Detail_Original"] = SQL_MyDataSet_Detail_Information.Copy();
                }
                else if (varTypeID == 2)
                {
                    returnVal = objWS_ProductionPlanning.PP_TCreditCases_Search_Information(Session, "", 2, Convert.ToDateTime(cmbMonth.SelectedValue), out SQL_MyDataSet_Detail_Information, out SQL_MyDataAdapter);
                    ViewState["PP_TCreditCases_LateFee"] = SQL_MyDataSet_Detail_Information;
                    Session["PP_TCreditCases_LateFee_Original"] = SQL_MyDataSet_Detail_Information.Copy();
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
        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            try
            {
                int varTypeID = Convert.ToInt32(cmbType.SelectedValue);
                if (varTypeID == 1)
                {
                    if ((grdCreditCasesInformation.EditItems.Count != 0) || (grdCreditCasesInformation.MasterTableView.IsItemInserted == true))
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCreditCasesInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_TCreditCases_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TCreditCasesDetail], pconst_grdCreditCasesInformation_JobEntryNo, pconst_grdCreditCasesInformation_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCreditCasesInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                   

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdCreditCasesInformation, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_TCreditCases_Detail"] as DataSet).Tables[0], 0, 1, false, 4, 6,9) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCreditCasesInformation);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    for (int i = 0; i < (ViewState["PP_TCreditCases_Detail"] as DataSet).Tables[0].Rows.Count; i++)
                    {
                        if (Convert.ToBoolean((ViewState["PP_TCreditCases_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdCreditCasesInformation_Delete]) == false)
                        {
                            if (Convert.ToDecimal((ViewState["PP_TCreditCases_Detail"] as DataSet).Tables[0].Rows[i]["CreditUnits"]) >
                                Convert.ToDecimal((ViewState["PP_TCreditCases_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdCreditCasesInformation_Units]))
                            {
                                ajxmngr.Alert("Credit Units Cannot be more than Actual Units");
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCreditCasesInformation, i, pconst_grdCreditCasesInformation_CreditUnits);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                            if (Convert.ToDecimal((ViewState["PP_TCreditCases_Detail"] as DataSet).Tables[0].Rows[i]["CreditRate"]) >
                                Convert.ToDecimal((ViewState["PP_TCreditCases_Detail"] as DataSet).Tables[0].Rows[i][pconst_grdCreditCasesInformation_Rate]))
                            {
                                ajxmngr.Alert("Credit Rate Cannot be more than Actual Rate");
                                BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCreditCasesInformation, i, pconst_grdCreditCasesInformation_Rate);
                                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                            }
                        }
                    }
                }
                else if (varTypeID == 2)
                {
                    if ((grdLateFee.EditItems.Count != 0) || (grdLateFee.MasterTableView.IsItemInserted == true))
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_GridRowInEditMode]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLateFee);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Sufficient_Row_Information((ViewState["PP_TCreditCases_LateFee"] as DataSet).Tables[pconstDataSet_Table_PP_TCreditCasesDetail], pconst_grdLateFee_CustomerCode, pconst_grdLateFee_Delete, false) == false)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLateFee);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }

                    if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdLateFee, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (ViewState["PP_TCreditCases_LateFee"] as DataSet).Tables[0], 0, 1, false, 2) == false)
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdLateFee);
                        return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                    }
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdCreditCasesInformation);
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;
        }

        #endregion
        #region Clear_Page_Control

        private void Clear_Page_Control(params bool[] arrArgumentClearPage)
        {
            try
            {
                if (cmbType.SelectedValue == "1")
                {
                    (ViewState["PP_TCreditCases_Detail"] as DataSet).Tables[0].Rows.Clear();
                    (ViewState["PP_TCreditCases_Detail"] as DataSet).AcceptChanges();
                    grdCreditCasesInformation.DataSource = (ViewState["PP_TCreditCases_Detail"] as DataSet);
                    grdCreditCasesInformation.DataBind();
                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdCreditCasesInformation.ID, false);
                }
                else if (cmbType.SelectedValue == "2")
                {
                    (ViewState["PP_TCreditCases_LateFee"] as DataSet).Tables[0].Rows.Clear();
                    (ViewState["PP_TCreditCases_LateFee"] as DataSet).AcceptChanges();
                    grdLateFee.DataSource = (ViewState["PP_TCreditCases_LateFee"] as DataSet);
                    BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, grdLateFee.ID, false);
                }
                cmbType.SelectedValue = "0";
                dvCreditCase.Visible = false;
                dvLateFee.Visible = false;

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

                throw ex;
            }
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                try
                {
                    ViewState["SetReadOnlyColumn_CreditCase"] = true;
                    ViewState["SetReadOnlyColumn_LateFee"] = true;
                    cmbType.Items.Insert(0, new RadComboBoxItem("", "0"));
                    cmbType.Items.Insert(1, new RadComboBoxItem("Credit Cases", "1"));
                    cmbType.Items.Insert(2, new RadComboBoxItem("Late Fee", "2"));
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbMonth, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Last12Month_CC, BL_Common.Common.Enum_ComboListType.Clt_Boundid);


                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                }
            }
        }
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            Set_Grid_Value_From_DataSet(Convert.ToInt32(cmbType.SelectedValue));
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Convert.ToInt32(cmbType.SelectedValue) != 0)
                {
                    if (Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                    {
                        int varID = 0;
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        try
                        {
                            if (Convert.ToInt32(cmbType.SelectedValue) == 1)
                            {
                                varID = objWS_ProductionPlanning.PP_TCreditCases_Save_Information(Session, Convert.ToDateTime(cmbMonth.SelectedValue), (ViewState["PP_TCreditCases_Detail"] as DataSet));
                            }
                            else
                            {
                                varID = objWS_ProductionPlanning.PP_TCreditCases_Save_Information_LateFee(Session, Convert.ToDateTime(cmbMonth.SelectedValue), (ViewState["PP_TCreditCases_LateFee"] as DataSet));

                            }
                            if (varID == 0)
                            {
                                Set_Grid_Value_From_DataSet(Convert.ToInt32(cmbType.SelectedValue));
                                ajxmngr.Alert("Record Saved Successfully");
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnRefresh);

                            }
                            else
                            {
                                ajxmngr.Alert("Failed !");
                            }
                        }
                        catch (Exception ex)
                        {
                            ajxmngr.Alert(ex.Message);
                        }
                        finally
                        {
                            objWS_ProductionPlanning = null;
                        }
                    }
                }
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                // Set_Operation_Button();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            string[] varSearchComponent = hdfSoftwareSubComponentID.Value.Split(new Char[] { ',' });
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });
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
                            BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreditCases);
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
                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreditCases:
                                        {
                                            if (hdfSearchComponent.Value != "")
                                            {
                                                if (varSearchComponent_Grid[2] == grdCreditCasesInformation.ID)
                                                {
                                                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCreditCasesInformation_Row"];
                                                    if (varSearchComponent[2].ToString() == pconst_grdCreditCasesInformation_JobEntryNo)
                                                    {
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CSIDetailID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CSIReferenceID].Controls[0] as RadNumericTextBox);

                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_ProductID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_JobEntryNo].Controls[0] as TextBox);

                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CustomerCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_Customer].Controls[0] as TextBox);

                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_OfficeCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_Office].Controls[0] as TextBox);


                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_JobEntryID].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_ProductCode].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_Product].Controls[0] as TextBox);


                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_AltNo].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_Patient].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_Doctor].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CSINo].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CSIDate].Controls[0] as TextBox);
                                                        
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_JobDesignID].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_Design].Controls[0] as TextBox);
                                                        
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_Units].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_Rate].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_Amount].Controls[0] as TextBox);

                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CreditToothNo].Controls[0] as TextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CreditUnits].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CreditRate].Controls[0] as RadNumericTextBox);
                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CreditAmount].Controls[0] as TextBox);

                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_ToothNo].Controls[0] as TextBox);

                                                        varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CSIID].Controls[0] as RadNumericTextBox);

                                                        BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_2, varSearchComponent.Length);

                                                        if (((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_JobEntryNo].Controls[0] as TextBox).Text != "")
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CreditToothNo].Controls[0] as TextBox));
                                                        }

                                                        else
                                                        {
                                                            BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_JobEntryNo].Controls[0] as TextBox));
                                                        }
                                                    }
                                                    Session["grdCreditCasesInformation_Row"] = null;
                                                }

                                            }

                                        }
                                        break;

                                    case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                        {
                                            if (varSearchComponent_Grid[2] == grdLateFee.ID)
                                            {
                                                GridItemEventArgs e1 = (GridItemEventArgs)Session["grdLateFee_Row"];
                                                if (varSearchComponent[2].ToString() == pconst_grdLateFee_CustomerCode)
                                                {
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLateFee_CustomerID].Controls[0] as RadNumericTextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLateFee_CustomerCode].Controls[0] as TextBox);
                                                    varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdLateFee_Customer].Controls[0] as TextBox);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);
                                                    varControlArrayList.Add(null);

                                                    BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_9, varSearchComponent.Length);

                                                    hdfSearchComponent.Value = "";
                                                    if (((e1.Item as GridEditableItem)[pconst_grdLateFee_CustomerID].Controls[0] as RadNumericTextBox).Text != "")
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLateFee_Remark].Controls[0] as TextBox));

                                                    }
                                                    else
                                                    {
                                                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdLateFee_CustomerCode].Controls[0] as TextBox));

                                                    }
                                                }
                                                Session["grdLateFee_Row"] = null;
                                            }
                                        }
                                        break;
                                }
                            }
                            Session[BL_Common.Common.Const_Search_Component_Session] = null;
                            hdfSoftwareSubComponentID.Value = "";
                            hdfSearchComponent.Value = "";
                        }
                        break;
                }
            }
            // }
        }

        #region Credit cases
        protected void grdCreditCasesInformation_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdCreditCasesInformation.DataSource = (ViewState["PP_TCreditCases_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TCreditCasesDetail];
            }
        }
        protected void grdCreditCasesInformation_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_CreditCase"] == true)
            {
                for (int i = 0; i < grdCreditCasesInformation.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdCreditCasesInformation, (ViewState["PP_TCreditCases_Detail"] as DataSet).Tables[pconstDataSet_Table_PP_TCreditCasesDetail], pconst_grdCreditCasesInformation_Edit, pconst_grdCreditCasesInformation_Delete, i);
                    if ((grdCreditCasesInformation.Items[i]["CreditGiven"].Controls[0] as CheckBox).Checked == true)
                    {
                        (grdCreditCasesInformation.Items[i][pconst_grdCreditCasesInformation_Edit].Controls[0] as ImageButton).Enabled = false;
                        (grdCreditCasesInformation.Items[i][pconst_grdCreditCasesInformation_Delete].Controls[0] as ImageButton).Enabled = false;
                    }
                }
                ViewState["SetReadOnlyColumn_CreditCase"] = false;
            }
        }
        protected void grdCreditCasesInformation_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdCreditCasesInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdCreditCasesInformation);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdCreditCasesInformation_CustomerCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCreditCasesInformation_OfficeCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCreditCasesInformation_ProductCode].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCreditCasesInformation_Design].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCreditCasesInformation_AltNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCreditCasesInformation_Patient].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCreditCasesInformation_Doctor].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCreditCasesInformation_CSINo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCreditCasesInformation_ToothNo].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCreditCasesInformation_Units].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCreditCasesInformation_CreditUnits].Controls[0] as RadNumericTextBox).ReadOnly = true;
                (item[pconst_grdCreditCasesInformation_Rate].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCreditCasesInformation_Amount].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdCreditCasesInformation_CSIDate].Controls[0] as TextBox).ReadOnly = true;

                (item[pconst_grdCreditCasesInformation_CustomerCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdCreditCasesInformation_OfficeCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdCreditCasesInformation_ProductCode].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdCreditCasesInformation_Design].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdCreditCasesInformation_AltNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdCreditCasesInformation_Patient].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdCreditCasesInformation_Doctor].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdCreditCasesInformation_CSINo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdCreditCasesInformation_ToothNo].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdCreditCasesInformation_Units].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdCreditCasesInformation_CreditUnits].Controls[0] as RadNumericTextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdCreditCasesInformation_Rate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdCreditCasesInformation_Amount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdCreditCasesInformation_CSIDate].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdCreditCasesInformation_CreditAmount].Controls[0] as TextBox).BorderStyle = BorderStyle.None;


                //(item[pconst_grdCreditCasesInformation_CustomerCode].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdCreditCasesInformation_OfficeCode].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdCreditCasesInformation_ProductCode].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdCreditCasesInformation_AltNo].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdCreditCasesInformation_Patient].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdCreditCasesInformation_Doctor].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdCreditCasesInformation_CSINo].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdCreditCasesInformation_ToothNo].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdCreditCasesInformation_Units].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdCreditCasesInformation_Rate].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdCreditCasesInformation_Amount].Controls[0] as TextBox).TabIndex = -1;
                //(item[pconst_grdCreditCasesInformation_CSIDate].Controls[0] as TextBox).TabIndex = -1;

                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdCreditCasesInformation, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdCreditCasesInformation_JobEntryNo].Controls[0] as TextBox), (item[pconst_grdCreditCasesInformation_Remark].Controls[0] as TextBox));
            }

        }
        protected void grdCreditCasesInformation_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdCreditCasesInformation_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdCreditCasesInformation_JobEntryNo].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCreditCasesInformation_JobEntryNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtJobEntryNo_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry, ((e.Item as GridEditableItem)[pconst_grdCreditCasesInformation_JobEntryNo].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdCreditCasesInformation_JobEntryNo.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdCreditCasesInformation.ID);

                ((e.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CreditAmount].Controls[0] as TextBox).Enabled = false;
                BL_Common.Grid_Common_Function.Set_Grid_AttributeForCalculation("*", ((e.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CreditUnits].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CreditRate].Controls[0] as RadNumericTextBox), ((e.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CreditAmount].Controls[0] as TextBox));

                ((e.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CreditToothNo].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdCreditCasesInformation_CreditToothNo].Controls[0] as TextBox).TextChanged += new EventHandler(txtCreditToothNo_TextChanged);


            }
        }
        protected void grdCreditCasesInformation_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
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
                ViewState["PP_TCreditCases_Detail"] = null;
                ViewState["PP_TCreditCases_Detail"] = (Session["PP_TCreditCases_Detail_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn_CreditCase"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_CreditCase"] = true;
                        grdCreditCasesInformation.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TCreditCases_Detail"];
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdCreditCasesInformation.EditItems.Count != 0) || (grdCreditCasesInformation.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
        }
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdCreditCasesInformation_JobEntryNo)
                {
                    ajxmngr.Alert("Please provide Case No.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCreditCasesInformation, varItemIndex, pconst_grdCreditCasesInformation_JobEntryNo);
                }
                if (varColumnUniqueName == pconst_grdCreditCasesInformation_CreditToothNo)
                {
                    ajxmngr.Alert("Please provide Credit Tooth No.");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCreditCasesInformation, varItemIndex, pconst_grdCreditCasesInformation_CreditToothNo);
                }
                if (varColumnUniqueName == pconst_grdCreditCasesInformation_CreditUnits)
                {
                    ajxmngr.Alert("Please provide Credit Units");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCreditCasesInformation, varItemIndex, pconst_grdCreditCasesInformation_CreditUnits);
                }
                if (varColumnUniqueName == pconst_grdCreditCasesInformation_CreditRate)
                {
                    ajxmngr.Alert("Please provide Credit Rate");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdCreditCasesInformation, varItemIndex, pconst_grdCreditCasesInformation_CreditRate);
                }

            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

            }
        }
        protected void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TCreditCases_Detail"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdCreditCasesInformation.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCreditCasesDetail].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdCreditCasesInformation.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCreditCasesDetail].Rows[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdCreditCasesInformation.ID)
                                {
                                    DataSet_Row[pconst_grdCreditCasesInformation_Delete] = false;
                                    DataSet_Row[pconst_grdCreditCasesInformation_CreditCaseID] = 0;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCreditCasesDetail].Rows.Add(DataSet_Row);
                                }

                                ViewState["PP_TCreditCases_Detail"] = SQL_MyDataSet_Detail_Information;
                                grdCreditCasesInformation.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCreditCasesDetail].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdCreditCasesInformation.ID)
                                {
                                    DataSet_Row[pconst_grdCreditCasesInformation_Edit] = true;
                                }
                                ViewState["PP_TCreditCases_Detail"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdCreditCasesInformation.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TCreditCases_Detail"];
                    if (e.Item.OwnerGridID == grdCreditCasesInformation.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCreditCasesDetail].Rows[e.Item.ItemIndex][pconst_grdCreditCasesInformation_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCreditCasesDetail].Rows[e.Item.ItemIndex][pconst_grdCreditCasesInformation_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCreditCasesDetail].Rows[e.Item.ItemIndex][pconst_grdCreditCasesInformation_Delete].ToString()));
                    }
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                lblMessage.Text = ex.Message;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        protected void txtJobEntryNo_TextChanged(object sender, EventArgs e)
            {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_TCreditCases, (sender as TextBox).Text, false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdCreditCasesInformation_JobEntryNo.ToString()), out My_DataRow, (sender as TextBox).Text.Trim(), 1, Convert.ToDateTime(cmbMonth.SelectedValue));

            (varGridEditableItem[pconst_grdCreditCasesInformation_JobEntryID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryID"].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_JobEntryReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow["JobEntryReferenceID"].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_JobEntryNo].Controls[0] as TextBox).Text = My_DataRow["JobEntryNo"].ToString();

            (varGridEditableItem[pconst_grdCreditCasesInformation_CustomerCode].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_CustomerCode].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_Customer].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_Customer].ToString();


            (varGridEditableItem[pconst_grdCreditCasesInformation_OfficeCode].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_OfficeCode].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_Office].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_Office].ToString();


            (varGridEditableItem[pconst_grdCreditCasesInformation_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_ProductID].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_ProductCode].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_ProductCode].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_Product].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_Product].ToString();

            (varGridEditableItem[pconst_grdCreditCasesInformation_JobDesignID].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_JobDesignID].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_Design].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_Design].ToString();

            (varGridEditableItem[pconst_grdCreditCasesInformation_AltNo].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_AltNo].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_Patient].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_Patient].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_Doctor].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_Doctor].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_CSINo].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_CSINo].ToString();

            (varGridEditableItem[pconst_grdCreditCasesInformation_ToothNo].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_ToothNo].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_Units].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_Units].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_Rate].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_Rate].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_Amount].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_Amount].ToString();

            (varGridEditableItem[pconst_grdCreditCasesInformation_CreditToothNo].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_ToothNo].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_CreditUnits].Controls[0] as RadNumericTextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_Units].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_CreditRate].Controls[0] as RadNumericTextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_Rate].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_CreditAmount].Controls[0] as TextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_Amount].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_CSIDate].Controls[0] as TextBox).Text = My_DataRow["CSIDate"].ToString();

            (varGridEditableItem[pconst_grdCreditCasesInformation_CSIDetailID].Controls[0] as RadNumericTextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_CSIDetailID].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_CSIReferenceID].Controls[0] as RadNumericTextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_CSIReferenceID].ToString();
            (varGridEditableItem[pconst_grdCreditCasesInformation_CSIID].Controls[0] as RadNumericTextBox).Text = My_DataRow[pconst_grdCreditCasesInformation_CSIID].ToString();

            if ((varGridEditableItem[pconst_grdCreditCasesInformation_JobEntryNo].Controls[0] as TextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCreditCasesInformation_CreditToothNo].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdCreditCasesInformation_JobEntryNo].Controls[0] as TextBox));
            }
        }
        protected void txtCreditToothNo_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            if ((varGridEditableItem[pconst_grdCreditCasesInformation_CreditToothNo].Controls[0] as TextBox).Text != "")
            {
                string varToothNo = "";
                string[] arr = (varGridEditableItem[pconst_grdCreditCasesInformation_CreditToothNo].Controls[0] as TextBox).Text.Split(',');
                for (int i = 0; i < arr.Length; i++)
                {
                    varToothNo = arr[i].ToString();
                    if ((varGridEditableItem[pconst_grdCreditCasesInformation_ToothNo].Controls[0] as TextBox).Text.Trim().Split(',').Contains(varToothNo) == false)
                    {
                        ajxmngr.Alert("Provide Tooth No. is Not available in original Tooth List");
                        BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCreditCasesInformation, varGridEditableItem.ItemIndex, pconst_grdCreditCasesInformation_CreditToothNo, false);
                        return;

                    }
                }
                (varGridEditableItem[pconst_grdCreditCasesInformation_CreditUnits].Controls[0] as RadNumericTextBox).Text =
                    (varGridEditableItem[pconst_grdCreditCasesInformation_CreditToothNo].Controls[0] as TextBox).Text.Trim().Split(',').Length.ToString();

                (varGridEditableItem[pconst_grdCreditCasesInformation_CreditAmount].Controls[0] as TextBox).Text =
                   (Convert.ToDecimal(
                    (varGridEditableItem[pconst_grdCreditCasesInformation_CreditUnits].Controls[0] as RadNumericTextBox).Text) *
                     Convert.ToDecimal(
                     (varGridEditableItem[pconst_grdCreditCasesInformation_CreditRate].Controls[0] as RadNumericTextBox).Text == "" ? "0" :
                     (varGridEditableItem[pconst_grdCreditCasesInformation_CreditRate].Controls[0] as RadNumericTextBox).Text)).ToString();

                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCreditCasesInformation, varGridEditableItem.ItemIndex, pconst_grdCreditCasesInformation_CreditRate, false);

            }
            else
            {
                ajxmngr.Alert("Please Provide Credit Tooth !");
                BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdCreditCasesInformation, varGridEditableItem.ItemIndex, pconst_grdCreditCasesInformation_CreditToothNo, false);
                return;
            }

        }
        # endregion

        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_TJobEntry))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdCreditCasesInformation_Row"];
                    txtJobEntryNo_TextChanged(((e1.Item as GridEditableItem)[pconst_grdCreditCasesInformation_JobEntryNo].Controls[0] as TextBox), e);
                }
            }
        }
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }


        protected void cmbType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbType.SelectedValue != "0")
            {
                Set_Grid_Value_From_DataSet(Convert.ToInt32(cmbType.SelectedValue));
            }
            else
            {
                dvCreditCase.Visible = false;
                dvLateFee.Visible = false;
            }
        }

        #region Late Fee
        protected void grdLateFee_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdLateFee.DataSource = (ViewState["PP_TCreditCases_LateFee"] as DataSet).Tables[pconstDataSet_Table_PP_TCreditCasesDetail];
            }
        }
        protected void grdLateFee_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["SetReadOnlyColumn_LateFee"] == true)
            {
                for (int i = 0; i < grdLateFee.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdLateFee, (ViewState["PP_TCreditCases_LateFee"] as DataSet).Tables[pconstDataSet_Table_PP_TCreditCasesDetail], pconst_grdLateFee_Edit, pconst_grdLateFee_Delete, i);
                    if ((grdLateFee.Items[i]["CreditGiven"].Controls[0] as CheckBox).Checked == true)
                    {
                        (grdLateFee.Items[i][pconst_grdLateFee_Edit].Controls[0] as ImageButton).Enabled = false;
                        (grdLateFee.Items[i][pconst_grdLateFee_Delete].Controls[0] as ImageButton).Enabled = false;
                    }

                }
                ViewState["SetReadOnlyColumn_LateFee"] = false;
            }
        }
        protected void grdLateFee_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdLateFee, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Label_Convention(grdLateFee);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                if ((item[pconst_grdLateFee_LateFeeChargesID].Controls[0] as RadNumericTextBox).Text == "" ||
                    (item[pconst_grdLateFee_LateFeeChargesID].Controls[0] as RadNumericTextBox).Text == "0")
                {
                    (item[pconst_grdLateFee_Amount].Controls[0] as RadNumericTextBox).Text = "50";
                }
                (item[pconst_grdLateFee_Customer].Controls[0] as TextBox).ReadOnly = true;
                (item[pconst_grdLateFee_Customer].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdLateFee, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdLateFee_CustomerCode].Controls[0] as TextBox), (item[pconst_grdLateFee_Remark].Controls[0] as TextBox));
            }

        }
        protected void grdLateFee_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                Session["grdLateFee_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdLateFee_CustomerCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdLateFee_CustomerCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtCustomer_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, ((e.Item as GridEditableItem)[pconst_grdLateFee_CustomerCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdLateFee_CustomerCode.ToString()), btnSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdLateFee.ID);

            }
        }
        protected void grdLateFee_ItemCommand(object source, GridCommandEventArgs e)
        {
            hdfSearchComponent.Value = "";
            if (
                (e.CommandName == RadGrid.PerformInsertCommandName)
                || (e.CommandName == RadGrid.UpdateCommandName)
                || (e.CommandName == RadGrid.DeleteCommandName)
               )
            {
                Update_Single_Row_In_Dataset_LateFee(e);
            }
            else if (e.CommandName == RadGrid.RebindGridCommandName)
            {
                ViewState["PP_TCreditCases_LateFee"] = null;
                ViewState["PP_TCreditCases_LateFee"] = (Session["PP_TCreditCases_LateFee_Original"] as DataSet).Copy();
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
                ViewState["SetReadOnlyColumn_LateFee"] = true;

                if (e.CommandName == RadGrid.EditCommandName)
                {
                    if (e.Item.OwnerTableView.IsItemInserted == true)
                    {
                        e.Canceled = true;
                    }
                    else
                    {
                        ViewState["SetReadOnlyColumn_LateFee"] = true;
                        grdLateFee.Rebind();
                    }
                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TCreditCases_LateFee"];
                }
                if (e.CommandName == RadGrid.InitInsertCommandName)
                {
                    if ((grdLateFee.EditItems.Count != 0) || (grdLateFee.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }
        }
        private void Display_Message_For_Compulsary_Column_LateFee(string varColumnUniqueName, int varItemIndex)
        {
            try
            {
                if (varColumnUniqueName == pconst_grdLateFee_CustomerCode)
                {
                    ajxmngr.Alert("Please provide Customer");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLateFee, varItemIndex, pconst_grdLateFee_CustomerCode);
                }
                if (varColumnUniqueName == pconst_grdLateFee_Amount)
                {
                    ajxmngr.Alert("Please provide Amount");
                    BL_Common.Grid_Common_Function.Set_Focus(ajxmngr, grdLateFee, varItemIndex, pconst_grdLateFee_Amount);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);

            }
        }
        protected void Update_Single_Row_In_Dataset_LateFee(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TCreditCases_LateFee"];
                    DataRow DataSet_Row = null;
                    string varCompulsary_Column_UniqueName;

                    if (e.Item.OwnerTableView.IsItemInserted)
                    {
                        if (e.Item.OwnerGridID == grdLateFee.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCreditCasesDetail].NewRow();
                        }
                    }
                    else
                    {
                        if (e.Item.OwnerGridID == grdLateFee.ID)
                        {
                            DataSet_Row = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCreditCasesDetail].Rows[e.Item.ItemIndex];
                        }
                    }
                    BL_Common.Grid_Common_Function.Check_Compulsory_column_And_Add_New_Row(e, DataSet_Row, out varCompulsary_Column_UniqueName);

                    if (varCompulsary_Column_UniqueName != "")
                    {
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false) ///New added @@@@@@@@
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                if (e.Item.OwnerGridID == grdLateFee.ID)
                                {
                                    DataSet_Row[pconst_grdLateFee_Delete] = false;
                                    DataSet_Row[pconst_grdLateFee_LateFeeChargesID] = 0;
                                    SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCreditCasesDetail].Rows.Add(DataSet_Row);
                                }
                                ViewState["PP_TCreditCases_LateFee"] = SQL_MyDataSet_Detail_Information;
                                grdLateFee.VirtualItemCount = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCreditCasesDetail].Rows.Count;
                            }
                            else
                            {
                                if (e.Item.OwnerGridID == grdLateFee.ID)
                                {
                                    DataSet_Row[pconst_grdLateFee_Edit] = true;
                                }
                                ViewState["PP_TCreditCases_LateFee"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdLateFee.Items.Count + " );", true);
                        }
                    }
                }
                else if (e.CommandName == RadGrid.DeleteCommandName)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)ViewState["PP_TCreditCases_LateFee"];
                    if (e.Item.OwnerGridID == grdLateFee.ID)
                    {
                        SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCreditCasesDetail].Rows[e.Item.ItemIndex][pconst_grdLateFee_Delete] = !Convert.ToBoolean((SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCreditCasesDetail].Rows[e.Item.ItemIndex][pconst_grdLateFee_Delete].ToString() == "") ? false : Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_PP_TCreditCasesDetail].Rows[e.Item.ItemIndex][pconst_grdLateFee_Delete].ToString()));
                    }
                }

            }
            catch (Exception ex)
            {
                e.Canceled = true;
                lblMessage.Text = ex.Message;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }

        protected void txtCustomer_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, (sender as TextBox).Text.Trim(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdLateFee_CustomerCode.ToString()), out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID,
           objLogin_Information.LoginOrganizationUnitID, objLogin_Information.LoginUserID, (sender as TextBox).Text.Trim(), false, false, true, 0, 0);

            (varGridEditableItem[pconst_grdLateFee_CustomerID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdLateFee_CustomerCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdLateFee_Customer].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if ((varGridEditableItem[pconst_grdLateFee_CustomerCode].Controls[0] as TextBox).Text != "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLateFee_Remark].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdLateFee_CustomerCode].Controls[0] as TextBox));
            }
        }

        # endregion

        protected void cmbMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Grid_Value_From_DataSet(Convert.ToInt32(cmbType.SelectedValue));
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(cmbType.SelectedValue) == 1)
            {
                DataTable dt = new DataTable();
                dt = (ViewState["PP_TCreditCases_Detail"] as DataSet).Tables[0].Copy();
                
                dt.Columns.Remove(pconst_grdCreditCasesInformation_Edit);
                dt.Columns.Remove(pconst_grdCreditCasesInformation_Delete);
                dt.Columns.Remove(pconst_grdCreditCasesInformation_JobEntryID);
                dt.Columns.Remove(pconst_grdCreditCasesInformation_JobEntryReferenceID);
                dt.Columns.Remove(pconst_grdCreditCasesInformation_ProductID);
                dt.Columns.Remove(pconst_grdCreditCasesInformation_CreditCaseID);  
                
                string FileName = "CreditCases";

                string attachment = "attachment; filename=" + FileName + ".xls";
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                string sTab = "";
                foreach (DataColumn dc in dt.Columns)
                {
                    HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
                int i;
                foreach (DataRow dr in dt.Rows)
                {
                    sTab = "";
                    for (i = 0; i < dt.Columns.Count; i++)
                    {
                        HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                        sTab = "\t";
                    }
                    HttpContext.Current.Response.Write("\n");
                }
                HttpContext.Current.Response.End();
            }
            else if (Convert.ToInt32(cmbType.SelectedValue) == 2)
            {
                DataTable dt = new DataTable();
                dt = (ViewState["PP_TCreditCases_LateFee"] as DataSet).Tables[0].Copy();

                dt.Columns.Remove(pconst_grdLateFee_Edit);
                dt.Columns.Remove(pconst_grdLateFee_Delete);
                dt.Columns.Remove("CustomerID");
                dt.Columns.Remove(pconst_grdLateFee_LateFeeChargesID);
                dt.Columns.Remove("ReferenceID"); 

                string FileName = "LateFee";

                string attachment = "attachment; filename=" + FileName + ".xls";
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("content-disposition", attachment);
                HttpContext.Current.Response.ContentType = "application/vnd.ms-excel";
                string sTab = "";
                foreach (DataColumn dc in dt.Columns)
                {
                    HttpContext.Current.Response.Write(sTab + dc.ColumnName);
                    sTab = "\t";
                }
                HttpContext.Current.Response.Write("\n");
                int i;
                foreach (DataRow dr in dt.Rows)
                {
                    sTab = "";
                    for (i = 0; i < dt.Columns.Count; i++)
                    {
                        HttpContext.Current.Response.Write(sTab + dr[i].ToString());
                        sTab = "\t";
                    }
                    HttpContext.Current.Response.Write("\n");
                }
                HttpContext.Current.Response.End();

            }
        }
        
    }
}



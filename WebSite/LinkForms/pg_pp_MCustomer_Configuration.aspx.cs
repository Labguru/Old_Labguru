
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

namespace DentaSoft.LinkForms
{
    public partial class pg_pp_MCustomer_Configuration : System.Web.UI.Page
    {

        int pvarDataSet_RowCounter;
        const byte pconstDataSet_Table_PP_CustomerConfigration = 0;

        protected void SearchDetailInformation()
        {
            SqlDataAdapter SQL_MyDataAdapter = new SqlDataAdapter();
            DataSet Sql_MyDataSet = new DataSet();
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful SearchResult;
            try
            {
                SearchResult = new BL_Common.Form_Common_Method().Search_CustomerConfigration(
                    Convert.ToInt32(hdfCustomerID.Value),
                     out Sql_MyDataSet,
                    out SQL_MyDataAdapter);
                if (SearchResult == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
                {
                    ViewState["PP_CustomerConfigration_DataSet"] = Sql_MyDataSet;
                    pvarDataSet_RowCounter = BL_Common.Common.Const_On_First_Record;
                    ViewState["DataSet_RowCounter"] = pvarDataSet_RowCounter;
                    ViewState["ScreenInEditMode"] = true;
                    Set_Control_Value_From_DataSet();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    lblMessage.Text = Sql_MyDataSet.Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows.Count.ToString() + " " + (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_SearchFound]["Description"].ToString();
                }
                //$$$ If in search system not found record
                else
                {
                    ViewState["ScreenInEditMode"] = false;
                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    // ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                //objWS_ProductionPlanning = null;
                Sql_MyDataSet = null;
                SQL_MyDataAdapter = null;
            }

        }

        private void Set_Control_Value_From_DataSet()
        {
            try
            {
                pvarDataSet_RowCounter = Convert.ToInt32(ViewState["DataSet_RowCounter"]);
                var table = (ViewState["PP_CustomerConfigration_DataSet"] as DataSet).Tables[0];
                if (table.Rows.Count > 0)
                {

                    chkIsFinanceChargeApplicable.Checked = Convert.ToBoolean((ViewState["PP_CustomerConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["IsFinanceChargeApplicable"]);

                    if (chkIsFinanceChargeApplicable.Checked == true)
                    {
                        lblFinanceChargePercentage.Attributes.Add("class", "validation");
                        txtFinanceChargePercentage.Enabled = true;

                    }
                    else
                    {
                        lblFinanceChargePercentage.Attributes.Remove("class");
                        txtFinanceChargePercentage.Enabled = false;

                    }

                    txtFinanceChargePercentage.Text = Convert.ToString((ViewState["PP_CustomerConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["FinanceChargePercentage"]);
                    chkIsAlternateJobNoMandatory.Checked = Convert.ToBoolean((ViewState["PP_CustomerConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["IsAlternateJobNoMandatory"]);
                    chkDoNotChargeMTBTCases.Checked = Convert.ToBoolean((ViewState["PP_CustomerConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["DoNotChargeMTBTCases"]);
                    cmbLocation.SelectedValue = Convert.ToString((ViewState["PP_CustomerConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["LocationID"]);
                    cmbBillingFrequency.SelectedValue = Convert.ToString((ViewState
                       ["PP_CustomerConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["BillingFrequencyID"]);
                    cmbApplicableOffer.SelectedValue = Convert.ToString((ViewState["PP_CustomerConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["ApplicableOfferID"]);

                    cmbProductFull.Items.Clear();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProductFull, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SA_ISmart_ProductType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1, true);
                    cmbProductFull.Items.Remove(0);
                    
                    Fill_ProductFull((ViewState["PP_CustomerConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["ProductFull"].ToString());

                    cmbProductAnterior.Items.Clear();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProductAnterior, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SA_ISmart_ProductType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1, true);
                    cmbProductAnterior.Items.Remove(0);
                   
                    Fill_ProductAnterior((ViewState["PP_CustomerConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["ProductAnterior"].ToString());

                    chkIsRefinementChargeZero.Checked = Convert.ToBoolean((ViewState["PP_CustomerConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["IsRefinementChargeZero"]);

                    chkIsScannerOwner.Checked = Convert.ToBoolean((ViewState["PP_CustomerConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["IsScannerOwner"]);

                    if(chkIsScannerOwner.Checked)
                    {
                        cmbScannerName.Enabled = true;
                        cmbScannerName.Items.Clear();
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbScannerName, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ScannerList, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                        cmbScannerName.Items.Remove(0);

                        Fill_ScannerList((ViewState["PP_CustomerConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["ScannerName"].ToString());
                    }
                    else
                    {
                        cmbScannerName.Enabled = false;
                        cmbScannerName.Items.Clear();
                        cmbScannerName.Text = "";
                    }

                    if (chkIsFinanceChargeApplicable.Checked == true)
                    {
                        txtFinanceChargePercentage.Enabled = true;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFinanceChargePercentage);
                    }
                    else
                    {
                        txtFinanceChargePercentage.Enabled = false;
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }


                    lblModifyBy.Text = (ViewState["PP_CustomerConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["ModifyBy"].ToString();
                    lblModificationDate.Text = (ViewState["PP_CustomerConfigration_DataSet"] as DataSet).Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["ModificationDate"].ToString();

                }



            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
        }

        protected bool Update_Into_DataSet()
        {
            bool varReturnVal = true;
            DataSet Sql_MyDataSet = new DataSet();
            try
            {
                Sql_MyDataSet = (DataSet)ViewState["PP_CustomerConfigration_DataSet"];
                pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                var table = (ViewState["PP_CustomerConfigration_DataSet"] as DataSet).Tables[0];
                if (table.Rows.Count > 0)
                {
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["IsFinanceChargeApplicable"] = chkIsFinanceChargeApplicable.Checked;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["FinanceChargePercentage"] = txtFinanceChargePercentage.Text;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["IsAlternateJobNoMandatory"] = chkIsAlternateJobNoMandatory.Checked;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["DoNotChargeMTBTCases"] = chkDoNotChargeMTBTCases.Checked;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["LocationID"] = Convert.ToInt32(cmbLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLocation.SelectedValue);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows
                   [pvarDataSet_RowCounter]["BillingFrequencyID"] = Convert.ToInt32(cmbBillingFrequency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBillingFrequency.SelectedValue);
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows
                     [pvarDataSet_RowCounter]["ApplicableOfferID"] = Convert.ToInt32(cmbApplicableOffer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbApplicableOffer.SelectedValue);

                    string ProductFull= (string)ViewState["ProductFull"];
                    string ProductAnterior = (string)ViewState["ProductAnterior"];
                    string ScannerName = (string)ViewState["ScannerName"];

                    cmbProductFull.Items.Clear();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProductFull, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SA_ISmart_ProductType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1, true);
                    cmbProductFull.Items.Remove(0);

                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                    Fill_ProductFull(ProductFull);

                    cmbProductAnterior.Items.Clear();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProductAnterior, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SA_ISmart_ProductType, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 1, true);
                    cmbProductAnterior.Items.Remove(0);

                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "SelectAllCheckbox", "CheckAll();", true);
                    Fill_ProductAnterior(ProductAnterior);
                   
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows
                    [pvarDataSet_RowCounter]["ProductFull"] = ProductFull;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows
                    [pvarDataSet_RowCounter]["ProductAnterior"] = ProductAnterior;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["IsRefinementChargeZero"] = chkIsRefinementChargeZero.Checked;
                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows[pvarDataSet_RowCounter]["IsScannerOwner"] = chkIsScannerOwner.Checked;
                    
                    if(chkIsScannerOwner.Checked)
                    {
                        cmbScannerName.Items.Clear();
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbScannerName, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ScannerList, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                        cmbScannerName.Items.Remove(0);

                        Fill_ScannerList(ScannerName);
                    }

                    Sql_MyDataSet.Tables[pconstDataSet_Table_PP_CustomerConfigration].Rows
                    [pvarDataSet_RowCounter]["ScannerName"] = ScannerName;

                    Sql_MyDataSet.AcceptChanges();
                }

                ViewState["PP_CustomerConfigration_DataSet"] = Sql_MyDataSet;
            }
            catch (Exception ex)
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                ajxmngr.Alert(ex.Message);
                varReturnVal = false;
            }
            finally
            {
                Sql_MyDataSet = null;
            }

            return varReturnVal;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {

                hdfCustomerID.Value = Request.QueryString["ModuleID"];
                txtCustomerCode.Text = Request.QueryString["Code"].ToString();
                txtCustomer.Text = Request.QueryString["Description"].ToString();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                try
                {
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbLocation, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_JobEntryLocation, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_LocationTypeID.Production);
                    cmbLocation.Items[0].Text = "Random";

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbBillingFrequency, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_Billing_Frequency, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                    //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbAccessType, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Admin_Mobile_AccessType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProductFull, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SA_ISmart_ProductType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbProductAnterior, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_SA_ISmart_ProductType, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                    cmbProductFull.Items.Remove(0);
                    cmbProductAnterior.Items.Remove(0);

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    if (Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value) != 0)
                    {
                        SearchDetailInformation();
                    }
                    else
                    {
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);

                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    //ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                }
                finally
                {
                    // objWS_ProductionPlanning = null;
                }

            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid == true)
            {

                int varError_Number = 0;

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                if (txtFinanceChargePercentage.Text == "")
                {
                    ajxmngr.Alert("Please Provide Finance Charge Percentage");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFinanceChargePercentage);
                    return;
                }
                //else
                //if (double.Parse(txtFinanceChargePercentage.Text)==0)
                //{
                //    ajxmngr.Alert("Please Provide Finance Charge Percentage");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFinanceChargePercentage);
                //    return;
                //}

                string varSelectedProductFull = "";
                string varSelectedProductFullText = "";
                int varSelectedProductFullCount = 0;

                for (int i = 0; i < cmbProductFull.Items.Count; i++)
                {
                    if ((cmbProductFull.Items[i].FindControl("chkProductFull") as CheckBox).Checked == true)
                    {
                        varSelectedProductFull = varSelectedProductFull + "," + (cmbProductFull.Items[i].FindControl("lblProductTypeFull") as Label).Text;
                        varSelectedProductFullText = (cmbProductFull.Items[i].FindControl("lblProductTypeFull") as Label).Text;
                        varSelectedProductFullCount++;
                    }
                }
                ViewState["ProductFull"] = varSelectedProductFull;

                string varSelectedProductAnterior = "";
                string varSelectedProductAnteriorText = "";
                int varSelectedProductAnteriorCount = 0;

                for (int i = 0; i < cmbProductAnterior.Items.Count; i++)
                {
                    if ((cmbProductAnterior.Items[i].FindControl("chkProductAnterior") as CheckBox).Checked == true)
                    {
                        varSelectedProductAnterior = varSelectedProductAnterior + "," + (cmbProductAnterior.Items[i].FindControl("lblProductTypeAnterior") as Label).Text;
                        varSelectedProductAnteriorText = (cmbProductAnterior.Items[i].FindControl("lblProductTypeAnterior") as Label).Text;
                        varSelectedProductAnteriorCount++;
                    }
                }
                ViewState["ProductAnterior"] = varSelectedProductAnterior;

               
                string varSelectedScannerName = "";
                string varSelectedScannerNameText = "";
                int varSelectedScannerNameCount = 0;

                if (chkIsScannerOwner.Checked)
                {
                    for (int i = 0; i < cmbScannerName.Items.Count; i++)
                    {
                        if ((cmbScannerName.Items[i].FindControl("chkScannerName") as CheckBox).Checked == true)
                        {
                            varSelectedScannerName = varSelectedScannerName + "," + (cmbScannerName.Items[i].FindControl("lblScannerName") as Label).Text;
                            varSelectedScannerNameText = (cmbScannerName.Items[i].FindControl("lblScannerName") as Label).Text;
                            varSelectedScannerNameCount++;
                        }
                    }

                    if(varSelectedScannerName == "")
                    {
                        ajxmngr.Alert("Please select Scanner Name");
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbScannerName);
                        return;
                    }
                }

                ViewState["ScannerName"] = varSelectedScannerName;
                

                try
                {
                    // Convert.ToDecimal(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["TargetPoint"]));
                    //$$$ If Screen is in edit mode then update record
                    if ((bool)ViewState["ScreenInEditMode"] == true)
                    {
                        DataSet Sql_MyDataSet = new DataSet();
                        Sql_MyDataSet = (DataSet)ViewState["PP_CustomerConfigration_DataSet"];
                        pvarDataSet_RowCounter = (int)ViewState["DataSet_RowCounter"];
                        //*** Screen wise changes for parameters
                        varError_Number = new BL_Common.Form_Common_Method().Insert_CustomerConfigration(
                            Convert.ToInt32(hdfCustomerID.Value),
                            chkIsFinanceChargeApplicable.Checked,
                            Convert.ToDecimal(txtFinanceChargePercentage.Text),
                            objLogin_Information.LoginUserID,
                            chkIsAlternateJobNoMandatory.Checked,
                            chkDoNotChargeMTBTCases.Checked,
                            Convert.ToInt32(cmbLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLocation.SelectedValue),
                            Convert.ToInt32(cmbBillingFrequency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBillingFrequency.SelectedValue),
                            Convert.ToInt32(cmbApplicableOffer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbApplicableOffer.SelectedValue),
                            varSelectedProductFull, varSelectedProductAnterior, chkIsRefinementChargeZero.Checked, chkIsScannerOwner.Checked, varSelectedScannerName
                            );

                        Sql_MyDataSet = null;

                        if (varError_Number == 0)
                        {
                            if (Update_Into_DataSet())
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateSuceessful]["Description"].ToString();
                            }
                            else
                            {

                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                        }
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                            }
                            else
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                            }
                        }
                    }
                    //$$$ If Screen is in insert mode then inseert record
                    else
                    {
                        //*** Screen wise changes for parameters

                        varError_Number = new BL_Common.Form_Common_Method().Insert_CustomerConfigration(
                            Convert.ToInt32(hdfCustomerID.Value),
                            chkIsFinanceChargeApplicable.Checked,
                            Convert.ToDecimal(txtFinanceChargePercentage.Text),
                            objLogin_Information.LoginUserID,
                            chkIsAlternateJobNoMandatory.Checked,
                            chkDoNotChargeMTBTCases.Checked,
                            Convert.ToInt32(cmbLocation.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbLocation.SelectedValue),Convert.ToInt32(cmbBillingFrequency.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbBillingFrequency.SelectedValue),
                            Convert.ToInt32(cmbApplicableOffer.SelectedValue == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : cmbApplicableOffer.SelectedValue), varSelectedProductFull, varSelectedProductAnterior, chkIsRefinementChargeZero.Checked,
                            chkIsScannerOwner.Checked, varSelectedScannerName
                            );



                        if (varError_Number == 0)
                        {

                            lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_RecordInsertedSuccessfully]["Description"].ToString() + " ";
                        }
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
                                if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString());
                                }
                                else
                                {
                                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString());
                                }
                            }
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
                    else
                    {
                        ajxmngr.Alert(ex.Message);
                    }
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    //objWS_ProductionPlanning = null;

                }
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_Account_Information);
                        hdfSoftwareSubComponentID.Value = "";
                        return;
                    }

            }
        }

        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }

        protected void chkIsFinanceChargeApplicable_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIsFinanceChargeApplicable.Checked == true)
            {
                lblFinanceChargePercentage.Attributes.Add("class", "validation");
                txtFinanceChargePercentage.Enabled = true;
                // txtFinanceChargePercentage.Text = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFinanceChargePercentage);
            }
            else
            {
                lblFinanceChargePercentage.Attributes.Remove("class");
                txtFinanceChargePercentage.Enabled = false;
                txtFinanceChargePercentage.Text = "0";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtFinanceChargePercentage);
            }
        }

        protected void chkIsScannerOwner_CheckedChanged(object sender, EventArgs e)
        {
            if(chkIsScannerOwner.Checked)
            {
                cmbScannerName.Enabled = true;
                cmbScannerName.Items.Clear();
                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbScannerName, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_PP_ScannerList, BL_Common.Common.Enum_ComboListType.Clt_Boundid);
                cmbScannerName.Items.Remove(0);
            }
            else
            {
                cmbScannerName.Enabled = false;
                cmbScannerName.Items.Clear();
                cmbScannerName.Text = "";
            }
        }

        public void Fill_ProductFull(string page)
        {
            string[] arrays = page.Split(',');
            for(int i=0; i<arrays.Length;i++)
            {
                for(int j=0;j<cmbProductFull.Items.Count;j++)
                {
                    if ((cmbProductFull.Items[j].FindControl("lblProductTypeFull") as Label).Text == arrays[i].ToString())
                    {
                        (cmbProductFull.Items[j].FindControl("chkProductFull") as CheckBox).Checked = true;
                    }
                }
            }
        }

        public void Fill_ProductAnterior(string page)
        {
            string[] arrays = page.Split(',');
            for (int i = 0; i < arrays.Length; i++)
            {
                for (int j = 0; j < cmbProductFull.Items.Count; j++)
                {
                    if ((cmbProductAnterior.Items[j].FindControl("lblProductTypeAnterior") as Label).Text == arrays[i].ToString())
                    {
                        (cmbProductAnterior.Items[j].FindControl("chkProductAnterior") as CheckBox).Checked = true;
                    }
                }
            }
        }

        public void Fill_ScannerList(string page)
        {
            string[] arrays = page.Split(',');
            for (int i = 0; i < arrays.Length; i++)
            {
                for (int j = 0; j < cmbScannerName.Items.Count; j++)
                {
                    if ((cmbScannerName.Items[j].FindControl("lblScannerName") as Label).Text == arrays[i].ToString())
                    {
                        (cmbScannerName.Items[j].FindControl("chkScannerName") as CheckBox).Checked = true;
                    }
                }
            }
        }
    }
}



using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Collections;
using Telerik.Web.UI;
using CrystalDecisions.CrystalReports.Engine;
using System.Drawing;
using System.Configuration;
using RestSharp;

namespace DentaSoft.ProductionPlanning1
{
    public partial class pg_PP_MCustomer_Coupon : System.Web.UI.Page
    {
        #region Set_Operation_Button

        const string pconst_grdProductDetail_Edit = "Edit";
        const string pconst_grdProductDetail_Delete = "Delete";
        const string pconst_grdProductDetail_ProductID = "ProductID#";
        const string pconst_grdProductDetail_ProductCode = "ProductCode";
        const string pconst_grdProductDetail_Product = "Product";
        const string pconst_grdProductDetail_Remarks = "Remarks";


        const int pconst_grdProductDetail_ColIndex_Edit = 0;
        const int pconst_grdProductDetail_ColIndex_Delete = 1;
        const int pconst_grdProductDetail_ColIndex_ProductID = 2;
        const int pconst_grdProductDetail_ColIndex_ProductCode = 3;
        const int pconst_grdProductDetail_ColIndex_Product = 4;
        const int pconst_grdProductDetail_ColIndex_Remarks = 5;
        const int pconst_grdProductDetail_ColIndex_ApplicableProductsID = 6;
        int CustomerID = 0;
        private void Set_Operation_Button()
        {
            try
            {
                BL_Common.Form_Common_Method.Set_Operation_Button(Session, ajxmngr, (Session["RPT_PP_GenerateBarCode_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_ScreenPrivilege], (Session["RPT_PP_GenerateBarCode_Screen_Initial_Information_Session"] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_AutomaticNumberingSystem], (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], false, false, pnlOperationButton, false);
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_OperationButtonSettingProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Fill_Combo

        private void Fill_Combo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDuration, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration, BL_Common.Common.Enum_ComboListType.Clt_Boundid, BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_ReceivedFinishJobRegister, objLogin_Information.LoginLanguageID, true);
            BL_Common.Form_Common_Method.Combo_Fill(Session, cmbEvents, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.pp_MEvents, BL_Common.Common.Enum_ComboListType.Clt_Boundid, 0);
            
            //BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCustomer, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginOrganizationUnitID, "", 0, objLogin_Information.LoginUserID, 0, 0, 1);
        }

        #endregion

        #region Set_Duration_Information

        public void Set_Duration_Information(bool varSetOptionButtonValue)
        {
            if (varSetOptionButtonValue == true)
            {
                optDuration.Checked = true;
                cmbDuration.Enabled = true;
                cmbDuration.SelectedValue = Convert.ToString(BL_Common.Form_Common_Method.Get_Default_Value_For_Combo((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_Auto_Table_Default_Value], BL_Common.Common.Enum_SoftwareSubComponent.None, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Duration));

                optCustomRange.Checked = false;
                dtpStartingDate.SelectedDate = null;
                dtpEndingDate.SelectedDate = null;
                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;
            }
            if (optDuration.Checked == true)
            {
                cmbDuration.Enabled = true;

                DateTime varStartDate, varEndDate;
                BL_Common.Form_Common_Method.Get_StartAndEndDate(Session, Convert.ToByte(cmbDuration.SelectedValue), out varStartDate, out varEndDate);
                dtpStartingDate.SelectedDate = varStartDate;
                dtpEndingDate.SelectedDate = varEndDate;

                dtpStartingDate.Enabled = false;
                dtpEndingDate.Enabled = false;

                if (cmbDuration.SelectedValue == BL_Common.Common.Const_Zero_Value_In_String_DataType)
                {
                    dtpStartingDate.SelectedDate = null;
                    dtpEndingDate.SelectedDate = null;
                }
            }
            if (optCustomRange.Checked == true)
            {
                dtpStartingDate.Enabled = true;
                dtpEndingDate.Enabled = true;
                cmbDuration.Enabled = false;
                cmbDuration.SelectedValue = BL_Common.Common.Const_Zero_Value_In_String_DataType;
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

                Set_Duration_Information(true);
                if (objLogin_Information.LoginRoleTypeID != (byte)BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User)
                {
                    hdfOrganizationUnit.Value = "";
                    txtOrganizationUnitCode.Text = "";
                    txtOrganizationUnit.Text = "";
                    txtDiscountName.Text = "";
                    txtRemarks.Text = "";
                    txtDiscountAmt.Text = "";
                    txtDiscountPercentage.Text = "";
                    txtDiscountFlatCharge.Text = "";
                    cmbDiscountName.SelectedValue = "0";
                    cmbEvents.SelectedValue = "0";
                    chkUsePercentage.Checked = false;
                    chkCouponRequired.Checked = false;
                    dtpStartdate.SelectedDate = System.DateTime.Now;
                    dtpEnddate.SelectedDate = null;
                    txtPreUnits.Text = "";
                    hdfCustomerID.Value = "";
                    txtCustomerCode.Text = "";
                    txtCustomerDescription.Text = "";
                    txtNoofImressions.Text = "";
                    txtLastImpressionInvoiceNo.Text = "";
                    txtAmount.Text = "";
                    txtTransactionDate.Text = "";                    
                    cmbTransactionNumber.Items.Clear();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                else
                {
                    txtDiscountName.Text = "";
                    txtRemarks.Text = "";
                    txtDiscountAmt.Text = "";
                    txtDiscountPercentage.Text = "";
                    txtDiscountFlatCharge.Text = "";
                    cmbDiscountName.SelectedValue = "0";
                    cmbEvents.SelectedValue = "0";
                    chkUsePercentage.Checked = false;
                    chkCouponRequired.Checked = false;
                    dtpStartdate.SelectedDate = System.DateTime.Now;
                    dtpEnddate.SelectedDate = null;
                    txtPreUnits.Text = "";
                    hdfCustomerID.Value = "";
                    txtCustomerCode.Text = "";
                    txtCustomerDescription.Text = "";
                    txtNoofImressions.Text = "";
                    txtLastImpressionInvoiceNo.Text = "";
                    

                    //getLastTransactionNo();
                    //txtLastImpressionInvoiceNo.Text = "";
                    txtAmount.Text = "";
                    txtTransactionDate.Text = "";
                    //cmbTransactionNumber.SelectedItem.Text = "";
                    cmbTransactionNumber.Items.Clear();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                }

                txtNoofImressions.Text = "";
                (Session["BarcodeInformationDetails"] as DataSet).Tables[0].Rows.Clear();
                (Session["BarcodeInformationDetails"] as DataSet).AcceptChanges();
                grdBarcodeInformation.DataSource = (DataSet)Session["BarcodeInformationDetails"];
                grdBarcodeInformation.Rebind();


                (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[0].Rows.Clear();
                (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).AcceptChanges();
                grdProductDetail.DataSource = (DataSet)Session["Admin_TProductCorrection_Detail_DataSet"];
                grdProductDetail.Rebind();
            }
            catch (Exception ex)
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                throw ex;
            }
        }

        #endregion

        #region Saving_Validation

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Saving_Validation()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {

                if (txtDiscountName.Text == "")
                {
                    ajxmngr.Alert("Please Provide Discount Name.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountName);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (BL_Common.Grid_Common_Function.Check_For_Grid_Information_Selected((Session["BarcodeInformationDetails"] as DataSet).Tables[0], "Select") == false)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_InsufficientGridInformation]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdBarcodeInformation);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                //if (chkUsePercentage.Checked == false && txtDiscountAmt.Text == "")
                //{
                //    ajxmngr.Alert("Please Provide Discount Amount.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountAmt);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}

                //if (chkUsePercentage.Checked == true && txtDiscountPercentage.Text == "")
                //{
                //    ajxmngr.Alert("Please Provide Discount Percentage.");
                //    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountPercentage);
                //    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                //}
                if (txtPreUnits.Text == "")
                {
                    ajxmngr.Alert("Please Provide Per Units.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtPreUnits);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (BL_Common.Grid_Common_Function.Check_For_Grid_Repeated_Row_Information(ajxmngr, grdProductDetail, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[0], pconst_grdProductDetail_ColIndex_ProductID, pconst_grdProductDetail_ColIndex_Delete, false, pconst_grdProductDetail_ColIndex_ProductCode) == false)
                {
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, grdProductDetail);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (chkUsePercentage.Checked == true && txtDiscountPercentage.Text == "0" && txtDiscountFlatCharge.Text == "0")
                {
                    ajxmngr.Alert("Please Provide Either Discount Percentage  or  Discount Flat Charge.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountPercentage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (chkUsePercentage.Checked == false && txtDiscountAmt.Text == "0" && txtDiscountFlatCharge.Text == "0")
                {
                    ajxmngr.Alert("Please Provide Either Discount Amount  or  Discount Flat Charge.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountAmt);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }
                if (chkUsePercentage.Checked == false && txtDiscountAmt.Text == "" && txtDiscountFlatCharge.Text == "")
                {
                    ajxmngr.Alert("Please Provide Either Discount Amount  or  Discount Flat Charge.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountAmt);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }

                if (chkUsePercentage.Checked == true && txtDiscountPercentage.Text == "" && txtDiscountFlatCharge.Text == "")
                {
                    ajxmngr.Alert("Please Provide  Either Discount Percentage  or  Discount Flat Charge.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountPercentage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (chkUsePercentage.Checked == true && Convert.ToDecimal(txtDiscountPercentage.Text == "" ? "0" : txtDiscountPercentage.Text) != 0 && Convert.ToDecimal(txtDiscountFlatCharge.Text == "" ? "0" : txtDiscountFlatCharge.Text) != 0)
                {
                    txtDiscountPercentage.Text = "";
                    txtDiscountFlatCharge.Text = "";
                    ajxmngr.Alert("You Can  Either Enter Discount Percentage  or  Discount Flat Charge.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountPercentage);
                    return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
                }


                if (chkUsePercentage.Checked == false && Convert.ToDecimal(txtDiscountAmt.Text == "" ? "0" : txtDiscountAmt.Text) != 0 && Convert.ToDecimal(txtDiscountFlatCharge.Text == "" ? "0" : txtDiscountFlatCharge.Text) != 0)
                {
                    txtDiscountAmt.Text = "";
                    txtDiscountFlatCharge.Text = "";
                    ajxmngr.Alert("You Can Either Enter Discount Amount  or  Discount Flat Charge.");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtDiscountAmt);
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

        protected void Set_Atribute_For_Search_Component_And_Link_Window()
        {
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Administrator, BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit, txtOrganizationUnitCode, txtOrganizationUnitCode.ID, imgbtnOrganizationUnit.ID, "", 0, "");
            BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "False", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, txtCustomerCode, txtCustomerCode.ID, imgbtnCustomerCode.ID, "", 0, "");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();

                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                try
                {

                    //*** Screen wise changes for softwaresubcomponent
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.Get_Screen_Initial_Information(BL_Common.Common.Enum_SoftwareSubComponent.PP_GenerateCouponForCustomer, objLogin_Information.LoginLanguageID, objLogin_Information.LoginUserID, objLogin_Information.LoginRoleTypeID);
                    Session["RPT_PP_GenerateBarCode_Screen_Initial_Information_Session"] = SQL_MyScreenInitialInformation_DataSet;
                    btnrdwinClose.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();


                    Fill_Combo();
                    Set_Operation_Button();
                    Set_Atribute_For_Search_Component_And_Link_Window();
                    ViewState["Set_Edit_Delete_Column"] = true;

                    DataSet SQL_MyDataSet_Detail_Information = new DataSet();
                    SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdBarcodeInformation);
                    Session["BarcodeInformationDetails"] = SQL_MyDataSet_Detail_Information;
                    grdBarcodeInformation.DataSource = (DataSet)Session["BarcodeInformationDetails"];
                    grdBarcodeInformation.VirtualItemCount = (Session["BarcodeInformationDetails"] as DataSet).Tables[0].Rows.Count;
                    grdBarcodeInformation.Rebind();
                    ViewState["grdBarcodeInformation_Edit_Row"] = true;

                    Set_Default_Value_In_Controls(true);
                    if (chkIsCustomerMandatory.Checked)
                    {
                        lblCustomerCode.Font.Bold = chkIsCustomerMandatory.Checked;
                        txtCustomerCode.Enabled = chkIsCustomerMandatory.Checked;
                        txtCustomerDescription.Enabled = chkIsCustomerMandatory.Checked;
                        //rqfvModule.Visible = chkIsCustomerMandatory.Checked;
                    }
                    else
                    {
                        lblCustomerCode.Font.Bold = chkIsCustomerMandatory.Checked;
                        txtCustomerCode.Enabled = chkIsCustomerMandatory.Checked;
                        txtCustomerDescription.Enabled = chkIsCustomerMandatory.Checked;
                        //rqfvModule.Visible = chkIsCustomerMandatory.Checked;
                    }
                }
                catch
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_PageLoadProblem]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }
        protected void cmbTransactionNumber_SelectedIndexChanged(object o, RadComboBoxSelectedIndexChangedEventArgs e)
        {
            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();


            if (cmbTransactionNumber.SelectedValue != "Select" && cmbTransactionNumber.SelectedValue != "")
            {
                DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
                string varTransactionNumner = cmbTransactionNumber.SelectedItem.Text.ToString();
                // int varTransactioNumberID = Convert.ToInt32(cmbTransactionNumber.SelectedValue);
                long varTransactioNumberID = Convert.ToInt64(cmbTransactionNumber.SelectedValue);
                if (varTransactioNumberID == -1)
                {
                    txtAmount.Text = "0";
                    DateTime dt = DateTime.UtcNow;
                    txtTransactionDate.Text = dt.ToString("dd-MM-yyyy");
                }
                else
                {
                    SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.GetTransactionDetail(varTransactionNumner);
                    if (SQL_MyScreenInitialInformation_DataSet.Tables[0].Rows.Count > 0)
                    {
                        txtAmount.Text = SQL_MyScreenInitialInformation_DataSet.Tables[0].Rows[0][1].ToString();
                        txtTransactionDate.Text = SQL_MyScreenInitialInformation_DataSet.Tables[0].Rows[0][0].ToString();
                    }
                }
                
            }
            else
            {
                ajxmngr.Alert("Please select Transaction Number");
                txtTransactionDate.Text = "";
                txtAmount.Text = "";
                return;
            }
            

        }
        private void getLastTransactionNo()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

            DataSet SQL_MyScreenInitialInformation_DataSet = new DataSet();
            SQL_MyScreenInitialInformation_DataSet = objWS_ProductionPlanning.GenerateBarcodeForCustomer_Search_Reprint(Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_GenerateCouponForCustomer), objLogin_Information.LoginUserID,
                objLogin_Information.LoginRoleTypeID, objLogin_Information.LoginReferenceID,
                           Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), "", "", 0,
                          Convert.ToInt32(hdfCustomerID.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfCustomerID.Value));
            if (SQL_MyScreenInitialInformation_DataSet.Tables[0].Rows.Count > 0)
            {
                txtLastImpressionInvoiceNo.Text = SQL_MyScreenInitialInformation_DataSet.Tables[0].Rows[0]["CouponNo"].ToString();
                txtLastImpressionNo.Text = SQL_MyScreenInitialInformation_DataSet.Tables[0].Rows[0]["ID"].ToString();
            }
            else
            {
                txtLastImpressionInvoiceNo.Text = "";
                txtLastImpressionNo.Text = "0";

            }
        }
        protected void Set_Default_Value_In_Controls(bool varFromPageLoad)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            dtpStartdate.SelectedDate = System.DateTime.Now;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            if (varFromPageLoad == true)
            {
                SQL_MyDataSet_Detail_Information = BL_Common.Grid_Common_Function.Create_EmptyDataset_OnPageLoad(grdProductDetail);
                Session["Admin_TProductCorrection_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                Session["Admin_TProductCorrection_Detail_DataSet_Original"] = (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Copy();
                grdProductDetail.DataSource = (DataSet)Session["Admin_TProductCorrection_Detail_DataSet"];
                grdProductDetail.Rebind();
            }

            SetLoginOrganizationUnitDetail();
        }

        private void SetLoginOrganizationUnitDetail()
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            if (objLogin_Information.LoginRoleTypeID == Convert.ToByte(BL_Common.Common.Enum_Auto_admin_userroletype.Organization_Unit_User))
            {
                txtOrganizationUnitCode.Text = objLogin_Information.LoginOrganizationUnitCode;
                txtOrganizationUnit.Text = objLogin_Information.LoginOrganizationUnit;
                hdfOrganizationUnit.Value = objLogin_Information.LoginOrganizationUnitID.ToString();
                txtOrganizationUnitCode.ReadOnly = true;
                imgbtnOrganizationUnit.Enabled = false;
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);

            }
            else
            {
                txtOrganizationUnitCode.Text = "";
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                txtOrganizationUnit.Text = "";
                hdfOrganizationUnit.Value = "";
                txtOrganizationUnitCode.ReadOnly = false;
                imgbtnOrganizationUnit.Enabled = true;
                txtLastImpressionInvoiceNo.Text = "";
            }
        }

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Update_Into_Detail_DataSet()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            try
            {
                SQL_MyDataSet_Detail_Information = (Session["BarcodeInformationDetails"] as DataSet);
                for (int i = 0; i < grdBarcodeInformation.Items.Count; i++)
                {
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"] = (grdBarcodeInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked;
                }
                SQL_MyDataSet_Detail_Information.AcceptChanges();
                Session["BarcodeInformationDetails"] = SQL_MyDataSet_Detail_Information;
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful;

            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_DetailInformationSaveProblem]["Description"].ToString());
                return BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful;
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }


        protected void btnPrint_Click(object sender, EventArgs e)
        {
            if (Update_Into_Detail_DataSet() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
                int varCouponID = 0;
                if ((Saving_Validation() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful))
                {
                    try
                    {
                        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning;
                        objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                        int varError_Number = 0;
                        varError_Number = objWS_ProductionPlanning.GenerateCouponForCustomer_Insert(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_GenerateCouponForCustomer), objLogin_Information.LoginRoleTypeID,
                            Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                            objLogin_Information.LoginReferenceID, 0, "",
                            objLogin_Information.ServerDate, objLogin_Information.LoginUserID, (Session["BarcodeInformationDetails"] as DataSet), Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value), txtDiscountName.Text, Convert.ToInt32(cmbDiscountName.SelectedValue), chkUsePercentage.Checked,
                            Convert.ToDecimal(txtDiscountAmt.Text == "" ? "0" : txtDiscountAmt.Text), Convert.ToDecimal(txtDiscountPercentage.Text == "" ? "0" : txtDiscountPercentage.Text), Convert.ToDateTime(dtpStartdate.SelectedDate == null ? objLogin_Information.NullDate : dtpStartdate.SelectedDate),
                            Convert.ToDateTime(dtpEnddate.SelectedDate == null ? objLogin_Information.NullDate : dtpEnddate.SelectedDate), chkCouponRequired.Checked, Convert.ToInt32(txtPreUnits.Text), out varCouponID, (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet), Convert.ToInt32(cmbEvents.SelectedValue == "" ? "0" : cmbEvents.SelectedValue),
                             Convert.ToDecimal(txtDiscountFlatCharge.Text == "" ? "0" : txtDiscountFlatCharge.Text), txtRemarks.Text.Trim(),cmbTransactionNumber.SelectedItem.Text.Trim(), Convert.ToDecimal((Session["BarcodeInformationDetails"] as DataSet).Tables[0].Rows[0][5].ToString()));

                        if (varError_Number == 0)
                        {

                            ReportDocument myReportDocument = new ReportDocument();
                            myReportDocument.Load(Server.MapPath(@"~/Rpts/Customer_Coupons.rpt"));

                            if (objWS_ProductionPlanning.Show_RPT_PP_GenerateCoupon(Session, this, myReportDocument,
                                (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_InvoiceAnalysis,
                                objLogin_Information.OrganizationLanguageID,
                                objLogin_Information.LoginLanguageID,
                                objLogin_Information.LoginRoleTypeID,
                                objLogin_Information.LoginCompanyID,
                                Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value),
                                objLogin_Information.LoginUserID,
                                objLogin_Information.LoginReferenceID,
                                Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),
                                varCouponID, txtOrganizationUnit.Text) == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Unsuccessful)
                            {
                                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_NoRecordFound]["Description"].ToString());
                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                                return;
                            }

                            Clear_Page_Control();
                        }
                        else
                        {
                            //$$$ If Unique Key Violation 
                            if (varError_Number == BL_Common.Common.Const_Unique_Key_Violation)
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UniqueKey]["Description"].ToString();
                            }
                            //$$$ If Other than Unique Key Violation 
                            else
                            {
                                lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_UpdateFail]["Description"].ToString();
                            }
                        }
                    }
                    catch(Exception ex)
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Print_Fail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                    }
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
            }
            catch
            {
                ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[0].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ClearScreenProblem]["Description"].ToString());
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void optDurationOption_CheckedChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }

        protected void cmbDuration_SelectedIndexChanged(object sender, EventArgs e)
        {
            Set_Duration_Information(false);
        }

        protected void cmbGroupBy_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        #region Search Component

        protected void imgbtnOrganization_Click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtOrganizationcode_TextChanged(sender, e);
        }

        protected void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        protected void txtOrganizationcode_TextChanged(object sender, EventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            DataRow My_DataRow;
            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Administrator, (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser, txtOrganizationUnitCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtOrganizationUnitCode.ID, out My_DataRow);
            ViewState["ImageButtonClicked"] = false;
            hdfOrganizationUnit.Value = My_DataRow["ID"].ToString();
            txtOrganizationUnitCode.Text = My_DataRow["Code"].ToString();
            txtOrganizationUnit.Text = My_DataRow["Description"].ToString();
            if (My_DataRow["Description"].ToString() != "")
            {

            }
            else
            {
            }
        }

        #endregion

        //<< Ajaxmanager Related and set onajaxrequest event in design of ajax manager
        protected void ajxmngr_AjaxRequest(object sender, AjaxRequestEventArgs e)
        {
            BL_Common.Form_Common_Method.AjaxRequest_Setting(ajxmngr, e.Argument.ToString(), true);
        }
        //>>

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {
            ArrayList varControlArrayList = new ArrayList();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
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
                        BL_Common.Form_Common_Method.Remove_Page_Level_Sesstion(Session, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_RPT_InvoiceAnalysis);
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
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.Admin_MOrganizationUnit_WithUser:
                                    {

                                        if (varSearchComponent[2].ToString() == txtOrganizationUnitCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfOrganizationUnit);
                                            varControlArrayList.Add(txtOrganizationUnitCode);
                                            varControlArrayList.Add(txtOrganizationUnit);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                            if (hdfOrganizationUnit.Value != "")
                                            {
                                            }
                                            else
                                            {
                                            }
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct:
                                    {
                                        if (varSearchComponent_Grid[2] == grdProductDetail.ID)
                                        {
                                            GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProductDetail_Row"];
                                            if (varSearchComponent[2].ToString() == pconst_grdProductDetail_ProductCode)
                                            {
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProductDetail_ProductID].Controls[0] as RadNumericTextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProductDetail_ProductCode].Controls[0] as TextBox);
                                                varControlArrayList.Add((e1.Item as GridEditableItem)[pconst_grdProductDetail_Product].Controls[0] as TextBox);

                                                BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_1, varSearchComponent.Length);
                                                hdfSearchComponent.Value = "";
                                                if (((e1.Item as GridEditableItem)[pconst_grdProductDetail_ProductCode].Controls[0] as TextBox).Text != "")
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProductDetail_Remarks].Controls[0] as TextBox));
                                                }
                                                else
                                                {
                                                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, ((e1.Item as GridEditableItem)[pconst_grdProductDetail_ProductCode].Controls[0] as TextBox));
                                                }
                                            }
                                            Session["grdProductDetail_Row"] = null;
                                        }
                                    }
                                    break;
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.SD_MCustomer:
                                case (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch:
                                    {
                                        if (varSearchComponent[2].ToString() == txtCustomerCode.ID.ToString())
                                        {
                                            varControlArrayList.Add(hdfCustomerID);
                                            varControlArrayList.Add(txtCustomerCode);
                                            varControlArrayList.Add(txtCustomerDescription);

                                            BL_Common.Search_Component.Set_Selected_Value_On_Page_Control(Convert.ToInt16(varSearchComponent[1]), varControlArrayList, (Session[BL_Common.Common.Const_Search_Component_Session] as DataSet).Tables[0], BL_Common.Search_Component.Enum_Result_Pattern.Result_Pattern_20, varSearchComponent.Length);

                                            ViewState["CustomerID"] = hdfCustomerID.Value;
                                            ViewState["CustomerCode"] = txtCustomerCode.Text;
                                            ViewState["Customer"] = txtCustomerDescription.Text;
                                            if (hdfCustomerID.Value == "")
                                            {
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                                            }
                                            else
                                            {
                                                BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTransactionNumber,                    BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, hdfCustomerID.Value, 0);
                                                getLastTransactionNo();
                                                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoofImressions);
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

        protected void grdBarcodeInformation_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
        {

        }

        protected void grdBarcodeInformation_PreRender(object source, EventArgs e)
        {
            if (Convert.ToBoolean(ViewState["grdBarcodeInformation_Edit_Row"]) == true)
            {
                for (int i = 0; i < grdBarcodeInformation.Items.Count; i++)
                {
                    grdBarcodeInformation.Items[i].Edit = true;
                }
                grdBarcodeInformation.Rebind();
                SetSelectColumnForAttributes();
                ViewState["grdBarcodeInformation_Edit_Row"] = false;
            }


        }
        private void SetSelectColumnForAttributes()
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            SQL_MyDataSet_Detail_Information = Session["BarcodeInformationDetails"] as DataSet;
            for (int i = 0; i < grdBarcodeInformation.Items.Count; i++)
            {
                (grdBarcodeInformation.Items[i]["Select"].FindControl("chkSelectAll") as CheckBox).Checked = Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[i]["Select"]);
            }
        }

        protected void grdBarcodeInformation_ToggleRowSelection(object sender, EventArgs e)
        {
            ((sender as CheckBox).Parent.Parent as GridItem).Selected = (sender as CheckBox).Checked;
        }

        protected void grdBarcodeInformation_ToggleSelectedState(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked)
            {
                foreach (GridDataItem dataItem in grdBarcodeInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = true;
                    dataItem.Selected = true;
                }
            }
            else
            {
                foreach (GridDataItem dataItem in grdBarcodeInformation.MasterTableView.Items)
                {
                    (dataItem.FindControl("chkSelectAll") as CheckBox).Checked = false;
                    dataItem.Selected = false;
                }
            }
        }


        protected void grdBarcodeInformation_NeedDataSource(object source, Telerik.Web.UI.GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdBarcodeInformation.DataSource = (Session["BarcodeInformationDetails"] as DataSet).Tables[0];
            }
        }

        protected void btnGetDetails_Click(object sender, EventArgs e)
        {
            if (hdfOrganizationUnit.Value == "" || hdfOrganizationUnit.Value == "0")
            {
                ajxmngr.Alert("Please Provide Organization Unit");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
                return;
            }
            if (chkIsCustomerMandatory.Checked)
            {
                if (hdfCustomerID.Value == "" || hdfCustomerID.Value == "0")
                {
                    ajxmngr.Alert("Please Select Customer");
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);
                    return;
                }
            }
            if (chkIsCustomerMandatory.Checked == false)
            {
                getLastTransactionNo();
            }
            if (cmbTransactionNumber.SelectedItem.Text == "Select" || cmbTransactionNumber.SelectedItem.Text == "")
            {
                ajxmngr.Alert("Please Select Transaction Number");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbTransactionNumber);
                return;
            }
            if (Search_Detail_Information() == BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful.Procedure_Successful)
            {
                grdBarcodeInformation.DataSource = (DataSet)Session["BarcodeInformationDetails"];
                grdBarcodeInformation.VirtualItemCount = (Session["BarcodeInformationDetails"] as DataSet).Tables[0].Rows.Count;
                grdBarcodeInformation.Rebind();
                ViewState["grdBarcodeInformation_Edit_Row"] = true;
            }
        }

        #region Search_Detail_Information//Grid New Code

        private BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful Search_Detail_Information()
        {
            BL_Common.Common.Enum_ProcedureSuccessfulUnsuccessful returnVal;
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            try
            {
                //*** Screen wise changes for parameter                                                                                            
                returnVal = BL_Common.Form_Common_Method.Get_NextNumberingSystemForCoupon(Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer), Convert.ToInt32(txtLastImpressionNo.Text == "" ? "0" : txtLastImpressionNo.Text),
                    Convert.ToInt32(txtNoofImressions.Text == "" ? "1" : txtNoofImressions.Text),
                    0, objLogin_Information.ServerDate.Date, out SQL_MyDataSet_Detail_Information, Convert.ToInt32(hdfCustomerID.Value == "" ? "0" : hdfCustomerID.Value),Convert.ToString(cmbTransactionNumber.SelectedItem.Text));
                Session["BarcodeInformationDetails"] = SQL_MyDataSet_Detail_Information;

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
        #endregion.

        protected void chkUsePercentage_Clicked(object sender, EventArgs e)
        {
            if (chkUsePercentage.Checked == true)
            {
                lblDiscountPercentage.Visible = true;
                txtDiscountPercentage.Visible = true;
                lblDiscountPercentage.Font.Bold = true;

                txtDiscountAmt.Text = "";
                txtDiscountAmt.Visible = false;
                lblDiscountAmount.Visible = false;
                lblDiscountAmount.Font.Bold = false;
            }
            else
            {
                lblDiscountPercentage.Visible = false;
                txtDiscountPercentage.Visible = false;
                lblDiscountPercentage.Font.Bold = false;
                txtDiscountPercentage.Text = "";

                txtDiscountAmt.Visible = true;
                lblDiscountAmount.Visible = true;
                lblDiscountAmount.Font.Bold = true;
            }
        }
        protected void grdProductDetail_PreRender(object source, EventArgs e)
        {
            if ((bool)ViewState["Set_Edit_Delete_Column"] == true)
            {
                for (int i = 0; i < grdProductDetail.Items.Count; i++)
                {
                    BL_Common.Grid_Common_Function.Set_Edit_Delete_Column(grdProductDetail, (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[0], pconst_grdProductDetail_Edit, pconst_grdProductDetail_Delete, i);
                }

                ViewState["Set_Edit_Delete_Column"] = false;
            }

        }
        protected void grdProductDetail_NeedDataSource(object source, GridNeedDataSourceEventArgs e)
        {
            if (e.RebindReason == GridRebindReason.ExplicitRebind)
            {
                grdProductDetail.DataSource = (Session["Admin_TProductCorrection_Detail_DataSet"] as DataSet).Tables[0];
            }
        }

        protected void grdProductDetail_ItemCreated(object sender, GridItemEventArgs e)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;
                Session["grdProductDetail_Row"] = e;
                ((e.Item as GridEditableItem)[pconst_grdProductDetail_ProductCode].Controls[0] as TextBox).AutoPostBack = true;
                ((e.Item as GridEditableItem)[pconst_grdProductDetail_ProductCode].Controls[0] as TextBox).TextChanged += new EventHandler(txtProductCode_TextChanged);
                BL_Common.Form_Common_Method.Open_Search_Component_OR_Link_Window(Session, "", BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, ((e.Item as GridEditableItem)[pconst_grdProductDetail_ProductCode].Controls[0] as TextBox), HttpUtility.UrlEncode(pconst_grdProductDetail_ProductCode.ToString()), hdfSearchComponent.ID, hdfSearchComponent.ID, e.Item.ItemIndex, grdProductDetail.ID);

            }
        }

        protected void grdProductDetail_ItemDataBound(object sender, GridItemEventArgs e)
        {
            BL_Common.Grid_Common_Function.Set_Grid_Column_Width(grdProductDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning);
            BL_Common.Grid_Common_Function.Set_Grid_Column_For_MultiLanguage(Session, grdProductDetail, e);

            if (e.Item is GridEditableItem && e.Item.IsInEditMode)
            {
                GridEditableItem item = (GridEditableItem)e.Item;

                (item[pconst_grdProductDetail_Product].Controls[0] as TextBox).BorderStyle = BorderStyle.None;
                (item[pconst_grdProductDetail_Product].Controls[0] as TextBox).ReadOnly = true;
                BL_Common.Grid_Common_Function.Set_Grid_Column_Attribute(ajxmngr, grdProductDetail, e, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (item[pconst_grdProductDetail_ProductCode].Controls[0] as TextBox), (item[pconst_grdProductDetail_Remarks].Controls[0] as TextBox));

            }
        }

        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            GridEditableItem varGridEditableItem = (sender as TextBox).NamingContainer as GridEditableItem;
            DataRow My_DataRow;
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);
            string[] varSearchComponent_Grid = hdfSearchComponent.Value.Split(new Char[] { ',' });

            Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct, (sender as TextBox).Text.ToString(), false, Convert.ToBoolean(ViewState["SearchComponentButtonClicked"]), HttpUtility.UrlEncode(pconst_grdProductDetail_ProductCode.ToString()), out My_DataRow);

            ViewState["SearchComponentButtonClicked"] = false;

            (varGridEditableItem[pconst_grdProductDetail_ProductID].Controls[0] as RadNumericTextBox).Text = My_DataRow["ID"].ToString();
            (varGridEditableItem[pconst_grdProductDetail_ProductCode].Controls[0] as TextBox).Text = My_DataRow["Code"].ToString();
            (varGridEditableItem[pconst_grdProductDetail_Product].Controls[0] as TextBox).Text = My_DataRow["Description"].ToString();

            if (My_DataRow["ID"].ToString() == "")
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProductDetail_ProductCode].Controls[0] as TextBox));
            }
            else
            {
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, (varGridEditableItem[pconst_grdProductDetail_Remarks].Controls[0] as TextBox));
            }

        }
        protected void grdProductDetail_ItemCommand(object source, GridCommandEventArgs e)
        {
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
                Session["Admin_TProductCorrection_Detail_DataSet"] = null;
                Session["Admin_TProductCorrection_Detail_DataSet"] = (Session["Admin_TProductCorrection_Detail_DataSet_Original"] as DataSet).Copy();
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
                    if ((grdProductDetail.EditItems.Count != 0) || (grdProductDetail.MasterTableView.IsItemInserted == true))
                    {
                        e.Canceled = true;
                    }
                }
            }

        }
        private void Update_Single_Row_In_Dataset(GridCommandEventArgs e)
        {
            DataSet SQL_MyDataSet_Detail_Information = new DataSet();
            try
            {
                if (e.Item is GridEditableItem && e.Item.IsInEditMode)
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Admin_TProductCorrection_Detail_DataSet"];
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
                        Display_Message_For_Compulsary_Column(varCompulsary_Column_UniqueName, e.Item.ItemIndex);
                        e.Canceled = true;
                    }
                    else
                    {
                        if (e.Canceled == false)
                        {
                            if (e.Item.OwnerTableView.IsItemInserted)
                            {
                                DataSet_Row[pconst_grdProductDetail_Delete] = false;
                                SQL_MyDataSet_Detail_Information.Tables[0].Rows.Add(DataSet_Row);

                                Session["Admin_TProductCorrection_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            else
                            {
                                DataSet_Row[pconst_grdProductDetail_Edit] = true;
                                Session["Admin_TProductCorrection_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                            }
                            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Add New", "AddNewItem( " + e.Item.ItemIndex + ", " + grdProductDetail.Items.Count + " );", true);
                            ViewState["Detail_Info_Changed"] = true;
                        }
                    }
                }
                else
                {
                    SQL_MyDataSet_Detail_Information = (DataSet)Session["Admin_TProductCorrection_Detail_DataSet"];
                    SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductDetail_Delete] = !Convert.ToBoolean(SQL_MyDataSet_Detail_Information.Tables[0].Rows[e.Item.ItemIndex][pconst_grdProductDetail_Delete]);
                    Session["Admin_TProductCorrection_Detail_DataSet"] = SQL_MyDataSet_Detail_Information;
                }
            }
            catch (Exception ex)
            {
                e.Canceled = true;
                ajxmngr.Alert(ex.Message);
            }
            finally
            {
                SQL_MyDataSet_Detail_Information = null;
            }
        }
        private void Display_Message_For_Compulsary_Column(string varColumnUniqueName, int varItemIndex)
        {
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);

            try
            {
                if (varColumnUniqueName == pconst_grdProductDetail_ProductID)
                {
                    ajxmngr.Alert("Please Provide Product.");
                    BL_Common.Grid_Common_Function.Set_Focus_New(false, ajxmngr, grdProductDetail, varItemIndex, pconst_grdProductDetail_ProductCode, false);
                }
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
                throw ex;
            }
            finally
            {
                objLogin_Information = null;
            }
        }
        protected void btnSearchComponent_Click(object sender, EventArgs e)
        {
            if (hdfSearchComponent.Value != "")
            {
                string[] varGridSearchComponent = hdfSearchComponent.Value.Split(new Char[] { ',' });
                if (Convert.ToInt16(varGridSearchComponent[1] == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : varGridSearchComponent[1]) == Convert.ToInt16(BL_Common.Common.Enum_SoftwareSubComponent.PP_MProduct))
                {
                    ViewState["SearchComponentButtonClicked"] = true;
                    GridItemEventArgs e1 = (GridItemEventArgs)Session["grdProductDetail_Row"];
                    txtProductCode_TextChanged(((e1.Item as GridEditableItem)[pconst_grdProductDetail_ProductCode].Controls[0] as TextBox), e);
                }
            }
        }
        protected void imgbtnCustomerCode_click(object sender, EventArgs e)
        {
            ViewState["ImageButtonClicked"] = true;
            txtCustomerCode_TextChanged(sender, e);
        }
        protected void txtCustomerCode_TextChanged(object sender, EventArgs e)
        {
            if (hdfOrganizationUnit.Value != "")
            {
                DataRow My_DataRow;
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session[BL_Common.Common.Const_Login_Information_Session] as BL_Common.Login_Information);
                Search.Quick_Search1(Session, (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages], ajxmngr, (short)BL_Common.Common.Enum_SoftwareComponent.Production_Planning, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer_QuickSearch, txtCustomerCode.Text.Trim(), false, Convert.ToBoolean(ViewState["ImageButtonClicked"]), txtCustomerCode.ID, out My_DataRow, (short)BL_Common.Common.Enum_SoftwareSubComponent.PP_MCustomer, objLogin_Information.OrganizationLanguageID, objLogin_Information.LoginLanguageID, objLogin_Information.LoginCompanyID, Convert.ToInt32(hdfOrganizationUnit.Value == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : hdfOrganizationUnit.Value), objLogin_Information.LoginUserID, txtCustomerCode.Text.Trim(), false, false, true, 0, 0, (byte)BL_Common.Common.Enum_Auto_sd_natureofbusiness.Trader_Sale);
                
                ViewState["ImageButtonClicked"] = false;

                if (My_DataRow["ID"].ToString() != "")
                {
                    if (hdfCustomerID.Value == "" && My_DataRow["ID"].ToString() != "")
                    {
                        
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTransactionNumber, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, My_DataRow["ID"].ToString(), 0);
                    }
                    else if (Convert.ToInt32(hdfCustomerID.Value) != Convert.ToInt32(My_DataRow["ID"].ToString()))
                    {
                        cmbTransactionNumber.Items.Clear();
                        txtAmount.Text = "";
                        txtTransactionDate.Text = "";
                        
                        BL_Common.Form_Common_Method.Combo_Fill(Session, cmbTransactionNumber, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.RM_ACC_TCustomerDirectInvoice, BL_Common.Common.Enum_ComboListType.Clt_Boundid, My_DataRow["ID"].ToString(), 0);
                    }
                    else if(hdfCustomerID.Value != "" && My_DataRow["ID"].ToString() == "")
                    {
                        
                        cmbTransactionNumber.Items.Clear();
                        txtAmount.Text = "";
                        txtTransactionDate.Text = "";
                        
                    }
                }

                hdfCustomerID.Value = My_DataRow["ID"].ToString();
                txtCustomerCode.Text = My_DataRow["Code"].ToString();
                txtCustomerDescription.Text = My_DataRow["Description"].ToString();            

                if (hdfCustomerID.Value == "")
                {
                    cmbTransactionNumber.Items.Clear();
                    txtAmount.Text = "";
                    txtTransactionDate.Text = "";
                    //cmbTransactionNumber.SelectedValue = "0";
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtCustomerCode);                   
                }
                else
                {
                    getLastTransactionNo();
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtNoofImressions);
                }
               

            }
            else
            {
                txtCustomerCode.Text = "";
                ajxmngr.Alert("Please Provide Organization Unit");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, txtOrganizationUnitCode);
            }
        }

        protected void chkIsCustomerMandatory_CheckedChanged(object sender, EventArgs e)
        {
            lblCustomerCode.Font.Bold = chkIsCustomerMandatory.Checked;
            txtCustomerCode.Enabled = chkIsCustomerMandatory.Checked;
            txtCustomerDescription.Enabled = chkIsCustomerMandatory.Checked;
            //rqfvModule.Visible = chkIsCustomerMandatory.Checked;
            //rqfvModule.Enabled = chkIsCustomerMandatory.Checked;
            if (hdfCustomerID.Value != "")
            {
                hdfCustomerID.Value = "";
                txtCustomerCode.Text = "";
                txtCustomerDescription.Text = "";
                txtLastImpressionInvoiceNo.Text = "";
                if ((Session["BarcodeInformationDetails"] as DataSet).Tables[0].Rows.Count != 0)
                {
                    (Session["BarcodeInformationDetails"] as DataSet).Tables[0].Rows.Clear();
                    (Session["BarcodeInformationDetails"] as DataSet).AcceptChanges();
                    grdBarcodeInformation.DataSource = (DataSet)Session["BarcodeInformationDetails"];
                    grdBarcodeInformation.Rebind();
                }
            }
        }

        protected void btnSyncInvoice_Click(object sender, EventArgs e)
        {
            try
            {
                long ViewID = 387070000063313960;
                var client = new RestClient(Convert.ToString(ConfigurationManager.AppSettings["API_URL"]) + "/Analytics/ViewData");
                client.Timeout = -1;
                var request = new RestRequest(Method.POST);
                request.AddHeader("postman-token", "6c934297-79cb-766a-0bc2-bd1ce60840f6");
                request.AddHeader("cache-control", "no-cache");
                request.AddHeader("Content-Type", "application/json");
                var body = @"{""ViewID"":" + Convert.ToInt64(ViewID) + @"}";
                request.AddParameter("application/json", body, ParameterType.RequestBody);
                IRestResponse response = client.Execute(request);

                ajxmngr.Alert("Invoice synced successfully");
            }
            catch (Exception ex)
            {
                ajxmngr.Alert(ex.Message);
            }
        }
    }
}

using System;
using System.Web.UI;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace DentaSoft.Production
{
    public partial class pg_pp_TCustomerInvoice_OtherInformation : System.Web.UI.Page
    {
        WS_DentaSoft.WS_ProductionPlanning objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();

        const byte pconstDataSet_Table_CustomerInvoice_OtherInfo = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!Page.IsPostBack)
            {
                try
                {
                    BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                    objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                    ViewState["TransactionNumber"] = Request.QueryString["TransactionNumber"].ToString();
                    ViewState["CustomerInvoiceID"] = Request.QueryString["CustomerInvoiceID"].ToString();
                    ViewState["ReferenceID"] = Request.QueryString["ReferenceID"].ToString();
                    ViewState["CustomerBranchID"] = Request.QueryString["CustomerBranchID"].ToString();

                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCountryOriginGoods, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Country, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbCountryFinalDestination, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_Common_Country, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbDelivery, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Delivery, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPort, BL_Common.Common.Enum_SoftwareComponent.Auto_Tables, BL_Common.Common.Enum_SoftwareSubComponent.Auto_mm_Port, BL_Common.Common.Enum_ComboListType.Clt_Boundid, objLogin_Information.LoginLanguageID, true);
                    BL_Common.Form_Common_Method.Combo_Fill(Session, cmbPayment, BL_Common.Common.Enum_SoftwareComponent.Production_Planning, BL_Common.Common.Enum_SoftwareSubComponent.FI_ACC_MPayTerm, BL_Common.Common.Enum_ComboListType.Clt_Boundid);

                    cmbCountryOriginGoods.SelectedValue = "1"; //For India
                    cmbDelivery.SelectedValue = "1"; //C & F
                    cmbPort.SelectedValue = "1"; //Sahara Airport, Mumbai
                    dtpExpiryDate.Text = "N.A";
                    cmbPayment.SelectedValue = "5"; //100% Advance Payment

                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCountryOriginGoods);

                    lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_ScreenReadyForInsertNew]["Description"].ToString();
                    btnrdwinClose.Text= (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Confirmation_For_Exit]["Description"].ToString();

                    SetValueFromDataSet();
                }
                catch(Exception ex)
                {
                    ajxmngr.Alert(ex.Message);
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if(Page.IsValid)
            {
                objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
                BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
                objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

                int InfoID, SSCID, CustomerInvoiceID, ReferenceID, OriginCountryID, DestinationCountryID, CreatedbyID, ModifyByID;
                string DeliveryTerms, PaymentTerms, PortOfLoading, PortOfDischarge, FinalDestination, MarksAndNos, TotalPkgs,
                    LotNo, ExpiryDate, NetWeight, GrossWeight, UOM, ConsigneeName, ConsigneeAddress, ConsigneeContactNo, NotifyPartyName,
                    NotifyPartyAddress, NotifyPartyContactNo, BenBankName, BenName, BenAccountNo, BenSwiftCode, BankAddress,
                    IntBankName, SwiftCode, IntWaybillNo;

                try
                {
                    if (Convert.ToInt32(ViewState["InfoID"]) == 0)
                    {
                        InfoID = 0;
                    }
                    else
                    {
                        InfoID = Convert.ToInt32(ViewState["InfoID"].ToString() == "" ? "0" : ViewState["InfoID"]);
                    }
                    SSCID = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice);
                    CustomerInvoiceID = Convert.ToInt32(ViewState["CustomerInvoiceID"]);
                    ReferenceID = Convert.ToInt32(ViewState["ReferenceID"]);
                   
                    OriginCountryID = Convert.ToInt32(cmbCountryOriginGoods.SelectedValue == "" ? "0" : cmbCountryOriginGoods.SelectedValue);
                    DestinationCountryID = Convert.ToInt32(cmbCountryFinalDestination.SelectedValue == "" ? "0" : cmbCountryFinalDestination.SelectedValue);
                    DeliveryTerms = cmbDelivery.SelectedItem.Text;
                    PaymentTerms = cmbPayment.SelectedItem.Text;
                    PortOfLoading = cmbPort.Text.Trim();
                    PortOfDischarge = txtPortDischarge.Text.Trim();
                    FinalDestination = txtFinalDestation.Text.Trim();
                    MarksAndNos = txtMarksAndNos.Text.Trim();
                    TotalPkgs = txtTotalPkgs.Text.Trim();
                    IntWaybillNo = txtIntWaybillNo.Text.Trim();
                    LotNo = txtLotNo.Text.Trim();
                    ExpiryDate = dtpExpiryDate.Text.Trim();
                    NetWeight = Convert.ToString(txtNetWeight.Text.Trim());
                    GrossWeight = Convert.ToString(txtGrossWeight.Text.Trim());
                    UOM = txtUOM.Text.Trim();
                    
                    ConsigneeName = txtNameConsignee.Text.Trim();
                    ConsigneeAddress = txtAddressConsignee.Text.Trim();                   
                    ConsigneeContactNo = txtContactNoConsignee.Text.Trim();
                    NotifyPartyName = txtNameNotifyParty.Text.Trim();
                    NotifyPartyAddress = txtAddressNotifyParty.Text.Trim();                    
                    NotifyPartyContactNo = txtContactNoNotifyParty.Text.Trim();

                    BenBankName = txtBenBankName.Text.Trim();
                    BenName = txtBenName.Text.Trim();
                    BenAccountNo = txtBenAccountNo.Text.Trim();
                    BenSwiftCode = txtBenSwiftCode.Text.Trim();
                    BankAddress = txtBankAddress.Text.Trim();
                    IntBankName = txtIntBankName.Text.Trim();
                    SwiftCode = txtSwiftCode.Text.Trim();

                    CreatedbyID = objLogin_Information.LoginUserID;
                    ModifyByID = objLogin_Information.LoginUserID;

                    var result = objWS_ProductionPlanning.PP_TCustomerInvoice_OtherInfo_Insert(InfoID, SSCID, CustomerInvoiceID, ReferenceID, OriginCountryID, DestinationCountryID,
                        DeliveryTerms, PaymentTerms, PortOfLoading, PortOfDischarge, MarksAndNos, LotNo,
                     NetWeight, GrossWeight, ExpiryDate, FinalDestination, TotalPkgs, IntWaybillNo, UOM, ConsigneeName, ConsigneeAddress, ConsigneeContactNo, NotifyPartyName,
                    NotifyPartyAddress, NotifyPartyContactNo, BenBankName, BenName, BenAccountNo, BenSwiftCode, BankAddress,
                    IntBankName, SwiftCode, CreatedbyID, ModifyByID);

                    if (result == "")
                    {
                        lblMessage.Text = (Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Successfully]["Description"].ToString();
                        SetValueFromDataSet();
                    }

                    else
                    {
                        ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                        BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                    }
                }
                catch (Exception ex)
                {
                    ajxmngr.Alert((Session[BL_Common.Common.Const_Application_Initial_Information] as DataSet).Tables[BL_Common.Common.Const_DataSet_Table_CommonErrorMessages].Rows[(byte)BL_Common.Error_Message.Enum_Common_ErrorMessage.Common_Err_Msg_Record_Saved_Fail]["Description"].ToString());
                    BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnSave);
                }
                finally
                {
                    objWS_ProductionPlanning = null;
                }
            }
        }

        protected void ajxmnger_AjaxRequest(object sender, Telerik.Web.UI.AjaxRequestEventArgs e)
        {

        }

        protected void btnrdwinClose_Click(object sender, EventArgs e)
        {

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                Clear_Page_Control();
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCountryOriginGoods);
            }
            catch (Exception ex) 
            {
                ajxmngr.Alert(ex.Message);
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, btnClear);
            }

        }

        private void Clear_Page_Control()
        {
            cmbPayment.SelectedValue = "0";

            cmbCountryOriginGoods.SelectedValue = "0";
            cmbCountryFinalDestination.SelectedValue = "0";
            cmbDelivery.SelectedItem.Text = "";
            cmbDelivery.SelectedValue = "0";            
            cmbPort.SelectedValue = "0";
            txtPortDischarge.Text = "";
            txtFinalDestation.Text = "";
            txtMarksAndNos.Text = "";
            txtTotalPkgs.Text = "";
            txtIntWaybillNo.Text = "";
            txtLotNo.Text = "";            
            dtpExpiryDate.Text = "";
            txtNetWeight.Text = "";
            txtGrossWeight.Text = "";
            txtUOM.Text = "";

            txtNameConsignee.Text = "";
            txtAddressConsignee.Text = "";            
            txtContactNoConsignee.Text = "";

            txtNameNotifyParty.Text = "";
            txtAddressNotifyParty.Text = "";            
            txtContactNoNotifyParty.Text = "";

            txtBenBankName.Text = "";
            txtBenName.Text = "";
            txtBankAddress.Text = "";
            txtBenAccountNo.Text = "";
            txtBenSwiftCode.Text = "";
            txtIntBankName.Text = "";
            txtSwiftCode.Text = "";


        }

        protected void SetValueFromDataSet()
        {
            objWS_ProductionPlanning = new WS_DentaSoft.WS_ProductionPlanning();
            BL_Common.Login_Information objLogin_Information = new BL_Common.Login_Information();
            objLogin_Information = (Session["Login_Information"] as BL_Common.Login_Information);

            DataSet SQL_MyDataSet_Detail_Information = new DataSet();

            txtTransactionNumber.Text = ViewState["TransactionNumber"].ToString();

            int CustomerInvoiceID = Convert.ToInt32(ViewState["CustomerInvoiceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerInvoiceID"].ToString());
            int ReferenceID = Convert.ToInt32(ViewState["ReferenceID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["ReferenceID"].ToString());
            int CustomerBranchID = Convert.ToInt32(ViewState["CustomerBranchID"].ToString() == "" ? BL_Common.Common.Const_Zero_Value_In_String_DataType : ViewState["CustomerBranchID"].ToString());
            int SSCID = Convert.ToInt32(BL_Common.Common.Enum_SoftwareSubComponent.PP_TCustomerInvoice);

            SQL_MyDataSet_Detail_Information = objWS_ProductionPlanning.PP_TCustomerInvoice_OtherInfo_Search(CustomerInvoiceID, ReferenceID, CustomerBranchID, SSCID);

            if (SQL_MyDataSet_Detail_Information.Tables[0].Rows.Count!=0)
            {
                ViewState["InfoID"] = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["InfoID"].ToString();
                hdnInfoID.Value = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["InfoID"].ToString();

                cmbCountryOriginGoods.SelectedValue = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["OriginCountryID"].ToString();
                cmbCountryFinalDestination.SelectedValue = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["DestinationCountryID"].ToString();
                cmbDelivery.SelectedValue = cmbDelivery.Items.FindItemByText(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["DeliveryTerms"].ToString()).Value;
                cmbPayment.SelectedValue = cmbPayment.Items.FindItemByText(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["PaymentTerms"].ToString()).Value;

                cmbPort.SelectedValue = cmbPort.Items.FindItemByText(SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["PortOfLoading"].ToString()).Value;
                txtPortDischarge.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["PortOfDischarge"].ToString();
                txtMarksAndNos.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["MarksAndNos"].ToString();
                txtLotNo.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["LotNo"].ToString();
                
                dtpExpiryDate.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["ExpiryDate"].ToString();
                txtFinalDestation.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["FinalDestination"].ToString();
                txtTotalPkgs.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["TotalPkgs"].ToString();
                txtIntWaybillNo.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["IntWaybillNo"].ToString();
                txtUOM.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["UOM"].ToString();
                txtNetWeight.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["NetWeight"].ToString();
                txtGrossWeight.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["GrossWeight"].ToString();
           
                txtNameConsignee.Text= SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["ConsigneeName"].ToString();
                txtAddressConsignee.Text= SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["ConsigneeAddress"].ToString();
                txtContactNoConsignee.Text= SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["ConsigneeContactNo"].ToString();
                txtNameNotifyParty.Text= SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["NotifyPartyName"].ToString();
                txtAddressNotifyParty.Text= SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["NotifyPartyAddress"].ToString();
                txtContactNoNotifyParty.Text= SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["NotifyPartyContactNo"].ToString();
               
                
                txtBenBankName.Text= SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["BeneficiaryBankName"].ToString();
                txtBenName.Text= SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["BeneficiaryName"].ToString();
                txtBenAccountNo.Text= SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["BeneficiaryAccountNo"].ToString();
                txtBenSwiftCode.Text= SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["BeneficiarySwiftCode"].ToString();
                txtBankAddress.Text= SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["BankAddress"].ToString();
                txtIntBankName.Text= SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["IntermediaryBankName"].ToString();
                txtSwiftCode.Text= SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["SwiftCode"].ToString();


                lblCreatedBy.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["CreatedbyID"].ToString();
                lblCreationDate.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["CreationDate"].ToString();
                lblModifyBy.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["ModifyByID"].ToString();
                lblModificationDate.Text = SQL_MyDataSet_Detail_Information.Tables[pconstDataSet_Table_CustomerInvoice_OtherInfo].Rows[0]["ModificationDate"].ToString();

            }
            else if (SQL_MyDataSet_Detail_Information.Tables[1].Rows.Count!=0)
            {
                txtNameConsignee.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["CustomerName"].ToString();
                txtAddressConsignee.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["FullAddress"].ToString();
                txtContactNoConsignee.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["MobileNumber"].ToString();
                 
                txtNameNotifyParty.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["CustomerName"].ToString();
                txtAddressNotifyParty.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["FullAddress"].ToString();
                txtContactNoNotifyParty.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["MobileNumber"].ToString();

                txtBenBankName.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["BeneficiaryBankName"].ToString();
                txtBenName.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["BeneficiaryName"].ToString();
                txtBenAccountNo.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["BeneficiaryAccountNo"].ToString();
                txtBenSwiftCode.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["BeneficiarySwiftCode"].ToString();
                txtBankAddress.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["BankAddress"].ToString();
                txtIntBankName.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["IntermediaryBankName"].ToString();
                txtSwiftCode.Text = SQL_MyDataSet_Detail_Information.Tables[1].Rows[0]["SwiftCode"].ToString();

            }
            else
            {
                SQL_MyDataSet_Detail_Information = null;
                ajxmngr.Alert("No Other Information Found For This Invoice.");
                BL_Common.Form_Common_Method.Set_Focus_Control(ajxmngr, cmbCountryOriginGoods);
            }
        }

        protected void btnCopyConsignee_Click(object sender, EventArgs e)
        {
            txtNameNotifyParty.Text = txtNameConsignee.Text.Trim();
            txtAddressNotifyParty.Text = txtAddressConsignee.Text.Trim();            
            txtContactNoNotifyParty.Text = txtContactNoConsignee.Text.Trim();
        }
    }
}

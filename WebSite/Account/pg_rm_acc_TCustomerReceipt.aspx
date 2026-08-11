<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rm_acc_TCustomerReceipt.aspx.cs" Inherits="DentaSoft.Account.pg_rm_acc_TCustomerReceipt" Theme="MetaCubeSkin" StylesheetTheme ="FinanceSkin" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title></title>

    <script type="text/javascript" src="/scripts/collapsible_div.js"></script>
    <script type="text/javascript" src="../Scripts/Script.js" ></script>
        

</head>
<body >
    <form id="frmCustomerReceipt" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    
    <telerik:RadAjaxLoadingPanel ID="ajxLoadingpanel" runat="server" Transparency="10">
    </telerik:RadAjaxLoadingPanel>
    
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" DefaultLoadingPanelID="ajxLoadingpanel"> 
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="grdOtherAdjustment"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                    <telerik:AjaxUpdatedControl ControlID="grdOtherAdjustment"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <%--<telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            
            <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                    <telerik:AjaxUpdatedControl ControlID="grdOtherAdjustment"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="btnSearch_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
           <%-- <telerik:AjaxSetting AjaxControlID="btnDelete_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            
            <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            
            <telerik:AjaxSetting AjaxControlID="cmbReceiptCategory">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="cmbNumberingType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerReceiptInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="txtReceiptTypeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
        
            <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="cmbPayCurrency">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="cmbPaymentRoute">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="cmbPayMode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
            <telerik:AjaxSetting AjaxControlID="txtBankCashCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPaymentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlInstrumentInformation"/>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage"/>
                </UpdatedControls>
            </telerik:AjaxSetting>
            
        </AjaxSettings>
        
    </telerik:RadAjaxManager>
         
         <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="CUSTOMER RECEIPT"
                        SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton_Top" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious_Top" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord_Top" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount" OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true"
                            DataType="System.Int32">
                            
                                
                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label2" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord_Top" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext_Top" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo_Top" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton_Top" runat="server">
                        <asp:ImageButton ID="imgbtnLanguageSetting_Top" runat="server" ImageUrl="../Image/language.bmp"
                                    />            
                        <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" SkinID="Finance_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        <asp:Button ID="btnSearch_Top" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" SkinID="Finance_Operation_Button" CommandName="Search" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnSaveAndAuthorize_Top" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            Width="87px" SkinID="Finance_Operation_Button" CommandName="SaveAndAuthorize" OnClick="btnSaveAndAuthorize_Click"/>
                        <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            SkinID="Finance_Operation_Button" ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                            CommandName="Save" />
                       <%-- <asp:Button ID="btnDelete_Top" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" OnClick="btnDelete_Click" CommandName="Delete" />--%>
                        <asp:Button ID="btnClear_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" OnClick="btnClear_Click" CommandName="Clear" />
                        <%--<asp:Button ID="btnExit_Top" runat="server" Text="Exit" CssClass="Operation_Button" Width="45px"
                            SkinID="Finance_Operation_Button" CommandName="Exit" OnClick="btnExit_Click" />--%>
                            </asp:Panel>
                </td>
            </tr>
        </table>      
        
            <div class="Control_Holder_Head"> 
            <div class="Control_Holder"> 
                <asp:Panel ID="pnlCustomerReceiptInformation" runat="server">
                <table class="PanelTable" >
                    <tr>
                        <td class="TD1"></td>
                        <td class="TD2"></td>
                        <td class="TD3"></td>
                        <td class="TD4"></td>
                        <td class="TD5"></td>
                        <td class="TD6"></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCompanyCode" runat="server" Text="Company" ></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCompanyCode" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCompanyDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                    
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Finance_Combo"></telerik:RadComboBox> 
                            <asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
                                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    
                    <tr>
                        <td>
                            <asp:Label ID="lblReceiptCategory" runat="server" Text="Receipt category" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbReceiptCategory" runat="server" SkinID="Finance_Combo" AutoPostBack="True" OnSelectedIndexChanged="cmbReceiptCategory_SelectedIndexChanged"></telerik:RadComboBox> 
                            <asp:RequiredFieldValidator ID="rqfvReceiptCategory" runat="server" ControlToValidate="cmbReceiptCategory"
                            Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        
                        <td>
                            <asp:Label ID="lblNumberingType" runat="server" Text="Numbering type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbNumberingType" runat="server" SkinID="Finance_Combo"
                                AutoPostBack="True" OnSelectedIndexChanged="cmbNumberingType_SelectedIndexChanged">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvNumberingType" runat="server" ControlToValidate="cmbNumberingType"
                                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtNumberingDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomerReceiptNumber" runat="server" Text="Receipt number" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerReceiptNumber" runat="server" SkinID="Finance_Text_Mid"></telerik:RadTextBox> 
                            <asp:ImageButton ID="imgbtnCustomerReceiptNumber" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:RequiredFieldValidator ID="rqfvCustomerReceiptNumber" runat="server" ControlToValidate="txtCustomerReceiptNumber"
                                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblReceiptDate" runat="server" Text="Receipt date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpReceiptDate" runat="server" SkinID="Finance_DTP"></telerik:RadDatePicker> 
                            <asp:RequiredFieldValidator ID="rqfvReceiptDate" runat="server" ControlToValidate="dtpReceiptDate"
                                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    
                    <tr>
                        <td>
                            <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Reference entry no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReferenceEntryNumber" runat="server" SkinID="Finance_Text_Mid">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpEntryDate" runat="server" SkinID="Finance_DTP">
                            </telerik:RadDatePicker>
                            <asp:RequiredFieldValidator ID="rqfvEntryDate" runat="server" ControlToValidate="dtpEntryDate"
                                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblRefDocDate" runat="server" Text="Reference doc. date" ></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpRefDocDate" runat="server" SkinID="Finance_DTP">
                            </telerik:RadDatePicker>
                        </td>
                    </tr>
                    </table>
                    </asp:Panel>
                    </div>
                </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader2" runat="server" Text="Payment Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <asp:Panel ID="pnlPaymentInformation" runat="server">
			        <table class ="PanelTable">
			            <tr>
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                        </tr>
                        
                         <tr>
                            <td>
                                <asp:Label ID="lblReceiptTypeCode" runat="server" Text="Receipt type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtReceiptTypeCode" runat="server" SkinID="Finance_Text_Mid" AutoPostBack="True"
                                    OnTextChanged="txtReceiptTypeCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnReceiptTypeCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtReceiptTypeDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfReceiptTypeID" runat="server" />
                            </td>
			            </tr>
			            
			            <tr>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Finance_Text_Mid" AutoPostBack="True"
                                    OnTextChanged="txtCustomerCode_TextChanged" >
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                                <asp:RequiredFieldValidator ID="rqvfCustomerCode" runat="server" ControlToValidate="txtCustomerCode"
                                    Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" ></asp:RequiredFieldValidator>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                            </td>
                            
			            </tr>
			            
			            <tr>
			                <td >
			                    <asp:Label ID="lblPayCurrency" runat="server" Text="Receipt currency" SkinID="RequiredField"></asp:Label>
			                </td>
			                <td>
			                    <telerik:RadComboBox ID="cmbPayCurrency" runat="server" SkinID="Finance_Combo" AutoPostBack="True" OnSelectedIndexChanged="cmbPayCurrency_SelectedIndexChanged"></telerik:RadComboBox> 
			                    <asp:RequiredFieldValidator ID="rqfvCurrency" runat="server" ControlToValidate="cmbPayCurrency"
                                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
			                </td>
			                
			                <td >
                                <asp:Label ID="lblExchangeRate" runat="server" Text="Exchange rate" SkinID="RequiredField"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadNumericTextBox ID="txtExchangeRate" runat="server" SkinID="Finance_Text_Mid" MinValue="1" NumberFormat-DecimalDigits="4"></telerik:RadNumericTextBox>
                                
                                <asp:RequiredFieldValidator ID="rqfvExchangeRate" runat="server" ControlToValidate="txtExchangeRate"
                                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                            
                            <td>
                                <asp:Label ID="lblReceiptAmount" runat="server" Text="Receipt amount" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtReceiptAmount" runat="server" SkinID="Finance_Text_Mid" MinValue="1" ></telerik:RadNumericTextBox> 
                                <asp:RequiredFieldValidator ID="rqfvReceiptAmount" runat="server" ControlToValidate="txtReceiptAmount"
                                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblPaymentRoute" runat="server" Text="Receipt route" SkinID="RequiredField" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPaymentRoute" runat="server" SkinID="Finance_Combo" AutoPostBack="True" OnSelectedIndexChanged="cmbPaymentRoute_SelectedIndexChanged"></telerik:RadComboBox> 
                                <asp:RequiredFieldValidator ID="rqfvPaymentRoute" runat="server" ControlToValidate="cmbPaymentRoute"
                                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                            <td >
                                <asp:Label ID="lblBankCash" runat="server" Text="Bank / Cash " SkinID="RequiredField"></asp:Label>
                             </td>
                            <td>
                                <telerik:RadTextBox ID="txtBankCashCode" runat="server" SkinID="Finance_Text_Mid" AutoPostBack="True"
                                    OnTextChanged="txtBankCashCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnBankCashCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                                <asp:RequiredFieldValidator ID="rqfvBankCashCode" runat="server" ControlToValidate="txtBankCashCode"
                                    Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtBankCashDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfBankCashID" runat="server" />
                            </td>
                            
                        </tr>
                        <tr>
                            <td >
                                <asp:Label ID="lblAccountCode" runat="server" Text="Account code" ></asp:Label>
                             </td>
                            <td>
                                <telerik:RadTextBox ID="txtAccountCode" runat="server" SkinID="Finance_Text_ReadOnly_Mid">
                                </telerik:RadTextBox>
                            </td>
                            <td >
                                <asp:Label ID="lblAccountName" runat="server" Text="Account name" ></asp:Label>
                             </td>
                            <td>
                                <telerik:RadTextBox ID="txtAccountName" runat="server" SkinID="Finance_Text_ReadOnly_Mid">
                                </telerik:RadTextBox>
                            </td>
                            
                            <td >
                                <asp:Label ID="lblPayMode" runat="server" Text="Receipt mode" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbPayMode" runat="server" SkinID="Finance_Combo" OnSelectedIndexChanged="cmbPayMode_SelectedIndexChanged" AutoPostBack="true"></telerik:RadComboBox>
                                <asp:RequiredFieldValidator ID="rqfvPayMode" runat="server" ControlToValidate="cmbPayMode"
                                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator> 
                            </td>
                        </tr>
                        <tr>    
                            <td>
                                <asp:Label ID="lblPostingDate" runat="server" Text="Posting date" ></asp:Label>
                            </td>
                            <td >
                                <telerik:RadDatePicker ID="dtpPostingDate" runat="server" SkinID="Finance_DTP"></telerik:RadDatePicker> 
                                <asp:RequiredFieldValidator ID="rqfvPostingDate" runat="server" ControlToValidate="dtpPostingDate"
                                    Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                                
                            <td  valign="top">
                                <asp:Label ID="lblParticulars" runat="server" Text="Particulars"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtParticulars" runat="server" SkinID="Finance_Text_Max" ></telerik:RadTextBox>  
                            </td>
                        </tr>
                    </table>
                    </asp:Panel>
                </div>
            </div>
            
            
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblInstrumentInformation" runat="server" Text="Instrument Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
                    <asp:Panel ID="pnlInstrumentInformation" runat="server" >
			        
			         <table class ="PanelTable">
			            <tr>
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                        </tr>
                        
                        <tr>
                            <td>
                                <asp:Label ID="lblInstrumentNumber" runat="server" Text="Instrument number"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadTextBox ID="txtInstrumentNumber" runat="server" SkinID="Finance_Text_Mid" ></telerik:RadTextBox>
                                
                                <asp:RequiredFieldValidator ID="rqfvInstrumentNumber" runat="server" ControlToValidate="txtInstrumentNumber"
                                    Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                            <td>
                                <asp:Label ID="lblInstrumentDate" runat="server" Text="Instrument date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpInstrumentDate" runat="server" SkinID="Finance_DTP"></telerik:RadDatePicker> 
                                
                                <asp:RequiredFieldValidator ID="rqfvInstrumentDate" runat="server" ControlToValidate="dtpInstrumentDate"
                                    Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>  
                            <td>
                                <asp:Label ID="lblInstrumentAmount" runat="server" Text="Instrument amount"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtInstrumentAmount" runat="server" SkinID="Finance_Text_Mid" MinValue="0" ></telerik:RadNumericTextBox>
                                
                                <asp:RequiredFieldValidator ID="rqfvInstrumentAmount" runat="server" ControlToValidate="txtInstrumentAmount"
                                    Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblMICRNo" runat="server" Text="MICR no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtMICRNo" runat="server" SkinID="Finance_Text_Mid" ></telerik:RadTextBox>
                                
                                <asp:RequiredFieldValidator ID="rqfvMICRNo" runat="server" ControlToValidate="txtMICRNo"
                                    Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                            <td >
                                <asp:Label ID="lblBankName" runat="server" Text="Bank name"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtBankName" runat="server" SkinID="Finance_Text_Mid" ></telerik:RadTextBox>
                                
                                <asp:RequiredFieldValidator ID="rqfvBankName" runat="server" ControlToValidate="txtBankName"
                                    Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                            </td>
                            <td >
                                <asp:Label ID="lblCharges" runat="server" Text="Charges"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtCharges" runat="server" SkinID="Finance_Text_Mid" MinValue="0" ></telerik:RadNumericTextBox>
                            </td>
                        </tr>
                    </table>
                   </asp:Panel>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader3" runat="server" Text="Document Reference" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
			            <tr>
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                        </tr>
                        
                        <tr>
                           <td>
                                <asp:Label ID="lblDebitCompany" runat="server" Text="Debit company" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtDebitCompany" runat="server" SkinID="Finance_Text_Mid">
                                </telerik:RadTextBox>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtDebitCompanyDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td >
                                <asp:Label ID="lblDebitDocumentType" runat="server" Text="Debit doc. type" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbbDebitDocumentType" runat="server" SkinID="Finance_Combo"></telerik:RadComboBox> 
                            </td>
                            <td >
                                <asp:Label ID="lblDebitDocumentCurrency" runat="server" Text="Debit doc. currency"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbDebitDocumentCurrency" runat="server" SkinID="Finance_Combo"></telerik:RadComboBox> 
                            </td>
                        </tr>
                        <tr>
                           <td>
                                <asp:Label ID="lblDocumentNoFromCode" runat="server" Text="Document no. from" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtDocumentNoFromCode" runat="server" SkinID="Finance_Text_Mid">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnDocumentNoFromCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtDocumentNoFromDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                                </telerik:RadTextBox>
                            </td>
                            <td >
                                <asp:Label ID="lblDocumentDateFrom" runat="server" Text="Document date from"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadDatePicker ID="dtpDocumentDateFrom" runat="server" SkinID="Finance_DTP"></telerik:RadDatePicker> 
                            </td>
                        </tr>
                        <tr>
                            
                           <td>
                                <asp:Label ID="lblDocumentNoToCode" runat="server" Text="Document no. to" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtDocumentNoToCode" runat="server" SkinID="Finance_Text_Mid">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnDocumentNoToCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtDocumentNoToDescripion" runat="server" SkinID="Finance_Text_ReadOnly">
                                </telerik:RadTextBox>
                            </td>
                            
                            <td >
                                <asp:Label ID="lblDocumentDateTo" runat="server" Text="Document date to"></asp:Label>
                            </td> 
                            <td>
                                <telerik:RadDatePicker ID="dtpDocumentDateTo" runat="server" SkinID="Finance_DTP"></telerik:RadDatePicker> 
                            </td>
                        </tr>
                        <tr>
                        </tr>
                        <tr>
                            <td>
                            </td>
                            <td></td>
                            <td >
                            </td> 
                            <td >
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Details" CssClass = "Button"/>
                            </td>
                        </tr>
                    </table>
                    <table>
                        <tr>
                            <td >
                                <telerik:RadTabStrip 
                                    ID="RadTabStrip1" 
                                    runat="server" 
                                    MultiPageID ="RadMultiPage1"
                                    >       
                                    <Tabs>
                                        <telerik:RadTab Text="Document Details" PageViewID = "RadPageDocumentDetail" > 
                                        </telerik:RadTab>
                                        <telerik:RadTab Text="Other Adjustments" PageViewID = "RadPageOtherAdjustment"> 
                                        </telerik:RadTab>
                                    </Tabs>                                             
                                </telerik:RadTabStrip >
                                <telerik:RadMultiPage ID="RadMultiPage1" runat="server" Width="900px" BorderStyle="Solid" BorderWidth="1px" ScrollBars="Hidden">
                                    <telerik:RadPageView ID="RadPageDocumentDetail" runat="server" Selected="true">
                                        <table class="PanelTable">
                                            <tr>
                                                <td>
                                                    <telerik:RadGrid 
                                                        ID ="grdDocumentDetails" 
                                                        runat ="server" 
                                                        AutoGenerateColumns="false" 
                                                        AllowPaging = "true" 
                                                        OnNeedDataSource="grdDocumentDetails_NeedDataSource"
                                                        width="880px"
                                                        GridLines="None" 
                                                        PageSize="10" 
                                                        AllowMultiRowSelection="true">
                                                        <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle">
                                                            <Columns>
                                                                <telerik:GridClientSelectColumn ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="30px"/>
                                                                <telerik:GridNumericColumn DataField = "Company" HeaderText="Company" DataType="System.Int64" HeaderStyle-Width="200px"/>
                                                                <telerik:GridBoundColumn DataField = "DocumentType" HeaderText="Document Type" DataType="System.Int16" HeaderStyle-Width="200px"/>
                                                                <telerik:GridBoundColumn DataField = "DocumentNumber" HeaderText="Document Number" DataType="System.Int16" HeaderStyle-Width="200px"/>
                                                                <telerik:GridBoundColumn DataField = "DocumentDate" HeaderText="Document Date" DataType="System.String" HeaderStyle-Width="200px"/>
                                                                <telerik:GridBoundColumn DataField = "DocumentAmount" HeaderText="Document Amount" DataType="System.String" HeaderStyle-Width="200px"/>
                                                                <telerik:GridBoundColumn DataField = "Currency" HeaderText="Currency" DataType="System.Int64" HeaderStyle-Width="200px"/>
                                                                <telerik:GridNumericColumn DataField = "ReceivedAmountInReceiptCurrency" HeaderText="Received Amount In Receipt Currency" DataType="System.Int64" HeaderStyle-Width="250px"/>
                                                                <telerik:GridNumericColumn DataField = "Discount" HeaderText="Discount" DataType="System.Int64" HeaderStyle-Width="200px"/>
                                                                <telerik:GridBoundColumn DataField = "AdjustmentVoucher" HeaderText="Adjustment Voucher" DataType="System.Int16" HeaderStyle-Width="200px"/>
                                                                <telerik:GridNumericColumn DataField = "OutstandingAmount" HeaderText="Outstanding Amount" DataType="System.Int64" HeaderStyle-Width="200px"/>
                                                                <telerik:GridNumericColumn DataField = "TermNo" HeaderText="Term No. / Pay Term" DataType="System.Int64" HeaderStyle-Width="200px"/>
                                                                <telerik:GridNumericColumn DataField = "DueDate" HeaderText="Due Date" DataType="System.Int64" HeaderStyle-Width="200px"/>
                                                                <telerik:GridNumericColumn DataField = "Panelty" HeaderText="Panelty" DataType="System.Int64" HeaderStyle-Width="200px"/>
                                                                <telerik:GridBoundColumn DataField = "CostCenter" HeaderText="Cost Center" DataType="System.Int16" HeaderStyle-Width="250px"/>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings>
                                                            <Scrolling AllowScroll="true" UseStaticHeaders="true"/>
                                                            <Selecting AllowRowSelect="true" UseClientSelectColumnOnly ="true" />
                                                        </ClientSettings>
                                                        <PagerStyle AlwaysVisible="true" />
                                                    </telerik:RadGrid>
                                                </td>
                                            </tr>
                                        </table>
                                    </telerik:RadPageView>
                                    <telerik:RadPageView ID="RadPageOtherAdjustment" runat="server" >
                                        <table class ="PanelTable">
                                            <tr>
                                                <td>
                                                    <telerik:RadGrid 
                                                        ID ="grdOtherAdjustment" 
                                                        runat ="server" 
                                                        AutoGenerateColumns="false" 
                                                        AllowPaging = "true" 
                                                        OnNeedDataSource="grdOtherAdjustment_NeedDataSource"
                                                        width="880px"
                                                        GridLines="None" 
                                                        PageSize="10" 
                                                        AllowMultiRowSelection="true"
                                                        OnPreRender="grdOtherAdjustment_PreRender"
                                                        >
                                                        <MasterTableView Width="100%" HeaderStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Middle"  EditMode="InPlace">
                                                            <Columns>
                                                                <telerik:GridClientSelectColumn ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" HeaderStyle-Width="30px" />
                                                                <telerik:GridBoundColumn DataField = "DocumentNumber" HeaderText="Document Number" DataType="System.Int16" HeaderStyle-Width="200px" />
                                                                <telerik:GridBoundColumn DataField = "ReceiptType" HeaderText="Receipt Type" DataType="System.Int64" HeaderStyle-Width="200px" />
                                                                <%--<telerik:GridDropDownColumn ListTextField="description" DataField = "ReceiptType" HeaderText="Receipt Type" HeaderStyle-Width="200px" DataSourceID="SqlDataSource2" DropDownControlType="DropDownList"/>--%>
                                                                <telerik:GridBoundColumn DataField = "AccountCode" HeaderText="Account Code" DataType="System.Int64" HeaderStyle-Width="200px" />
                                                                <telerik:GridBoundColumn DataField = "DrCr" HeaderText="Dr / Cr" DataType="System.String" HeaderStyle-Width="200px"/>
                                                                <telerik:GridNumericColumn DataField = "Amount" HeaderText="Amount" DataType="System.Int64" HeaderStyle-Width="200px"/>
                                                                <telerik:GridNumericColumn DataField = "AccountDescription" HeaderText="Account Description" DataType="System.Int64" HeaderStyle-Width="200px"/>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings>
                                                            <Scrolling AllowScroll="true" UseStaticHeaders="true"/>
                                                            <Selecting AllowRowSelect="true" UseClientSelectColumnOnly ="true" />
                                                        </ClientSettings>
                                                        <PagerStyle AlwaysVisible="true" />
                                                    </telerik:RadGrid>
                                                </td>
                                            </tr>
                                        </table>
                                    </telerik:RadPageView>
                                </telerik:RadMultiPage>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader4" runat="server" Text="Reversal Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
			             <tr>
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD3"></td>
                            <td class="TD4"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                        </tr>
                        
                        <tr>
                            <td > 
                                <asp:Label ID="lblReversalDocumentNumberCap" runat="server" Text="Reversal doc. no" SkinID="ReadOnlyFieldIndicator"></asp:Label>
                            </td>
                            <td >
                                <telerik:RadTextBox ID="txtReversalDocumentNumber" runat="server" SkinID="Finance_Text_Mid"></telerik:RadTextBox> 
                            </td>
                            <td >
                                <asp:Label ID="lblReversalDocumentDate" runat="server" Text="Reversal doc. date" ></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpReversalDocumentDate" runat="server" SkinID="Finance_DTP"></telerik:RadDatePicker> 
                            </td>
                         </tr>
                        <tr>
                            <td valign="top">
                                <asp:Label ID="lblReversalRemarks" runat="server" Text="Remarks"></asp:Label>
                            </td>
                            <td colspan="5">
                                <telerik:RadTextBox ID="txtReversalRemarks" runat="server" SkinID="Finance_Text_Remark"></telerik:RadTextBox> 
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div class="Control_Holder_Head"> 
                <h3 class="trigger"><a><asp:Label ID="lblSectionHeaderOptioanlLink" runat="server" Text="Optional Link" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
                <div class="Control_Holder"> 
			        <table class ="PanelTable">
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkbtnMaintainAdjustment" runat="server" Text="Maintain Adjustment" ></asp:LinkButton>&nbsp;
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnAdditionalInformation" runat="server" Text="Additional Information"></asp:LinkButton>&nbsp;
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnSendAlerts" runat="server" Text="Send Alerts"></asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                 </div>
            </div>
            
            <table class="OperationButton_Table" border="0"> 
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount" AutoPostBack="true"
                                DataType="System.Int32" OnTextChanged="txtRecord_TextChanged" >
                                
                                    
                            </telerik:RadNumericTextBox>
                        <%--                             <asp:TextBox ID="" runat="server" ></asp:TextBox>--%>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:ImageButton ID="imgbtnLanguageSetting" runat="server" ImageUrl="../Image/language.bmp"
                                    />            
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" SkinID="Finance_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" SkinID="Finance_Operation_Button" CommandName="Search" OnClick="btnSearch_Click" />
                        <%--OnClientClick="ShowConfirmation()"--%>
                       <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            Width="87px" SkinID="Finance_Operation_Button" CommandName="SaveAndAuthorize" OnClick="btnSaveAndAuthorize_Click"/>
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            SkinID="Finance_Operation_Button" ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                            CommandName="Save" />
                       <%-- <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" OnClick="btnDelete_Click" CommandName="Delete" />--%>
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" OnClick="btnClear_Click" CommandName="Clear" />
                        
                        <%--OnClientClick="PromptMsg()"--%></asp:Panel>
                    <%--OnClientClick="return confirm('Do you want to exit?');" CausesValidation="False"--%>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                    <asp:Panel ID="pnlMessage" runat="server">
                        <table class="PanelTable">
                            <tr>
                                <td style="color: Red;">
                                    <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                                        <asp:ValidationSummary ID="vSummary" runat="server" DisplayMode="BulletList" ValidationGroup="SavingValidation"
                                                    ShowSummary="false" ShowMessageBox="true" />
                                        <telerik:RadWindow ID="RadWindow1" runat="server" ShowContentDuringLoad="true" Behaviors="Close, Move, Resize"
                                            Title="Validation Errors" Height="300px" Width="300px" Font-Names="Lucida Fax"
                                            Font-Size="Small" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
        </div>
   
    <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="[CUSTOMER RECEIPT] : Receipt is an acknowledgement for receiving the payment from customers for the services rendered or goods sold by a company. Payments can be received in various forms like check, demand draft, or by cash. The receipt issued is either for an invoice or for a debit document issued to the customer. Pending payments can be adjusted against a credit note issued to the customer.
                    The “Maintain Receipt Details” screen allows you to record the receipt issued to a customer. The receipt can be a regular receipt or advance receipt. A regular receipt is issued against an invoice or against debit note issued to the customer. On the other hand, an advance receipt is issued when payments are made by the customer before the supply of goods is made to a customer. You can issue a receipt for order-based invoices or direct invoices. "></asp:Label>
                </td>
            </tr>
        </table>
        </telerik:RadToolTip>
            <telerik:RadToolTip  ID="tltpDataHistory" Position="BottomLeft" Animation="Slide" runat="server" IsClientID="true" ManualClose="true"
            Skin="Web20" Width="700px" Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory"
            ContentScrolling="Auto">
                <table class="PanelTable">
                        <tr>
                            <td class="TD1">
                                <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                            </td>
                            <td class="TD2">
                                <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                            </td>
                            <td class="TD3">
                                <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                            </td>
                            <td class="TD4">
                                <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td >
                                <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                            </td>
                            <td >
                                <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                            </td>
                            <td >
                                <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                            </td>
                            <td >
                                <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                            </td>
                        </tr>
                </table>
        </telerik:RadToolTip>
        
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" skinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>    
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    </form>
</body>
</html>

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rm_acc_TCustomerDebitCreditNoteWOInvoice.aspx.cs"
    Inherits="DentaSoft.Account.pg_rm_acc_TCustomerDebitCreditNoteWOInvoice" Theme="MetaCubeSkin"
    StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>


    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function Open_PP_TDocuments(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID, varPageNameForUploadFiles, varPageID, varFormName, varFolderID) {
                var oWnd = GetRadWindow().get_windowManager().open("General/pg_General_TUploadDocuments.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID + "&PageNameForUploadFiles=" + varPageNameForUploadFiles + "&PageID=" + varPageID + "&FormName=" + varFormName + "&FolderID=" + varFolderID, "rdWinLinkPage");
                oWnd.Cente
                ClientShow(oWnd);
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmTCustomerDebitCreditNoteWOInvoices" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerDebitCreditNoteWOInvoiceno">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
               <%-- <telerik:AjaxSetting AjaxControlID="txtReversalNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
               <%-- <telerik:AjaxSetting AjaxControlID="imgbtnReversalNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerDebitCreditNoteWOInvno">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCustomerDebitCreditNoteWOInvNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rqfvCustomerDebitCreditNoteWOInvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationunit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOrganizationunit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCustomerDebitCreditNoteWOInvNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rqfvCustomerDebitCreditNoteWOInvno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbNumberingSystem">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
               <%-- <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">

                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="cmbStatus">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="grdCustomerDebitCreditNoteWOInvDetailInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerDebitCreditNoteWOInvDetailInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbNoteType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbNoteType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerDebitCreditNoteWOInvDetailInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInvoiceTCD">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnCalculate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnOpenGL">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnOpenGL" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnAccountEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="dtpCustomerDebitCreditNoteWOInvdate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteWOInvInformation"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                
                 <telerik:AjaxSetting AjaxControlID="grdAccountEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="CUSTOMER DEBIT CREDIT NOTE WITHOUT INVOICE"
                        SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlCustomerDebitCreditNoteWOInvInformation" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblOrganizationunitcode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtOrganizationUnitCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoCompleteType="Disabled" OnTextChanged="txtOrganizationUnitCode_TextChanged"
                                    AutoPostBack="true" TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationunit" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOrganizationunit_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                                <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Finance_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblNoteType" runat="server" Text="Note type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbNoteType" runat="server" SkinID="Finance_Combo" TabIndex="2"
                                    OnSelectedIndexChanged="cmbNoteType_SelectedIndexChanged" AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblNumberingSystem" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbNumberingSystem" runat="server" SkinID="Finance_Combo"
                                    TabIndex="2" HighlightTemplatedItems="true" AutoPostBack="true" OnSelectedIndexChanged="cmbNumberingSystem_SelectedIndexChanged">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%# Eval("EffectiveFrom")%>'
                                                        Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("EffectiveTo")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtNumberingTypeDescription" runat="server" SkinID="Finance_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                           <%-- <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Finance_Combo" TabIndex="3"
                                   AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>--%>
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status :"></asp:Label>
                            </td>
                            <td>
                                <asp:Label ID="lblStatusSet" runat="server"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Finance_Combo" TabIndex="5" Visible="false"
                                    AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCustomerDebitCreditNoteWOInvNo" runat="server" Text="Note number"
                                    SkinID="RequiredAndUniqueField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerDebitCreditNoteWOInvoiceno" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="4" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerDebitCreditNoteWOInvno" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomerDebitCreditNoteWOInvno_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfCustomerDebitCreditNoteWOInvID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerDebitCreditNoteWOInvdate" runat="server" Text="Note date"
                                    SkinID="RequiredField"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                            <asp:TextBox ID="txtCustomerDebitCreditNoteWOInvdate" runat="server" ValidationGroup="SavingValidation"
                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                TabIndex="5" />
                            <asp:Calendar ID="calCustomerDebitCreditNoteWOInvdate" runat="server" TabIndex="-1"
                                SkinID="Finance_Calendar" OnSelectionChanged="calCustomerDebitCreditNoteWOInvdate_SelectionChanged">
                            </asp:Calendar>
                            <asp:PopupControlExtender ID="pceCustomerDebitCreditNoteWOInvdate" runat="server"
                                TargetControlID="txtCustomerDebitCreditNoteWOInvdate" PopupControlID="calCustomerDebitCreditNoteWOInvdate"
                                BehaviorID="CustomerDebitCreditNoteWOInvdate" />
                        </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpCustomerDebitCreditNoteWOInvdate" runat="server" SkinID="Finance_DTP" TabIndex="5" AutoPostBack="true" OnSelectedDateChanged="dtpCustomerDebitCreditNoteWOInvdate_SelectedDateChanged">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Ref. entry no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtReferenceEntryNumber" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="6" AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblReferenceEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                                <asp:TextBox ID="txtReferenceEntryDate" runat="server" ValidationGroup="SavingValidation"
                                    AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                    TabIndex="7" />
                                <asp:Calendar ID="calReferenceEntryDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                    OnSelectionChanged="calReferenceEntryDate_SelectionChanged"></asp:Calendar>
                                <asp:PopupControlExtender ID="pceReferenceEntryDate" runat="server" TargetControlID="txtReferenceEntryDate"
                                    PopupControlID="calReferenceEntryDate" BehaviorID="ReferenceEntryDate" />
                            </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpReferenceEntryDate" runat="server" SkinID="Finance_DTP" TabIndex="7">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader1" runat="server" Text="Account Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlAccountingInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdCustomerDebitCreditNoteWOInvDetailInformation" runat="server"
                                    SkinID="Finance_Grid_Without_Height" Height="150px" OnPreRender="grdCustomerDebitCreditNoteWOInvDetailInformation_PreRender"
                                    OnNeedDataSource="grdCustomerDebitCreditNoteWOInvDetailInformation_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                                    OnItemCreated="grdCustomerDebitCreditNoteWOInvDetailInformation_ItemCreated"
                                    OnItemDataBound="grdCustomerDebitCreditNoteWOInvDetailInformation_ItemDataBound"
                                    OnCustomAggregate="grdCustomerDebitCreditNoteWOInvDetailInformation_CustomAggregate"
                                    ClientSettings-Scrolling-SaveScrollPosition="false" ShowFooter="true"
                                    OnItemCommand="grdCustomerDebitCreditNoteWOInvDetailInformation_ItemCommand"
                                    TabIndex="9">
                                    <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <table id="tblCommandItem" runat="server">
                                                <tr>
                                                    <td>
                                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                    </td>
                                                    <td>
                                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                            onkeydown="AddNewRow(grdCustomerDebitCreditNoteWOInvDetailInformation)" TabIndex="10">
                                                        </asp:LinkButton>
                                                    </td>
                                                    <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                <asp:Label ID="lblFixedColumnText" Text="Selected Customer : " runat="server" Font-Bold="true"
                                                    SkinID="NoSkin"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin" Font-Bold="true"></asp:Label>
                                                    </td>
                                                </tr>
                                            </table>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                                ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                                InsertImageUrl="../Image/AddRecord.gif">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                                HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                            </telerik:GridButtonColumn>
                                            <telerik:GridNumericColumn DataField="CustomerDebitCreditNoteWOInvDetailID" UniqueName="CustomerDebitCreditNoteWOInvDetailID"
                                                Visible="false" NumericType="Number" />
                                            <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                                ReadOnly="true" NumericType="Number" />
                                            <telerik:GridNumericColumn DataField="CustomerDebitCreditNoteWOInvID" UniqueName="CustomerDebitCreditNoteWOInvID"
                                                Visible="false" NumericType="Number" />
                                            <telerik:GridDropDownColumn DataField="OnetimeRegularID" UniqueName="OnetimeRegularID#"
                                                HeaderText="Customer Type" HeaderStyle-Width="150px" DataType="System.String"
                                                ListTextField="Description" ListValueField="OnetimeRegularID" DataSourceID="dsOneTimeRegularID"
                                                HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Left" Visible="false">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="OnetimeRegular" UniqueName="OnetimeRegular" HeaderText="OnetimeRegular"
                                                HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" HeaderStyle-Font-Italic="true" Visible="false" />
                                            <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID#" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="CustomerCode" UniqueName="CustomerCode" HeaderText="[ Code ]"
                                                HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" HeaderStyle-Font-Bold="true" />
                                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" HeaderStyle-Font-Italic="true" />                                             

                                            <telerik:GridNumericColumn DataField="SaleTypeGroupID" UniqueName="SaleTypeGroupID#" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="SaleTypeGroupcode"  UniqueName="SaleTypeGroupCode" HeaderText="[ Code ]"
                                                HeaderStyle-Width="110px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" HeaderStyle-Font-Bold="true" Visible="true" />
                                            <telerik:GridBoundColumn DataField="SaleTypeGroup" UniqueName="SaleTypeGroup" HeaderText="Sale Type Group"
                                                HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" HeaderStyle-Font-Italic="true"  Visible="true" />


                                            <telerik:GridBoundColumn DataField="CustomerName" UniqueName="CustomerName#" HeaderText="Customer Name"
                                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" Visible="false" />
                                            <telerik:GridBoundColumn DataField="CustomerName1" UniqueName="CustomerName1" HeaderText="Customer Name(0rg Lang.)"
                                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" HeaderStyle-Font-Bold="false" />
                                            <telerik:GridNumericColumn DataField="SalesPersonEmployeeID" UniqueName="SalesPersonEmployeeID"
                                                Visible="false" NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="SalesPersonEmployeeCode" UniqueName="SalesPersonEmployeeCode"
                                                HeaderText="[ Code ]" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="SalesPersonEmployee" UniqueName="SalesPersonEmployee"
                                                HeaderText="Sales Person" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridNumericColumn DataField="GeneralLedgerAccountID" UniqueName="GeneralLedgerAccountID"
                                                Visible="false" NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="GeneralLedgerAccountCode" UniqueName="GeneralLedgerAccountCode"
                                                HeaderText="[ Code ]" HeaderStyle-Width="110px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true" Visible="false" />
                                            <telerik:GridBoundColumn DataField="GeneralLedgerAccount" UniqueName="GeneralLedgerAccount"
                                                HeaderText="Account" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" Visible="false" />
                                            <telerik:GridCheckBoxColumn DataField="AllowOtherCurrency" HeaderText="AllowOtherCurrency"
                                                HeaderStyle-Width="50px" UniqueName="AllowOtherCurrency" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle" Visible="false" />
                                            <telerik:GridDropDownColumn DataField="CurrencyID" UniqueName="CurrencyID#" HeaderText="Currency"
                                                HeaderStyle-Width="65px" DataType="System.String" ListTextField="ISOCode" ListValueField="CurrencyID"
                                                DataSourceID="dsCurrencyID" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Left">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                                                HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" HeaderStyle-Font-Italic="true" Visible="false" />
                                            <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount#" HeaderText="Amount" DataFormatString="{0:#####0.00}"
                                                DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                                HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" Aggregate="Custom" FooterText="Total ItemTCD: ">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="ExchangeRate" UniqueName="ExchangeRate#" HeaderText="Exch. Rate"
                                                DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                                HeaderStyle-Width="80px" HeaderStyle-Font-Bold="true" DataFormatString="{0:#####0.00}">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="BaseAmount" UniqueName="BaseAmount" HeaderText="Base Amount"
                                                DataType="System.Decimal" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Middle"
                                                HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" DataFormatString="{0:#####0.00}" />

                                            <telerik:GridTemplateColumn UniqueName="CostCenter" HeaderStyle-Width="80px" HeaderText="Cost Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                <EditItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnCostCenterDetail" runat="server" Text="..." OnClick="lnkbtnCostCenterDetail_Click"></asp:LinkButton>
                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>



                                            <telerik:GridNumericColumn DataField="PurposeUserDefineTypeID" UniqueName="PurposeUserDefineTypeID"
                                                Visible="false" NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="PurposeUserDefineTypeCode" UniqueName="PurposeUserDefineTypeCode"
                                                HeaderText="Purpose Code" HeaderStyle-Width="110px" ItemStyle-HorizontalAlign="Left" Visible="false"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="PurposeUserDefineType" UniqueName="PurposeUserDefineType" Visible="false"
                                                HeaderText="Purpose" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridNumericColumn DataField="CustomerNoteTypeUserDefineTypeID" UniqueName="CustomerNoteTypeUserDefineTypeID"
                                                Visible="false" NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="CustomerNoteTypeUserDefineTypeCode" UniqueName="CustomerNoteTypeUserDefineTypeCode"
                                                HeaderText="Customer Note Type Code" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" Visible="false"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="CustomerNoteTypeUserDefineType" UniqueName="CustomerNoteTypeUserDefineType"
                                                HeaderText="Customer Note Type" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Left" Visible="false"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CustomerNoteNumber" UniqueName="CustomerNoteNumber"
                                                HeaderText="Customer Note No." HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="CustomerNoteNumber1" UniqueName="CustomerNoteNumber1"
                                                HeaderText="Customer Note No.(Org Lang)" HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                            <%--<telerik:GridTemplateColumn HeaderText="Customer Note Date" DataField="CustomerNoteDate" UniqueName="CustomerNoteDate"
                                        HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                        DataType="System.DateTime">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCustomerNoteDate" runat="server" SkinID="Finance_TextBox_For_Date" ReadOnly="true"
                                                Style="border: none;" Text='<%# Eval("CustomerNoteDate")%>'>
                                            </asp:TextBox>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:PopupControlExtender ID="pceCustomerNoteDate" runat="server" PopupControlID="pnlCustomerNoteDate"
                                                TargetControlID="txtCustomerNoteDate" BehaviorID="CustomerNoteDate">
                                            </asp:PopupControlExtender>
                                            <asp:TextBox ID="txtCustomerNoteDate" runat="server" MaxLength="10" SkinID="Finance_TextBox_For_Date"
                                                Text='<%# Eval("CustomerNoteDate")%>' OnTextChanged="txtCustomerNoteDate_TextChanged" AutoPostBack="true">
                                            </asp:TextBox>
                                            <asp:Panel ID="pnlCustomerNoteDate" runat="server" Style="display: none">
                                                <table>
                                                    <tr>
                                                        <td class="calendar">
                                                            <asp:Calendar ID="calCustomerNoteDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                                                OnSelectionChanged="calCustomerNoteDate_SelectionChanged" OnVisibleMonthChanged="calCustomerNoteDate_VisibleMonthChanged">
                                                            </asp:Calendar>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn> --%>
                                            <telerik:GridDateTimeColumn DataField="CustomerNoteDate" UniqueName="CustomerNoteDate#"
                                                HeaderText="Customer Note Date" HeaderStyle-Width="180px" DataType="System.String"
                                                 DataFormatString="{0:dd-MM-yyyy}"  HeaderStyle-Font-Bold="true" />


                                            <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                                HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark (Org.Lang.)"
                                                HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                                 ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                  ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                                HeaderStyle-Font-Italic="true" />

                                            <telerik:GridBoundColumn DataField="GeneralLedgerAccountIDOLS" UniqueName="GeneralLedgerAccountIDOLS"
                                                Visible="false" />

                                              <telerik:GridNumericColumn DataField="SaleTypeID" UniqueName="SaleTypeID" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="SaleTypecode" UniqueName="SaleTypeCode" HeaderText="SaleTypeGroupCode"
                                                HeaderStyle-Width="110px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" HeaderStyle-Font-Bold="true" Visible="false"  />
                                            <telerik:GridBoundColumn DataField="SaleType" UniqueName="SaleType" HeaderText="Sale Type"
                                                HeaderStyle-Width="220px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" HeaderStyle-Font-Italic="true" HeaderStyle-Font-Bold="true" Visible="false" />
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="TCD Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlDetailInformation" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                        </tr>
                        <tr>
                            <td colspan="3" valign="top">
                                <telerik:RadGrid ID="grdInvoiceTCD" TabIndex="11" runat="server" SkinID="Finance_Grid_Without_Height_Max_Width_NoAddRow"
                                    AllowMultiRowEdit="true" Height="150px" OnNeedDataSource="grdInvoiceTCD_NeedDataSource"
                                    OnPreRender="grdInvoiceTCD_PreRender" OnItemDataBound="grdInvoiceTCD_ItemDataBound" OnItemCommand="grdInvoiceTCD_ItemCommand"
                                    OnItemCreated="grdInvoiceTCD_ItemCreated" ShowFooter="true" OnCustomAggregate="grdInvoiceTCD_CustomAggregate">
                                    <MasterTableView Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <table id="tblCommandItem" runat="server">
                                                <tr>
                                                    <td>
                                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                    </td>
                                                    <td>
                                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                            onkeydown="AddNewRow(grdInvoiceTCD)" TabIndex="12">
                                                        </asp:LinkButton>
                                                    </td>
                                                </tr>
                                            </table>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                                ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                                InsertImageUrl="../Image/AddRecord.gif">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                                HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                            </telerik:GridButtonColumn>
                                            <telerik:GridNumericColumn DataField="TCDID" UniqueName="TCDID#" HeaderText="TCDID"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="TCDCode" UniqueName="TCDCode@" ReadOnly="true"
                                                DataType="System.String" HeaderText="TCD Code" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="TCD" UniqueName="TCD$" DataType="System.String"
                                                HeaderText="TCD" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="TCDType" HeaderText="TCD Type" DataType="System.String"
                                                HeaderStyle-Font-Italic="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" UniqueName="TCDType">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridCheckBoxColumn DataField="HasEffectOnNetRate" HeaderText="Affecting Net Rate"
                                                DataType="System.Boolean" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                                Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="HasEffectOnNetRate" />
                                            <telerik:GridBoundColumn DataField="Percentage" UniqueName="Percentage" HeaderText="%"
                                                DataType="System.Decimal" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Right"
                                                ItemStyle-VerticalAlign="Bottom" DataFormatString="{0:#####0.00}" />
                                            <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount"
                                                Aggregate="Custom" FooterText="Total: " DataType="System.Decimal" HeaderStyle-Width="75px"
                                                ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" FooterStyle-VerticalAlign="Top"
                                                FooterStyle-HorizontalAlign="Right" DataFormatString="{0:#####0.00}" />
                                            <telerik:GridNumericColumn DataField="SupplierID" UniqueName="SupplierID" HeaderText="SupplierID"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="SupplierCode" UniqueName="SupplierCode" DataType="System.String"
                                                HeaderText="Supplier Code" HeaderStyle-Width="150px" Visible="false" />
                                            <telerik:GridBoundColumn DataField="Supplier" UniqueName="Supplier" DataType="System.String"
                                                HeaderText="Supplier" HeaderStyle-Width="250px" Visible="false" />
                                            <telerik:GridNumericColumn DataField="GeneralLedgerAccountID" UniqueName="GeneralLedgerAccountID"
                                                HeaderText="GeneralLedgerAccountID" HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="GeneralLedgerAccountCode" Visible="false" UniqueName="GeneralLedgerAccountCode"
                                                DataType="System.String" HeaderText="Account Code" HeaderStyle-Width="150px" />
                                            <telerik:GridBoundColumn DataField="GeneralLedgerAccount" Visible="false" UniqueName="GeneralLedgerAccount"
                                                DataType="System.String" HeaderText="Account" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridNumericColumn DataField="CommonGroupTCDDetailID" UniqueName="CommonGroupTCDDetailID"
                                                HeaderText="CommonGroupTCDDetailID" HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="ModuleSoftwareSubComponentID" UniqueName="ModuleSoftwareSubComponentID"
                                                HeaderText="ModuleSoftwareSubComponentID" HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="ModuleID" UniqueName="ModuleID" HeaderText="ModuleID"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="ModuleReferenceID" UniqueName="ModuleReferenceID"
                                                HeaderText="ModuleReferenceID" HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridCheckBoxColumn DataField="Fixed" HeaderText="Fixed" DataType="System.Boolean"
                                                ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                                Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="Fixed" />
                                            <telerik:GridNumericColumn DataField="TCDTypeID" UniqueName="TCDTypeID" HeaderText="TCDTypeID"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="TCDBasisID" UniqueName="TCDBasisID" HeaderText="TCDBasisID"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="TCDLevelID" UniqueName="TCDLevelID" HeaderText="TCDLevelID"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="SerialNo" UniqueName="SerialNo" HeaderText="SerialNo"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" Visible="true" DataType="System.String"
                                                HeaderText="Remark" HeaderStyle-Width="250px" />
                                            <telerik:GridNumericColumn DataField="TCDAppliedOnID" UniqueName="TCDAppliedOnID"
                                                HeaderText="TCDAppliedOnID" HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="TCDAccountRuleID" UniqueName="TCDAccountRuleID"
                                                HeaderText="TCDAccountRuleID" HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="Value" UniqueName="Value" HeaderText="Value"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Decimal" />
                                            <telerik:GridNumericColumn DataField="RoundTypeID" UniqueName="RoundTypeID" HeaderText="RoundTypeID"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                            <telerik:GridCheckBoxColumn DataField="SupplierIsMandatory" HeaderText="SupplierIsMandatory"
                                                DataType="System.Boolean" ItemStyle-Width="40px" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Center"
                                                Visible="false" ItemStyle-VerticalAlign="Middle" UniqueName="SupplierIsMandatory" />
                                            <telerik:GridCheckBoxColumn DataField="SlabBased" UniqueName="SlabBased" HeaderText="SlabBased"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Boolean" />
                                            <telerik:GridNumericColumn DataField="GroupTCDID" UniqueName="GroupTCDID" HeaderText="GroupTCDID"
                                                HeaderStyle-Width="100px" Visible="false" DataType="System.Int32" />
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                            <td colspan="2" valign="top">
                                <table class="PanelTable" border="0" style="vertical-align: top;">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblBaseAmount" runat="server" Text="Base amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtGrossAmount" runat="server" SkinID="Finance_Text_ReadOnly_WithoutWidth"
                                                TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTCDAmount" runat="server" Text="Tax & Charges Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtTCDAmount" runat="server" SkinID="Finance_Text_ReadOnly_WithoutWidth"
                                                EnabledStyle-HorizontalAlign="Right" TabIndex="-1">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label10" runat="server" Text="Discount Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtDiscount" runat="server" SkinID="Finance_Text_ReadOnly_WithoutWidth"
                                                EnabledStyle-HorizontalAlign="Right" TabIndex="-1">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                    <tr style="display: none;">
                                        <td>
                                            <asp:Label ID="lblOutStandingDueAmount" runat="server" Text="Previous Balance"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="Finance_Text_ReadOnly_Without_Width" ID="txtOutStandingDueAmount"
                                                runat="server" AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblAdjustmentAmount" runat="server" Text="Adjustment Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox TabIndex="-1" ID="txtAdjustmentAmount" runat="server" SkinID="Finance_Text_Mid_AllowNegativeValues1"
                                                EnabledStyle-HorizontalAlign="Right" Width="126px" AutoCompleteType="Disabled">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblNetAmount" runat="server" Text="Net amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtNetAmount" runat="server" SkinID="Finance_Text_ReadOnly_WithoutWidth"
                                                EnabledStyle-HorizontalAlign="Right" TabIndex="-1">
                                            </telerik:RadNumericTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td></td>
                                        <td>
                                            <asp:Button ID="btnCalculate" runat="server" Text="Calculate TCD" CssClass="btn_TurGreen"
                                                TabIndex="13" OnClick="btnCalculate_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <asp:Panel ID="pnlRemarks" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD_1"></td>
                            <td class="TD_2"></td>
                            <td class="TD_3"></td>
                            <td class="TD_4"></td>
                            <td class="TD_5"></td>
                            <td class="TD_6"></td>
                            <td class="TD_7"></td>
                            <td class="TD_8"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblRemark" runat="server" Text="Remarks"></asp:Label>
                            </td>
                            <td colspan="7">
                                <telerik:RadTextBox ID="txtRemark" runat="server" TabIndex="8" SkinID="Finance_Text_Remark_SingleLine"
                                    Width="97%">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head" style="display:none;">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblReversalInfo" runat="server" Text="Reversal Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlReversalInfo" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblReversalNumber" runat="server" Text="Reversal number"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtReversalNumber" runat="server" SkinID="Finance_Text_Mid"
                                    OnTextChanged="txtReversalNumber_TextChanged" AutoPostBack="True" TabIndex="13">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnReversalNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnReversalNumber_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfRevarsalCustomerDebitCreditNoteWOInvID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblReversalDate" runat="server" Text="Reversal date"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                                <asp:TextBox ID="txtReversalDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                    AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" TabIndex="9" />
                                <asp:Calendar ID="calReversalDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                    OnSelectionChanged="calReversalDate_SelectionChanged"></asp:Calendar>
                                <asp:PopupControlExtender ID="pceReversalDate" runat="server" TargetControlID="txtReversalDate"
                                    PopupControlID="calReversalDate" BehaviorID="ReversalDate" />
                            </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpReversalDate" runat="server" SkinID="Finance_DTP" TabIndex="14">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblReversalRemark" runat="server" Text="Reversal remark"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtReversalRemark" runat="server" TabIndex="15" SkinID="Finance_Text_WithoutWidth"
                                    Width="92%">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader3" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlAdditionalInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <%--  <td style="width: 20%">
                                <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Document Management"
                                    CssClass="Operation_Button"></asp:LinkButton>
                            </td>--%>
                            <td style="width: 20%">
                                <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Upload Documents"
                                    CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                            <td style="width: 20%">
                                <%--<asp:LinkButton ID="LinkButton1" runat="server" Text="Upload Document"
                                SkinID="Pages_Navigate_Button"></asp:LinkButton>--%>
                            </td>
                            <td style="width: 20%">
                                <%--<asp:LinkButton ID="lnkbtnReminderForMaterial" Enabled="false" runat="server" Text="Material Information"
                                SkinID="Pages_Navigate_Button"></asp:LinkButton>--%>
                            </td>
                            <td style="width: 20%">
                                <%--<asp:LinkButton ID="lnkbtnReasonAndComments" runat="server" Enabled="false" Text="Comments"
                                SkinID="Pages_Navigate_Button"></asp:LinkButton>--%>
                            </td>
                            <td style="width: 20%"></td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                            TabIndex="16" Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                        <%--<telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                        TabIndex="18" DataType="System.Int32">
                    </telerik:RadNumericTextBox>--%>
                        <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                            TabIndex="17" AutoPostBack="true">
                        </telerik:RadTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next" TabIndex="18"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" TabIndex="19"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <%--<asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" SkinID="Finance_Operation_Button" OnClick="btnPrint_Click" CommandName="Print"
                        TabIndex="34" />--%>
                        <asp:Button ID="btnAccountEffect" runat="server" Text="Account Effect"  ToolTip="Click To View Transaction Account Effect"
                                OnClick="btnAccountEffect_Click" TabIndex="-1" CssClass="Operation_Button" Visible="false"
                                CommandName="SaveAndAuthorize1" />
                        <asp:Button ID="btnOpenGL" TabIndex="-1" runat="server" CssClass="Operation_Button"
                            Width="150px" CommandName="Save" OnClick="btnOpenGL_Click" Text="Open Ledger Statement" Visible="false"></asp:Button>
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" OnClick="btnPrint_Click" CommandName="Print" TabIndex="20" />
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="21" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="22" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="23" />
                         <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" CommandName="Delete" OnClick="btnDelete_Click"
                            TabIndex="23" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="24" />
                        <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            Width="87px" SkinID="Finance_Operation_Button" Visible="false"
                            ValidationGroup="SavingValidation" CommandName="SaveAndAuthorize" TabIndex="25" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="26" OnClick="btnLanguage_Click" />

                        <asp:HiddenField ID="dtpOperationalDate"  runat="server"   />
                    </asp:Panel>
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
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                                SkinID="MetaCube_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
            Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
            <table class="PanelTable">
                <tr>
                    <td class="TD1" align="right">
                        <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                    </td>
                    <td class="TD2">
                        <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                    </td>
                    <td class="TD3" align="right">
                        <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                    </td>
                    <td class="TD4">
                        <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                    </td>
                    <td align="right">
                        <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        <asp:Label ID="lblAuthorizedByCap" runat="server" Text="Authorized by : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblAuthorizedBy" runat="server"></asp:Label>
                    </td>
                    <td align="right">
                        <asp:Label ID="lblAuthorizationDateCap" runat="server" Text="Authorization date : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblAuthorizationDate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr style="display:none;">
                    <td align="right">
                        <asp:Label ID="lblReversedByCap" runat="server" Text="Reversed by : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblReversedBy" runat="server"></asp:Label>
                    </td>
                    <td align="right">
                        <asp:Label ID="lblReversedDateCap" runat="server" Text="Reversal date : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblReversedDate" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
     <telerik:RadToolTip ID="tltpAccountEffect" Position="TopCenter" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="380px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
            <asp:Label ID="Label8" runat="server" Text="Account Transaction Effect:" Style="font-weight: bold; color: #3b84aa; text-decoration: underline; padding-left: 34em"></asp:Label>

            <table class="PanelTable" border="0">
                <tr>
                    <td class="TD1_1"></td>
                    <td class="TD1_2"></td>
                    <td class="TD1_3"></td>
                    <td class="TD1_4"></td>
                    <td class="TD1_5"></td>
                    <td class="TD1_6"></td>
                    <td class="TD1_7"></td>
                    <td class="TD1_8"></td>
                </tr>
                <tr>
                    <td colspan="8">
                        <telerik:RadGrid ID="grdAccountEffect" runat="server" AutoGenerateColumns="false" SkinID="Finance_Grid_Without_Height"
                            TabIndex="-1" AllowMultiRowEdit="true">
                            <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Account Effect">
                                <Excel FileExtension="xls" />
                                <Pdf PageTitle="Report" Title="Report" />
                            </ExportSettings>
                            <MasterTableView CommandItemDisplay="None">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                        runat="server" />
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Type" UniqueName="Type" HeaderText="Type" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="RefDocNumber" UniqueName="RefDocNumber" HeaderText="Transaction No." ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="PostingDate" DataFormatString="{0:dd-MM-yyyy}"  UniqueName="PostingDate" HeaderText="Transaction Date" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Account Code" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Account" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="TransactionExchangeRate" UniqueName="TransactionExchangeRate" HeaderText="Exchange Rate"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Debit/Credit" UniqueName="Debit/Credit" HeaderText="Debit/Credit"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="LocalAmount" UniqueName="LocalAmount" HeaderText="Amount in Local "
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr>

                    <td colspan="2">
                        <asp:Label ID="Label4" runat="server" Text="Total Debit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>

                    <td>
                        <asp:Label ID="txtgrdTotalDebitAmount" runat="server" ReadOnly="true" Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                    <td>&nbsp;
                    </td>
                    <td colspan="2">
                        <asp:Label ID="Label3" runat="server" Text="Total Credit Amount :" Style="font-weight: bold;"></asp:Label>
                    </td>


                    <td>
                        <asp:Label ID="txtgrdTotalCreditAmount" runat="server" ReadOnly="true"
                            Style="font-weight: bold;"
                            AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                        </asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="The 'Maintain Journal Voucher' screen allows you to record transactions into the journal register. The journal voucher can be created individually for each single transaction or can be created as a single activity for recurring transactions, which can be authorized later. A journal voucher is first created and then posted to the books of accounts. The voucher can be created on the current date or on an earlier date. It cannot be created on a future date."></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfModuleID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:SqlDataSource ID="dsCurrencyID" runat="server" OnInit="dsCurrencyID_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsOneTimeRegularID" runat="server" OnInit="dsOneTimeRegularID_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsCreditDebitID" runat="server" OnInit="dsCreditDebitID_Init"></asp:SqlDataSource>
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvOrganizationunit" runat="server" ControlToValidate="txtOrganizationUnitCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvNoteType" runat="server" ControlToValidate="cmbNoteType"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvNumberingSystem" runat="server" ControlToValidate="cmbNumberingSystem"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
           <%-- <asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
            <asp:RequiredFieldValidator ID="rqfvCustomerDebitCreditNoteWOInvno" runat="server"
                ControlToValidate="txtCustomerDebitCreditNoteWOInvoiceno" Display="None" ErrorMessage="*"
                SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomerDebitCreditNoteWOInvdate" runat="server"
                ControlToValidate="dtpCustomerDebitCreditNoteWOInvdate" Display="None" ErrorMessage="*"
                SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvReferenceEntryDate" runat="server" ControlToValidate="dtpReferenceEntryDate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
           <%-- <asp:RequiredFieldValidator ID="rqfvReversalDate" runat="server" ControlToValidate="dtpReversalDate"
                Enabled="false" Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"
                SetFocusOnError="true"></asp:RequiredFieldValidator>--%>
        </asp:Panel>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    </form>
</body>
</html>

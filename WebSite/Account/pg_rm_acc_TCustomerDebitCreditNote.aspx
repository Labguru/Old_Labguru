<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rm_acc_TCustomerDebitCreditNote.aspx.cs"
    Inherits="DentaSoft.Account.pg_rm_acc_TCustomerDebitCreditNote" Theme="MetaCubeSkin"
    StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">
            function centerLoadingPanel(sender, args) {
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
    <form id="frmCustomerDebitCreditNote" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1"
            UpdatePanelRenderMode="Inline">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationunitcode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationunitcode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationunitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationunitdescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOrganizationunit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNoteNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationunit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOrganizationunit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationunitcode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationunitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationunitdescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnOrganizationunit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNoteNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbNumberingType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblEffectiveFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblEffectiveTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNoteNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtNoteNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnNoteNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbNoteType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbNoteType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkAutoAdjust" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtNumberingDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblNoteNumber" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbReferencedocumenttype" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="cmbStatus">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbStatus" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="cmbCustomerType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCustomerType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblCustomerName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="btnLanguage_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="btnLanguage" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlOperationButton_Top" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="pnlNavigationButton_Top" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleTypeGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSaleTypeGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGeneralLedgerAccountID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleTypeGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSaleTypeGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGeneralLedgerAccountID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCurrency">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblISOCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="txtExchangeRate">
                    <UpdatedControls>                      
                        <telerik:AjaxUpdatedControl ControlID="txtExchangeRate" UpdatePanelRenderMode="Inline" />                        
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerName">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerName">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerNoteTypeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerNoteTypeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerNoteTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerNoteTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCustomerNoteTypeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerNoteTypeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerNoteTypeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerNoteTypeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerNoteTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPurposeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfPurposeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurposeDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPurposeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtBasicAmount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSalesPersonCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesPersonCode" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesPerson" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSalesPersonID" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSalesPerson">
                    <UpdatedControls>

                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesPersonCode" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="txtSalesPerson" />
                        <telerik:AjaxUpdatedControl UpdatePanelRenderMode="Inline" ControlID="hdfSalesPersonID" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPaytermCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPayterm" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPaytermID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPaytermCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnPayterm">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnPayterm" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayterm" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPaytermID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPaytermCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbReferencedocumenttype">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbReferencedocumenttype" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocNoForm" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocNoFromID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocFromReferenceID" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="txtRefdatefrom" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocBalAmtFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocNoTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocNoToID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocToReferenceID" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="txtRefdateto" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocBalAmtTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRefDocNoForm">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocNoForm" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocNoFromID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocFromReferenceID" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="txtRefdatefrom" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocBalAmtFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnRefDocNoForm">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocNoForm" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocNoFromID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocFromReferenceID" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="txtRefdatefrom" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocBalAmtFrom" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRefDocNoTo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocNoTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocNoToID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocToReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="txtRefdateto" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocBalAmtTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnRefDocNoTo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocNoTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocNoToID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocToReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="txtRefdateto" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocBalAmtTo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDefaultAccount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDefaultAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDefaultAccounID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDefaultAccountDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDefaultAccount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnDefaultAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDefaultAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDefaultAccounID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDefaultAccountDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAccountingInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%-- <telerik:AjaxSetting AjaxControlID="txtReversalNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />               
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <%--<telerik:AjaxSetting AjaxControlID="imgbtnReversalNumber">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />               
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbNoteType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAccountingInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleTypeGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblSaleTypeGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCreditbaseamount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSaleTypeGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleTypeGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSaleTypeGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSaleTypeGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSaleTypeGroupDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdInvoiceTCD">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdInvoiceTCD" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnCalculate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDebitBaseamount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnOpenGL_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnOpenGL_Top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnOpenGL">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="btnOpenGL" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAccountEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAccountEffect" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnAccountEffect">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                
                 <telerik:AjaxSetting AjaxControlID="dtpNoteDate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnAccountEffect_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerDebitCreditNoteInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomerInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteriaInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReversalInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAmount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDetailInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRemarks" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpAccountEffect" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="CUSTOMER DEBIT CREDIT NOTE"
                        CssClass="Screen_HeaderInformation" SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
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
                        <%--<telerik:RadNumericTextBox ID="txtRecord_Top" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                        OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true" DataType="System.Int32">
                    </telerik:RadNumericTextBox>--%>
                        <telerik:RadTextBox ID="txtRecord_Top" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                            TabIndex="-1" OnTextChanged="txtRecord_Top_TextChanged" AutoPostBack="true">
                        </telerik:RadTextBox>
                        <asp:Label ID="Label2" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord_Top" Height="16px" runat="server" CssClass="RecordLable"
                            Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext_Top" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo_Top" runat="server" OnClick="lnkbtnGo_Click" Text="Go"
                            CssClass="Operation_Button" CommandName="GoToRecord"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton_Top" runat="server">
                        <asp:Button ID="btnAccountEffect_Top" runat="server" Text="Account Effect" ToolTip="Click To View Transaction Account Effect"
                            OnClick="btnAccountEffect_Click" TabIndex="-1" CssClass="Operation_Button" Visible="false"
                            CommandName="SaveAndAuthorize1" />
                        <asp:Button ID="btnOpenGL_Top" TabIndex="-1" runat="server" CssClass="Operation_Button"
                            Width="150px" CommandName="Save" OnClick="btnOpenGL_Click" Text="Open Ledger Statement"></asp:Button>
                        <asp:Button ID="btnPrint_Top" runat="server" Text="Print" CssClass="Operation_Button"
                            OnClick="btnPrint_Click" Width="45px" CommandName="Print" TabIndex="10" />
                        <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" ValidationGroup="SavingValidation"
                            OnClick="btnSave_Click" CommandName="Save" TabIndex="-1" />
                        <asp:Button ID="btnSearch_Top" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" SkinID="Finance_Operation_Button" CommandName="Search" OnClick="btnSearch_Click"
                            TabIndex="-1" />
                        <asp:Button ID="btnClear_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" OnClick="btnClear_Click" CommandName="Clear"
                            TabIndex="-1" />
                        <asp:Button ID="btnDelete_Top" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" CommandName="Delete" OnClick="btnDelete_Click"
                            TabIndex="-1" />
                        <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" SkinID="Finance_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click"
                            TabIndex="-1" />
                        <asp:Button ID="btnSaveAndAuthorize_Top" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            Width="87px" SkinID="Finance_Operation_Button" CommandName="SaveAndAuthorize" Visible="false"
                            ValidationGroup="SavingValidation" TabIndex="-1" />
                        <asp:Button ID="btnLanguage_Top" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="-1" OnClick="btnLanguage_Click" />

                        <asp:HiddenField ID="dtpOperationalDate_Top"  runat="server" />

                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlCustomerDebitCreditNoteInformation" runat="server">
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
                                <asp:Label ID="lblOrganizationunitcode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtOrganizationunitcode" runat="server"
                                    SkinID="Finance_Text_Mid" AutoPostBack="true" ReadOnly="true" OnTextChanged="txtOrganizationunitcode_TextChanged"
                                    TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationunit" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnOrganizationunit_click" Enabled="false" TabIndex="-1" />
                                <asp:HiddenField ID="hdfOrganizationunitID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtOrganizationunitdescription"
                                    runat="server" SkinID="Finance_Text_ReadOnly" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblNoteType" runat="server" Text="Note type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbNoteType" runat="server" SkinID="Finance_Combo" TabIndex="2">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblNumberingType" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbNumberingType" runat="server" SkinID="Finance_Combo"
                                    AutoPostBack="True" OnSelectedIndexChanged="cmbNumberingType_SelectedIndexChanged"
                                    HighlightTemplatedItems="true" EnableLoadOnDemand="false" DropDownWidth="100"
                                    TabIndex="3">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%# Eval("EffectiveFrom")%>'
                                                        Visible="false"></asp:Label>
                                                    <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("EffectiveTo")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtNumberingDescription" runat="server"
                                    SkinID="Finance_Text_ReadOnly" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <%--<td>
                                <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="Finance_Combo" AutoPostBack="True"
                                    OnSelectedIndexChanged="cmbStatus_SelectedIndexChanged" TabIndex="4">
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
                                <asp:Label ID="lblNoteNumber" runat="server" Text="Note number" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtNoteNumber" runat="server"
                                    TabIndex="5" SkinID="Finance_Text_Mid">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnNoteNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnNoteNumber_click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfCustomerDrCrNoteID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblNoteDate" runat="server" Text="Note date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <%-- <td class="calendar">
                            <asp:TextBox ID="txtNoteDate" runat="server" ValidationGroup="SavingValidation" AutoPostBack="true"
                                OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                TabIndex="6" />
                            <asp:Calendar ID="calNoteDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                OnSelectionChanged="calNoteDate_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceNoteDate" runat="server" TargetControlID="txtNoteDate"
                                PopupControlID="calNoteDate" BehaviorID="NoteDate" />
                        </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpNoteDate" runat="server" SkinID="Finance_DTP" TabIndex="6" AutoPostBack="true" OnSelectedDateChanged="dtpNoteDate_SelectedDateChanged">
                                </telerik:RadDatePicker>
                            </td>
                            <%--</tr>
                        <tr>--%>
                            <td>
                                <asp:Label ID="lblReferenceEntryNumber" runat="server" Text="Ref. entry no."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtReferenceEntryNumber" runat="server"
                                    SkinID="Finance_Text_Mid" TabIndex="7">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                                <asp:TextBox ID="txtEntryDate" runat="server" ValidationGroup="SavingValidation"
                                    AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="Finance_TextBox_For_Date"
                                    TabIndex="8" />
                                <asp:Calendar ID="calEntryDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                    OnSelectionChanged="calEntryDate_SelectionChanged"></asp:Calendar>
                                <asp:PopupControlExtender ID="pceEntryDate" runat="server" TargetControlID="txtEntryDate"
                                    PopupControlID="calEntryDate" BehaviorID="EntryDate" />
                            </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpEntryDate" runat="server" SkinID="Finance_DTP" TabIndex="8">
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
                    <asp:Label ID="lblSectionHeader1" runat="server" Text="Customer Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlCustomerInformation" runat="server">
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
                                <asp:Label ID="lblCustomerType" runat="server" Text="Customer type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCustomerType" runat="server" SkinID="Finance_Combo" OnSelectedIndexChanged="cmbCustomerType_SelectedIndexChanged" Enabled="false"
                                    AutoPostBack="true" TabIndex="10">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCustomerCode" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtCustomerCode" runat="server"
                                    SkinID="Finance_Text_Mid" AutoPostBack="True" OnTextChanged="txtCustomerCode_TextChanged"
                                    TabIndex="11">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomerCode_click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtCustomerDescription" runat="server"
                                    SkinID="Finance_Text_ReadOnly" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                                <asp:HiddenField ID="hdfGeneralLedgerAccountID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerName" runat="server" Text="Customer name"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtCustomerName" runat="server" ReadOnly="true" SkinID="Finance_Text"
                                    TabIndex="12" AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomerName_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerName" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomerName_Click" TabIndex="-1" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSalesPersonID" runat="server" Text="Sales person"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSalesPersonCode" runat="server" SkinID="Finance_Text_Mid"
                                    AutoPostBack="True" OnTextChanged="txtSalesPersonCode_TextChanged" TabIndex="13">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSalesPerson" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnSalesPerson_Click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtSalesPerson" runat="server" SkinID="Finance_Text_ReadOnly"
                                    TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfSalesPersonID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblSaleTypeGroupCode" runat="server" Text="Sale Type Group" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtSaleTypeGroupCode" runat="server" SkinID="Finance_Text_Mid" TabIndex="14"
                                    AutoCompleteType="Disabled" OnTextChanged="txtSaleTypeGroupCode_TextChanged" AutoPostBack="true">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnSaleTypeGroupCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnSaleTypeGroupCode_click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfSaleTypeGroupID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtSaleTypeGroupDescription" runat="server" SkinID="Finance_Text_ReadOnly" TabIndex="2"
                                    AutoCompleteType="Disabled">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerNoteDate" runat="server" Text="Customer note date" Visible="false"></asp:Label>
                            </td>

                            <%--<td class="calendar">
                                <asp:TextBox ID="txtCustomerNoteDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                    AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged"
                                    TabIndex="14" />
                                <asp:Calendar ID="calCustomerNoteDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                    OnSelectionChanged="calCustomerNoteDate_SelectionChanged"></asp:Calendar>
                                <asp:PopupControlExtender ID="pceCustomerNoteDate" runat="server" TargetControlID="txtCustomerNoteDate"
                                    PopupControlID="calCustomerNoteDate" BehaviorID="CustomerNoteDate">
                                </asp:PopupControlExtender>
                            </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpCustomerNoteDate" runat="server" Visible="false" SkinID="Finance_DTP" TabIndex="14">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblCustomerNoteNumber" runat="server" Text="Customer note no." Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtCustomerNoteNumber" runat="server" Visible="false"
                                    TabIndex="15" SkinID="Finance_Text_Mid">
                                </telerik:RadTextBox>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblPurposeCode" runat="server" Text="Purpose" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtPurposeCode" runat="server" Visible="false"
                                    TabIndex="17" SkinID="Finance_Text_Mid" AutoPostBack="true" OnTextChanged="txtPurposeCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnPurposeCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnPurposeCode_click" TabIndex="-1" Visible="false" />
                                <asp:HiddenField ID="hdfPurposeID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtPurposeDescription" runat="server"
                                    TabIndex="-1" SkinID="Finance_Text_ReadOnly" Visible="false">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblPayTerm" runat="server" Text="Pay term" SkinID="RequiredField"
                                    Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtPaytermCode" runat="server"
                                    Visible="false" TabIndex="16" SkinID="Finance_Text_Mid" AutoPostBack="True" OnTextChanged="txtPaytermCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnPayterm" runat="server" ImageUrl="../Image/Component_Search.png"
                                    Visible="false" OnClick="imgbtnPayterm_click" TabIndex="-1" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtPayterm" runat="server" SkinID="Finance_Text_ReadOnly"
                                    Visible="false" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfPaytermID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCurrency" runat="server" Text="Currency" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbCurrency" runat="server" SkinID="Finance_Combo" TabIndex="15"
                                    HighlightTemplatedItems="true" DropDownWidth="250px" AutoPostBack="true" OnSelectedIndexChanged="cmbCurrency_SelectedIndexChanged">
                                    <HeaderTemplate>
                                        <table>
                                            <tr>
                                                <td style="width: 100px; text-align: left;">
                                                    <asp:Label ID="lblISOCodeCap" runat="server" Text="Code"></asp:Label>
                                                </td>
                                                <td style="width: 150px; text-align: left;">
                                                    <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td style="width: 100px; text-align: left;">
                                                    <asp:Label ID="lblISOCode" runat="server" Text='<%# Eval("ISOCode")%>'></asp:Label>
                                                </td>
                                                <td style="width: 150px; text-align: left;">
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblExchangeRate" runat="server" Text="Exchange rate" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <%--<telerik:RadNumericTextBox ID="txtExchangeRate" runat="server" SkinID="Finance_Text_Mid"
                                TabIndex="19" EnabledStyle-HorizontalAlign="Right" MinValue="1" NumberFormat-DecimalDigits="4">
                            </telerik:RadNumericTextBox>--%>
                                <telerik:RadTextBox ID="txtExchangeRate" TabIndex="16" runat="server" SkinID="Finance_Text_Mid_ExchangeRate"
                                    EnabledStyle-HorizontalAlign="Right">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblBasicAmount" runat="server" Text="Sale Basic amount" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <%--<telerik:RadNumericTextBox ID="txtBasicAmount" runat="server" SkinID="Finance_Text_Mid"
                                TabIndex="20" EnabledStyle-HorizontalAlign="Right" MinValue="1" NumberFormat-DecimalDigits="4">
                            </telerik:RadNumericTextBox>--%>
                                <telerik:RadTextBox ID="txtBasicAmount" runat="server" EnabledStyle-HorizontalAlign="Right" AutoPostBack="true"
                                    SkinID="Finance_Text_Mid_AllowPositiveAndDecimal_4" TabIndex="17" OnTextChanged="txtBasicAmount_TextChanged">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkAutoAdjust" runat="server" Text="Auto adjust" TabIndex="18" />
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCustomerNoteTypeCode" runat="server" Text="Cust. note type" Visible="false"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtCustomerNoteTypeCode" runat="server"
                                    SkinID="Finance_Text_Mid" AutoPostBack="true" OnTextChanged="txtCustomerNoteTypeCode_TextChanged"
                                    TabIndex="13" Visible="false">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerNoteTypeCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnCustomerNoteTypeCode_click" TabIndex="-1" Visible="false" />
                                <asp:HiddenField ID="hdfCustomerNoteTypeID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtCustomerNoteTypeDescription"
                                    TabIndex="-1" runat="server" SkinID="Finance_Text_ReadOnly" Visible="false">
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
                    <asp:Label ID="lblSearchCriteriaInformation" runat="server" Text="Search Criteria Information"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlSearchCriteriaInformation" runat="server">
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
                                <asp:Label ID="lblRefDocType" runat="server" Text="Ref. doc. type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbReferencedocumenttype" runat="server" SkinID="Finance_Combo"
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbReferencedocumenttype_SelectedIndexChanged"
                                    TabIndex="19" DropDownWidth ="200px" >
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblRefDocNoForm" runat="server" Text="Invoice No."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtRefDocNoForm" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="20" AutoPostBack="true" OnTextChanged="txtRefDocNoForm_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnRefDocNoForm" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnRefDocNoForm_Click" />
                                <asp:HiddenField ID="hdfRefDocNoFromID" runat="server" />
                                <asp:HiddenField ID="hdfRefDocFromReferenceID" runat="server" />
                            </td>
                            <td></td>
                            <td></td>
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Details" CssClass="btn_TurGreen"
                                    TabIndex="21" OnClick="btnGetDetail_Click" ValidationGroup="SavingValidationDetail"
                                    CommandName="GetDetail" />
                            </td>

                        </tr>
                        <tr style="display: none">
                            <td>
                                <asp:Label ID="lblRefDocNoTo" runat="server" Text="Ref. doc. no. to"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtRefDocNoTo" runat="server" SkinID="Finance_Text_Mid" TabIndex="24"
                                    AutoPostBack="true" OnTextChanged="txtRefDocNoTo_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnRefDocNoTo" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnRefDocNoTo_Click" />
                                <asp:HiddenField ID="hdfRefDocNoToID" runat="server" />
                                <asp:HiddenField ID="hdfRefDocNoToReferenceID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblRefDocDateFrom" runat="server" Text="Ref. doc. date from"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                                <asp:TextBox ID="txtRefdatefrom" runat="server" SkinID="Finance_TextBox_For_Date"
                                    AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" TabIndex="25" />
                                <asp:Calendar ID="calRefdatefrom" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                    OnSelectionChanged="calRefdatefrom_SelectionChanged"></asp:Calendar>
                                <asp:PopupControlExtender ID="pceRefdatefrom" runat="server" TargetControlID="txtRefdatefrom"
                                    PopupControlID="calRefdatefrom" BehaviorID="Refdatefrom" />
                                <asp:HiddenField ID="hdfRefDocDateFromID" runat="server" />
                            </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpRefdatefrom" runat="server" SkinID="Finance_DTP" TabIndex="25">
                                </telerik:RadDatePicker>
                                <asp:HiddenField ID="hdfRefDocDateFromID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblRefDocDateTo" runat="server" Text="Ref. doc. date to"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                                <asp:TextBox ID="txtRefdateto" runat="server" SkinID="Finance_TextBox_For_Date" AutoPostBack="true"
                                    OnTextChanged="ValidateSelectedDate_TextChanged" TabIndex="26" />
                                <asp:Calendar ID="calRefdateto" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                    OnSelectionChanged="calRefdateto_SelectionChanged"></asp:Calendar>
                                <asp:PopupControlExtender ID="pceRefdateto" runat="server" TargetControlID="txtRefdateto"
                                    PopupControlID="calRefdateto" BehaviorID="Refdateto" />
                                <asp:HiddenField ID="hdfRefDocDateToID" runat="server" />
                            </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpRefdateto" runat="server" SkinID="Finance_DTP" TabIndex="26">
                                </telerik:RadDatePicker>
                                <asp:HiddenField ID="hdfRefDocDateToID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblRefDocBalAmtFrom" runat="server" Text="Ref. doc. bal. amt. from"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtRefDocBalAmtFrom" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="27" AutoPostBack="true">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr style="display: none">
                            <td>
                                <asp:Label ID="lblRefDocBalAmtTo" runat="server" Text="Ref. doc. bal. amt. to"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtRefDocBalAmtTo" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="28" AutoPostBack="true">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblDefaultAccount" runat="server" Text="Default Account"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtDefaultAccount" runat="server" SkinID="Finance_Text_Mid"
                                    TabIndex="29" AutoPostBack="true" OnTextChanged="txtDefaultAccount_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnDefaultAccount" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnDefaultAccount_Click" />
                                <asp:HiddenField ID="hdfDefaultAccounID" runat="server" />
                                <asp:HiddenField ID="hdfAllowOtherCurrency" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox AutoCompleteType="Disabled" ID="txtDefaultAccountDescription"
                                    runat="server" TabIndex="-1" SkinID="Finance_Text_ReadOnly">
                                </telerik:RadTextBox>
                            </td>
                            <td></td>
                            <td></td>
                            <td></td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader4" runat="server" Text="Account Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlAccountInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdAccountingInformation" OnNeedDataSource="grdAccountingInformation_NeedDataSource"
                                    OnPreRender="grdAccountingInformation_PreRender" OnItemDataBound="grdAccountingInformation_ItemDataBound"
                                    OnItemCommand="grdAccountingInformation_ItemCommand" OnItemCreated="grdAccountingInformation_ItemCreated"
                                    ClientSettings-Scrolling-SaveScrollPosition="false" runat="server" AutoGenerateColumns="false"
                                    AllowMultiRowSelection="true" SkinID="Finance_Grid_Without_Height" Height="150px" OnCustomAggregate="grdAccountingInformation_CustomAggregate"
                                    ShowFooter="true">
                                    <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="None">
                                        <CommandItemTemplate>
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdAccountingInformation)" TabIndex="21"> </asp:LinkButton>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="lblFixedColumnText" Text="Selected Account :" runat="server" SkinID="No_Skin"></asp:Label>
                                            <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                                ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                                InsertImageUrl="../Image/AddRecord.gif" DataType="System.Boolean">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                                HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.Boolean">
                                            </telerik:GridButtonColumn>
                                            <telerik:GridNumericColumn DataField="CustomerDebitCreditNoteDetailID" UniqueName="CustomerDebitCreditNoteDetailID"
                                                Visible="false" ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                                ReadOnly="true" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="CustomerDebitCreditNoteID" UniqueName="CustomerDebitCreditNoteID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="GeneralLedgerAccountID" UniqueName="GeneralLedgerAccountID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="GeneralLedgerAccountCode" UniqueName="GeneralLedgerAccountCode"
                                                HeaderText="[ Account Code ]" HeaderStyle-Width="110px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true" />
                                            <telerik:GridBoundColumn DataField="GeneralLedgerAccount" UniqueName="GeneralLedgerAccount"
                                                HeaderText="Account" HeaderStyle-Width="210px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridCheckBoxColumn DataField="AllowOtherCurrency" HeaderText="AllowOtherCurrency"
                                                HeaderStyle-Width="75px" UniqueName="AllowOtherCurrency" ItemStyle-VerticalAlign="Middle"
                                                ItemStyle-HorizontalAlign="Center" Visible="false" DataType="System.Boolean" />
                                            <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount#" HeaderText="Amount"
                                                DataType="System.Decimal" HeaderStyle-Width="100px" Aggregate="Custom" DataFormatString="{0:#####0.00}"
                                                FooterStyle-HorizontalAlign="Right" FooterText="Total : " HeaderStyle-Font-Bold="true"
                                                ItemStyle-HorizontalAlign="Right">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridTemplateColumn UniqueName="CostCenter" HeaderStyle-Width="80px" HeaderText="Cost Center"
                                                ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle" Visible="false">
                                                <EditItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnCostCenterDetail" runat="server" Text="..." OnClick="lnkbtnCostCenterDetail_Click"></asp:LinkButton>
                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridDropDownColumn DataField="RefDocSoftwareSubComponentID" UniqueName="RefDocSoftwareSubComponentID#"
                                                HeaderText="Ref. Doc. Type" HeaderStyle-Width="150px" DataType="System.Int16"
                                                ListTextField="Description" ListValueField="SoftwaresubcomponentID" DataSourceID="dsRefDocSoftwareSubComponentID"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Italic="true"
                                                ReadOnly="true" Visible="false" />
                                            <telerik:GridBoundColumn DataField="RefDocSoftwareSubComponent" UniqueName="RefDocSoftwareSubComponent"
                                                HeaderText="Ref. Doc. Type" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true"
                                                ReadOnly="true" />
                                            <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                                Visible="false" NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="RefDocNo" UniqueName="RefDocNo#" HeaderText="Invoice No."
                                                HeaderStyle-Width="110px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="RefDocDate" UniqueName="RefDocDate" HeaderText="Invoice Date"
                                                DataType="System.DateTime" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true"
                                                 DataFormatString="{0:dd-MM-yyyy}" >
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn DataField="RefDocAmount" UniqueName="RefDocAmount" HeaderText="Invoice Amount"
                                                DataType="System.Decimal" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" DataFormatString="{0:#####0.00}">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="RefDocBalanceAmount" UniqueName="RefDocBalanceAmount" DataFormatString="{0:#####0.00}"
                                                HeaderText="Invoice Bal. Amount" DataType="System.Decimal" HeaderStyle-Width="100px"
                                                HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>
                                             <telerik:GridBoundColumn DataField="CGSTRate" UniqueName="CGSTRate" HeaderText="CGST Rate %"
                                                DataType="System.Decimal" HeaderStyle-Width="70px" ItemStyle-VerticalAlign="Middle"
                                                DataFormatString="{0:#####0.00}" Visible="true" />
                                            <telerik:GridBoundColumn DataField="CGSTAmount" UniqueName="CGSTAmount" HeaderText="CGST Amount"
                                                DataType="System.Decimal" HeaderStyle-Width="70px" ItemStyle-VerticalAlign="Middle" Aggregate="Sum"
                                                FooterStyle-HorizontalAlign="Right" FooterStyle-Width="250px" DataFormatString="{0:#####0.00}"
                                                FooterStyle-VerticalAlign="Top" Visible="true" />
                                            <telerik:GridBoundColumn DataField="SGSTRate" UniqueName="SGSTRate" HeaderText="SGST Rate %"
                                                DataType="System.Decimal" HeaderStyle-Width="65px" ItemStyle-VerticalAlign="Middle"
                                                DataFormatString="{0:#####0.00}" Visible="true" />
                                            <telerik:GridBoundColumn DataField="SGSTAmount" UniqueName="SGSTAmount" HeaderText="SGST Amount"
                                                DataType="System.Decimal" HeaderStyle-Width="75px" ItemStyle-VerticalAlign="Middle" Aggregate="Sum"
                                                FooterStyle-HorizontalAlign="Right" FooterStyle-Width="250px" DataFormatString="{0:#####0.00}"
                                                FooterStyle-VerticalAlign="Top" Visible="true" />
                                            <telerik:GridBoundColumn DataField="IGSTRate" UniqueName="IGSTRate" HeaderText="IGST Rate %"
                                                DataType="System.Decimal" HeaderStyle-Width="65px" ItemStyle-VerticalAlign="Middle"
                                                DataFormatString="{0:#####0.00}" Visible="true" />
                                            <telerik:GridBoundColumn DataField="IGSTAmount" UniqueName="IGSTAmount" HeaderText="IGST Amount"
                                                DataType="System.Decimal" HeaderStyle-Width="75px" ItemStyle-VerticalAlign="Middle" Aggregate="Sum"
                                                FooterStyle-HorizontalAlign="Right" FooterStyle-Width="250px" DataFormatString="{0:#####0.00}"
                                                FooterStyle-VerticalAlign="Top" Visible="true" />
                                            <telerik:GridNumericColumn DataField="CGSTSaleTypeID" UniqueName="CGSTSaleTypeID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="CGSTSaleTypeTCDID" UniqueName="CGSTSaleTypeTCDID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="SGSTSaleTypeID" UniqueName="SGSTSaleTypeID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="SGSTSaleTypeTCDID" UniqueName="SGSTSaleTypeTCDID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="IGSTSaleTypeID" UniqueName="IGSTSaleTypeID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="IGSTSaleTypeTCDID" UniqueName="IGSTSaleTypeTCDID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                                HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark(Org.Lang.)"
                                                HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                                 ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"  HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                  ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime"  HeaderStyle-Width="150px"
                                                HeaderStyle-Font-Italic="true" />
                                            <%--<telerik:GridBoundColumn DataField="TCDAmount" UniqueName="TCDAmount" HeaderText="TCDAmount"
                                                DataType="System.Decimal" HeaderStyle-Width="100px" Aggregate="Custom" DataFormatString="{0:#####0.00}"
                                                FooterStyle-HorizontalAlign="Right" FooterText="Total : " HeaderStyle-Font-Bold="true"
                                                ItemStyle-HorizontalAlign="Right" Visible="false">
                                            </telerik:GridBoundColumn>--%>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings EnableRowHoverStyle="true">
                                        <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                                        <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                                    </ClientSettings>
                                    <PagerStyle AlwaysVisible="true" />
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <asp:Panel ID="pnlDisplayAmount" runat="server">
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
                    <td></td>
                    <td></td>
                    <td></td>
                    <td></td>
                    <td>
                        <asp:Label ID="lblDebitBaseAmount" runat="server" Text="Debit amount"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtDebitBaseamount" runat="server" SkinID="Finance_Text_ReadOnly_Mid"
                            AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right" TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                    <td>
                        <asp:Label ID="lblCreditBaseAmount" runat="server" Text="Credit amount"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox ID="txtCreditbaseamount" runat="server" SkinID="Finance_Text_ReadOnly_Mid"
                            AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right" TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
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
                                <telerik:RadGrid ID="grdInvoiceTCD" TabIndex="22" runat="server" SkinID="Finance_Grid_Without_Height_Max_Width_NoAddRow"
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
                                                            onkeydown="AddNewRow(grdInvoiceTCD)" TabIndex="23">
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
                                            <asp:Label ID="lblGST" runat="server" Text="GST Amount"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox TabIndex="-1" ID="txtGSTAmount" runat="server" SkinID="Finance_Text_ReadOnly_WithoutWidth" NumberFormat-DecimalDigits="2"
                                                EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled">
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
                                            <telerik:RadTextBox SkinID="Finance_Text_ReadOnly_WithoutWidth" ID="txtOutStandingDueAmount"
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
                                                TabIndex="24" OnClick="btnCalculate_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>

        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlremarks" runat="server">
                    <table class="PanelTable_1" border="0">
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
                                <asp:Label ID="lblParticulars" runat="server" Text="Remarks"></asp:Label>
                            </td>
                            <td colspan="7">
                                <telerik:RadTextBox ID="txtParticulars" runat="server" SkinID="Finance_Text_Remark_SingleLine"
                                    AutoCompleteType="Disabled" Width="99%">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>

        <div class="Control_Holder_Head" style="display: none;">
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
                                    AutoPostBack="True" TabIndex="25" OnTextChanged="txtReversalNumber_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnReversalNumber" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnReversalNumber_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfRevarsalCustomerDebitCreditNoteID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblReversalDate" runat="server" Text="Reversal date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <%--<td class="calendar">
                                <asp:TextBox ID="txtReversalDate" runat="server" SkinID="Finance_TextBox_For_Date"
                                    AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" TabIndex="33" />
                                <asp:Calendar ID="calReversalDate" runat="server" TabIndex="-1" SkinID="Finance_Calendar"
                                    OnSelectionChanged="calReversalDate_SelectionChanged"></asp:Calendar>
                                <asp:PopupControlExtender ID="pceReversalDate" runat="server" TargetControlID="txtReversalDate"
                                    PopupControlID="calReversalDate" BehaviorID="ReversalDate" />
                            </td>--%>
                            <td>
                                <telerik:RadDatePicker ID="dtpReversalDate" runat="server" SkinID="Finance_DTP" TabIndex="26">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblReversalRemark" runat="server" Text="Reversal remark"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtReversalRemark" runat="server" SkinID="Finance_Text" TabIndex="27">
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
                    <asp:Label ID="Label3" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlAdditionalInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <%-- <td style="width: 20%">
                                <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Document Management"
                                    TabIndex="28" CssClass="Operation_Button"></asp:LinkButton>
                            </td>--%>
                            <td style="width: 20%">
                                <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Upload Documents"
                                    CssClass="Operation_Button" TabIndex="33"></asp:LinkButton>
                            </td>
                            <td style="width: 20%">
                                <asp:LinkButton ID="lnkbtnCostCenterDetail" runat="server" Text="Define Cost Center"
                                    TabIndex="29" CssClass="Operation_Button" OnClick="lnkbtnCostCenter_Click"></asp:LinkButton>
                            </td>
                            <td style="width: 20%"></td>
                            <td style="width: 20%"></td>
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
                            Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="30"></asp:LinkButton>
                        <%--<telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                        AutoPostBack="true" DataType="System.Int32" OnTextChanged="txtRecord_TextChanged"
                        TabIndex="44">
                    </telerik:RadNumericTextBox>--%>
                        <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
                            TabIndex="31" OnTextChanged="txtRecord_TextChanged" AutoPostBack="true">
                        </telerik:RadTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next" TabIndex="32"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" TabIndex="33"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnAccountEffect" runat="server" Text="Account Effect" ToolTip="Click To View Transaction Account Effect"
                            OnClick="btnAccountEffect_Click" TabIndex="-1" CssClass="Operation_Button" Visible="false"
                            CommandName="SaveAndAuthorize1" />
                        <asp:Button ID="btnOpenGL" TabIndex="-1" runat="server" CssClass="Operation_Button"
                            Width="150px" CommandName="Save" OnClick="btnOpenGL_Click" Text="Open Ledger Statement"></asp:Button>
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            OnClick="btnPrint_Click" Width="45px" CommandName="Print" TabIndex="34" />
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            SkinID="Finance_Operation_Button" ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                            CommandName="Save" TabIndex="35" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" SkinID="Finance_Operation_Button" CommandName="Search" OnClick="btnSearch_Click"
                            TabIndex="36" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" OnClick="btnClear_Click" CommandName="Clear"
                            TabIndex="37" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" SkinID="Finance_Operation_Button" CommandName="Delete" OnClick="btnDelete_Click"
                            TabIndex="38" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" SkinID="Finance_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click"
                            TabIndex="39" />
                        <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            Width="87px" SkinID="Finance_Operation_Button" CommandName="SaveAndAuthorize" Visible="false"
                            ValidationGroup="SavingValidation" TabIndex="40" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="41" OnClick="btnLanguage_Click" />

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
                            <%--<telerik:RadWindow ID="RadWindow1" runat="server" ShowContentDuringLoad="true" Behaviors="Close, Move, Resize"
                            Title="Validation Errors" Height="300px" Width="300px" Font-Names="Lucida Fax"
                            Font-Size="Small" />--%>
                            <asp:ValidationSummary ID="vSummary_Detail" runat="server" ValidationGroup="SavingValidationDetail"
                                SkinID="MetaCube_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="[CUSTOMER DEBIT / CREDIT NOTE] : The Customer debit / credit note is a document raised by the company upon a Customer. A credit note issued by the company increases the liability of the company and a debit note decreases the liability of the company The “Maintain Customer Debit / Credit Note” screen allows you to record the details of account based debit / credit note issued by the Customer / company. An account based debit / credit note is created either for charges applicable to the Customer or to write off and write back or to track any other expenses. For the specified Note Type “Debit Note” the account code is debited to the Customer control account and for the specified Note Type “Credit Note” the account code is credited to the Customer control account."></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>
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
                        <asp:Label ID="Label5" runat="server" Text="Total Credit Amount :" Style="font-weight: bold;"></asp:Label>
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
        <asp:SqlDataSource ID="dsRefDocSoftwareSubComponentID" runat="server" OnInit="dsRefDocSoftwareSubComponentID_Init"></asp:SqlDataSource>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnSearchComponent" Style="display: none;" OnClick="btnSearchComponent_Click" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvOrganizationunit" runat="server" ControlToValidate="txtOrganizationunitcode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvNoteType" runat="server" ControlToValidate="cmbNoteType"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvNumberingType" runat="server" ControlToValidate="cmbNumberingType"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
            <%--<asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
            <asp:RequiredFieldValidator ID="rqfvNoteNumber" runat="server" ControlToValidate="txtNoteNumber"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvNoteDate" runat="server" ControlToValidate="dtpNoteDate"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvEntryDate" runat="server" ControlToValidate="dtpEntryDate"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomertype" runat="server" ControlToValidate="cmbCustomerType"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomerCode" runat="server" ControlToValidate="txtCustomerCode"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" Enabled="false"
                SetFocusOnError="true"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomerName" runat="server" Enabled="false"
                ControlToValidate="txtCustomerName" Display="None" ErrorMessage="*" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSalesPerson" runat="server" ControlToValidate="txtSalesPersonCode" Visible="false"
                Display="None" ErrorMessage="*" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvPayTerm" runat="server" ControlToValidate="txtPaytermCode"
                Enabled="false" Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"
                SetFocusOnError="true"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCurrency" runat="server" ControlToValidate="cmbCurrency"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvExchangeRate" runat="server" ControlToValidate="txtExchangeRate"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvBasicAmount" runat="server" ControlToValidate="txtBasicAmount"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <%--<asp:RequiredFieldValidator ID="rqfvReversalDate" runat="server" ControlToValidate="dtpReversalDate"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidation" SetFocusOnError="true"
                Enabled="false"> </asp:RequiredFieldValidator>--%>
            <asp:RequiredFieldValidator ID="rqfvOrganizationUnitDetail" runat="server" ControlToValidate="txtOrganizationunitcode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidationDetail"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomerTypeDetail" runat="server" ControlToValidate="cmbCustomerType"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidationDetail"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomerCodeDetail" runat="server" ControlToValidate="txtCustomerCode"
                Display="None" ErrorMessage="*" ValidationGroup="SavingValidationDetail" Enabled="false"
                SetFocusOnError="true"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCustomerNameDetail" runat="server" Enabled="false"
                ControlToValidate="txtCustomerName" Display="None" ErrorMessage="*" SetFocusOnError="True"
                ValidationGroup="SavingValidationDetail"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSalesPersonDetail" runat="server" ControlToValidate="txtSalesPersonCode" Visible="false"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidationDetail"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCurrencyDetail" runat="server" ControlToValidate="cmbCurrency"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidationDetail"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvcmbReferencedocumenttype" runat="server" ControlToValidate="cmbReferencedocumenttype"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidationDetail"></asp:RequiredFieldValidator>
            <%--<asp:RequiredFieldValidator ID="rqfvSaleTypeGroup" runat="server" ControlToValidate="txtSaleTypeGroupCode"
                Display="None" ErrorMessage="Please Provide Sale Type" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
        </asp:Panel>
    </form>
</body>
</html>

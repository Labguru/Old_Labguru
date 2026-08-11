<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TReceivingRowJob.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_TReceivingRowJob" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("btnExport") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            
            function Open_ScanRx(varReceiveRowJobID, varReferenceID, varReceivingJobDetailID, varCustomerID, varOfficeID, varGridIndex) {
                var oWnd = radopen("../ProductionPlanning/pg_pp_TScanRx.aspx?ReceiveRowJobID=" + varReceiveRowJobID + "&ReferenceID=" + varReferenceID + "&ReceivingJobDetailID=" + varReceivingJobDetailID + "&CustomerID=" + varCustomerID + "&OfficeID=" + varOfficeID + "&GridIndex=" + varGridIndex, "RadWindow1");
                oWnd.Center();
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmTCollectNewJob" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
        ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1"
        ClientEvents-OnRequestStart="gridRequestStart" EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdReceivingRowJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdReceivingRowJob">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdReceivingRowJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />                    
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJobdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJobdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJobdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnExport">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJobdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJobdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJobdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJobdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJobdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJobdetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtReceivingJobNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdReceivingRowJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnReceivingJobno">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlReceivingRowJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDefaultInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdReceivingRowJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOUCalendarStartingDate" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCollectJobNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbNumberingType">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveFrom" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEffectiveTo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCollectJobNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbReceivingMode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbReceivingMode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblCourierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCourierID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCourierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCourierDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnCourierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblTrackingNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtTrackingNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblDeliveryBoyCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDeliveryBoyID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnDeliveryBoyCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdReceivingRowJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCourierCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCourierCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCourierDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCourierID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDeliveryBoyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDeliveryBoyDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDeliveryBoyID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                    Text="COLLECT NEW JOB"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/Pages_Screen_Help.gif" vspace="-20px" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlReceivingRowJob" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_3">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_5">
                        </td>
                        <td class="TD1_6">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged" TabIndex="1"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnOrganizationUnit" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnOrganizationUnit_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                            <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblNumberingType" runat="server" Text="Num. system" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbNumberingType" runat="server" SkinID="Pages_Combo" HighlightTemplatedItems="true"
                                AutoPostBack="true" OnSelectedIndexChanged="cmbNumberingType_SelectedIndexChanged"
                                TabIndex="2">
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
                            <telerik:RadTextBox ID="txtNumberingTypeDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfEffectiveFrom" runat="server" />
                            <asp:HiddenField ID="hdfEffectiveTo" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCollectJobNo" runat="server" Text="Collect job no." SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtReceivingJobNo" runat="server"
                                TabIndex="3" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnReceivingJobno" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnReceivingJobno_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfReceivingJobNo" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblReceivingJobDate" runat="server" Text="Collect job date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpReceivingJobDate" runat="server"
                                TabIndex="4">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblReferenceEntryNo" runat="server" Text="Ref. entry no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtReferenceEntryNo" runat="server"
                                AutoCompleteType="Disabled" TabIndex="5">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEntryDate" runat="server" Text="Entry date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEntryDate" runat="server" TabIndex="6">
                            </telerik:RadDatePicker>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblReceivingMode" runat="server" Text="Collecting mode" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbReceivingMode" runat="server" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbReceivingMode_SelectedIndexChanged" TabIndex="7">
                            </telerik:RadComboBox>
                        </td>
                        <td valign="top">
                            <asp:Label ID="lblRemarks" runat="server" Text="Remarks"></asp:Label>
                        </td>
                        <td colspan="5">
                            <telerik:RadTextBox ID="txtRemarks" runat="server" SkinID="Pages_Text_Remark" TabIndex="8">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                             <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                 AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged" TabIndex="9">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="~/Image/Component_Search.png"
                                 OnClick="imgbtnCustomer_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfCustomerID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                 AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblStartDate" runat="server" Text="From Date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartDate" runat="server" TabIndex="9">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblEndDate" runat="server" Text="To Date"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEndDate" runat="server"  TabIndex="9">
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
                <asp:Label ID="lblSectionHeaderDataHistory" runat="server" Text="Default Information"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlDefaultInformation" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_3">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_5">
                        </td>
                        <td class="TD1_6">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCourierCode" runat="server" Text="Courier" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCourierCode" runat="server" SkinID="Pages_Text_Mid" AutoPostBack="true"
                                OnTextChanged="txtCourierCode_TextChanged" TabIndex="9">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCourierCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCourierCode_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCourierDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfCourierID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblTrackingNo" runat="server" Text="Tracking no." SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtTrackingNo" runat="server" TabIndex="10">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblDeliveryBoyCode" runat="server" Text="Delivery person" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtDeliveryBoyCode" runat="server"
                                AutoPostBack="True" AutoCompleteType="Disabled" OnTextChanged="txtDeliveryBoyCode_TextChanged"
                                TabIndex="11">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnDeliveryBoyCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnDeliveryBoyCode_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfDeliveryBoyID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" ID="txtDeliveryBoyDescription" runat="server"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkDefaultValue" runat="server" Text="Is default value" AutoPostBack="true"
                                TabIndex="12" SkinID="Pages_CheckBox_NotAvalilableSearchFieldIndicator" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblReceivingRowJob" runat="server" Text="Collect Job Detail" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label>
            </a>
        </h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlReceivingRowJobdetail" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdReceivingRowJob" runat="server" OnNeedDataSource="grdReceivingRowJob_NeedDataSource"
                                SkinID="Pages_Grid_Without_Height" OnPreRender="grdReceivingRowJob_PreRender"
                                OnItemCommand="grdReceivingRowJob_ItemCommand" OnItemDataBound="grdReceivingRowJob_ItemDataBound"
                                OnItemCreated="grdReceivingRowJob_ItemCreated" Height="270px" ShowFooter="true" EnableLinqExpressions="false" GridLines="None">
                                <MasterTableView CommandItemDisplay="Top">
                                    <CommandItemTemplate>
                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                            onkeydown="AddNewRow(grdReceivingRowJob)" TabIndex="13">
                                        </asp:LinkButton>
                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="lblFixedColumnText" Text="Selected Customer : " runat="server" SkinID="NoSkin"></asp:Label>
                                        <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin"></asp:Label>
                                    </CommandItemTemplate>
                                    <Columns>
                                        <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                            ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                            UpdateImageUrl="../App_Themes/PagesSkin/Grid/Update.gif" CancelImageUrl="../App_Themes/PagesSkin/Grid/Cancel.gif"
                                            EditImageUrl="../Image/False.JPG" InsertImageUrl="../Image/AddRecord.gif">
                                        </telerik:GridEditCommandColumn>
                                        <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                            HeaderStyle-Width="50px" ImageUrl="../Image/False.JPG" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridButtonColumn>
                                        <telerik:GridNumericColumn DataField="ReceivingRowJobDetailID" UniqueName="ReceivingRowJobDetailID"
                                            Visible="false" ReadOnly="true" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            ReadOnly="true" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="ReceivingRowJobID" UniqueName="ReceivingRowJobID"
                                            Visible="false" NumericType="Number" />


                                         <telerik:GridBoundColumn DataField="IncomingCourierTrackingNo" UniqueName="IncomingCourierTrackingNo"
                                            HeaderText="Tracking No." HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true" />

                                         <telerik:GridNumericColumn DataField="CourierID" UniqueName="CourierID" Visible="false"
                                            NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="CourierCode" UniqueName="CourierCode@" HeaderText="Courier Code"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="Courier" UniqueName="Courier$" HeaderText="Courier"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />                                    
                                        

                                        <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID#" Visible="false"
                                            NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="CustomerCode" UniqueName="CustomerCode" HeaderText="Code"
                                            HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <telerik:GridNumericColumn DataField="CustomerBranchID" UniqueName="CustomerBranchID#"
                                            Visible="false" NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="CustomerBranchCode" UniqueName="CustomerBranchCode"
                                            HeaderText="Code" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="CustomerBranch" UniqueName="CustomerBranch" HeaderText="Office"
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <telerik:GridNumericColumn DataField="DeliveryBoyEmployeeID" UniqueName="DeliveryBoyEmployeeID"
                                            Visible="false" NumericType="Number" /> 
                                        <telerik:GridBoundColumn DataField="DeliveryBoyEmployeeCode" UniqueName="DeliveryBoyEmployeeCode@"
                                            HeaderText="Delivery Person Code" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridBoundColumn DataField="DeliveryBoyEmployee" UniqueName="DeliveryBoyEmployee$"
                                            HeaderText="Delivery Person" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                       

                                         <telerik:GridTemplateColumn HeaderStyle-Width="70px" HeaderText="Scan Rx" DataField="ScanRx" UniqueName="ScanRx"
                                                DataType="System.string" ItemStyle-HorizontalAlign="Center">
                                                <EditItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnCaseDetails" runat="server" ForeColor="Blue" Text="Rx"
                                                        ToolTip="Click to view case details" OnClick="lnkbtnCaseDetails_Click"></asp:LinkButton>
                                                </EditItemTemplate>
                                            </telerik:GridTemplateColumn>

                                        <telerik:GridNumericColumn DataField="NoOfCases" HeaderText="No. Of Cases Received"
                                            DataType="System.Decimal" HeaderStyle-Width="100px" UniqueName="NoOfCases" Aggregate="Sum" FooterText=" ">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridNumericColumn DataField="NoOfCasesSent" HeaderText="No. Of Cases Sent"
                                            DataType="System.Decimal" HeaderStyle-Width="80px" UniqueName="NoOfCasesSent" Aggregate="Sum" FooterText=" ">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridCheckBoxColumn DataField="ShippingCharges" HeaderText="Shipping Charges"
                                            DataType="System.Boolean" HeaderStyle-Width="60px" UniqueName="ShippingCharges"
                                            ItemStyle-HorizontalAlign="Center">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridNumericColumn DataField="Weight" HeaderText="Weight" DataType="System.Decimal"
                                            HeaderStyle-Width="80px" UniqueName="Weight">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridNumericColumn DataField="Rate" HeaderText="Rate" DataType="System.Decimal"
                                            HeaderStyle-Width="80px" UniqueName="Rate">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridNumericColumn DataField="Amount" HeaderText="Amount" DataType="System.Decimal"
                                            HeaderStyle-Width="80px" UniqueName="Amount" Visible="false">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark" HeaderText="Remark"
                                            HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="Remark1" UniqueName="Remark1" HeaderText="Remark1"
                                            HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" />
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                            ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridCheckBoxColumn DataField="RateFix" HeaderText="RateFix" DataType="System.Boolean"
                                            HeaderStyle-Width="60px" UniqueName="RateFix" ItemStyle-HorizontalAlign="Center"
                                            Visible="false">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridNumericColumn DataField="RatePerShipment" HeaderText="RatePerShipment"
                                            DataType="System.Decimal" HeaderStyle-Width="80px" UniqueName="RatePerShipment"
                                            Visible="false">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridNumericColumn DataField="ShipmentRateSheetID" HeaderText="ShipmentRateSheetID"
                                            DataType="System.Decimal" HeaderStyle-Width="80px" UniqueName="ShipmentRateSheetID"
                                            Visible="false">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridCheckBoxColumn DataField="ShippingChargeApply" HeaderText="ShippingChargeApply"
                                            DataType="System.Boolean" HeaderStyle-Width="60px" UniqueName="ShippingChargeApply"
                                            ItemStyle-HorizontalAlign="Center" Visible="false">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridCheckBoxColumn DataField="CreditGiven" HeaderText="Credit Given" DataType="System.Boolean"
                                            HeaderStyle-Width="70px" UniqueName="CreditGiven" ItemStyle-HorizontalAlign="Center"
                                            ReadOnly="true">
                                        </telerik:GridCheckBoxColumn>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious" runat="server" Text="<" CssClass="Operation_Button"
                        CommandName="Previous" OnClick="lnkbtnPrevious_Click"></asp:LinkButton>
                    <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32">
                        <NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                            AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
                    </telerik:RadNumericTextBox>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" Text=">" CssClass="Operation_Button"
                        CommandName="Next" OnClick="lnkbtnNext_Click"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord" OnClick="lnkbtnGo_Click"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td valign="middle" align="right">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" CommandName="Save" OnClick="btnSave_Click" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" CommandName="Clear" OnClick="btnClear_Click" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" CommandName="Delete" OnClick="btnDelete_Click" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="55px" CommandName="Language" />
                    <asp:Button ID="btnExport" runat="server" Text="Print" CommandName="Print" CssClass="Operation_Button"
                        OnClick="btnExport_Click" Width="55px"></asp:Button>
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
                    <td>
                        <asp:Label ID="lblMessage" runat="server" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                            SkinID="DentaSoft_vSummary" />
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
                    <asp:Label ID="lblUserInformation" runat="server" Text="[RECEIVING JOB] : "></asp:Label>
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
        </table>
    </telerik:RadToolTip>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvOrganizationUnit" runat="server" ControlToValidate="txtOrganizationUnitCode"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvNumberingType" runat="server" ControlToValidate="cmbNumberingType"
            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvReceivingJobNo" runat="server" ControlToValidate="txtReceivingJobNo"
            ErrorMessage="*" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
        </asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvReceivingJobDate" runat="server" ControlToValidate="dtpReceivingJobDate"
            ErrorMessage="*" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
        </asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvEntryDate" runat="server" ControlToValidate="dtpEntryDate"
            ErrorMessage="*" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
        </asp:RequiredFieldValidator>
        <asp:RequiredFieldValidator ID="rqfvReceivingMode" runat="server" ControlToValidate="cmbReceivingMode"
            ErrorMessage="*" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
        </asp:RequiredFieldValidator>
    </asp:Panel>
    </form>
</body>
</html>

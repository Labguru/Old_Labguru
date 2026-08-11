<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pm_acc_TProcessEmployeeEarning.aspx.cs"
    Inherits="DentaSoft.Account.pg_pm_acc_TProcessEmployeeEarning" Theme="MetaCubeSkin"
    StylesheetTheme="HRSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script type="text/javascript" src="../Scripts/collapsible_div.js"></script>
    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock2" runat="server">

        <script type="text/javascript">

            function GetRadWindow() {
                var oWindow = null;
                if (window.radWindow) oWindow = window.radWindow;
                else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow;
                return oWindow;
            }
            function SendAndClose() {
                var oWindow = GetRadWindow();
                var arg = new Array(1);
                arg[0] = document.getElementById("hdfEarningDeductionID").value;
                oWindow.Close(arg);  
            }
            function CloseWin() {
                if (event.keyCode == 27) {
                    var oWindow = GetRadWindow();
                    var arg = new Array(1);
                    arg[0] = 0;
                    oWindow.Close(arg);
                }
            }
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmTProcessEmployeeEarning" runat="server" defaultbutton="btnrdwinclose"
    onkeydown="CloseWin()">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnResponseEnd="OnResponseEnd"
        DefaultLoadingPanelID="RadAjaxLoadingPanel1" ClientEvents-OnRequestStart="centerLoadingPanel"
        EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEarningInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShiftOTInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlShiftDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlPenaltyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCommissionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdEarningInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdEarningInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdDeductionInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdShiftOTInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdShiftOTInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdShiftDeductionInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdShiftDeductionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdCommissionInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdCommissionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdPenaltyInformation">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdPenaltyInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOTAdjustedAmount">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOTAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDeductionAdjustedAmount">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDeductionAmount" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="EMPLOYEE EARNING/DEDUCTION"
                    CssClass="Screen_HeaderInformation" SkinID="ScreenInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/HR_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <br />
        <br />
        <div class="Control_Holder">
            <asp:Panel ID="pnlEarningInformation" runat="server" Visible="false">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdEarningInformation"
                                runat="server"
                                AutoGenerateColumns="false"
                                OnNeedDataSource="grdEarningInformation_NeedDataSource"
                                OnPreRender="grdEarningInformation_PreRender"
                                AllowMultiRowEdit="true" 
                                OnItemDataBound="grdEarningInformation_ItemDataBound"
                                OnItemCreated="grdEarningInformation_ItemCreated"
                                SkinID="HR_Grid_Without_Height_NoAddRow"
                                Height="250px"
                                TabIndex="1">
                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-Height="7px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdEarningInformation_ToggleRowSelection"
                                                    AutoPostBack="True" Checked='<%# Eval("Select")%>' />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdEarningInformation_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="ProcessEmployeePaymentReceiptDetailDetailID"
                                            UniqueName="ProcessEmployeePaymentReceiptDetailDetailID" DataType="System.Int32"
                                            HeaderStyle-Width="150px" NumericType="Number" Visible="false" ReadOnly="true" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="ProcessEmployeePaymentReceiptDetailID" UniqueName="ProcessEmployeePaymentReceiptDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="OtherPaymentDeductionID" UniqueName="OtherPaymentDeductionID"
                                            Visible="false" NumericType="Number" DataType="System.Byte" />
                                        <telerik:GridNumericColumn DataField="RefDocSoftwaresubcomponentID" UniqueName="RefDocSoftwaresubcomponentID"
                                            Visible="false" NumericType="Number" DataType="System.Int16" />
                                        <telerik:GridBoundColumn DataField="RefDocSoftwaresubcomponent" UniqueName="RefDocSoftwaresubcomponent"
                                            HeaderText="Reference Document" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                            ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocDetailID" UniqueName="RefDocDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="RefDocNo" UniqueName="RefDocNo" HeaderText="Document Number"
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="RefDocDate" UniqueName="RefDocDate"
                                            HeaderText="Document Date" DataType="System.DateTime" HeaderStyle-Width="150px" ReadOnly="true"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="AccountCode" UniqueName="AccountCode" HeaderText="Account Code"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" ReadOnly="true" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Account" UniqueName="Account" HeaderText="Account"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" ReadOnly="true" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="CurrencyID" UniqueName="CurrencyID" Visible="false"
                                            NumericType="Number" DataType="System.Byte" />
                                        <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ReadOnly="true" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="RefDocAmount" UniqueName="RefDocAmount" HeaderText="Amount"
                                            HeaderStyle-Font-Italic="true"  DataType="System.Decimal"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridBoundColumn DataField="DueAmount" UniqueName="DueAmount" HeaderText="Due Amount"
                                            HeaderStyle-Font-Italic="true"  DataType="System.Decimal"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Earned Amount"
                                            HeaderStyle-Font-Bold="true"  DataType="System.Decimal" HeaderStyle-Width="150px"
                                            ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridBoundColumn DataField="PaidAmount" UniqueName="PaidAmount" HeaderText="Paid Amount"
                                            HeaderStyle-Font-Italic="true"  DataType="System.Decimal"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                             DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"  ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true" 
                                              HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlDeductionInformation" runat="server" Visible="false">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdDeductionInformation" runat="server" AutoGenerateColumns="false"
                                OnNeedDataSource="grdDeductionInformation_NeedDataSource" OnPreRender="grdDeductionInformation_PreRender"
                                AllowMultiRowEdit="true" OnItemDataBound="grdDeductionInformation_ItemDataBound"
                                OnItemCreated="grdDeductionInformation_ItemCreated"
                                SkinID="HR_Grid_Without_Height_NoAddRow" Height="250px" TabIndex="1">
                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-Height="7px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdDeductionInformation_ToggleRowSelection"
                                                    AutoPostBack="True" Checked='<%# Eval("Select")%>' />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdDeductionInformation_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="ProcessEmployeePaymentReceiptDetailDetailID"
                                            UniqueName="ProcessEmployeePaymentReceiptDetailDetailID" DataType="System.Int32"
                                            HeaderStyle-Width="150px" NumericType="Number" Visible="false" ReadOnly="true" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="ProcessEmployeePaymentReceiptDetailID" UniqueName="ProcessEmployeePaymentReceiptDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="OtherPaymentDeductionID" UniqueName="OtherPaymentDeductionID"
                                            Visible="false" NumericType="Number" DataType="System.Byte" />
                                        <telerik:GridNumericColumn DataField="RefDocSoftwaresubcomponentID" UniqueName="RefDocSoftwaresubcomponentID"
                                            Visible="false" NumericType="Number" DataType="System.Int16" />
                                        <telerik:GridBoundColumn DataField="RefDocSoftwaresubcomponent" UniqueName="RefDocSoftwaresubcomponent"
                                            HeaderText="Reference Document" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocDetailID" UniqueName="RefDocDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="RefDocNo" UniqueName="RefDocNo" HeaderText="Document Number"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" ReadOnly="true" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="RefDocDate" UniqueName="RefDocDate"
                                            HeaderText="Document Date" DataType="System.DateTime" HeaderStyle-Width="150px" ReadOnly="true"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="AccountCode" UniqueName="AccountCode" HeaderText="Account Code"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" ReadOnly="true" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Account" UniqueName="Account" HeaderText="Account"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" ReadOnly="true" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="CurrencyID" UniqueName="CurrencyID" Visible="false"
                                            NumericType="Number" DataType="System.Byte" />
                                        <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ReadOnly="true" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="RefDocAmount" UniqueName="RefDocAmount" HeaderText="Amount"
                                            HeaderStyle-Font-Italic="true" DataType="System.Decimal"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridBoundColumn DataField="DueAmount" UniqueName="DueAmount" HeaderText="Due Amount"
                                            HeaderStyle-Font-Italic="true" DataType="System.Decimal"
                                             HeaderStyle-Width="100px" HeaderStyle-Font-Bold="true" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Deduction Amount"
                                            DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridBoundColumn DataField="PaidAmount" UniqueName="PaidAmount" HeaderText="Paid Amount"
                                            HeaderStyle-Font-Italic="true"  DataType="System.Decimal"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                             DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" ReadOnly="true"  />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true" 
                                             HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlShiftOTInformation" runat="server" Visible="false">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdShiftOTInformation" runat="server" AutoGenerateColumns="false"
                                OnNeedDataSource="grdShiftOTInformation_NeedDataSource" OnPreRender="grdShiftOTInformation_PreRender"
                                AllowMultiRowEdit="true" OnItemDataBound="grdShiftOTInformation_ItemDataBound"
                                SkinID="HR_Grid_Without_Height_NoAddRow" Height="250px" TabIndex="1">
                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-Height="7px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdShiftOTInformation_ToggleRowSelection"
                                                    AutoPostBack="True" Checked='<%# Eval("Select")%>' />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdShiftOTInformation_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="ProcessEmployeePaymentReceiptDetailDetailID"
                                            UniqueName="ProcessEmployeePaymentReceiptDetailDetailID" DataType="System.Int32"
                                            HeaderStyle-Width="150px" NumericType="Number" Visible="false" ReadOnly="true" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="ProcessEmployeePaymentReceiptDetailID" UniqueName="ProcessEmployeePaymentReceiptDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="OtherPaymentDeductionID" UniqueName="OtherPaymentDeductionID"
                                            Visible="false" NumericType="Number" DataType="System.Byte" />
                                        <telerik:GridNumericColumn DataField="RefDocSoftwaresubcomponentID" UniqueName="RefDocSoftwaresubcomponentID"
                                            Visible="false" NumericType="Number" DataType="System.Int16" />
                                        <telerik:GridBoundColumn DataField="RefDocSoftwaresubcomponent" UniqueName="RefDocSoftwaresubcomponent"
                                            HeaderText="Reference Document" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocDetailID" UniqueName="RefDocDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="RefDocNo" UniqueName="RefDocNo" HeaderText="Document Number"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" ReadOnly="true" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="RefDocDate" UniqueName="RefDocDate"
                                            HeaderText="Document Date" ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ShiftCode" UniqueName="ShiftCode" HeaderText="Shift Code"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" ReadOnly="true" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Shift" UniqueName="Shift" HeaderText="Shift"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" ReadOnly="true" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="CurrencyID" UniqueName="CurrencyID" Visible="false"
                                            NumericType="Number" DataType="System.Byte" />
                                        <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ReadOnly="true" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridDateTimeColumn DataField="TimeIn" UniqueName="TimeIn" HeaderText="Time In"
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="80px" PickerType="TimePicker"
                                            DataFormatString="{0 :hh:mm tt}">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="TimeOut" UniqueName="TimeOut" ReadOnly="true"
                                            HeaderText="Time Out" DataType="System.DateTime" HeaderStyle-Width="80px" PickerType="TimePicker"
                                            DataFormatString="{0 :hh:mm tt}">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="ActualTimeIn" UniqueName="ActualTimeIn" HeaderText="Actual Time In"
                                            DataType="System.DateTime" ReadOnly="true" HeaderStyle-Width="100px" PickerType="TimePicker"
                                            DataFormatString="{0 :hh:mm tt}">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="ActualTimeOut" UniqueName="ActualTimeOut"
                                            ReadOnly="true" HeaderText="Actual Time Out" DataType="System.DateTime" HeaderStyle-Width="100px"
                                            PickerType="TimePicker" DataFormatString="{0 :hh:mm tt}">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="OverTime" UniqueName="OverTime" HeaderText="Over Time"
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="90px" PickerType="TimePicker"
                                            DataFormatString="{0 :HH:mm}">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridNumericColumn DataField="OverTimeRate" UniqueName="OverTimeRate" HeaderText="Over Time Rate"
                                            ReadOnly="true" HeaderStyle-Font-Italic="true" NumericType="Number" DataType="System.Decimal"
                                            Visible="false" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridNumericColumn DataField="DueAmount" UniqueName="DueAmount" HeaderText="Due Amount"
                                            HeaderStyle-Font-Italic="true" NumericType="Number" DataType="System.Decimal"
                                            ReadOnly="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom"
                                            Visible="false" />
                                        <telerik:GridNumericColumn DataField="Amount" UniqueName="Amount" HeaderText="Over Time Amount"
                                            NumericType="Number" DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Bottom" HeaderStyle-Font-Bold="false" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                            ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlShiftDeductionInformation" runat="server" Visible="false">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdShiftDeductionInformation" runat="server" AutoGenerateColumns="false"
                                OnNeedDataSource="grdShiftDeductionInformation_NeedDataSource" OnPreRender="grdShiftDeductionInformation_PreRender"
                                AllowMultiRowEdit="true" OnItemDataBound="grdShiftDeductionInformation_ItemDataBound"
                                SkinID="HR_Grid_Without_Height_NoAddRow" Height="250px" TabIndex="1">
                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-Height="7px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdShiftDeductionInformation_ToggleRowSelection"
                                                    AutoPostBack="True" Checked='<%# Eval("Select")%>' />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdShiftDeductionInformation_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="ProcessEmployeePaymentReceiptDetailDetailID"
                                            UniqueName="ProcessEmployeePaymentReceiptDetailDetailID" DataType="System.Int32"
                                            HeaderStyle-Width="150px" NumericType="Number" Visible="false" ReadOnly="true" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="ProcessEmployeePaymentReceiptDetailID" UniqueName="ProcessEmployeePaymentReceiptDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="OtherPaymentDeductionID" UniqueName="OtherPaymentDeductionID"
                                            Visible="false" NumericType="Number" DataType="System.Byte" />
                                        <telerik:GridNumericColumn DataField="RefDocSoftwaresubcomponentID" UniqueName="RefDocSoftwaresubcomponentID"
                                            Visible="false" NumericType="Number" DataType="System.Int16" />
                                        <telerik:GridBoundColumn DataField="RefDocSoftwaresubcomponent" UniqueName="RefDocSoftwaresubcomponent"
                                            HeaderText="Reference Document" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocDetailID" UniqueName="RefDocDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="RefDocNo" UniqueName="RefDocNo" HeaderText="Document Number"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" ReadOnly="true" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="RefDocDate" UniqueName="RefDocDate"
                                            HeaderText="Document Date" ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ShiftCode" UniqueName="ShiftCode" HeaderText="Shift Code"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" ReadOnly="true" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="Shift" UniqueName="Shift" HeaderText="Shift"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" ReadOnly="true" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="CurrencyID" UniqueName="CurrencyID" Visible="false"
                                            NumericType="Number" DataType="System.Byte" />
                                        <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ReadOnly="true" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridDateTimeColumn DataField="TimeIn" UniqueName="TimeIn" HeaderText="Time In"
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="80px" PickerType="TimePicker"
                                            DataFormatString="{0 :hh:mm tt}">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="TimeOut" UniqueName="TimeOut" ReadOnly="true"
                                            HeaderText="Time Out" DataType="System.DateTime" HeaderStyle-Width="80px" PickerType="TimePicker"
                                            DataFormatString="{0 :hh:mm tt}">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="ActualTimeIn" UniqueName="ActualTimeIn" HeaderText="Actual Time In"
                                            DataType="System.DateTime" ReadOnly="true" HeaderStyle-Width="100px" PickerType="TimePicker"
                                            DataFormatString="{0 :hh:mm tt}">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="ActualTimeOut" UniqueName="ActualTimeOut"
                                            ReadOnly="true" HeaderText="Actual Time Out" DataType="System.DateTime" HeaderStyle-Width="100px"
                                            PickerType="TimePicker" DataFormatString="{0 :hh:mm tt}">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridDateTimeColumn DataField="DeductionTime" UniqueName="DeductionTime"
                                            HeaderText="Deduction Time" DataType="System.DateTime" ReadOnly="true" HeaderStyle-Width="100px"
                                            PickerType="TimePicker" DataFormatString="{0 :HH:mm}">
                                        </telerik:GridDateTimeColumn>
                                        <telerik:GridNumericColumn DataField="DeductionRate" UniqueName="DeductionRate" HeaderText="Deduction Rate"
                                            HeaderStyle-Font-Italic="true" NumericType="Number" DataType="System.Decimal"
                                            Visible="false" ReadOnly="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridNumericColumn DataField="DueAmount" UniqueName="DueAmount" HeaderText="Due Amount"
                                            HeaderStyle-Font-Italic="true" NumericType="Number" DataType="System.Decimal"
                                            ReadOnly="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom"
                                            Visible="false" />
                                        <telerik:GridNumericColumn DataField="Amount" HeaderStyle-Font-Bold="true" UniqueName="Amount"
                                            HeaderText="Deduction Amount" NumericType="Number" DataType="System.Decimal"
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                            ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlShiftOTInformation_Biometrics" runat="server" Visible="false">
                <table class="PanelTable">
                    <tr>
                        <td colspan="6">
                            <telerik:RadGrid ID="grdShiftOTInformation_Biometrics" runat="server" AutoGenerateColumns="false"
                                OnNeedDataSource="grdShiftOTInformation_Biometrics_NeedDataSource" OnPreRender="grdShiftOTInformation_Biometrics_PreRender"
                                AllowMultiRowEdit="true" OnItemDataBound="grdShiftOTInformation_Biometrics_ItemDataBound"
                                OnItemCreated="grdShiftOTInformation_Biometrics_ItemCreated"
                                SkinID="HR_Grid_Without_Height_NoAddRow" Height="250px" TabIndex="1">
                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" Visible="false"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" ItemStyle-Height="7px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdShiftOTInformation_Biometrics_ToggleRowSelection"
                                                    AutoPostBack="True" Checked='<%# Eval("Select")%>' />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdShiftOTInformation_Biometrics_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="ProcessEmployeePaymentReceiptDetailDetailID"
                                            UniqueName="ProcessEmployeePaymentReceiptDetailDetailID" DataType="System.Int32"
                                            HeaderStyle-Width="150px" NumericType="Number" Visible="false" ReadOnly="true" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="ProcessEmployeePaymentReceiptDetailID" UniqueName="ProcessEmployeePaymentReceiptDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="OtherPaymentDeductionID" UniqueName="OtherPaymentDeductionID"
                                            Visible="false" NumericType="Number" DataType="System.Byte" />
                                        <telerik:GridNumericColumn DataField="RefDocSoftwaresubcomponentID" UniqueName="RefDocSoftwaresubcomponentID"
                                            Visible="false" NumericType="Number" DataType="System.Int16" />
                                        <telerik:GridBoundColumn DataField="RefDocSoftwaresubcomponent" UniqueName="RefDocSoftwaresubcomponent"
                                            HeaderText="Reference Document" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocDetailID" UniqueName="RefDocDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="RefDocNo" UniqueName="RefDocNo" HeaderText="Document Number"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" ReadOnly="true" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="RefDocDate" UniqueName="RefDocDate"
                                            HeaderText="Document Date" ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="CurrencyID" UniqueName="CurrencyID" Visible="false"
                                            NumericType="Number" DataType="System.Byte" />
                                        <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ReadOnly="true" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="OverTime_Biometrics" UniqueName="OverTime_Biometrics"
                                            HeaderText="Over Time Biometrics"  HeaderStyle-Font-Italic="true"
                                            DataType="System.Decimal" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridNumericColumn DataField="OverTimeRate" UniqueName="OverTimeRate" HeaderText="Over Time Rate"
                                            ReadOnly="true" HeaderStyle-Font-Italic="true" NumericType="Number" DataType="System.Decimal"
                                            Visible="false" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridNumericColumn DataField="DueAmount" UniqueName="DueAmount" HeaderText="Due Amount"
                                            HeaderStyle-Font-Italic="true" NumericType="Number" DataType="System.Decimal"
                                            ReadOnly="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Over Time Amount"
                                             DataType="System.Decimal" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Bottom" HeaderStyle-Font-Bold="false"  />
                                        <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                             DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"  ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true" 
                                              HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblOriginalOTAmount" runat="server" Text="Original Amount"></asp:Label>
                        </td>
                        <td>                         
                             <telerik:RadTextBox ID="txtOriginalOTAmount" runat="server" SkinID="HR_Text_Mid_AllowPositiveAndDecimal_4"
                                TabIndex="15" EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled" ReadOnly="true"
                               >
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblOTAmount" runat="server" Text="Adjusted Amount"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtOTAdjustedAmount" runat="server" SkinID="HR_Text_Mid_AllowPositiveAndDecimal_4"
                                AutoPostBack="true" OnTextChanged="txtOTAdjustedAmount_TextChanged" EnabledStyle-HorizontalAlign="Right"
                                >
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblOTDueAmount" runat="server" Text="Net Amount"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtOTAmount" runat="server" ReadOnly="true" SkinID="HR_Text_Mid_AllowPositiveAndDecimal_4"
                                EnabledStyle-HorizontalAlign="Right" >
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlShiftDeductionInformation_Biometrics" runat="server" Visible="false">
                <table class="PanelTable">
                    <tr>
                        <td colspan="6">
                            <telerik:RadGrid ID="grdShiftDeductionInformation_Biometrics" runat="server" AutoGenerateColumns="false"
                                OnNeedDataSource="grdShiftDeductionInformation_Biometrics_NeedDataSource" OnPreRender="grdShiftDeductionInformation_Biometrics_PreRender"
                                AllowMultiRowEdit="true" OnItemDataBound="grdShiftDeductionInformation_Biometrics_ItemDataBound"
                                OnItemCreated="grdShiftDeductionInformation_Biometrics_ItemCreated"
                                SkinID="HR_Grid_Without_Height_NoAddRow" Height="250px" TabIndex="1">
                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" Visible="false"
                                            HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center" ItemStyle-Height="7px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdShiftDeductionInformation_Biometrics_ToggleRowSelection"
                                                    AutoPostBack="True" Checked='<%# Eval("Select")%>' />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdShiftDeductionInformation_Biometrics_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="ProcessEmployeePaymentReceiptDetailDetailID"
                                            UniqueName="ProcessEmployeePaymentReceiptDetailDetailID" DataType="System.Int32"
                                            HeaderStyle-Width="150px" NumericType="Number" Visible="false" ReadOnly="true" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="ProcessEmployeePaymentReceiptDetailID" UniqueName="ProcessEmployeePaymentReceiptDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="OtherPaymentDeductionID" UniqueName="OtherPaymentDeductionID"
                                            Visible="false" NumericType="Number" DataType="System.Byte" />
                                        <telerik:GridNumericColumn DataField="RefDocSoftwaresubcomponentID" UniqueName="RefDocSoftwaresubcomponentID"
                                            Visible="false" NumericType="Number" DataType="System.Int16" />
                                        <telerik:GridBoundColumn DataField="RefDocSoftwaresubcomponent" UniqueName="RefDocSoftwaresubcomponent"
                                            HeaderText="Reference Document" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocDetailID" UniqueName="RefDocDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="RefDocNo" UniqueName="RefDocNo" HeaderText="Document Number"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" ReadOnly="true" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="RefDocDate" UniqueName="RefDocDate"
                                            HeaderText="Document Date" DataType="System.DateTime" HeaderStyle-Width="150px" ReadOnly="true"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="CurrencyID" UniqueName="CurrencyID" Visible="false"
                                            NumericType="Number" DataType="System.Byte" />
                                        <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ReadOnly="true" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="DeductionTime_Biometrics" UniqueName="DeductionTime_Biometrics"
                                            HeaderText="Deduction Time Biometrics" HeaderStyle-Font-Italic="true" 
                                            DataType="System.Decimal" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridNumericColumn DataField="DeductionRate" UniqueName="DeductionRate" HeaderText="Deduction Rate"
                                            HeaderStyle-Font-Italic="true" NumericType="Number" DataType="System.Decimal"
                                            Visible="false" ReadOnly="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right"
                                            ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridNumericColumn DataField="DueAmount" UniqueName="DueAmount" HeaderText="Due Amount"
                                            HeaderStyle-Font-Italic="true" NumericType="Number" DataType="System.Decimal"
                                            ReadOnly="true" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom"
                                            Visible="false" />
                                        <telerik:GridBoundColumn DataField="Amount" HeaderStyle-Font-Bold="true" UniqueName="Amount"
                                            HeaderText="Deduction Amount"  DataType="System.Decimal"
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"  ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true" 
                                             HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblOriginalDeductionAmount" runat="server" Text="Original Amount"></asp:Label>
                        </td>
                        <td>                           
                            
                             <telerik:RadTextBox ID="txtOriginalDeductionAmount" runat="server" SkinID="HR_Text_Mid_AllowPositiveAndDecimal_4"
                                 EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled" ReadOnly="true"
                               >
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="Label1" runat="server" Text="Adjusted Amount"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDeductionAdjustedAmount" runat="server" AutoPostBack="true"
                                OnTextChanged="txtDeductionAdjustedAmount_TextChanged" SkinID="HR_Text_Mid_AllowPositiveAndDecimal_4" EnabledStyle-HorizontalAlign="Right"
                             >
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblDeductionDueAmount" runat="server" Text="Net Amount"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDeductionAmount" runat="server" ReadOnly="true"
                                SkinID="HR_Text_Mid_AllowPositiveAndDecimal_4" EnabledStyle-HorizontalAlign="Right" >
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlCommissionInformation" runat="server" Visible="false">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdCommissionInformation" runat="server" AutoGenerateColumns="false"
                                OnNeedDataSource="grdCommissionInformation_NeedDataSource" OnPreRender="grdCommissionInformation_PreRender"
                                AllowMultiRowEdit="true" OnItemDataBound="grdCommissionInformation_ItemDataBound"
                                OnItemCreated="grdCommissionInformation_ItemCreated"
                                SkinID="HR_Grid_Without_Height_NoAddRow" Height="250px" TabIndex="1">
                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-Height="7px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdCommissionInformation_ToggleRowSelection"
                                                    AutoPostBack="True" Checked='<%# Eval("Select")%>' />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdCommissionInformation_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="ProcessEmployeePaymentReceiptDetailDetailID"
                                            UniqueName="ProcessEmployeePaymentReceiptDetailDetailID" DataType="System.Int32"
                                            HeaderStyle-Width="150px" NumericType="Number" Visible="false" ReadOnly="true" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="ProcessEmployeePaymentReceiptDetailID" UniqueName="ProcessEmployeePaymentReceiptDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="OtherPaymentDeductionID" UniqueName="OtherPaymentDeductionID"
                                            Visible="false" NumericType="Number" DataType="System.Byte" />
                                        <telerik:GridNumericColumn DataField="RefDocSoftwaresubcomponentID" UniqueName="RefDocSoftwaresubcomponentID"
                                            Visible="false" NumericType="Number" DataType="System.Int16" />
                                        <telerik:GridBoundColumn DataField="RefDocSoftwaresubcomponent" UniqueName="RefDocSoftwaresubcomponent"
                                            HeaderText="Reference Document" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocDetailID" UniqueName="RefDocDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="RefDocNo" UniqueName="RefDocNo" HeaderText="Document Number"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" Visible="false" ReadOnly="true" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="RefDocDate" UniqueName="RefDocDate"
                                            HeaderText="Document Date" DataType="System.DateTime" HeaderStyle-Width="150px" ReadOnly="true"
                                            HeaderStyle-Font-Italic="true" Visible="false" />
                                        <telerik:GridBoundColumn DataField="Month" UniqueName="Month" HeaderText="Month"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" ReadOnly="true" Visible="false" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="FromDate" UniqueName="FromDate" HeaderText="From Date"
                                             DataFormatString="{0:dd-MM-yyyy}"  HeaderStyle-Font-Italic="true" HeaderStyle-Width="80px"
                                            ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" ReadOnly="true"
                                            DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="ToDate" UniqueName="ToDate" HeaderText="To Date"
                                             DataFormatString="{0:dd-MM-yyyy}"  HeaderStyle-Font-Italic="true" HeaderStyle-Width="80px"
                                            ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" ReadOnly="true"
                                            DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="CurrencyID" UniqueName="CurrencyID" Visible="false"
                                            NumericType="Number" DataType="System.Byte" />
                                        <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ReadOnly="true" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="DueAmount" UniqueName="DueAmount" HeaderText="Due Amount"
                                            HeaderStyle-Font-Italic="true" DataType="System.Decimal"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridBoundColumn DataField="Amount" HeaderStyle-Font-Bold="true" UniqueName="Amount"
                                            HeaderText="Commission Amount" DataType="System.Decimal"
                                            HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"  ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true" 
                                             HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlPenaltyInformation" runat="server" Visible="false">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdPenaltyInformation" runat="server" AutoGenerateColumns="false"
                                OnNeedDataSource="grdPenaltyInformation_NeedDataSource" OnPreRender="grdPenaltyInformation_PreRender"
                                AllowMultiRowEdit="true" OnItemDataBound="grdPenaltyInformation_ItemDataBound"
                                OnItemCreated="grdPenaltyInformation_ItemCreated"
                                SkinID="HR_Grid_Without_Height_NoAddRow" Height="250px" TabIndex="1">
                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center" ItemStyle-Height="7px">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdPenaltyInformation_ToggleRowSelection"
                                                    AutoPostBack="True" Checked='<%# Eval("Select")%>' />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdPenaltyInformation_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="ProcessEmployeePaymentReceiptDetailDetailID"
                                            UniqueName="ProcessEmployeePaymentReceiptDetailDetailID" DataType="System.Int32"
                                            HeaderStyle-Width="150px" NumericType="Number" Visible="false" ReadOnly="true" />
                                        <telerik:GridNumericColumn DataField="ReferenceID" UniqueName="ReferenceID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="ProcessEmployeePaymentReceiptDetailID" UniqueName="ProcessEmployeePaymentReceiptDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="OtherPaymentDeductionID" UniqueName="OtherPaymentDeductionID"
                                            Visible="false" NumericType="Number" DataType="System.Byte" />
                                        <telerik:GridNumericColumn DataField="RefDocSoftwaresubcomponentID" UniqueName="RefDocSoftwaresubcomponentID"
                                            Visible="false" NumericType="Number" DataType="System.Int16" />
                                        <telerik:GridBoundColumn DataField="RefDocSoftwaresubcomponent" UniqueName="RefDocSoftwaresubcomponent"
                                            HeaderText="Reference Document" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" ReadOnly="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="RefDocID" UniqueName="RefDocID" Visible="false"
                                            NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocReferenceID" UniqueName="RefDocReferenceID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridNumericColumn DataField="RefDocDetailID" UniqueName="RefDocDetailID"
                                            Visible="false" NumericType="Number" DataType="System.Int32" />
                                        <telerik:GridBoundColumn DataField="RefDocNo" UniqueName="RefDocNo" HeaderText="Document Number"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" Visible="false" ReadOnly="true" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn  DataFormatString="{0:dd-MM-yyyy}"  DataField="RefDocDate" UniqueName="RefDocDate"
                                            HeaderText="Document Date" Visible="false" DataType="System.DateTime" ReadOnly="true"
                                            HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Month" UniqueName="Month" HeaderText="Month"
                                            HeaderStyle-Font-Italic="true" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" ReadOnly="true" Visible="false" DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="FromDate" UniqueName="FromDate" HeaderText="From Date"
                                             DataFormatString="{0:dd-MM-yyyy}"  HeaderStyle-Font-Italic="true" HeaderStyle-Width="80px"
                                            ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" ReadOnly="true"
                                            DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="ToDate" UniqueName="ToDate" HeaderText="To Date"
                                             DataFormatString="{0:dd-MM-yyyy}"  HeaderStyle-Font-Italic="true" HeaderStyle-Width="80px"
                                            ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" ReadOnly="true"
                                            DataType="System.String">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridNumericColumn DataField="CurrencyID" UniqueName="CurrencyID" Visible="false"
                                            NumericType="Number" DataType="System.Byte" />
                                        <telerik:GridBoundColumn DataField="Currency" UniqueName="Currency" HeaderText="Currency"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ReadOnly="true" ItemStyle-VerticalAlign="Middle"
                                            DataType="System.String" HeaderStyle-Font-Italic="true">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="DueAmount" UniqueName="DueAmount" HeaderText="Due Amount"
                                            HeaderStyle-Font-Italic="true"  DataType="System.Decimal"
                                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridBoundColumn DataField="Amount" HeaderStyle-Font-Bold="true" UniqueName="Amount"
                                            HeaderText="Penalty Amount"  DataType="System.Decimal" HeaderStyle-Width="150px"
                                            ItemStyle-HorizontalAlign="Right" ItemStyle-VerticalAlign="Bottom" />
                                        <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                            ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"  ReadOnly="true" 
                                             HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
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
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        OnClick="btnSave_Click" SkinID="HR_Operation_Button" ValidationGroup="SavingValidation"
                        CommandName="Save" TabIndex="2" />
                    <asp:Button ID="btnClose" runat="server" Text="Close" CssClass="Operation_Button"
                        Width="55px" OnClick="btnClose_Click" TabIndex="3" />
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
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                            SkinID="MetaCube_vSummary" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:HiddenField ID="hdfEarningDeductionID" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" />
    </form>
</body>
</html>

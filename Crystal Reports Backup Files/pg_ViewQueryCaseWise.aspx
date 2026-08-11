<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_ViewQueryCaseWise.aspx.cs"
    Inherits="DentaSoft.Dashboard.pg_ViewQueryCaseWise" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function Open_ViewQueryCaseWise(varCaseNo) {
                var oWnd = radopen("../ProductionPlanning/pg_pp_TJobInquiry.aspx?JobEntry=" + varCaseNo, "RadWindow1");
                oWnd.Center();
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmQueryOtherInstructions" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            EnableViewState="true" ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQueryOtherInstructions" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdQueryOtherInstructions">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdQueryOtherInstructions" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdQueryOtherInstructions" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdQueryDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="QUERY CASES WISE" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
            </tr>
        </table>
        <asp:Panel ID="pnlCustomerEntry" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <table class="PanelTable" border="0">
                        <tr>
                            
                        </tr>
                        <tr><td></td>
                            <td>
                                <asp:Label ID="lblOffice" runat="server" Text="Office Code"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOffice" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="1">
                                </telerik:RadTextBox></td>
                           
                            
                            <td>
                                <asp:Label ID="Label1" runat="server" Text="Selected Option"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtQueries" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="1">
                                </telerik:RadTextBox></td>
                        </tr>
                        <tr>
                            <td colspan="8">
                                <telerik:RadGrid ID="grdQueryOtherInstructions" runat="server"
                                    EnableViewState="true" AllowMultiRowEdit="true" GridLines="Both" BorderStyle="Solid"
                                    AllowSorting="false" AllowPaging="false"
                                    Skin="PagesSkin" EnableEmbeddedSkins="false" Font-Names="Tahoma" Font-Size="11px"
                                    PagerStyle-Visible="true" MasterTableView-NoMasterRecordsText="" MasterTableView-TableLayout="Auto"
                                    MasterTableView-EditMode="InPlace" MasterTableView-HeaderStyle-HorizontalAlign="Center"
                                    MasterTableView-HeaderStyle-VerticalAlign="Middle" Style="height: auto; width: auto;" AutoGenerateColumns="false">
                                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Query Cases Wise">
                                        <Excel Format="Html" FileExtension=".xls" />
                                    </ExportSettings>
                                    <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top" NoMasterRecordsText="No Data Found."
                                        HeaderStyle-HorizontalAlign="Center">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" OnClick="gridBtnExcel_Click" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="Transactionnumber" HeaderStyle-Width="150px" HeaderText="Impression No."
                                                HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                DataType="System.Int32"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnTransactionnumber" runat="server" Text='<%# Eval("Transactionnumber")%>' ToolTip="Click here to Open Transaction"
                                                        OnClick="lnkbtnTransactionnumber_Click" ForeColor="Blue"></asp:LinkButton>
                                                </ItemTemplate>
                                                <FooterTemplate />
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="Transactiondate" UniqueName="Transactiondate" HeaderText="Impression Date" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" ItemStyle-HorizontalAlign="Left" DataFormatString="{0:dd-MM-yyyy}" />
                                            <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Ref. Customer" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" ItemStyle-HorizontalAlign="Left" />
                                            <telerik:GridBoundColumn DataField="QueryDate" UniqueName="QueryDate" HeaderText="Query Date" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" ItemStyle-HorizontalAlign="Left" DataFormatString="{0:dd-MM-yyyy}" />
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </asp:Panel>

        <table class="OperationButton_Table" border="0" style="display: none;">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" TabIndex="54" Visible="false" />
                    </asp:Panel>
                </td>
            </tr>
        </table>

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>


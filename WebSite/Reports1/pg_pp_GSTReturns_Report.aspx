<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_GSTReturns_Report.aspx.cs"
    Inherits="DentaSoft.Reports.pg_pp_GSTReturns_Report" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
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
            <%--function gridRequestStart(grid, eventArgs) {
                debugger;
                if ((eventArgs.EventTarget.indexOf("btnDownload") != -1)) {

                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadProgressArea1.ClientID %>"));
              }--%>

            function requestStart(sender, args) {
                if (args.get_eventTarget().indexOf("DownloadPDF") > 0)
                    args.set_enableAjax(false);
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) ||
                    (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1) || (eventArgs.EventTarget.indexOf("btnDownload") != -1)
                )
                {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            //|| (eventArgs.EventTarget.indexOf("btnDownload") != -1)

        </script>
    </telerik:RadScriptBlock>

</head>
<body>
    <form id="frmCustomerStatement" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="gridRequestStart"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDownload">
                    <UpdatedControls>
                       <%-- <telerik:AjaxUpdatedControl ControlID="btnDownload" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="RadProgressArea1" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                  <telerik:AjaxSetting AjaxControlID="RadProgressArea1">
                    <UpdatedControls>
                       <%-- <telerik:AjaxUpdatedControl ControlID="btnDownload" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="RadProgressArea1" UpdatePanelRenderMode="Inline" />
                        
                    </UpdatedControls>
                </telerik:AjaxSetting>
                
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <%-- <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="grdGSTReturnsReport" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlConsumption" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbGSTReportType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbGSTSheetType" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                 <telerik:AjaxSetting AjaxControlID="grdGSTReturnsReport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGSTReturnsReport" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin;">
            <tr>

                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="GST RETURNS" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
            

        </table>
        
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="PnlSearchCriteria" runat="server">
                    <table class="PanelTable" border="0">
                       
                        <tr>
                            <td></td>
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
                            <td>
                                <asp:Label ID="lblStatus" runat="server" Text="GST Report Type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbGSTReportType" runat="server" TabIndex="1" OnSelectedIndexChanged="cmbGSTReportType_SelectedIndexChanged" AutoPostBack="true">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="Label1" runat="server" Text="Sheet" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbGSTSheetType" runat="server" TabIndex="2">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="GST Name"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbGSTName" runat="server" TabIndex="3" Width="300">
                                </telerik:RadComboBox>
                            </td>
                          
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="From" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP"
                                    TabIndex="4">
                                </telerik:RadDatePicker>
                               
                                </td>
                            <td>
                                    <asp:Label ID="lblAND" runat="server" Text="To" SkinID="RequiredField"></asp:Label>
                                </td>
                            <td>
                                    <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="5">
                                    </telerik:RadDatePicker>
                                </td>
                            <td>
                                <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                                    TabIndex="6" OnClick="btnGetDetail_Click" CommandName="Search" />

                            </td>
                            <td>
                                <asp:Button ID="btnDownload" runat="server" CssClass="btn_TurGreen" Text="Download Format"
                                    TabIndex="7" OnClick="btnDownload_Click" CommandName="Search" />
                            </td>
                         
                        </tr>


                    </table>
                </asp:Panel>
            </div>
        </div>

        <asp:Panel ID="pnlConsumption" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <br />
                    <telerik:RadGrid ID="grdGSTReturnsReport" runat="server" HeaderStyle-Width="150px"
                        Skin="Simple" AllowMultiRowEdit="true" Height="455px" AutoGenerateColumns="true"
                        OnNeedDataSource="grdGSTReturnsReport_NeedDataSource" TabIndex="-1" GridLines="Both" OnItemCommand="grdGSTReturnsReport_ItemCommand"
                        SkinID="Pages_Grid_Without_Height_Export" OnItemCreated="grdGSTReturnsReport_ItemCreated"
                        AllowPaging="true" PageSize="15" OnPageIndexChanged="grdGSTReturnsReport_PageIndexChanged"
                        ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true">
                        <ExportSettings>
                            <Excel FileExtension="xls"   />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top" Width="100%">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                    runat="server"  />
                            </CommandItemTemplate>
                        </MasterTableView>
                        <ClientSettings AllowKeyboardNavigation="true">
                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                UseStaticHeaders="true" />
                            <KeyboardNavigationSettings FocusKey="G" />
                        </ClientSettings>
                        <GroupingSettings RetainGroupFootersVisibility="false"></GroupingSettings>
                    </telerik:RadGrid>
                </div>
            </div>
        </asp:Panel>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" ValidationGroup="SavingValidation" CommandName="Print" TabIndex="11"
                            Visible="false" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" TabIndex="15" Visible="true" OnClick="btnClear_Click" />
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

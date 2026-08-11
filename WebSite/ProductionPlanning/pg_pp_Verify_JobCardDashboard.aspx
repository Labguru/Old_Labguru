<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_Verify_JobCardDashboard.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_Verify_JobCardDashboard" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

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

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_JobEntry_RXImageWindow(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponent) {

                var oWnd = radopen("../General/pg_General_TUploadScannedImage.aspx?RowIndex=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + " &ModuleSoftwareSubComponent=" + varModuleSoftwareSubComponent, "RadWindow1");
                oWnd.Center();
            }

            function Open_JobEntry_RX(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponent, varImpNo) {

                var oWnd = radopen("../General/pg_General_TUploadScannedImage.aspx?RowIndex=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponent=" + varModuleSoftwareSubComponent + "&ImpNo=" + varImpNo, "RadWindow1");
                oWnd.Center();
            }
            function Open_JobCardPrint(varJobEntryNo) {
                var oWnd = radopen("../Reports/pg_pp_PrintJobEntry.aspx?EntryNo=" + varJobEntryNo, "RadWindow1");
                // oWnd.setSize(1500, 1500); 
                oWnd.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close);
                oWnd.set_visibleTitlebar(true);
                oWnd.set_visibleStatusbar(false);
            }

           

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMJobEntryRegister" runat="server">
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
                        <telerik:AjaxUpdatedControl ControlID="tltpVerifyJobCartDashboardDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlVerifyJobCartDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdVerifyJobCartDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpVerifyJobCartDashboardDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnTotalCount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdVerifyJobCartDashboardDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpVerifyJobCartDashboardDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdVerifyJobCartDashboard" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="grdVerifyJobCartDashboardDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdVerifyJobCartDashboardDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpVerifyJobCartDashboardDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpVerifyJobCartDashboardDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdVerifyJobCartDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbUser">
                    <UpdatedControls>
                         <telerik:AjaxUpdatedControl ControlID="pnlJobCartDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpVerifyJobCartDashboardDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdVerifyJobCartDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdVerifyJobCartDashboard">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdVerifyJobCartDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpVerifyJobCartDashboardDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdCustomerProductDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCustomerProductDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartDashboard" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpVerifyJobCartDashboardDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="VERIFIED JOB CARD DASHBOARD" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlVerifyJobCartDashboard" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblSearchUser" runat="server" Text="User"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbUser" SkinID="Pages_Combo" runat="server" Width="240px" AutoPostBack="true"
                                    DropDownWidth="350px" Height="190px" TabIndex="1" HighlightTemplatedItems="true"
                                    MarkFirstMatch="true" Filter="Contains" OnSelectedIndexChanged="cmbUser_SelectedIndexChanged"
                                    ToolTip="Select User Description to Search" placeholder="Select User Code" backgroundcolor="white">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblSearchUserDescription" Style="font-size: 12PX;" runat="server" Text='<%# Eval("User")%>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblSearchUserID" runat="server" Text='<%# Eval("UserID")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblDateRange" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartingDate" runat="server" TabIndex="2">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblEnddate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEndingDate" runat="server" TabIndex="3">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    ValidationGroup="GetValidation" OnClick="btnGetDetails_Click" TabIndex="4" />
                            </td>

                            <td align="right" valign="middle">
                                <asp:Panel ID="pnlOperationButton" runat="server" Style="padding-right: 30px;">
                                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn_TurGreen"
                                        OnClick="btnClear_Click" CommandName="Clear" TabIndex="5" />
                                </asp:Panel>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="Verified Job Card Detail" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlJobCartDashboard" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdVerifyJobCartDashboard" runat="server" SkinID="Pages_Grid_Without_Height_Paging"
                                    Height="380px" OnPreRender="grdVerifyJobCartDashboard_PreRender"
                                    AllowPaging="true" AllowCustomPaging="true" PageSize="10"
                                    OnPageIndexChanged="grdVerifyJobCartDashboard_PageIndexChanged"
                                    ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid"
                                    OnItemCommand="grdVerifyJobCartDashboard_ItemCommand"
                                    OnNeedDataSource="grdVerifyJobCartDashboard_NeedDataSource" GridLines="Both"
                                    OnItemCreated="grdVerifyJobCartDashboard_ItemCreated"
                                    ShowFooter="false" ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true">

                                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" IgnorePaging="true" FileName="VerifiedJobCardDashboard">
                                        <Excel Format="Html" FileExtension="xls" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" Width="100%" GridLines="Both">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" OnClick="btnExport_Click" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <%-- <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                                ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                                InsertImageUrl="../Image/AddRecord.gif" Visible="false">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                                HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                            </telerik:GridButtonColumn>--%>
                                           <telerik:GridDateTimeColumn DataField="VerifiedDate" UniqueName="VerifiedDate" HeaderText="Verified Date"
                                                 DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="85px" Visible="true" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="User" UniqueName="User" HeaderText="User"
                                                HeaderStyle-Width="180px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridTemplateColumn UniqueName="Total Count" HeaderText="Total Count" HeaderStyle-Width="75px"
                                                SortExpression="TotalCount" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnTotalCount" runat="server" Text='<%# Eval("UserCount")%>'
                                                        OnClick="lnkbtnTotalCount_Click" ForeColor="Blue"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="UserID" UniqueName="UserID" HeaderText="UserID"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" Visible="false" />

                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true" EnablePostBackOnRowClick="false">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                            UseStaticHeaders="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
                <telerik:RadToolTip ID="tltpVerifyJobCartDashboardDetails" Position="TopCenter" Animation="Resize" runat="server"
                    IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="400px"
                    ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
                    <asp:Label ID="Label2" runat="server" Text="Verified JobCard Information" Style="font-weight: bold; color: blue;"></asp:Label>
                    <telerik:RadGrid ID="grdVerifyJobCartDashboardDetail" runat="server" AutoGenerateColumns="false" SkinID="Pages_Grid_ForExport_AutoColumn"
                        TabIndex="-1" AllowMultiRowEdit="true" OnItemCreated="grdVerifyJobCartDashboardDetail_ItemCreated" GridLines="Both">
                        <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="VerifyJobCartDashboardDetail">
                            <Excel FileExtension="xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                    runat="server" />
                            </CommandItemTemplate>
                            <Columns>
                                <telerik:GridDateTimeColumn DataField="Transactiondate" UniqueName="Transactiondate" HeaderText="Transaction Date"
                                    DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="85px" Visible="true" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="TransactionNo" UniqueName="TransactionNo" HeaderText="Transaction No"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" />
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </telerik:RadToolTip>

            </div>
           
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />

        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
    </form>
</body>
</html>

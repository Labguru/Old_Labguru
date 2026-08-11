<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_fi_acc_Update_FormDetail.aspx.cs"
    Inherits="DentaSoft.Account.pg_fi_acc_Update_FormDetail" Theme="DentaSoftSkin"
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

            function Open_JobEntry_DetailWindow(varImpression) {

                var oWnd = radopen("pg_pp_TJobEntry.aspx?ImpressionNo=" + varImpression, "RadWindow1");
                oWnd.Center();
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

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobEntryRegister" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlgUpdateFormDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdUpdateFormDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="cmbPage">
                    <UpdatedControls>
                       <telerik:AjaxUpdatedControl ControlID="pnlJobEntryRegister" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlgUpdateFormDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdUpdateFormDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobEntryRegister" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlgUpdateFormDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdUpdateFormDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdUpdateFormDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdUpdateFormDetail" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="UPDATE FORM DETAIL" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlJobEntryRegister" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                            <td class="TD1_1"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblPages" runat="server" Text="Page"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbPage" runat="server" TabIndex="1"
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbPage_SelectedIndexChanged">
                                    <Items>
                                        <telerik:RadComboBoxItem Text="" />
                                        <telerik:RadComboBoxItem Value="12044" Text="Supplier Direct Invoice" />
                                        <telerik:RadComboBoxItem Value="5006" Text="Goods Receipt" />
                                        <telerik:RadComboBoxItem Value="5172" Text="Direct Sale" />
                                        <telerik:RadComboBoxItem Value="3046" Text="Customer Invoice" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblDateRange" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartingDate" runat="server" TabIndex="1">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblEnddate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEndingDate" runat="server" TabIndex="2">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="Button"
                                    ValidationGroup="GetValidation" OnClick="btnGetDetails_Click" TabIndex="3" />
                            </td>
                            <td align="right" valign="middle">
                                <asp:Panel ID="pnlOperationButton" runat="server" Style="padding-right: 30px;">
                                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                                        OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="5" />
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
                    <asp:Label ID="Label1" runat="server" Text=" Updated Form Detail" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlgUpdateFormDetail" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdUpdateFormDetail" runat="server" SkinID="Pages_Grid_Without_Height"
                                    AllowMultiRowEdit="true" Height="480px" AutoGenerateColumns="false" GridLines="Both" HeaderStyle-Width="150px"
                                    OnPreRender="grdUpdateFormDetail_PreRender"
                                    OnNeedDataSource="grdUpdateFormDetail_NeedDataSource" OnItemCommand="grdUpdateFormDetail_ItemCommand"
                                    AllowPaging="false" AllowCustomPaging="false"
                                    OnItemDataBound="grdUpdateFormDetail_ItemDataBound"
                                    TabIndex="4">
                                    <ExportSettings>
                                        <Excel Format="Html" FileExtension=".xls" />
                                        <Pdf PageTitle="Report" Title="Report" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="None" Width="100%">
                                      <%--  <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" runat="server"
                                                Text="Export to Excel" />
                                        </CommandItemTemplate>--%>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="Transaction Number"
                                                HeaderStyle-Width="150px" DataType="System.String" ReadOnly="true" />
                                            <telerik:GridDateTimeColumn DataField="TransactionDate" UniqueName="TransactionDate" HeaderText="Transaction Date"
                                                DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="130px" Visible="true" ReadOnly="true"  />
                                            <telerik:GridBoundColumn DataField="Party" UniqueName="Party" HeaderText="Party"
                                                DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="130px" Visible="true" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="FormNo" UniqueName="FormNo" HeaderText="FormNo"
                                                DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="130px" Visible="true" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="NetAmount" UniqueName="NetAmount" HeaderText="NetAmount"
                                                DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="130px" Visible="true" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="FormSerialNo" UniqueName="FormSerialNo" HeaderText="Form Serial No"
                                                DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="130px" ReadOnly="false" HeaderStyle-Font-Bold="true"/>
                                            <telerik:GridDateTimeColumn DataField="FormIssueDate" UniqueName="FormIssueDate" HeaderText="Form Issue Date"
                                                DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" HeaderStyle-Width="200px" ReadOnly="false" HeaderStyle-Font-Bold="true"   />
                                            <telerik:GridBoundColumn DataField="ReferenceID" UniqueName="ReferenceID" HeaderText="ReferenceID"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="80px" Visible="false" />
                                            <telerik:GridTemplateColumn HeaderStyle-Width="100px" HeaderText="Save" DataField="Save"
                                                UniqueName="Save" DataType="System.string" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnSave" runat="server" ForeColor="Blue" Text="Save"
                                                        OnClick="lnkbtnSave_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
    </form>
</body>
</html>

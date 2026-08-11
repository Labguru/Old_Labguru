<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_pp_TurnAroundDays_New.aspx.cs"
    Inherits="DentaSoft.Reports.pg_rpt_pp_TurnAroundDays_New" Theme="DentaSoftSkin"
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
            function CheckAll() {
                $(document).ready(function () {
                    debugger;
                    $('#cmbOU_i0_chkOU').click(function (event) {  //on click 
                        if (this.checked) { // check select status
                            $('#cmbOU_DropDown input').attr("checked", true);
                        } else {
                            $('#cmbOU_DropDown input').removeAttr("checked");
                        }
                    });
                });
            }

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

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmTurnAroundDaysNew" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="pnlTurnAroundDays" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTurnAroundDaysDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdTurnAroundDaysDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdTurnAroundDaysDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdTurnAroundDaysDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="TURN AROUND DAYS REPORT" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlTurnAroundDays" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_8"></td>
                            <td class="TD1_8"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblOU" runat="server" Text="Organization Unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbOU" runat="server" SkinID="Pages_Combo" DropDownWidth="200px" TabIndex="1">
                                    <ItemTemplate>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:CheckBox ID="chkOU" runat="server" Text='<%# Eval("Description")%>' />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>' Visible="false"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblUnits" runat="server" Text="Upto Units"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtUnits" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount" Width="70px"
                                    AutoCompleteType="Disabled" TabIndex="2" MinValue="1" MaxValue="32">
                                </telerik:RadNumericTextBox>
                            </td>

                            <td>
                                <asp:Label ID="lblDays" runat="server" Text="Upto Days"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadNumericTextBox ID="txtDays" runat="server" SkinID="Pages_Tiny_TextBox_For_RecordCount" Width="70px"
                                    AutoCompleteType="Disabled" TabIndex="3" MinValue="0" MaxValue="100">
                                </telerik:RadNumericTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCustomer" runat="server" Text="Customer" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbCustomer" runat="server" TabIndex="2" MarkFirstMatch="true" AllowCustomText="true" DropDownWidth="350px"
                                    >
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP"
                                    TabIndex="5">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblAND" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="6">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="8" align="right">
                                <asp:Button ID="btnGetDetails" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                                    TabIndex="7" OnClick="btnGetDetails_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="Turn Around Days Detail" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">

                <asp:Panel ID="pnlTurnAroundDaysDetails" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdTurnAroundDaysDetails" runat="server" Height="450px" Width="100%" SkinID="Pages_Grid_Without_Height_Export"
                                    AllowMultiRowEdit="false" GridLines="Both" HeaderStyle-Wrap="true" HeaderStyle-Width="195px"
                                    TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="false"
                                    AllowSorting="false"
                                    AllowPaging="false" PageSize="50"
                                    ShowFooter="true" FooterStyle-Font-Bold="true" ExportSettings-ExportOnlyData="true"
                                    ExportSettings-IgnorePaging="true" OnItemCreated="grdTurnAroundDaysDetails_ItemCreated">
                                    <ExportSettings>
                                        <Excel Format="Html" FileExtension=".xls" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                                        GroupLoadMode="Client" ShowGroupFooter="true">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" />
                                        </CommandItemTemplate>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                            UseStaticHeaders="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>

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
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="6" />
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


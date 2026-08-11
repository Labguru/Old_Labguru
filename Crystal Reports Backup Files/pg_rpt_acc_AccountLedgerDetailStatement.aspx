<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_acc_AccountLedgerDetailStatement.aspx.cs" Inherits="DentaSoft.Reports.pg_rpt_acc_AccountLedgerDetailStatement"
    Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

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
            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmAccount" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="gridRequestStart"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" DefaultLoadingPanelID="RadAjaxLoadingPanel1">

            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="txtGeneralLedgerAccountCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfGeneralLedgerAccountID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGeneralLedgerAccountCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGeneralLedgerAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnGeneralLedgerAccount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfGeneralLedgerAccountID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGeneralLedgerAccountCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGeneralLedgerAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>

                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdGLDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="ACCOUNT LEDGER DETAIL STATEMENT" CssClass="Screen_HeaderInformation"
                        SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder">
            <br />
            <asp:Panel ID="pnlReport" runat="server">
                <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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

                    <tr runat="server">
                        <td>
                            <asp:Label ID="lblGeneralLedgerAccount" runat="server" Text="Account" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="Finance_Text_Mid" ID="txtGeneralLedgerAccountCode" TabIndex="1"
                                OnTextChanged="txtGeneralLedgerAccountCode_TextChanged" AutoPostBack="true" AutoCompleteType="Disabled"
                                runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnGeneralLedgerAccount" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnGeneralLedgerAccount_Click" />
                            <asp:HiddenField ID="hdfGeneralLedgerAccountID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtGeneralLedgerAccount" runat="server" SkinID="Finance_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblFromDate" runat="server" Text="From date" SkinID="RequiredField"></asp:Label>
                        </td>

                        <td>
                            <telerik:RadDatePicker ID="dtpFromDate" runat="server" SkinID="Finance_DTP" TabIndex="2">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblToDate" runat="server" Text="To date" SkinID="RequiredField"></asp:Label>
                        </td>

                        <td>
                            <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Finance_DTP" TabIndex="3">
                            </telerik:RadDatePicker>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td></td>
                        <td></td> <td></td>
                        <td>
                            <asp:CheckBox ID="chkShowRemarkParticular" runat="server" Text="Show Remark" />
                        </td>
                        <td align="right">
                            <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                                TabIndex="4" OnClick="btnGetDetail_Click" ValidationGroup="SavingValidationGetDetail" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>

        </div>
        <asp:Panel ID="pnlGL" runat="server" Visible="true">
            <div class="Control_Holder_Head">
                <div class="Control_Holder">
                    <br />
                    <telerik:RadGrid ID="grdGLDetail" runat="server" HeaderStyle-Width="150px"
                        Skin="Simple" AllowMultiRowEdit="true" Height="455px" AutoGenerateColumns="true" OnItemCommand="grdGLDetail_ItemCommand" OnColumnCreated="grdGLDetail_ColumnCreated"
                        OnNeedDataSource="grdGLDetail_NeedDataSource" TabIndex="-1" GridLines="Both"
                        SkinID="Finance_Grid_Without_Height_Export"
                        AllowPaging="true" PageSize="12" OnPageIndexChanged="grdGLDetail_PageIndexChanged"
                        ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" ExportSettings-ExportOnlyData="true" ExportSettings-FileName="AccountLedgerDetailStatement" ExportSettings-IgnorePaging="true"
                        OnItemCreated="grdGLDetail_ItemCreated" 
                        OnItemDataBound="grdGLDetail_ItemDataBound">
                        <ExportSettings>
                            <Excel FileExtension="xls" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="Top" Width="100%">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                      runat="server" />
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
                                SkinID="MetaCube_vSummary" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
    </form>
</body>
</html>

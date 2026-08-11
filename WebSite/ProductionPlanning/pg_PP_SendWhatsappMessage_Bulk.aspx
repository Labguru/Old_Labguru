<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_SendWhatsappMessage_Bulk.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_PP_SendWhatsappMessage_Bulk"
    Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
    <style type="text/css">
        .reToolCell, .reEditorModesCell, .reBottomZone, .reResizeCell, .reRightVerticalSide, .reLeftVerticalSide {
            display: none !important;
        }
    </style>
</head>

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
</script>

<body>
    <form id="frmCheckUserAccess" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="gridRequestStart"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="grdWhatsAppmsgBulk">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdWhatsAppmsgBulk" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSend">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdWhatsAppmsgBulk" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnSend" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdWhatsAppmsgBulk" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>

        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="SEND WHATSAPP MESSAGE BULK" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlWhatsAppmsgBulk" runat="server">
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
                            <td class="TD1_9"></td>
                            <td class="TD1_10"></td>
                            <td class="TD1_11"></td>
                            <td class="TD1_12"></td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Label ID="lblMsgType" runat="server" Text="Message Type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadComboBox ID="cmbMsgType" runat="server" SkinID="Pages_Combo" TabIndex="1" DropDownWidth="240px">
                                </telerik:RadComboBox>

                            </td>
                            <td>
                                <asp:Button ID="btnSend" runat="server" Text="Send"
                                    OnClick="btnSend_Click" CssClass="btn_TurGreen"
                                    TabIndex="2" />
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Acknowledgement Report" CssClass="btn_TurGreen"
                                    TabIndex="3" OnClick="btnGetDetails_Click" />
                            </td>

                        </tr>
                    </table>
                </asp:Panel>
            </div>
            
        </div>
        <div class="Control_Holder_Head">
                        <h3 class="trigger">
                            <a>
                                <asp:Label ID="Label1" runat="server" Text="SEND WHATSAPP MESSAGE BULK" SkinID="SectionHeaderLabel"
                                    CssClass="SectionHeaderLabel"></asp:Label>
                            </a></h3>
                    </div>
        <div class="Control_Holder">
                        <table class="PanelTable">
                            <tr>
                                <td>
                                    <telerik:RadGrid ID="grdWhatsAppmsgBulk" runat="server"
                                        AllowMultiRowEdit="true" GridLines="Both" HeaderStyle-Wrap="true" HeaderStyle-Width="195px"
                                        Height="340px" SkinID="Pages_Grid_Without_Height_Export"
                                        TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" AutoGenerateColumns="true"
                                        AllowCustomPaging="true"
                                        AllowPaging="true" PageSize="10" OnPageIndexChanged="grdWhatsAppmsgBulk_PageIndexChanged"
                                        ShowFooter="true" ExportSettings-ExportOnlyData="true" ExportSettings-IgnorePaging="true"
                                        OnNeedDataSource="grdWhatsAppmsgBulk_NeedDataSource">
                                        <ExportSettings FileName="Whats App MsgAcknowledgement Report" Excel-Format="Html" ExportOnlyData="true" IgnorePaging="true">
                                            <Excel Format="Html" FileExtension="xls" />
                                        </ExportSettings>
                                        <MasterTableView CommandItemDisplay="Top" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                                            GroupLoadMode="Client" ShowGroupFooter="true">
                                            <CommandItemTemplate>
                                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                    Text="Export to Excel" />
                                            </CommandItemTemplate>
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
                       </div>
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
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </div>


        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>




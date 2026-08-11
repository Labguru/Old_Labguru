<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Admin_MCheckUserAccess.aspx.cs" Inherits="DentaSoft.Admin.pg_Admin_MCheckUserAccess"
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
</head>
<script type="text/javascript">
    function gridRequestStart(grid, eventArgs) {
        if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("btnExport") != -1)) {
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
               <telerik:AjaxSetting AjaxControlID="cmbAccessType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbAccessList" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbAccessList">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbAccessType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCheckUserAccess" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdCheckUserAccess">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCheckUserAccess" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdCheckUserAccess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCheckUserAccess" UpdatePanelRenderMode="Inline" />
                          <telerik:AjaxUpdatedControl ControlID="pnlCheckUserAccessTable" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>

        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="CHECK USER ACCESS" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlCheckUserAccesstable" runat="server">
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
                            <td>
                                <asp:Label ID="lblAccessType" runat="server" Text="Access Type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>


                                <telerik:RadComboBox ID="cmbAccessType" runat="server" SkinID="Pages_Combo" TabIndex="1" AutoPostBack="true" OnSelectedIndexChanged="cmbAccessType_SelectedIndexChanged1">
                                    <Items>
                                        <telerik:RadComboBoxItem Text="Page Wise" Value="1" Selected="True"></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="Role Wise" Value="2"></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="Role With Page" Value="3"></telerik:RadComboBoxItem>
                                    </Items>
                                </telerik:RadComboBox>

                            </td>
                            <td>
                                <asp:Label ID="lblAccessList" runat="server" Text="Access Type List" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbAccessList" runat="server" SkinID="Pages_Combo"  
                                    AutoPostBack="true" OnSelectedIndexChanged="cmbAccessList_SelectedIndexChanged"
                                    DropDownWidth="300px">
                                </telerik:RadComboBox>
                            </td>
                            <td></td>


                            <td colspan="6">
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen" OnClick="btnGetDetails_Click" />

                            </td>

                        </tr>



                    </table>
                </asp:Panel>
            </div>
        </div>



        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlCheckUserAccess" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdCheckUserAccess" runat="server"  
                                    AllowMultiRowEdit="false" Height="500px"
                                   AllowPaging="false" AllowCustomPaging="false"
                                     TabIndex="22" AutoGenerateColumns="true" SkinID="Pages_Grid_Without_Height_Export"
                                    GridLines="Both" HeaderStyle-Wrap="true" HeaderStyle-Width="195px" OnItemCreated="grdCheckUserAccess_ItemCreated"
                                    >
                                   <ExportSettings Excel-Format="Html" ExportOnlyData="true" IgnorePaging="true" FileName="UserAccess">
                                        <Excel Format="Html" FileExtension="xls" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                                        GroupLoadMode="Client" >
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" />
                                            <%-- OnClick="gridBtnExcel_click"--%>
                                        </CommandItemTemplate>
                                    </MasterTableView>
                                     </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>


         <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
       
    </form>
</body>
</html>



<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MBasePoint_Setup.aspx.cs" Inherits="DentaSoft.ProductionPlanning1.pg_pp_MBasePoint_Setup" 
     Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin"%>

<!DOCTYPE html>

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
    <form id="frmMBasePointSetup" runat="server">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>

        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="gridRequestStart"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdBasePointSetup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdBasePointSetup" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
              
            </AjaxSettings>
        </telerik:RadAjaxManager>

        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="BASE POINT SETUP" SkinID="ScreenInformation"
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
                <asp:Panel ID="pnlBasePointSetup" runat="server">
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
                        </tr>
                        <tr><td colspan="2"></td>
                            <td>
                                <asp:Label ID="lblType" runat="server" Text="Type" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbType" runat="server" SkinID="Pages_Combo_Mid" TabIndex="1" AutoPostBack="true">
                                    <Items>
                                        <telerik:RadComboBoxItem Text="Job Entry" Value="3036" Selected="True"></telerik:RadComboBoxItem>
                                        <telerik:RadComboBoxItem Text="Job Dispatch" Value="3158"></telerik:RadComboBoxItem>
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                             <td>
                                    <asp:Button ID="btnGetDetail" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                        TabIndex="1" onclick="btnGetDetail_Click" />
                                </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>


        <div class="Control_Holder">
            <asp:Panel ID="pnlBasePointSetupgrdpnl" runat="server">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdBasePointSetup" runat="server" SkinID="Pages_Grid_Without_Height"
                                AllowMultiRowEdit="true" Height="194px" OnNeedDataSource="grdBasePointSetup_NeedDataSource"
                                OnPreRender="grdBasePointSetup_PreRender" OnItemDataBound="grdBasePointSetup_ItemDataBound"
                                TabIndex="2">
                                <MasterTableView TableLayout="Fixed" Width="100%">
                                    <Columns>
                                         <telerik:GridNumericColumn DataField="BasePointID" UniqueName="BasePointID" Visible="false"
                                            ReadOnly="true" NumericType="Number" />
                                         <telerik:GridBoundColumn DataField="Description" UniqueName="Description"
                                            HeaderText="Description" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left"
                                            ReadOnly="true" ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridNumericColumn DataField="Point" DataType="System.Decimal" ReadOnly="false"
                                            UniqueName="Point" HeaderStyle-Width="15px" HeaderText="Points" HeaderStyle-Font-Italic="true">
                                        </telerik:GridNumericColumn>
                                        <telerik:GridBoundColumn DataField="Remark" UniqueName="Remark"
                                            HeaderText="Remark" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Left"
                                            ReadOnly="false" ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                          <telerik:GridBoundColumn DataField="UpdateBy" HeaderText="Update By" ReadOnly="true" Visible="true"
                                            DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                                         <telerik:GridBoundColumn DataField="UpdationDate" HeaderText="Updation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true"
                                            DataType="System.DateTime" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>

                </table>
            </asp:Panel>

        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <%--<td align="left" style="width: 200px; table-layout: fixed" valign="middle">&nbsp;
                </td>--%>
                <td align="middle" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server" >
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation"  OnClick="btnSave_Click" CommandName="Save" 
                            TabIndex="3" style="text-align: Center;"/>
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label>
                </a>
            </h3>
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
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    </form>
</body>
</html>

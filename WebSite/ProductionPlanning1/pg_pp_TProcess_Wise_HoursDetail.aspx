<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_TProcess_Wise_HoursDetail.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning1.pg_pp_TProcess_Wise_HoursDetail" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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

            function centerLoadingPanel(sender, args) {
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("btnPrint") != -1) || (eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            var time = 0; //-- Timer of 120 seconds i.e. 2 minutes
            var Min = 0;
            var temp = 0;
            var Sec = 0;
            window.onload = function () {
                setInterval(function () {
                    Min = document.getElementById("<%=lblMin.ClientID %>").innerHTML;
                    Sec = document.getElementById("<%=lblSec.ClientID %>").innerHTML;
                    temp = Min;
                    var timer = document.getElementById("<%=lblSec.ClientID %>");
                    time = document.getElementById("<%=lblSec.ClientID %>").innerHTML;
                    time--;
                    timer.innerHTML = time;
                    if (time == 0 && temp == 0) {
                        document.getElementById("<%=lblMin.ClientID %>").innerHTML = 14;
                        document.getElementById("<%=lblSec.ClientID %>").innerHTML = 59;
                        document.getElementById("<%=btnAutoRefresh.ClientID %>").click();
                        return;
                    }
                    if (time == 0) {
                        temp = parseInt(Min) - 1;
                        document.getElementById("<%=lblMin.ClientID %>").innerHTML = temp;
                        document.getElementById("<%=lblSec.ClientID %>").innerHTML = 59;
                    }


                }, 1000)
            };

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmRescheduledCasesDashboard" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDepartmentWise">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpDepartmentDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentWise" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmblocation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentWise" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnAutoRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentWise" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentWise" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltpDepartmentDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentWise" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDepartmentDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdDepartmentDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDepartmentDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin;">
            <tr>
                <td align="left"></td>
                <td align="right" style="width: 60%;">
                    <marquee direction="right" behavior="alternate" scrollamount="10">
                    <asp:Label SkinID="ScreenInformation" CssClass="Screen_HeaderInformation" ID="Label5"
                        runat="server" Text="SCREEN WILL REFRESH IN :- "  ></asp:Label>&nbsp;
                <asp:Label SkinID="ScreenInformation" CssClass="Screen_HeaderInformation" ID="lblMin"
                    runat="server" Text="14"    ></asp:Label>
                    <asp:Label SkinID="ScreenInformation" CssClass="Screen_HeaderInformation" ID="Label6"
                        runat="server" Text=":"    ></asp:Label>
                    <asp:Label SkinID="ScreenInformation" CssClass="Screen_HeaderInformation" ID="lblSec"
                        runat="server" Text="59"  ></asp:Label>
                    <asp:Label SkinID="ScreenInformation" CssClass="Screen_HeaderInformation" ID="Label7"
                        runat="server" Text="SEC."  ></asp:Label>
                </td>
                <td class="Screen_Information" align="left">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="DEPARTMENT IN/OUT MOVEMENT" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                    <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" Width="100px" DropDownWidth="150px" ID="cmblocation" runat="server" TabIndex="-1"
                        AutoPostBack="true" OnSelectedIndexChanged="cmblocation_SelectedIndexChanged">
                    </telerik:RadComboBox>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlCustomer" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                        </tr>

                    </table>
                </asp:Panel>
            </div>
        </div>
        <div style="padding-bottom: 60px">
            <div class="Control_Holder">
                <asp:Panel ID="pnlInvoiceDetail" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):" ></asp:Label>
                                <telerik:RadGrid ID="grdDepartmentWise" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    OnPreRender="grdDepartmentWise_PreRender" AllowMultiRowEdit="true" Height="450px" OnItemCreated="grdDepartmentWise_ItemCreated"
                                    AllowPaging="false" AllowCustomPaging="false" OnNeedDataSource="grdDepartmentWise_NeedDataSource" OnExcelExportCellFormatting="grdDepartmentWise_ExcelExportCellFormatting"
                                    OnPageIndexChanged="grdDepartmentWise_PageIndexChanged" OnItemDataBound="grdDepartmentWise_ItemDataBound" GridLines="Both"
                                    TabIndex="7" ShowFooter="true" ItemStyle-Font-Size="15px" FooterStyle-Font-Bold="true" FooterStyle-Font-Size="15px" HeaderStyle-Font-Bold="true"
                                    AlternatingItemStyle-Font-Bold="false" AlternatingItemStyle-Font-Size="15px">
                                    <ExportSettings Excel-Format="Html" ExportOnlyData="false" FileName="PROCESS WISE HOURS DETAIL" IgnorePaging="true">
                                        <Excel Format="Html" FileExtension=".xls" />
                                    </ExportSettings>
                                    <MasterTableView EditMode="InPlace" CommandItemDisplay="Top" GridLines="Both">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="50px" HeaderStyle-Font-Bold="true"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Size="15px"
                                                ReadOnly="true">
                                            </telerik:GridBoundColumn>

                                            <telerik:GridTemplateColumn DataField="1 Hr" UniqueName="1 Hr" HeaderText="1 Hr" HeaderStyle-Width="30px" HeaderStyle-Font-Size="15px" HeaderStyle-Font-Bold="true"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterStyle-HorizontalAlign="Center" FooterText=" " DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtn2Hr" runat="server" Text='<%# Eval("1 Hr") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnStatus_Click"></asp:LinkButton>
                                                    <asp:Label ID="lbl2Hr" runat="server" Visible="false"
                                                        Text='<%# Eval("1 Hr") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>


                                            <telerik:GridTemplateColumn DataField="2 Hr" UniqueName="2 Hr" HeaderText="2 Hr" HeaderStyle-Width="30px" HeaderStyle-Font-Size="15px" HeaderStyle-Font-Bold="true"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterStyle-HorizontalAlign="Center" FooterText=" " DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtn4Hr" runat="server" Text='<%# Eval("2 Hr") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnStatus_Click"></asp:LinkButton>

                                                    <asp:Label ID="lbl4Hr" runat="server" Visible="false"
                                                        Text='<%# Eval("2 Hr") %>'></asp:Label>

                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="3 Hr" UniqueName="3 Hr" HeaderText="3 Hr" HeaderStyle-Width="30px" HeaderStyle-Font-Size="15px" HeaderStyle-Font-Bold="true"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterText=" " FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtn6Hr" runat="server" Text='<%# Eval("3 Hr") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnStatus_Click"></asp:LinkButton>

                                                    <asp:Label ID="lbl6Hr" runat="server" Visible="false"
                                                        Text='<%# Eval("3 Hr") %>'></asp:Label>

                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="4 Hr" UniqueName="4 Hr" HeaderText="4 Hr" HeaderStyle-Width="30px" ItemStyle-Font-Size="15px" HeaderStyle-Font-Size="15px" HeaderStyle-Font-Bold="true"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterText=" " FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtn9Hr" runat="server" Text='<%# Eval("4 Hr") %>' ItemStyle-Font-Size="15px"
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnStatus_Click"></asp:LinkButton>

                                                    <asp:Label ID="lbl9Hr" runat="server" Visible="false"
                                                        Text='<%# Eval("4 Hr") %>'></asp:Label>

                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="5 Hr" UniqueName="5 Hr" HeaderText="5 Hr" HeaderStyle-Width="30px" HeaderStyle-Font-Size="15px" HeaderStyle-Font-Bold="true"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterText=" " FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtn12Hr" runat="server" Text='<%# Eval("5 Hr") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnStatus_Click"></asp:LinkButton>

                                                    <asp:Label ID="lbl12Hr" runat="server" Visible="false"
                                                        Text='<%# Eval("5 Hr") %>'></asp:Label>

                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn DataField="Count" UniqueName="Count" HeaderText="6 HR +" HeaderStyle-Width="30px" HeaderStyle-Font-Size="15px" HeaderStyle-Font-Bold="true"
                                                ReadOnly="true" Visible="true" Aggregate="Sum" FooterText=" " FooterStyle-HorizontalAlign="Center" DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtn15Hr" runat="server" Text='<%# Eval("Count") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnStatus_Click"></asp:LinkButton>

                                                    <asp:Label ID="lbl15Hr" runat="server" Visible="false"
                                                        Text='<%# Eval("Count") %>'></asp:Label>

                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridBoundColumn DataField="ProcessID" UniqueName="ProcessID"
                                                HeaderStyle-Width="10px" ReadOnly="true" Visible="false"
                                                DataType="System.Int32" />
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
        <telerik:RadToolTip ID="tltpDepartmentDetails" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="1200px" Height="500px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblContact" runat="server" SkinID="lblMessage" Text=""></asp:Label>
                        <%--  <asp:Label ID="lblCount" runat="server" SkinID="lblMessage" Text=""></asp:Label>--%>
                    </td>
                </tr>
                <tr>
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdDepartmentDetails" runat="server" AutoGenerateColumns="true" Skin="Simple"
                            OnItemCreated="grdDepartmentDetails_ItemCreated" SkinID="Pages_Grid_Without_Height_Export"
                            TabIndex="-1" AllowMultiRowEdit="true" HeaderStyle-Width="150px">

                            <ExportSettings>
                                <Excel Format="Html" FileExtension=".xls" />
                            </ExportSettings>
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
                                HeaderStyle-HorizontalAlign="Center">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" />
                                </CommandItemTemplate>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>

        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">


                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" OnClick="btnClear_Click" TabIndex="8" Visible="false" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel">
                    </asp:Label>
                    <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                        SkinID="DentaSoft_vSummary" />
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="GetDetailsValidation"
                        SkinID="DentaSoft_vSummary" />
                </a>
            </h3>
        </div>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnAutoRefresh" Style="display: none;" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Panel ID="pnlRQFV" runat="server">
        </asp:Panel>
    </form>
</body>
</html>




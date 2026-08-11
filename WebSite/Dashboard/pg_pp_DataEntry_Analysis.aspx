<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_DataEntry_Analysis.aspx.cs"
    Inherits="DentaSoft.Reports.pg_pp_DataEntry_Analysis" Theme="DentaSoftSkin"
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
                        document.getElementById("<%=btnGetDetails.ClientID %>").click();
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
    <form id="frmMJobEntryRegister" runat="server" defaultbutton="btnrdwinClose">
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
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJobCartInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtUserCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtUserCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfUserID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUserDescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnUser">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtUserCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnUser" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUserDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfUserID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdJobCartInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdJobCartInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdJobCartInformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="optDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="optCustomRange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="optCustomRange">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="optDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpStartingDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEndingDate" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td align="right" style="width: 60%; display: none">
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
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="DATA ENTRY ANALYSIS" SkinID="ScreenInformation"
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
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>

                        <tr>
                            <td style="display: none;">
                                <asp:Label ID="Label3" runat="server" Text="Report Type"></asp:Label>
                            </td>
                            <td style="display: none;">
                                <telerik:RadComboBox Enabled="false" SkinID="Pages_Combo_WithoutWidth" ID="cmbReportType" runat="server" TabIndex="1">
                                    <Items>
                                        <telerik:RadComboBoxItem Value="0" Text="All" />
                                        <telerik:RadComboBoxItem Value="1" Text="Job Entry" />
                                        <telerik:RadComboBoxItem Value="2" Text="Job Dispatch" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="User"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtUserCode" runat="server" AutoPostBack="true"
                                    OnTextChanged="txtUserCode_TextChanged" TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnUser" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnUser_click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfUserID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" ID="txtUserDescription" runat="server"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblDepartment" runat="server" Text="Department"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbDepartment" runat="server" TabIndex="-1">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:RadioButton ID="optDuration" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                    CausesValidation="true" Text="Duration" OnCheckedChanged="optDurationOption_CheckedChanged"
                                    TextAlign="Right" TabIndex="3" />
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbDuration" runat="server"
                                    OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged" AutoPostBack="true"
                                    TabIndex="4">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                    CausesValidation="true" Text="From" Checked="true" OnCheckedChanged="optCustomRange_CheckedChanged"
                                    TextAlign="Right" TabIndex="5" />
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="Pages_DTP"
                                    TabIndex="6">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblAND" runat="server" Text="To"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="Pages_DTP" TabIndex="7">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    ValidationGroup="btnGetDetails" OnClick="btnGetDetails_Click" TabIndex="8" />
                            </td>
                        </tr>
                        <tr>
                            <td align="right" valign="middle">
                                <asp:Panel ID="pnlOperationButton" runat="server" Style="padding-right: 30px;">
                                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn_TurGreen"
                                        OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="7" Visible="false" />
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
                    <asp:Label ID="Label1" runat="server" Text="Data Entry Analysis Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlJobCartInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdJobCartInformation" runat="server"
                                    AllowMultiRowEdit="true" GridLines="Both" HeaderStyle-Wrap="true" HeaderStyle-Width="195px"
                                    SkinID="Pages_Grid_Without_Height_Paging" Height="450px"
                                    TabIndex="-1" HeaderStyle-BorderStyle="Solid" MasterTableView-GridLines="Both"
                                    AllowSorting="false" AllowCustomPaging="true"
                                    AllowPaging="true" PageSize="10" AutoGenerateColumns="false"
                                    ShowFooter="true" ExportSettings-ExportOnlyData="true"
                                    OnNeedDataSource="grdJobCartInformation_NeedDataSource"
                                    OnPreRender="grdJobCartInformation_PreRender"
                                    OnItemCreated="grdJobCartInformation_ItemCreated"
                                    OnPageIndexChanged="grdJobCartInformation_PageIndexChanged">
                                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Data Entry Analysis" IgnorePaging="true">
                                        <Excel Format="Html" FileExtension="xls" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                                        GroupLoadMode="Client" ShowGroupFooter="true">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridNumericColumn DataField="UserID" UniqueName="UserID" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                                HeaderStyle-Width="80px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="User" UniqueName="User" HeaderText="User" ReadOnly="true"
                                                HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                HeaderStyle-Font-Italic="false" />
                                            <telerik:GridBoundColumn DataField="Department" UniqueName="Department" HeaderText="Department" ReadOnly="true"
                                                HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                HeaderStyle-Font-Italic="false" />
                                            <telerik:GridBoundColumn DataField="Date" UniqueName="Date" ReadOnly="true"
                                                HeaderText="Date" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                DataFormatString="{0:dd-MM-yyyy}"
                                                HeaderStyle-Font-Bold="false" />

                                            <telerik:GridBoundColumn DataField="TargetPoints" UniqueName="TargetPoints" ReadOnly="true"
                                                HeaderText="Target Points" DataType="System.Decimal" HeaderStyle-Width="120px" DataFormatString="{0:F}"
                                                HeaderStyle-Font-Bold="false" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" FooterStyle-HorizontalAlign="Center" FooterText=" " />


                                            <telerik:GridBoundColumn DataField="Entry_Count" UniqueName="Entry_Count" ReadOnly="true"
                                                HeaderText="Entry Count" DataType="System.Int32" HeaderStyle-Width="80px"
                                                HeaderStyle-Font-Bold="false" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" FooterStyle-HorizontalAlign="Center" FooterText=" " />
                                            <telerik:GridBoundColumn DataField="Dispatch_Count" UniqueName="Dispatch_Count" ReadOnly="true"
                                                HeaderText="Dispatch Count" DataType="System.Int32" HeaderStyle-Width="80px"
                                                HeaderStyle-Font-Bold="false" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" FooterStyle-HorizontalAlign="Center" FooterText=" " />
                                            <telerik:GridBoundColumn DataField="JobIn_Count" UniqueName="JobIn_Count" ReadOnly="true"
                                                HeaderText="JobIn Count" DataType="System.Int32" HeaderStyle-Width="80px"
                                                HeaderStyle-Font-Bold="false" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" FooterStyle-HorizontalAlign="Center" FooterText=" " />
                                            <telerik:GridBoundColumn DataField="Total_Count" UniqueName="Total_Count" ReadOnly="true"
                                                HeaderText="Total Count" DataType="System.Int32" HeaderStyle-Width="80px"
                                                HeaderStyle-Font-Bold="false" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" FooterStyle-HorizontalAlign="Center" FooterText=" " />
                                            <telerik:GridBoundColumn DataField="EarnedPoints_E" UniqueName="EarnedPoints_E" ReadOnly="true"
                                                HeaderText="Entry Earned Points" DataType="System.Decimal" HeaderStyle-Width="100px" DataFormatString="{0:F}"
                                                HeaderStyle-Font-Bold="false" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" FooterStyle-HorizontalAlign="Center" FooterText=" " />
                                            <telerik:GridBoundColumn DataField="EarnedPoints_D" UniqueName="EarnedPoints_D" ReadOnly="true"
                                                HeaderText="Dispatch Earned Points" DataType="System.Decimal" HeaderStyle-Width="120px" DataFormatString="{0:F}"
                                                HeaderStyle-Font-Bold="false" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" FooterStyle-HorizontalAlign="Center" FooterText=" " />


                                            <telerik:GridBoundColumn DataField="TotalEarnedPoints" UniqueName="TotalEarnedPoints" ReadOnly="true"
                                                HeaderText="Total Earned Points" DataType="System.Decimal" HeaderStyle-Width="120px" DataFormatString="{0:F}"
                                                HeaderStyle-Font-Bold="false" ItemStyle-HorizontalAlign="Center" Aggregate="Sum" FooterStyle-HorizontalAlign="Center" FooterText=" " />

                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                                            UseStaticHeaders="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                    <GroupingSettings RetainGroupFootersVisibility="true" />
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
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>

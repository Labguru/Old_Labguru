<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_PP_DepartmentWiseLiveCases.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_PP_DepartmentWiseLiveCases" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>
    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>
    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_UpdateDueDate(varCaseNo) {
                var oWnd = radopen("../Production/pg_pp_TJobInquiry.aspx?JobEntry=" + varCaseNo, "RadWindow1");
                oWnd.Center();
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("btnPrint") != -1)
                  ) {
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
                        document.getElementById("<%=btnRefresh.ClientID %>").click();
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
    <script type="text/javascript">

        function CheckAll() {
            $(document).ready(function () {
                $('#cmbSubHeader_i0_chkSelectHeader').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbSubHeader_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbSubHeader_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbArea_i0_chkSelectArea').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbArea_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbArea_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbMonth_i0_chkSelectMonth').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbMonth_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbMonth_DropDown input').removeAttr("checked");
                    }
                });
                $('#cmbOU_i0_chkOU').click(function (event) {  //on click 
                    if (this.checked) { // check select status
                        $('#cmbOU_DropDown input').attr("checked", true);
                    } else {
                        $('#cmbOU_DropDown input').removeAttr("checked");
                    }
                });
            });
        }

    </script>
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
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDiscription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdFCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnFromCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDiscription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdFCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDepartmentWiseLiveCases12">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentWiseLiveCases12" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCasesIformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdSatusCount_Today">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentWiseLiveCases12" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentWiseLiveCases12" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDepartmentWiseLiveCases6">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentWiseLiveCases6" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentWiseLiveCases12" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCasesIformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbOption">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentWiseLiveCases12" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDigitalOrImportant">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentWiseLiveCases6" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnCount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdCasesIformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmblocation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlCustomer" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentWiseLiveCases6" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentWiseLiveCases12" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdDepartmentWiseLiveCases18" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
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
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="DEPARTMENT WISE LIVE CASES" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                    <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" Width="100px" DropDownWidth="150px" ID="cmblocation" runat="server" TabIndex="-1"
                        AutoPostBack="true" OnSelectedIndexChanged="cmblocation_SelectedIndexChanged">
                    </telerik:RadComboBox>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlCustomer" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1_1"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_5"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_7"></td>
                            <td class="TD1_6"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>
                            <td></td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlInvoiceDetail" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdDepartmentWiseLiveCases6" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    OnPreRender="grdDepartmentWiseLiveCases6_PreRender" AllowMultiRowEdit="true" Height="178px"
                                    AllowPaging="false" AllowCustomPaging="false" OnNeedDataSource="grdDepartmentWiseLiveCases6_NeedDataSource"
                                    OnPageIndexChanged="grdDepartmentWiseLiveCases6_PageIndexChanged" OnItemDataBound="grdDepartmentWiseLiveCases6_ItemDataBound"
                                    TabIndex="0">
                                    <MasterTableView EditMode="InPlace" Width="100%">
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="DueInEightDay" DataField="DueInEightDay" HeaderText="Case On"
                                                HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Eight" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Eight" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Eight_ItemDataBound" Width="100%"
                                                        OnPreRender="grdSatusCount_Eight_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        HeaderStyle-Wrap="true" OnPageIndexChanged="grdSatusCount_Eight_PageIndexChanged"
                                                        AllowSorting="false" OnSortCommand="grdSatusCount_Eight_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <CommandItemTemplate>
                                                                <table style="width: 100%;">
                                                                    <tr>
                                                                        <td>
                                                                            <asp:Label ID="lblHigh" Text="High :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                                        </td>
                                                                        <td style="text-align: right;">
                                                                            <asp:Label ID="lblEight" Text="High :" runat="server" SkinID="LoginCaption" Font-Size="X-Large"></asp:Label>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </CommandItemTemplate>
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true" FooterText="Total">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="DueInNineDay" DataField="DueInNineDay" HeaderText="Case On"
                                                HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Nine" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Nine" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Nine_ItemDataBound"
                                                        OnPreRender="grdSatusCount_Nine_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdSatusCount_Nine_PageIndexChanged" AllowSorting="false"
                                                        OnSortCommand="grdSatusCount_Nine_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="DueInTenDay" DataField="DueInTenDay"
                                                HeaderText="Case On" HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true"
                                                HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Ten" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Ten" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Ten_ItemDataBound"
                                                        OnPreRender="grdSatusCount_Ten_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdSatusCount_Ten_PageIndexChanged" AllowSorting="false"
                                                        OnSortCommand="grdSatusCount_Ten_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="DueInElevenDay" DataField="DueInElevenDay" HeaderText="Case On"
                                                HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Eleven" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Eleven" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Eleven_ItemDataBound"
                                                        OnPreRender="grdSatusCount_Eleven_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdSatusCount_Eleven_PageIndexChanged" AllowSorting="false"
                                                        OnSortCommand="grdSatusCount_Eleven_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="DueInTwelveDay" DataField="DueInTwelveDay" HeaderText="Case On"
                                                HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Twelve" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Twelve" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Twelve_ItemDataBound"
                                                        OnPreRender="grdSatusCount_Twelve_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdSatusCount_Twelve_PageIndexChanged" AllowSorting="false"
                                                        OnSortCommand="grdSatusCount_Twelve_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="DueInThirteenDay" DataField="DueInThirteenDay" HeaderText="Case On"
                                                HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Thirteen" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Thirteen" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Thirteen_ItemDataBound"
                                                        OnPreRender="grdSatusCount_Thirteen_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdSatusCount_Thirteen_PageIndexChanged" AllowSorting="false"
                                                        OnSortCommand="grdSatusCount_Thirteen_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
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
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdDepartmentWiseLiveCases12" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    OnPreRender="grdDepartmentWiseLiveCases12_PreRender" AllowMultiRowEdit="true" Height="178px"
                                    AllowPaging="false" AllowCustomPaging="false" OnNeedDataSource="grdDepartmentWiseLiveCases12_NeedDataSource"
                                    OnPageIndexChanged="grdDepartmentWiseLiveCases12_PageIndexChanged" OnItemDataBound="grdDepartmentWiseLiveCases12_ItemDataBound"
                                    TabIndex="0">
                                    <MasterTableView EditMode="InPlace" Width="100%">
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="DueInTwoDay" DataField="DueInTwoDay" HeaderText="Case On"
                                                HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Two" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Two" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Two_ItemDataBound"
                                                        OnPreRender="grdSatusCount_Two_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdSatusCount_Two_PageIndexChanged" AllowSorting="false"
                                                        OnSortCommand="grdSatusCount_Two_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn UniqueName="DueInThreeDay" DataField="DueInThreeDay"
                                                HeaderText="Case On" HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true"
                                                HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Three" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Three" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Three_ItemDataBound"
                                                        OnPreRender="grdSatusCount_Three_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdSatusCount_Three_PageIndexChanged" AllowSorting="false"
                                                        OnSortCommand="grdSatusCount_Three_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn UniqueName="DueInFourDay" DataField="DueInFourDay" HeaderText="Case On"
                                                HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Four" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Four" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Four_ItemDataBound"
                                                        OnPreRender="grdSatusCount_Four_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdSatusCount_Four_PageIndexChanged" AllowSorting="false"
                                                        OnSortCommand="grdSatusCount_Four_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn UniqueName="DueInFiveDay" DataField="DueInFiveDay" HeaderText="Case On"
                                                HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Five" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Five" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Five_ItemDataBound"
                                                        OnPreRender="grdSatusCount_Five_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdSatusCount_Five_PageIndexChanged" AllowSorting="false"
                                                        OnSortCommand="grdSatusCount_Five_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn UniqueName="DueInSixDay" DataField="DueInSixDay" HeaderText="Case On"
                                                HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Six" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Six" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Six_ItemDataBound"
                                                        OnPreRender="grdSatusCount_Six_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdSatusCount_Six_PageIndexChanged" AllowSorting="false"
                                                        OnSortCommand="grdSatusCount_Six_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn UniqueName="DueInSevenDay" DataField="DueInSevenDay" HeaderText="Case On"
                                                HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Seven" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Seven" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Seven_ItemDataBound"
                                                        OnPreRender="grdSatusCount_Seven_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdSatusCount_Seven_PageIndexChanged" AllowSorting="false"
                                                        OnSortCommand="grdSatusCount_Seven_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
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
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdDepartmentWiseLiveCases18" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    OnPreRender="grdDepartmentWiseLiveCases18_PreRender" AllowMultiRowEdit="true" Height="178px"
                                    AllowPaging="false" AllowCustomPaging="false" OnNeedDataSource="grdDepartmentWiseLiveCases18_NeedDataSource"
                                    OnPageIndexChanged="grdDepartmentWiseLiveCases18_PageIndexChanged" OnItemDataBound="grdDepartmentWiseLiveCases18_ItemDataBound"
                                    TabIndex="0">
                                    <MasterTableView EditMode="InPlace" Width="100%">
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="DueInOneDay" DataField="DueInOneDay" HeaderText="Case On"
                                                HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Today" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Today" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Today_ItemDataBound" Width="100%"
                                                        OnPreRender="grdSatusCount_Today_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        HeaderStyle-Wrap="true" OnPageIndexChanged="grdSatusCount_Today_PageIndexChanged"
                                                        AllowSorting="false" OnSortCommand="grdSatusCount_Today_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="DueInFourteenDay" DataField="DueInFourteenDay" HeaderText="Case On"
                                                HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Fourteen" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Fourteen" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Fourteen_ItemDataBound"
                                                        OnPreRender="grdSatusCount_Fourteen_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdSatusCount_Fourteen_PageIndexChanged" AllowSorting="false"
                                                        OnSortCommand="grdSatusCount_Fourteen_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>


                                            <telerik:GridTemplateColumn UniqueName="DueInFifteenDay" DataField="DueInFifteenDay" HeaderText="Case On"
                                                HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Fifteen" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Fifteen" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Fifteen_ItemDataBound"
                                                        OnPreRender="grdSatusCount_Fifteen_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdSatusCount_Fifteen_PageIndexChanged" AllowSorting="false"
                                                        OnSortCommand="grdSatusCount_Fifteen_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="DueInSixteenDay" DataField="DueInSixteenDay" HeaderText="Case On"
                                                HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Sixteen" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Sixteen" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Sixteen_ItemDataBound"
                                                        OnPreRender="grdSatusCount_Sixteen_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdSatusCount_Sixteen_PageIndexChanged" AllowSorting="false"
                                                        OnSortCommand="grdSatusCount_Sixteen_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="DueInSeventeenDay" DataField="DueInSeventeenDay"
                                                HeaderText="Case On" HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true"
                                                HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Seventeen" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Seventeen" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Seventeen_ItemDataBound"
                                                        OnPreRender="grdSatusCount_Seventeen_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdSatusCount_Seventeen_PageIndexChanged" AllowSorting="false"
                                                        OnSortCommand="grdSatusCount_Seventeen_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="DueInEighteenDay" DataField="DueInEighteenDay" HeaderText="Case On"
                                                HeaderStyle-Width="170px" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Small">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblgrdSatusCount_Eighteen" runat="server" Text="Total : 0" Style="font-weight: bold; color: blue;"></asp:Label>
                                                    <telerik:RadGrid ID="grdSatusCount_Eighteen" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                                        AllowMultiRowEdit="true" Height="125px" OnItemDataBound="grdSatusCount_Eighteen_ItemDataBound"
                                                        OnPreRender="grdSatusCount_Eighteen_PreRender" AllowPaging="false" AllowCustomPaging="false"
                                                        OnPageIndexChanged="grdSatusCount_Eighteen_PageIndexChanged" AllowSorting="false"
                                                        OnSortCommand="grdSatusCount_Eighteen_SortCommand">
                                                        <MasterTableView AutoGenerateColumns="False" EditMode="InPlace" GroupsDefaultExpanded="false"
                                                            CommandItemDisplay="None">
                                                            <Columns>
                                                                <telerik:GridBoundColumn DataField="Process" UniqueName="Process" HeaderText="Process" HeaderStyle-Width="60px"
                                                                    ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                                    ReadOnly="true">
                                                                </telerik:GridBoundColumn>
                                                                <telerik:GridTemplateColumn UniqueName="Count" HeaderText="Count" HeaderStyle-Width="60px"
                                                                    SortExpression="Count" ItemStyle-HorizontalAlign="Center">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton Enabled="false" ID="lnkbtnCount" runat="server" Text='<%# Eval("Count")%>'
                                                                            OnClick="lnkbtnCount_Click" ForeColor="Blue" ToolTip=""></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                </telerik:GridTemplateColumn>
                                                            </Columns>
                                                        </MasterTableView>
                                                        <ClientSettings AllowKeyboardNavigation="true">
                                                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                                            <KeyboardNavigationSettings FocusKey="G" />
                                                        </ClientSettings>
                                                    </telerik:RadGrid>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                                <telerik:RadToolTip ID="tltpDataOffice" Position="TopCenter" Animation="Resize" runat="server"
                                    IsClientID="true" ManualClose="true" Skin="Web20" Width="1000px" Height="250px"
                                    ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">

                                    <asp:Label ID="Label1" runat="server" Text="Cases Analysis" Style="font-weight: bold; color: blue;"></asp:Label>
                                    <br />
                                    <telerik:RadGrid ID="grdCasesIformation" runat="server" AutoGenerateColumns="true"
                                        TabIndex="-1" AllowMultiRowEdit="true" HeaderStyle-Width="100px" SkinID="Pages_Grid_Without_Height_Export">
                                        <MasterTableView ShowHeader="true">
                                            <Columns>
                                            </Columns>
                                        </MasterTableView>
                                    </telerik:RadGrid>
                                </telerik:RadToolTip>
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
                        <telerik:RadComboBox ID="cmbOption" SkinID="Pages_Combo_WithoutWidth" Width="100px"
                            TabIndex="-1" runat="server" AutoPostBack="true" Style="display: none;">
                            <Items>
                                <telerik:RadComboBoxItem Value="1" Text="Due In One Day" Selected="true" />
                                <telerik:RadComboBoxItem Value="2" Text="Due In Two Days" />
                                <telerik:RadComboBoxItem Value="3" Text="Due In Three Days" />
                                <telerik:RadComboBoxItem Value="4" Text="Due In Four Days" />
                                <telerik:RadComboBoxItem Value="5" Text="Due In Five Days" />
                            </Items>
                        </telerik:RadComboBox>
                        <asp:Button ID="btnPrint" runat="server" Text="Export To Excel" CssClass="Operation_Button" Style="display: none;"
                            Width="55px" CausesValidation="false" CommandName="Print" TabIndex="11" OnClick="btnPrint_Click" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CausesValidation="false" CommandName="Refresh" TabIndex="11" OnClick="btnRefresh_Click" />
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
                </a>
            </h3>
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

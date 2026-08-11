<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_PendingCases.aspx.cs"
    Inherits="DentaSoft.Reports.pg_pp_PendingCases" Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style type="text/css">
        .button-success, .button-error, .button-warning, .button-secondary
        {
            color: white;
            border-radius: 4px;
            text-shadow: 0 1px 1px rgba(0, 0, 0, 0.2);
        }
        .button-success
        {
            background: rgb(28, 184, 65); /* this is a green */
        }
        .LeftAlign
        {
            background: skyblue;
            color: White;
        }
        .RightAlign
        {
            background: lightblue;
            color: White;
        }
    </style>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    <script src="../Scripts/Script_New.js" type="text/javascript"></script>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">

        <script type="text/javascript">

            function gridRequestStart(grid, eventArgs) {

                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("imgbtnDownload") != -1)
                ) {

                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function OnClientLoad(editor, args) {
                var style = editor.get_contentArea().style;
                style.fontFamily = 'Tahoma';
                style.fontSize = 13 + 'px';
                style.forColor = 'Red';
            }
            var myWindow;
            function Open_AttachedFilesInBrowser() {
                myWindow = radopen("../TicketManagement/pg_tm_viewPage.aspx", "RadWindow1");
                myWindow.Center();
                //window.open("../TicketManagement/pg_tm_viewPage.aspx", "Portal", "height = 10px,Width = 10px");
                // myWindow = window.open("../TicketManagement/pg_tm_viewPage.aspx", "myWindow", "width=200, height=100");
                setInterval(function() { closeWin() }, 1000);
            }
            function closeWin() {
                myWindow.Close();
            }

            newExcitingAlerts = (function() {
                var oldTitle = document.title;
                var msg = "New!";
                var timeoutId;
                var blink = function() { document.title = document.title == msg ? ' ' : msg; };
                var clear = function() {
                    clearInterval(timeoutId);
                    document.title = oldTitle;
                    window.onmousemove = null;
                    timeoutId = null;
                };
                return function() {
                    if (!timeoutId) {
                        timeoutId = setInterval(blink, 1000);
                        window.onmousemove = clear;
                    }
                };
            } ());
            var varSet = false;
            var varIndex = -1;
            function RowClick(sender, eventArgs) {
                // debugger;
                var grid = $find("<%= grdAttemptInfo.ClientID %>");
                // alert(grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.style.height);
                //                if (grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.style.height == "50px") {
                //                    grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.style.height = "100px";
                //                }
                //                else {
                //                    grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.style.height = "50px";
                //
                //   }
                // var cell = grid.get_masterTableView().getCellByColumnUniqueName(row, "CheckListRemark");
                //  var row = grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()];
                // var cell = row.getDataKeyValue("CheckListRemark");
                // alert(cell);
                if (grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[6].innerText != "") {
                    if (varSet == true && varIndex == eventArgs.get_itemIndexHierarchical()) {
                        grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[2].innerText = grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[6].innerText;
                        varSet = false;
                    }
                    else {
                        grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[2].innerText = grid.get_masterTableView().get_dataItems()[eventArgs.get_itemIndexHierarchical()]._element.cells[5].innerText;
                        varSet = true;
                    }

                    varIndex = eventArgs.get_itemIndexHierarchical();
                }
            }

        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmJobEntryRegister" runat="server" defaultbutton="btnrdwinClose">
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
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInvoiceRegister_Office" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustomerInvoiceRegister_Doctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCustoomRange" UpdatePanelRenderMode="Inline" /> 
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlCaseDetail" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCustomerOfficeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerOfficeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerOfficeID" UpdatePanelRenderMode="Inline" /> 
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCustomerOfficeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerOfficeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfCustomerOfficeID" UpdatePanelRenderMode="Inline" /> 
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDoctor">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDoctor" UpdatePanelRenderMode="Inline" /> 
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtndoctor">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDoctor" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDoctor" UpdatePanelRenderMode="Inline" /> 
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCaseDetail" UpdatePanelRenderMode="Inline" /> 
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdQueryDetail">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdQueryDetail" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpQuery" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpImages" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlCaseDetail" UpdatePanelRenderMode="Inline" />
                     
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdAttachments">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdAttachments" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="" SkinID="ScreenInformation"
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
            <asp:Panel ID="pnlCustomerInvoiceRegister_Office" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1">
                        </td>
                        <td class="TD1_2">
                        </td>
                        <td class="TD1_3">
                        </td>
                        <td class="TD1_4">
                        </td>
                        <td class="TD1_5">
                        </td>
                        <td class="TD1_6">
                        </td>
                        <td class="TD1_7">
                        </td>
                        <td class="TD1_8">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCustomerOffice" runat="server" Text="Office"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCustomerOfficeCode" runat="server" SkinID="Pages_Text_Mid"
                                AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomerOfficeCode_TextChanged"
                                TabIndex="4">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnCustomerOfficeCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                OnClick="imgbtnCustomerOfficeCode_Click" TabIndex="-1" />
                            <asp:HiddenField ID="hdfCustomerOfficeID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCustomerOffice" ReadOnly="true" runat="server" SkinID="Pages_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblDoctor" runat="server" Text="Doctor"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDoctor" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                AutoPostBack="true" TabIndex="5" OnTextChanged="txtDoctor_TextChanged">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfDoctor" runat="server" />
                            <asp:ImageButton ID="imgbtndoctor" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtndoctor_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblDateRange" runat="server" Text="Date Range"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="PAGES_DTP" TabIndex="17">
                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblAND" runat="server" Text="To"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="PAGES_DTP" TabIndex="18">
                            </telerik:RadDatePicker>
                        </td>
                        <td colspan="2" align="right">
                            <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail"  CssClass="button-success pure-button"
                                OnClick="btnGetDetails_Click" TabIndex="21" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblCommentsDetail" runat="server" Text="Pending Reply" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a>
        </h3>
        <div class="Control_Holder">
            <br />
            <asp:Panel ID="pnlCaseDetail" runat="server">
                <telerik:RadGrid ID="grdQueryDetail" runat="server" SkinID="Pages_Grid_ForExport_AutoColumn"
                    AllowMultiRowEdit="true" HeaderStyle-Font-Bold="true" HeaderStyle-HorizontalAlign="Center"
                    Height="430px" AutoGenerateColumns="false" AutoGenerateHierarchy="true" ItemStyle-Wrap="true"
                    TabIndex="-1" GridLines="Both" ItemStyle-BorderStyle="Double" HeaderStyle-BorderStyle="Double"
                    OnNeedDataSource="grdQueryDetail_NeedDataSource" OnPreRender="grdQueryDetail_PreRender">
                    <ExportSettings>
                        <Excel FileExtension="xls" />
                        <Pdf PageTitle="Report" Title="Report" />
                    </ExportSettings>
                    <MasterTableView CommandItemDisplay="None" TableLayout="Auto" Width="100%">
                        <CommandItemTemplate>
                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                Style="color: Green" runat="server" />
                        </CommandItemTemplate>
                        <Columns>
                            
                            <telerik:GridBoundColumn DataField="QueryDate" UniqueName="QueryDate" HeaderText="Date"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px"
                                DataType="System.String" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="Transactionnumber" UniqueName="Transactionnumber"
                                HeaderText="Imp. No." HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top"
                                HeaderStyle-Width="100px" DataType="System.String" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="Patient" UniqueName="Patient" HeaderText="Patient"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px"
                                DataType="System.String" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="Doctor" UniqueName="Doctor" HeaderText="Doctor"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px"
                                DataType="System.String" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="ReferenceEntryNo" UniqueName="ReferenceEntryNo"
                                HeaderText="Alt. No." HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top"
                                HeaderStyle-Width="100px" DataType="System.String" ReadOnly="true" />
                            <telerik:GridBoundColumn DataField="Office" UniqueName="Office" HeaderText="Office"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px"
                                DataType="System.String" ReadOnly="true" />
                            <telerik:GridTemplateColumn UniqueName="ViewDetail" HeaderStyle-Width="60px" HeaderText="Query Detail"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:ImageButton ID="imgbtnQuery" Height="22px" runat="server" ImageUrl="~/Image/Query.jpg"
                                        OnClick="imgbtnQuery_Click" />
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn UniqueName="ViewPhotos" HeaderStyle-Width="60px" HeaderText="View Images"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                ItemStyle-VerticalAlign="Middle">
                                <ItemTemplate>
                                    <asp:ImageButton ID="imgbtnPhotos" Height="22px" runat="server" ImageUrl="~/Image/ViewImage.png"
                                        OnClick="imgbtnPhotos_Click" />
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn DataField="Query" UniqueName="Query" HeaderText="Query"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-Width="100px" DataType="System.String" Visible="false" />
                            <telerik:GridBoundColumn DataField="ReferenceID" UniqueName="ReferenceID" HeaderText="ReferenceID"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-Width="100px" DataType="System.String" Visible="false" />
                            <telerik:GridBoundColumn DataField="TicketRegisterID" UniqueName="TicketRegisterID"
                                HeaderText="TicketRegisterID" HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top"
                                ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="100px" DataType="System.String"
                                Visible="false" />
                            <telerik:GridBoundColumn DataField="TicketNo" UniqueName="TicketNo" HeaderText="TicketNo"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-Width="100px" DataType="System.String" Visible="false" />
                            <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing" HeaderText="Pending (Days)"
                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-Width="100px" DataType="System.String" ReadOnly="true" />
                        </Columns>
                    </MasterTableView>
                    <ClientSettings AllowKeyboardNavigation="true">
                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                            UseStaticHeaders="true" />
                        <KeyboardNavigationSettings FocusKey="G" />
                        <Resizing ResizeGridOnColumnResize="true" />
                    </ClientSettings>
                    <GroupingSettings RetainGroupFootersVisibility="false"></GroupingSettings>
                </telerik:RadGrid>
            </asp:Panel>
        </div>
    </div>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="20" />
                </asp:Panel>
            </td>
        </tr>
    </table>
     
    <telerik:RadToolTip ID="tltpQuery" Position="Center" Animation="Resize" runat="server"
        IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="500px"
        ShowEvent="FromCode" ContentScrolling="Auto">
        <table border="0">
            <tr>
                <td align="center">
                    <div style="border: 1px solid #a1a1a1; padding: 10px 40px; width: 400px; background-color: skyblue;
                        color: White; font-weight: bold; border-radius: 25px; color: Red">
                        <asp:Label ID="Label1" runat="server" Text="Please write your reply below and send"
                            Style="color: White;"></asp:Label></div>
                </td>
            </tr>
            <tr>
                <td>
                    <table>
                        <tr>
                            <td>
                                <telerik:RadTextBox ID="txtReply" runat="server" SkinID="Pages_Text_Withoutwidth"
                                    Width="700px" TextMode="MultiLine" Rows="5" AutoCompleteType="Disabled" TabIndex="4">
                                </telerik:RadTextBox>
                                <asp:RequiredFieldValidator ID="rfvReply" runat="server" ControlToValidate="txtReply"
                                    ValidationGroup="Reply" ErrorMessage="Field is Mandatory"></asp:RequiredFieldValidator>
                            </td>
                            <td align="left" valign="middle">
                                <asp:Button ID="btnSave" runat="server" Text="Reply" OnClick="btnSave_click" ValidationGroup="Reply"
                                    CssClass="button-success pure-button" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td align="center">
                    <div style="border: 1px solid #a1a1a1; padding: 10px 40px; width: 230px; background-color: skyblue;
                        color: White; font-weight: bold; border-radius: 25px;">
                        <asp:Label ID="Second" runat="server" Text="Previous communication" Style="color: White;"></asp:Label></div>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater ID="rptQuery" runat="server" Visible="false">
                        <ItemTemplate>
                            <table border="1" style="border: 1px red;">
                                <tr>
                                    <td align="left" style="color: Blue; font-size: smaller;">
                                        <%#Eval("Createdby")%>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="font-weight: bold; font-size: medium;">
                                        <%#Eval("ChecklistRemark")%>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="right" style="color: Olive; font-size: smaller;">
                                        <%#Eval("ResponseDate")%>
                                    </td>
                                </tr>
                            </table>
                        </ItemTemplate>
                        <SeparatorTemplate>
                            <table>
                                <tr>
                                    <td>
                                        <br />
                                    </td>
                                </tr>
                            </table>
                        </SeparatorTemplate>
                    </asp:Repeater>
                    <asp:Label ID="lblCustomerName" runat="server" Text='<%# Eval("CustomerName") %>'>
                    </asp:Label>
                    <telerik:RadToolTip ID="RadToolTip3" runat="server" TargetControlID="lblCustomerName"
                        Width="400px" RelativeTo="Element" Position="BottomCenter" AutoCloseDelay="50000">
                        this is some content
                    </telerik:RadToolTip>
                    <telerik:RadGrid ID="grdAttemptInfo" runat="server" OnNeedDataSource="grdAttemptInfo_NeedDataSource"
                        OnPreRender="grdAttemptInfo_PreRender"  Skin="Simple" OnItemDataBound="grdAttemptInfo_ItemDataBound"
                        OnItemCommand="grdAttemptInfo_ItemCommand" AutoGenerateColumns="false" TabIndex="-1"
                        AllowMultiRowEdit="true" GridLines="Both" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid">
                        <MasterTableView TableLayout="Auto" EditMode="InPlace" Width="100%" CommandItemDisplay="None"
                            GroupsDefaultExpanded="false"  >
                            <Columns>
                                <telerik:GridBoundColumn DataField="Source" UniqueName="Source" HeaderText="Source"
                                    HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="50px"
                                    DataType="System.String" ReadOnly="true" ItemStyle-VerticalAlign="Top" />
                                <telerik:GridDateTimeColumn DataField="ResponseDate" UniqueName="ResponseDate" HeaderText="Date"
                                    DataType="System.DateTime" HeaderStyle-Width="80px" HeaderStyle-Font-Bold="true"
                                     DataFormatString="{0:dd-MM-yyyy}"  ReadOnly="true" ItemStyle-VerticalAlign="Top">
                                </telerik:GridDateTimeColumn>
                                <telerik:GridBoundColumn DataField="Part" UniqueName="Part" HeaderText="Query/Reply"
                                    DataType="System.String" HeaderStyle-Width="300px" HeaderStyle-Font-Bold="true"
                                    Visible="true" ReadOnly="true" ItemStyle-Wrap="true" />
                                <telerik:GridBoundColumn DataField="Attempt" UniqueName="Attempt" HeaderText="Comm. Type"
                                    DataType="System.String" HeaderStyle-Width="70px" HeaderStyle-Font-Bold="true"
                                    Visible="true" ReadOnly="true" ItemStyle-Wrap="true" ItemStyle-VerticalAlign="Top" />
                                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Action By"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="80px" Visible="true"
                                    HeaderStyle-Font-Bold="true" ItemStyle-VerticalAlign="Top" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                    ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="100px" Visible="false"
                                    HeaderStyle-Font-Bold="true" ItemStyle-Height="150" ItemStyle-VerticalAlign="Top" />
                                <telerik:GridBoundColumn DataField="CheckListRemark" UniqueName="CheckListRemark"
                                    HeaderText="CheckListRemark" DataType="System.String" HeaderStyle-Width="300px"
                                    HeaderStyle-Font-Bold="true" Visible="true" ReadOnly="true" Display="false">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="Part1" UniqueName="Part1" HeaderText="Part1"
                                    DataType="System.String" HeaderStyle-Width="300px" HeaderStyle-Font-Bold="true"
                                    Visible="true" ReadOnly="true" Display="false">
                                </telerik:GridBoundColumn>
                            </Columns>
                        </MasterTableView>
                        <ClientSettings EnablePostBackOnRowClick="false" AllowKeyboardNavigation="true">
                            <ClientEvents OnRowClick="RowClick" />
                        </ClientSettings>
                        <%-- <ItemStyle Height="50px" Wrap="false" />
                        <AlternatingItemStyle Height="40px" />--%>
                    </telerik:RadGrid>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <telerik:RadToolTip ID="tltpImages" Position="Center" Animation="Resize" runat="server"
        IsClientID="true" ManualClose="true" Skin="Web20" Width="700px" Height="300px"
        ShowEvent="FromCode" ContentScrolling="Auto">
        <%--<telerik:RadGrid ID="grdAttachments" runat="server" TabIndex="9" SkinID="Pages_Grid_Without_Height"
            EnableViewState="true" Height="500px" AllowMultiRowEdit="true"  
           >
            <MasterTableView TableLayout="Auto" EditMode="InPlace" Width="100%" CommandItemDisplay="None">
                <Columns>
                    <telerik:GridTemplateColumn UniqueName="FileContent" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center"
                        HeaderText="Content" ItemStyle-VerticalAlign="Middle" Visible="true">
                        <ItemTemplate>
                            <telerik:RadBinaryImage ID="rbiFileContent" runat="server" AutoAdjustImageControlSize="false"
                                ImageAlign="AbsMiddle" DataValue='<%# Eval("FileContent")%>' ResizeMode="None"
                                Width="100%" EnableViewState="true" />
                            <asp:LinkButton ID="lnkbtnview" runat="server" Text="View" ></asp:LinkButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>--%>
        <table>
            <tr>
                <td>
                    <asp:Label ID="lblCount" runat="server" Style="color: Red; text-decoration: underline;"> </asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Repeater runat="server" ID="grdAttachments">
                        <ItemTemplate>
                            <fieldset style="float: left; width: 130px; height: 110px;">
                                <%--  <legend><b>File Name</b>:
                        <%#Eval("FileName")%></legend>--%>
                                <table>
                                    <tr>
                                        <td>
                                            <telerik:RadBinaryImage runat="server" ID="RadBinaryImage1" DataValue='<%#Eval("FileContent") %>'
                                                AutoAdjustImageControlSize="false" Width="100px" Height="110px" />
                                            <asp:Label ID="lblFileType" runat="server" Text='<%#Eval("FileType") %>' Visible="false"></asp:Label>
                                            <asp:Label ID="lblPhysicalFilePath" runat="server" Text='<%#Eval("ImageFile") %>'
                                                Visible="false"></asp:Label>
                                        </td>
                                        <td valign="middle">
                                            <asp:ImageButton ID="imgbtnDownload" Height="22px" runat="server" ImageUrl="~/Image/DOWNLOAD1.gif"
                                                OnClick="imgbtnDownload_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </fieldset>
                        </ItemTemplate>
                    </asp:Repeater>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
        OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
        DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>

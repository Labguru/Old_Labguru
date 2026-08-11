
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MStockRequirement.aspx.cs" Inherits="DentaSoft.MaterialManagement.pg_mm_MStockRequirement"
    EnableEventValidation="true" Theme="MetaCubeSkin" StylesheetTheme="LogisticSkin" %>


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

            function Open_Stock_DetailWindow(SSID, TransactionNo) {
               // var SSID = 5043;
                var NewSSID = 5142;
                var oWnd = radopen("../MaterialManagement/pg_mm_TStockTransfer.aspx?SSCID=" + SSID + "&SSCID2=" + NewSSID + "&TransactionNo=" + TransactionNo, "RadWindow1");
                oWnd.Center();
            }


        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmMM_TStockRequirement" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" UpdatePanelsRenderMode="Inline" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnViewErrorDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNoOfCodeOrder">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnNoOfCodeOrder" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpStockDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdStockDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="RadToolTip1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnNoOfCodeOrder" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="RadToolTip1" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="grdStockReceiptConfiramtionDetails" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="grdStockDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnInstock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnOutOfStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltpStockDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnNoOfCodeOrder" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpStockDetails" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="grdStockReceiptConfiramtionDetails" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="grdStockDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnInstock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnOutOfStock" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnInstock">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnInstock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpStockDetails" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="grdStockReceiptConfiramtionDetails" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="grdStockDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnOutOfStock">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnOutOfStock" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpStockDetails" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="grdStockReceiptConfiramtionDetails" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="grdStockDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdStockDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnNoOfCodeOrder" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpStockDetails" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="grdStockReceiptConfiramtionDetails" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="grdStockDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnTransactionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnTransactionNo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdStockReceiptConfiramtionDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtTransactionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetail" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnAccept">
                    <UpdatedControls>

                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTransactionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnShippingOUCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtShippingOUCode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>

                        <telerik:AjaxUpdatedControl ControlID="txtTransactionNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdStockRequirementDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnShippingOUCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtShippingOUCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfShippingOUID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtShippingOUCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtShippingOUCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtShippingOU" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnShippingOUCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfShippingOUID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnShippingOUCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnShippingOUCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtShippingOUCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtShippingOU" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfShippingOUID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtShippingOU">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnShippingOUCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtShippingOUCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtShippingOU" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfShippingOUID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgBtnShippingNew">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgBtnShippingNew" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txt1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtTransactionNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtTransactionNo" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgBtnShippingNew" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnPrint" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdStockRequirementDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpStockDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"
                        Text="STOCK REQUIREMENT ">
                    </asp:Label>
                </td>
                <%--  <td class="Screen_Information" align="center">
                    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                                Width="45px" TabIndex="-1"  CommandName="Print" />
                </td>--%>
                <td class="Screen_Help" align="center">

                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Logistic_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <%--        <table class="OperationButton_Table" border="0">
                <tr>                    
                    <td align="right" valign="middle">              
                     <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                                Width="45px" TabIndex="-1" CommandName="Print" OnClick="btnPrint_Click" />                           
                          </td>
                </tr>
            </table>--%>


        <div class="Control_Holder_Head">
            <div class="Control_Holder">

                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1_1"></td>
                        <td class="TD1_2"></td>
                        <td class="TD1_3"></td>
                        <td class="TD1_4"></td>
                        <td class="TD1_5"></td>
                        <td class="TD1_6"></td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblShippingOUCode" runat="server" Text="Requested OU"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtShippingOUCode" AutoCompleteType="Disabled" runat="server"
                                AutoPostBack="true" SkinID="Logistic_Text_Mid" OnTextChanged="txtShippingOUCode_TextChanged"
                                TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnShippingOUCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnShippingOUCode_click" />

                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtShippingOU" AutoCompleteType="Disabled" runat="server"
                                SkinID="Logistic_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfShippingOUID" runat="server" />

                        </td>
                        <td>
                            <asp:Label ID="lblText" runat="server" Text="Transaction Number"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtTransactionNo" runat="server" SkinID="Logistic_Text_Mid" TabIndex="-1" />
                            <%--<telerik:RadTextBox ID="RadTextBox1" runat="server" SkinID="Logistic_Text_Mid" TabIndex="-1" AutoPostBack="true" OnTextChanged="txtShippingOUCode_TextChanged" />--%>
                        </td>

                        <td>
                            <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_LightBlue" Text="Get Details"
                                TabIndex="2" OnClick="btnGetDetail_Click" />
                        </td>
                    </tr>
                </table>

            </div>
        </div>
        <div class="Control_Holder">
            <br />
            <telerik:RadGrid ID="grdStockRequirementDetails" runat="server"
                Height="400px" AutoGenerateColumns="false" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow"
                GridLines="Both"
                TabIndex="-1" ItemStyle-BorderStyle="Solid" HeaderStyle-BorderStyle="Solid" OnPreRender="grdStockRequirementDetails_PreRender">
                <MasterTableView Width="100%" NoMasterRecordsText="No Data Found." ShowGroupFooter="true" GroupLoadMode="Client" GroupsDefaultExpanded="true">
                    <Columns>
                        <telerik:GridTemplateColumn UniqueName="Transactionnumber" HeaderText="Transaction number" HeaderStyle-Width="75px"
                            SortExpression="Transactionnumber" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkbtnTransactionNo" runat="server" Text='<%# Eval("Transactionnumber")%>'
                                    ForeColor="Blue" OnClick="lnkbtnTransactionNo_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridBoundColumn DataField="Trans" UniqueName="Trans"
                            HeaderText="Transaction Date" HeaderStyle-Width="0px" Visible="false"
                            DataType="System.String">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="Transactiondate" UniqueName="Transactiondate"
                            HeaderText="Transaction Date" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Left"
                            DataType="System.String">
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="RequestedOU" UniqueName="RequestedOU" HeaderText="Requested OU"
                            HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="left">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="Requester" UniqueName="Requester"
                            HeaderText="Name of Requester" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="left"
                            DataType="System.String">
                        </telerik:GridBoundColumn>

                        <telerik:GridTemplateColumn UniqueName="NoOfCode" HeaderText="No of Code Order" HeaderStyle-Width="75px"
                            SortExpression="NoofCodeOrder" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkbtnNoOfCodeOrder" runat="server" Text='<%# Eval("NoOfCode")%>'
                                    ForeColor="Blue" OnClick="lnkbtnNoOfCodeOrder_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn UniqueName="InStock" HeaderText="In Stock" HeaderStyle-Width="75px"
                            SortExpression="Instock" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkbtnInstock" runat="server" Text='<%# Eval("InStock")%>'
                                    ForeColor="Green" ItemStyle-ForeColor="Green" OnClick="lnkbtnInstock_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn UniqueName="OutOfStock" HeaderText="Out of Stock" HeaderStyle-Width="75px"
                            SortExpression="OutOfStock" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkbtnOutOfStock" runat="server" Text='<%# Eval("OutOfStock")%>'
                                    ForeColor="Red" ItemStyle-ForeColor="Red" OnClick="lnkbtnOutOfStock_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn UniqueName="CompletedStock" HeaderText="Completed Stock" HeaderStyle-Width="75px"
                            SortExpression="CompletedStock" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkbtnCompletedStock" runat="server" Text='<%# Eval("CompletedStock")%>'
                                    ForeColor="Green" ItemStyle-ForeColor="Red" OnClick="lnkbtnCompletedStock_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridNumericColumn DataField="days" UniqueName="days"
                            HeaderText="Days" DataType="System.Int32" HeaderStyle-Width="100px"
                            NumericType="Number" />

                        <telerik:GridTemplateColumn UniqueName="Transactionnumber" HeaderText="Print" HeaderStyle-Width="75px"
                            SortExpression="Transactionnumber" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:LinkButton ID="lblPrintTransaction" runat="server" Text='Print'
                                    ForeColor="Blue" OnClick="lblPrintTransaction_Click"></asp:LinkButton>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                         <telerik:GridBoundColumn DataField="UserHasAccess" UniqueName="UserHasAccess" HeaderText="UserHasAccess"
                           DataType="System.Boolean" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" Visible="true" />
                    </Columns>
                </MasterTableView>
                <ClientSettings AllowKeyboardNavigation="true" EnablePostBackOnRowClick="true">
                    <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="true" />
                    <KeyboardNavigationSettings FocusKey="G" />
                </ClientSettings>

            </telerik:RadGrid>

        </div>
        <br />


        <%--<table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle"></td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">

                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="60px" TabIndex="0" ValidationGroup="SavingValidation"
                            CommandName="Refresh"></asp:Button>
                    </asp:Panel>
                </td>
            </tr>
        </table>--%>
        <div class="Control_Holder_Head">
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

        <telerik:RadToolTip ID="tltpStockDetails" Position="TopCenter" Animation="Slide" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="500px"
            BackColor="Gold" ShowEvent="FromCode" ContentScrolling="Auto">
            <div class="Control_Holder">
                <asp:Panel ID="pnlAddRemark" runat="server">
                    <div style="border: 2px solid #a1a1a1; padding: 10px 40px; background-color: cornsilk; font-weight: bold; border-radius: 25px; margin-left: 40px; margin-right: 40px; width: 680px; margin-top: 5px;">
                        <table>
                            <tr align="center">
                                <asp:Label ID="tltpAddRemrk" runat="server" Text="AddRemrk" Style="font-family: revert; font-size: 15px; font-weight: 500; color: blue;"></asp:Label>
                            </tr>
                        </table>
                    </div>
                    <br />
                    <div style="height: 20px;"></div>
                    <%--ItemStyle-HorizontalAlign="Center"--%>
                    <telerik:RadGrid ID="grdStockDetails" runat="server" AutoGenerateColumns="false"
                        TabIndex="-1" AllowMultiRowEdit="true" SkinID="Logistic_Grid_Without_Height_Max_Width_NoAddRow">
                        <MasterTableView>
                            <Columns>
                                <telerik:GridBoundColumn DataField="transactionNumber" UniqueName="transactionNumber" HeaderText="Transaction No "
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="85px" />
                                <telerik:GridBoundColumn DataField="ItemCode" UniqueName="ItemCode" HeaderText="Item Code"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" />
                                <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" />
                                <telerik:GridBoundColumn DataField="InStock" UniqueName="InStock" HeaderText="In Stock (Units)"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="90px" />
                                <telerik:GridBoundColumn DataField="OutOfStock" UniqueName="OutOfStock" HeaderText="Out of Stock (Units)"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="80px" />
                                <telerik:GridBoundColumn DataField="CompletedStock" UniqueName="CompletedStock" HeaderText="Completed Stock (Units)"
                                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="80px" />

                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </asp:Panel>
            </div>
        </telerik:RadToolTip>

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Button runat="server" ID="btnSearchComponent"
            Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
    </form>

</body>
</html>

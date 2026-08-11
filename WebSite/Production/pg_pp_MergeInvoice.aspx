<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MergeInvoice.aspx.cs"
    Inherits="DentaSoft.Reports.pg_pp_MergeInvoice" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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

            function requestStart(sender, args) {
                if (args.get_eventTarget().indexOf("btnGetDetail") > 0)
                    args.set_enableAjax(false);
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("btnGetDetail") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("btnGetDetail") != -1)) {
                    eventArgs.EnableAjax = false;

                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }


        </script>
    </telerik:RadScriptBlock>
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
                        <telerik:AjaxUpdatedControl ControlID="tltpInvoiceDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkbtnTotalCount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdMergeInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpInvoiceDetails" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdMergeInvoiceCustomerDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="grdMergeInvoiceDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdMergeInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMergeInvoice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpInvoiceDetails" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="grdMergeInvoiceCustomerDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdMergeInvoiceCustomerDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpInvoiceDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <%--<telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnClear" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="pnlMergeInvoice" UpdatePanelRenderMode="Inline" />
                        
                        <telerik:AjaxUpdatedControl ControlID="grdMergeInvoiceCustomerDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnBulkEmailSend" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>

                  <telerik:AjaxSetting AjaxControlID="lnkbtnMergeFilePath">
                    <UpdatedControls>
                         <telerik:AjaxUpdatedControl ControlID="grdMergeInvoiceDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnMergeFilePath" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdMergeInvoiceCustomerDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                

                 <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                      <%--  <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnClear" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMergeInvoice" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="grdMergeInvoiceCustomerDetail" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="PnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="MERGE INVOICE" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="PnlSearchCriteria" runat="server">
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
                            <td></td>
                            <td></td>
                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="Invoice Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpInvoiceDate" runat="server" SkinID="Pages_DTP"
                                    TabIndex="1">
                                </telerik:RadDatePicker>
                            </td>

                            <td>
                                <asp:Button ID="btnGetDetail" runat="server" CssClass="btn_TurGreen" Text="Get Detail"
                                    TabIndex="1" OnClick="btnGetDetail_Click" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="Merge Invoice Detail"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlMergeInvoice" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdMergeInvoiceCustomerDetail" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    Height="380px"  OnItemDataBound="grdMergeInvoiceCustomerDetail_ItemDataBound" OnItemCreated="grdMergeInvoiceCustomerDetail_ItemCreated"
                                    OnNeedDataSource="grdMergeInvoiceCustomerDetail_NeedDataSource" OnPreRender="grdMergeInvoiceCustomerDetail_PreRender"
                                    AllowMultiRowEdit="true" AllowPaging="false" AllowCustomPaging="false">
                                    <MasterTableView CommandItemDisplay="None" Width="100%" GridLines="Both" >

                                        <Columns>

                                            <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="50px"
                                                HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdMergeInvoiceCustomerDetail_ToggleRowSelection" />
                                                </ItemTemplate>
                                               <%-- <HeaderTemplate>
                                                    <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdMergeInvoiceCustomerDetail_ToggleSelectedState"
                                                        AutoPostBack="True" />
                                                </HeaderTemplate>--%>
                                            </telerik:GridTemplateColumn>

                                           
                                            <telerik:GridNumericColumn DataField="CustomerID" UniqueName="CustomerID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" /> 

                                              <telerik:GridBoundColumn DataField="CustomerCode" UniqueName="CustomerCode" HeaderText="Customer Code"
                                                HeaderStyle-Width="180px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                                            </telerik:GridBoundColumn>
                                          

                                            <telerik:GridTemplateColumn UniqueName="TotalCount" HeaderText="Total Count" HeaderStyle-Width="60px"
                                                SortExpression="TotalCount" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnTotalCount" runat="server" Text='<%# Eval("TotalCount")%>'
                                                        OnClick="lnkbtnTotalCount_Click" ForeColor="Blue"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                           <%--  <telerik:GridTemplateColumn UniqueName="FilePath" HeaderText="File Path" HeaderStyle-Width="60px"
                                                 ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnFilePath" runat="server" Text='<%# Eval("FilePath")%>'
                                                         ForeColor="Blue"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>--%>

                                             <telerik:GridTemplateColumn UniqueName="MergeFilePath" HeaderText="Merge File Path" HeaderStyle-Width="60px"
                                                 ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>

                                                   
                                                    <a href='<%# Eval("MergeFilePath1")%>'  target="_blank" >
                                                        <asp:Label Text='<%# Eval("MergeFilePath1").ToString() == "" ? "Merge File Not Found" : "Downlaod"%>' runat="server"  />
                                                    </a>
                                                    <%--<asp:Label Text='<%# Eval("MergeFilePath1").ToString() == "" ? "File not found" : "Downlaod"%>' runat="server" />--%>
                                                  <%--  <a href='<%# Eval("MergeFilePath1")%>'  id="lnkMergeFilePath" target="_blank">Downlaod</a>--%>
     
                                                     <%--<asp:Label Text='<%# Eval("MergeFilePath").ToString() == "" ? "File not found" : "Downlaod" %>' runat="server"></asp:Label>--%>
                                                     <%-- <asp:LinkButton ID="lnkbtnMergeFilePath" runat="server" Text='<%# Eval("MergeFilePath")%>'
                                                        OnClick="lnkbtnMergeFilePath_Click" ForeColor="Blue"></asp:LinkButton>--%>
                                             <%--<asp:Label id="lblID" runat="server">Please click <a href='<%# Eval("MergeFilePath1")%>'target='_blank'>here</a> to open file</asp:Label>--%>
                                                   <%-- <a href='<%# Eval("MergeFilePath")%>' id="lnkMergeFilePath">Downlaod
                                                    </a>--%>
                                                     
                                                    
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                              <telerik:GridNumericColumn DataField="ExportCount" UniqueName="ExportCount" Visible="false"
                                                NumericType="Number" DataType="System.Int32" /> 
                                            <telerik:GridNumericColumn DataField="TotalCountNew" UniqueName="TotalCountNew" Visible="false"
                                                NumericType="Number" DataType="System.Int32" /> 
                                            
                                        </Columns>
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
                </asp:Panel>
                <telerik:RadToolTip ID="tltpInvoiceDetails" Position="TopCenter" Animation="Resize" runat="server"
                    IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="400px"
                    ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">

                    <asp:Label ID="Label2" runat="server" Text="Invoice Information" Style="font-weight: bold; color: blue;"></asp:Label>

                    <telerik:RadGrid ID="grdMergeInvoiceDetail" runat="server" AutoGenerateColumns="false" SkinID="Pages_Grid_Without_Height_NoAddRow"
                        OnNeedDataSource="grdMergeInvoiceDetail_NeedDataSource">

                        <MasterTableView CommandItemDisplay="None">
                            <%--   <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" Text="Export to Excel"
                                    runat="server" />
                            </CommandItemTemplate>--%>
                            <Columns>
                                <telerik:GridBoundColumn DataField="OrganizationUnit" UniqueName="OrganizationUnit" HeaderText="Org. Unit"
                                    HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="InvoiceNumber" UniqueName="InvoiceNumber" HeaderText="Invoice Number"
                                    HeaderStyle-Width="180px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                                </telerik:GridBoundColumn>

                                <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount"
                                    HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                    DataType="System.String" ReadOnly="true" HeaderStyle-Font-Italic="false">
                                </telerik:GridBoundColumn>
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>

                </telerik:RadToolTip>
            </div>

        </div>

        <table class="OperationButton_Table" border="0">
            <tr>

              <td valign="middle" align="right">
                    <asp:Panel ID="Panel2" runat="server">

                    
                        
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnSave_Click" TabIndex="2" />
                        <asp:Button ID="btnBulkEmailSend" runat="server" Text="Send Mail" CssClass="Operation_Button"
                            Width="60px" CommandName="Delete" OnClick="btnBulkEmailSend_Click" TabIndex="3" />

                       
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

<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_Product_Average_Price.aspx.cs"
    Inherits="DentaSoft.Reports.pg_pp_Product_Average_Price" Theme="DentaSoftSkin"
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
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtProductCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtProductCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProductID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnProductCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtProductCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfProductID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProduct" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnProductGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfProductGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductGroup" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtProductGroupCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfProductGroupID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductGroupCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductGroup" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="txtProductCategoryCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfProductCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductCategoryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductCategory" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnProductCategoryCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfProductCategoryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductCategoryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtProductCategory" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="tltpDataOffice1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAddressInformation_New" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAddressInformation_New">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAddressInformation_New" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>






                <telerik:AjaxSetting AjaxControlID="tltpDataOffice1">
                    <UpdatedControls>
                        
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="PRODUCT AVERAGE PRICE" SkinID="ScreenInformation"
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
                            <td>
                                <asp:Label ID="lblProductGroupCode" runat="server" Text="Product Group"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtProductGroupCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoPostBack="true" OnTextChanged="txtProductGroupCode_TextChanged" AutoCompleteType="Disabled"
                                    TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnProductGroupCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnProductGroupCode_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtProductGroup" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfProductGroupID" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblProductCategoryCode" runat="server" Text="Product Category"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtProductCategoryCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoPostBack="true" OnTextChanged="txtProductCategoryCode_TextChanged" AutoCompleteType="Disabled"
                                    TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnProductCategoryCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                    TabIndex="-1" OnClick="imgbtnProductCategoryCode_Click" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtProductCategory" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                                <asp:HiddenField ID="hdfProductCategoryID" runat="server" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblProduct" runat="server" Text="Product"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtProductCode" runat="server" AutoPostBack="true"
                                    TabIndex="3" OnTextChanged="txtProductCode_TextChanged">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnProductCode" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnProductCode_Click" /><asp:HiddenField ID="hdfProductID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox SkinID="Pages_Text_ReadOnly" TabIndex="-1" ID="txtProduct" runat="server">
                                </telerik:RadTextBox>
                            </td>


                            <td>
                                <asp:Label ID="lblDateRange" runat="server" Text="From Date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartingDate" runat="server" TabIndex="4">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblEnddate" runat="server" Text="To Date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEndingDate" runat="server" TabIndex="5">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" colspan="7">
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    ValidationGroup="btnGetDetails" OnClick="btnGetDetails_Click" TabIndex="6" /></td>
                            <td align="right" valign="middle">
                                <asp:Panel ID="pnlOperationButton" runat="server" Style="padding-right: 30px;">
                                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn_TurGreen"
                                        OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="7" />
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
                    <asp:Label ID="Label1" runat="server" Text="Product Average Price Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlJobCartInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>


                                <telerik:RadGrid ID="grdJobCartInformation" runat="server"
                                    AllowMultiRowEdit="true" GridLines="Both" HeaderStyle-Wrap="true" HeaderStyle-Width="195px"
                                    SkinID="Pages_Grid_Without_Height_Export" Height="340px"
                                    TabIndex="-1"   HeaderStyle-BorderStyle="Solid"
                                    AllowSorting="false" AllowCustomPaging="true" 
                                    AllowPaging="true" PageSize="10" AutoGenerateColumns="false"
                                    ShowFooter="false" ExportSettings-ExportOnlyData="true"  
                                    OnNeedDataSource="grdJobCartInformation_NeedDataSource"
                                    OnPreRender="grdJobCartInformation_PreRender"
                                    OnPageIndexChanged="grdJobCartInformation_PageIndexChanged">
                                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Product Average Price" IgnorePaging="true">
                                        <Excel Format="Html" FileExtension="xls" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" GroupsDefaultExpanded="true" NoMasterRecordsText="No Data Found."
                                        GroupLoadMode="Client" ShowGroupFooter="true">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" OnClick="gridBtnExcel_click" />

                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Product" ReadOnly="true"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String"   />
                                            <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Product" ReadOnly="true"
                                                HeaderStyle-Width="250px" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="Units" UniqueName="Units" ReadOnly="true"
                                                HeaderText="Unit Produce" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true" />
                                            <telerik:GridNumericColumn DataField="Ratio" UniqueName="Ratio" ReadOnly="true" Visible="false"
                                                HeaderText="Ratio" DataType="System.Int32" HeaderStyle-Width="100px" DataFormatString="{0:N2} %"
                                                HeaderStyle-Font-Bold="true" NumericType="Number" />
                                            <telerik:GridTemplateColumn UniqueName="TotalAvrgPricePerUnit" HeaderStyle-Width="100px" HeaderText="Total Avrg Price Per Unit"
                                                 HeaderStyle-VerticalAlign="Middle" DataType="System.Decimal" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnAvrgPrice" runat="server" Text='<%# Eval("AvgPrice", "{0:n}") %>'
                                                        OnClick="lnkbtnAvrgPrice_Click" ForeColor="Blue"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="false" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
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
            <telerik:RadToolTip ID="tltpDataOffice1" Position="TopCenter" Animation="Resize" runat="server"
                IsClientID="true" ManualClose="true" Skin="Web20" Width="1200px" Height="430px" HeaderStyle-Width="195px"
                ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
                <asp:Label ID="Label2" runat="server" Text="ITEM CONSUMPTION DETAIL" Style="font-weight: bold; color: blue;"></asp:Label>
                
                <telerik:RadGrid ID="grdAddressInformation_New" runat="server"
                    AllowMultiRowEdit="true" GridLines="Both" HeaderStyle-Wrap="true" HeaderStyle-Width="195px"
                    SkinID="Pages_Grid_Without_Height_Export" TabIndex="-1" HeaderStyle-BorderStyle="Solid"
                    AllowSorting="false" AllowCustomPaging="true" AllowPaging="true" PageSize="10" AutoGenerateColumns="false"
                    ShowFooter="false" ExportSettings-ExportOnlyData="true" ClientSettings-Scrolling-EnableVirtualScrollPaging="true"
                    OnNeedDataSource="grdAddressInformation_New_NeedDataSource" 
                    OnPageIndexChanged="grdAddressInformation_New_PageIndexChanged" 
                      >
                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Item Consumption" IgnorePaging="true">
                        <Excel FileExtension="xls" />
                        <Pdf PageTitle="Report" Title="Report" />
                    </ExportSettings>
                    <MasterTableView AllowSorting="false" CommandItemDisplay="Top" ShowFooter="true">
                        <CommandItemTemplate>
                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" Text="Export to Excel"
                                runat="server" />
                        </CommandItemTemplate>
                        <Columns>
                           
                            <telerik:GridBoundColumn DataField="ItemCode" UniqueName="ItemCode" HeaderText="Code"
                                HeaderStyle-Width="50px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                            <telerik:GridBoundColumn DataField="Item" UniqueName="Item" HeaderText="Item"
                                HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                             <telerik:GridBoundColumn DataField="UOM" UniqueName="UOM" HeaderText="UOM"
                                HeaderStyle-Width="50px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                           <telerik:GridBoundColumn DataField="ConsumedUnits" UniqueName="ConsumedUnits" HeaderText="Consumed Units"
                                HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Right" DataType="System.Int32"
                                ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="false" Aggregate="Sum"
                                FooterStyle-HorizontalAlign="Right" FooterStyle-Width="250px"  FooterText=" "
                                FooterStyle-VerticalAlign="Top"   />

                              <telerik:GridBoundColumn DataField="ConsumedAmount" UniqueName="ConsumedAmount" HeaderText="Consumed Amount"
                                HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Right"
                                ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="false" Aggregate="Sum"
                                FooterStyle-HorizontalAlign="Right" FooterStyle-Width="250px"  FooterText=" "
                                FooterStyle-VerticalAlign="Top"   />

                            <telerik:GridBoundColumn DataField="AverageRate" UniqueName="AverageRate" HeaderText="Item Avg Rate"  FooterText=" "
                                  HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Right"  
                                ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="false" Aggregate="Avg"
                                FooterStyle-HorizontalAlign="Right" FooterStyle-Width="250px"
                                FooterStyle-VerticalAlign="Top"   /> 

                             <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Mapped Product Produced Units"
                                  HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Right"  FooterText=" " HeaderStyle-Wrap ="true"
                                ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="false" Aggregate="Sum"
                                FooterStyle-HorizontalAlign="Right" FooterStyle-Width="250px"
                                FooterStyle-VerticalAlign="Top"   /> 
                             <telerik:GridBoundColumn DataField="Cost" UniqueName="Cost" HeaderText="Cost"  FooterText=" "
                                  HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Right"  
                                ItemStyle-VerticalAlign="Middle" HeaderStyle-Font-Bold="false" Aggregate="Sum"
                                FooterStyle-HorizontalAlign="Right" FooterStyle-Width="250px"
                                FooterStyle-VerticalAlign="Top"   /> 
                        </Columns>
                    </MasterTableView>
                    <ClientSettings AllowKeyboardNavigation="true">
                        <Scrolling AllowScroll="false" SaveScrollPosition="true" EnableVirtualScrollPaging="false"
                            UseStaticHeaders="true" />
                        <KeyboardNavigationSettings FocusKey="G" />
                    </ClientSettings>
                </telerik:RadGrid>
            </telerik:RadToolTip>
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

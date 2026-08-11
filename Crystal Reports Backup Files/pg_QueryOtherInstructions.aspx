<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_QueryOtherInstructions.aspx.cs"
    Inherits="DentaSoft.Dashboard.pg_QueryOtherInstructions" Theme="DentaSoftSkin"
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
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function Open_pg_ViewQueryCaseWise(varDepartmentID, varFromDate, varTodate, varQueryInfo, varSituationID, varcode) {
                debugger;
                var oWnd = radopen("../LinkForms/pg_ViewQueryCaseWise.aspx?DepartmentID=" + varDepartmentID + "&FromDate=" + varFromDate + "&Todate=" + varTodate + "&QueryInfo=" + varQueryInfo + "&SituationID=" + varSituationID + "&Code=" + varcode, "RadWindow1");
                oWnd.Center();
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmQueryOtherInstructions" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            EnableViewState="true" ClientEvents-OnRequestStart="gridRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQueryOtherInstructions" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdQueryOtherInstructions">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdQueryOtherInstructions" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdQueryOtherInstructions" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdQueryDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdQueryDetails" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="QUERY OTHER INSTRUCTIONS" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <asp:Panel ID="pnlEmployeeAdance" runat="server">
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
                                <asp:Label ID="lblDepartment" runat="server" Text="Department"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbDepartment" runat="server" SkinID="Pages_Combo" TabIndex="1"
                                    AutoPostBack="false">
                                </telerik:RadComboBox>
                            </td>




                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="From Date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpFromDate" runat="server" SkinID="Pages_DTP" TabIndex="2">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblToDate" runat="server" Text="To Date" SkinID="RequiredField"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Pages_DTP" TabIndex="3">
                                </telerik:RadDatePicker>
                            </td>
                            <td align="right">
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    ValidationGroup="btnGetDetails" OnClick="btnGetDetails_Click" TabIndex="4" />
                            </td>
                            <td align="right" valign="middle">
                                <asp:Panel ID="Panel1" runat="server" Style="padding-right: 30px;">
                                </asp:Panel>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <asp:Panel ID="pnlCustomerEntry" runat="server" Visible="true">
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
                            <td class="TD1_7"></td>
                            <td class="TD1_8"></td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="8">
                                <telerik:RadGrid ID="grdQueryOtherInstructions" runat="server" SkinID="Pages_Grid_ForExport_AutoColumn"
                                    EnableViewState="true" Height="620px" AllowMultiRowEdit="true" GridLines="Both" BorderStyle="Solid"
                                    AllowSorting="false" AllowPaging="false" Skin="Simple">
                                    <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Query Other Instructions">
                                        <Excel Format="Html" FileExtension=".xls" />
                                    </ExportSettings>
                                    <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
                                        HeaderStyle-HorizontalAlign="Center">
                                        <CommandItemTemplate>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" OnClick="gridBtnExcel_Click" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="Queries" UniqueName="Queries" HeaderText="Queries" HeaderStyle-VerticalAlign="Bottom"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" ItemStyle-HorizontalAlign="Left" />

                                            <telerik:GridTemplateColumn DataField="Count" UniqueName="Count" HeaderText="Count"
                                                HeaderStyle-Width="100px"
                                                DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnCount" runat="server" Text='<%# Eval("Count") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnCount_Click"></asp:LinkButton>
                                                    <asp:HiddenField ID="Count" runat="server" Value='<%# Eval("Count")%>' />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderStyle-Width="35px" HeaderText="View Case Wise" DataField="ViewCaseWise"
                                                UniqueName="ViewCaseWise" DataType="System.string" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnViewCaseWise" runat="server" ForeColor="Blue" CssClass="LinkEffect" Text="..." ToolTip="Click to see query case wise..."
                                                        OnClick="lnkbtnViewCaseWise_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings AllowKeyboardNavigation="true">
                                        <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="true" />
                                        <KeyboardNavigationSettings FocusKey="G" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </asp:Panel>

        <telerik:RadToolTip ID="tltpQueryDetails" Position="Center" Animation="Resize" runat="server" Modal="true"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="450px" Height="400px"
            ShowEvent="FromCode" ContentScrolling="Auto">
            <table border="0">
                <tr>
                    <td>
                        <asp:Label ID="lblContact" runat="server" SkinID="lblMessage" Text="QUERY DETAILS : "></asp:Label>
                        <asp:Label ID="lblQuery" runat="server" SkinID="lblMessage" Text=""></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <telerik:RadGrid ID="grdQueryDetails" runat="server" AutoGenerateColumns="false" Skin="Simple" SkinID="Pages_Grid_ForExport_AutoColumn"
                            TabIndex="-1" AllowMultiRowEdit="true" GridLines="Both" BorderStyle="Solid">
                            <ExportSettings Excel-Format="Html" ExportOnlyData="true" FileName="Query Details" IgnorePaging="true">
                                <Excel Format="Html" FileExtension=".xls" />
                            </ExportSettings>
                            <MasterTableView TableLayout="Fixed" EditMode="InPlace" Width="100%" CommandItemDisplay="Top"
                                HeaderStyle-HorizontalAlign="Center">
                                <CommandItemTemplate>
                                    <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                        Text="Export to Excel" TabIndex="5" OnClick="gridBtnExcel_Click1"/>
                                </CommandItemTemplate>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code"
                                        HeaderStyle-Width="25px" ReadOnly="true" Visible="true"
                                        DataType="System.String" />

                                    <telerik:GridBoundColumn DataField="Office" UniqueName="Office" HeaderText="Office"
                                        HeaderStyle-Width="25px" ReadOnly="true" Visible="true"
                                        DataType="System.String" />

<%--                                    <telerik:GridBoundColumn DataField="Count" UniqueName="Count" HeaderText="Count"
                                        HeaderStyle-Width="10px" ReadOnly="true" Visible="true"
                                        DataType="System.String" ItemStyle-HorizontalAlign="Center" />--%>

                                     <telerik:GridTemplateColumn DataField="Count" UniqueName="Count" HeaderText="Count"
                                                HeaderStyle-Width="10px"
                                                DataType="System.Int32" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnTooltipCount" runat="server" Text='<%# Eval("Count") %>'
                                                        ForeColor="Blue" ToolTip="Click to view detail" OnClick="lnkbtnTooltipCount_Click"></asp:LinkButton>
                                                    <asp:HiddenField ID="Count" runat="server" Value='<%# Eval("Count")%>' />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="OfficeID" UniqueName="OfficeID" HeaderText="OfficeID"
                                        HeaderStyle-Width="10px" ReadOnly="true" Visible="false"
                                        DataType="System.String" ItemStyle-HorizontalAlign="Center" />

                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        
<telerik:RadToolTip ID="tltpPageLoadMessage" Position="Center" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="900px" Height="500px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">
           
            <table>
                <tr>
                    <td></td>
                    <td></td>
                </tr>

            </table>
            <table class="PanelTable" border="0">
               

             
                 <tr>
                    <td style="width: 100%" align="center">
                        <table style="table-layout: fixed; width: 98%;" border="1">
                            <tr>
                                <td align="center"><span class="blinking" style="color:red; font-weight: bold; font-size: 20px">&#9888; Warning!!! &#9888;</span></td>
                            </tr>

                           <%--  <tr style="color:red; font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <span>
                                        <label  id="PageLoadMsg" runat="server"></label>
                                     </span>

                                </td>
                            </tr>--%>

                            <tr style="color:blue;font-family: 'Arial, Helvetica, sans-serif';font-weight:bolder; font-size:20px;background-color: gold;">
                                <td>

                                    <h4><span><span>Dear Labguru Users,</span></span></h4>
                                    <h4><span> 
                                        
                                     This page will not be available from 11th April. 2022 please login into new labguru updated version on below URL :
                                        <br />
                                       
                                        <asp:HyperLink id="HyperLiveUrl" 
                                             
                                              Target="_new"
                                              runat="server"
                                            style="color: blue;
                                                font-family: 'Arial, Helvetica, sans-serif';
                                                font-size: 20px;
                                                font-weight: bolder;"/>  

                                     </span></h4>
                                          <h4> <span>
                                       
                                           Your user credentials remain the same.<br />
                                              <br />
                                          If you have any question please contact Labguru Team - 8087465527  <h4><span><span>
                                          </span></span></h4>
                                </td>
                            </tr>
                            <tr style="color:deepskyblue;font-family: 'Arial, Helvetica, sans-serif';font-weight:bolder; font-size:20px;">
                                <td align="center">
                                    <h4><span> 
                                        Thanks for your kind support </span>
                                        <span> 
                                            <br />
                                            TEAM LABGURU.&nbsp;</span></h4>

                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                
                
            </table>
        </telerik:RadToolTip>

        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" CommandName="Clear" TabIndex="54" Visible="false" />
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


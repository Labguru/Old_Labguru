<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_VerifyChallanNo_RX.aspx.cs"
    Inherits="DentaSoft.Reports1.pg_pp_VerifyChallanNo_RX" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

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
            function checkBothDates() {
                return false;
            }
            function Open_JobCardPrint(varJobEntryID, varReferenceID, varImpressionNo, varSource, varStepID) {
            //function Open_JobCardPrint(varJobEntryID, varReferenceID, varImpressionNo) {
                //var oWnd = radopen("../Reports/pg_pp_PrintJobEntry.aspx?EntryNo=" + varImpressionNo + "&JobEntryID=" + varJobEntryID + "&ReferenceID=" + varReferenceID, "RadWindow1");
                  var oWnd = radopen("../Reports/pg_pp_PrintJobEntry.aspx?EntryNo=" + varImpressionNo + "&JobEntryID=" + varJobEntryID + "&ReferenceID=" + varReferenceID + "&Source=" + varSource + "&StepID=" + varStepID, "RadWindow1");
                // oWnd.setSize(1500, 1500); 
                oWnd.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close);
                oWnd.set_visibleTitlebar(true);
                oWnd.set_visibleStatusbar(false);
            }
            function Open_JobEntry_DetailWindow(varImpression) {

                var oWnd = radopen("../Production/pg_pp_TJobInquiry.aspx?JobEntry=" + varImpression, "RadWindow1");
                oWnd.Center();
            }
            function centerLoadingPanel(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1)
                  ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function Open_ScanDocument(varCode, varCallFromJobInquiry) {
                var oWnd = radopen("../LinkForms/pg_pp_TJobEntry_ScanDocuments.aspx?Code=" + varCode + "&CallFromJobInquiry=" + varCallFromJobInquiry, "RadWindow1");
                oWnd.Center();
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
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline"
                            LoadingPanelID="RadAjaxLoadingPanel1" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice1" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdChallannorx" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdChallannorx">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdChallannorx" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lmgbtnRefDocNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocTransactionDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpRefDocDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdChallannorx" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRefDocNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRefDocTransactionDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRefDocNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpRefDocDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdChallannorx" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="VERIFY CHALLAN " SkinID="ScreenInformation"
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
                            <td class="TD1_1"></td>
                            <td class="TD1_2"></td>
                            <td class="TD1_3"></td>
                            <td class="TD1_4"></td>
                            <td class="TD1_5"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtOrganizationUnitCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged"
                                    TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnOrganizationUnitCode" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnOrganizationUnitCode_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfOrganizationUnit" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" ReadOnly="true">
                                </telerik:RadTextBox>
                            </td>

                            <td>
                                <asp:Label ID="lblRefDocNo" runat="server" Text="Challan No"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtRefDocNo" runat="server" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtRefDocNo_TextChange" TabIndex="2">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="lmgbtnRefDocNo" runat="server" ImageUrl="../Image/Component_Search.png"
                                    OnClick="imgbtnRefDocNo_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfRefDocSoftwaresubComponentID" runat="server" />
                                <asp:HiddenField ID="hdfRefDocID" runat="server" />
                                <asp:HiddenField ID="hdfRefDocReferenceID" runat="server" />
                                <asp:HiddenField ID="hdfRefDocTransactionDate" runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="lblRefDocDate" runat="server" Text="Challan Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpRefDocDate" runat="server" SkinID="Pages_DTP" TabIndex="3">
                                </telerik:RadDatePicker>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblFromDate" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpFromDate" runat="server" SkinID="Pages_DTP" TabIndex="4">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblToDate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker ID="dtpToDate" runat="server" SkinID="Pages_DTP" TabIndex="5">
                                </telerik:RadDatePicker>
                            </td>

                            <td>
                                <asp:Label ID="lblTrackingno" runat="server" Text="Tracking No"></asp:Label>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtTrackingno" runat="server"
                                    AutoCompleteType="Disabled" TabIndex="6">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:Label ID="lblVerifyStatus" runat="server" Text="Status"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo" ID="cmbVerifyStatus" runat="server" TabIndex="7">
                                    <Items>
                                        <telerik:RadComboBoxItem runat="server" Text="Not Verified" Value="0" />
                                        <telerik:RadComboBoxItem runat="server" Text="Verified" Value="1" />
                                        <telerik:RadComboBoxItem runat="server" Text="ALL" Value="10" />
                                    </Items>
                                </telerik:RadComboBox>
                            </td>
                          <%--  <td>
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="Button"
                                    ValidationGroup="GetValidation" OnClick="btnGetDetails_Click" TabIndex="8" />
                            </td>--%>
                            <td align="right" valign="middle" style="display: none;">
                                <asp:Panel ID="pnlOperationButton" runat="server" Style="padding-right: 30px;">
                                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                                        Width="45px" CommandName="Clear" TabIndex="5" />
                                </asp:Panel>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblImpressionNo" runat="server" Text="Impression No."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtImpressionNo" runat="server" AutoCompleteType="Disabled"
                                    TabIndex="8">
                                </telerik:RadTextBox>
                            </td>
                            
                            <td colspan="6" align ="right" >
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    ValidationGroup="GetValidation" OnClick="btnGetDetails_Click" TabIndex="9" />
                            </td>
                        </tr>
                         
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="Challan No Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlgChallannorx" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdChallannorx" runat="server" ClientSettings-Scrolling-SaveScrollPosition="false"
                                    AllowMultiRowEdit="false" GridLines="Both" HeaderStyle-Wrap="true" HeaderStyle-Width="195px"
                                    SkinID="Pages_Grid_Without_Height_Export" Height="450px" OnPageIndexChanged="grdChallannorx_PageIndexChanged"
                                    TabIndex="-1" HeaderStyle-BorderStyle="Solid" OnNeedDataSource="grdChallannorx_NeedDataSource" OnItemCommand="grdChallannorx_ItemCommand"
                                    OnPreRender="grdChallannorx_PreRender"
                                    AllowCustomPaging="false"
                                    AllowPaging="true" PageSize="10" AutoGenerateColumns="false"
                                    OnItemCreated="grdChallannorx_ItemCreated"
                                    ExportSettings-ExportOnlyData="true">
                                    <ExportSettings IgnorePaging="true">
                                        <Excel Format="Html" FileExtension=".xls" />
                                        <Pdf PageTitle="Report" Title="Report" />
                                    </ExportSettings>
                                    <MasterTableView CommandItemDisplay="Top" Width="100%">
                                        <CommandItemTemplate>
                                            <%--<asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" runat="server"
                                                Text="Export to Excel" />--%>
                                            <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="btn_Red" runat="server"
                                                Text="Export to Excel" OnClick="gridBtnExcel_Click" />
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="IsVerified" HeaderStyle-Width="60px" HeaderText="Verify"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnVerify" runat="server" OnClick="lnkbtnVerify_Click" Visible='<%# Eval("IsVerified").ToString()=="0" ? true : false %>'>
                                                <img src="../Image/NotAccept.png" alt="Verify" title="Not Verified" width="25px"/>
                                                    </asp:LinkButton>
                                                    <img src="../Image/Accept.png" alt="Verify" title="Verified" visible='<%# Eval("IsVerified").ToString()=="0" ? false : true %>'
                                                        runat="server" width="20" height="20" />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="viewRX" HeaderStyle-Width="40px" HeaderText="RX"
                                                DataField="viewRX" HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnview" runat="server" Text="RX" OnClick="lnkbtnview_Click" ForeColor="Blue"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="Impression" UniqueName="Impression" HeaderText="Imp. No."
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="80px" DataType="System.String"
                                                Visible="false" ReadOnly="true" />
                                            <telerik:GridTemplateColumn UniqueName="Impression" DataField="Impression" HeaderStyle-Width="100px" HeaderText="Imp.No"
                                                HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnviewJobDetail" runat="server" Text='<%# Eval("ImpresionNoWithEstrick")%>'
                                                        OnClick="lnkbtnviewJobDetail_Click" ForeColor="Blue"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="viewOtherDocs" DataField="viewOtherDocs" HeaderStyle-Width="100px" HeaderText="view Other Docs"
                                                HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnViewOtherDocs" runat="server" Text='...'
                                                        OnClick="lnkbtnViewOtherDocs_Click" ForeColor="Blue"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn DataField="AlternetJobNo" UniqueName="AlternetJobNo" HeaderText="Alternet No"
                                                HeaderStyle-Width="80px" DataType="System.String"
                                                ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Patient" UniqueName="Patient" HeaderText="Patient"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="OfficeCode" UniqueName="OfficeCode" HeaderText="Office"
                                                HeaderStyle-Width="80px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Doctor" UniqueName="Doctor" HeaderText="Doctor"
                                                HeaderStyle-Width="100px" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode" HeaderText="Product Code"
                                                HeaderStyle-Width="150px" ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false" />
                                            <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product Description"
                                                HeaderStyle-Width="250px" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                                HeaderStyle-Font-Italic="true" />
                                            <telerik:GridNumericColumn DataField="Tooth" HeaderText="Tooth" DataType="System.Decimal"
                                                HeaderStyle-Width="75px" NumericType="Number" ItemStyle-HorizontalAlign="Right" UniqueName="Toothno" />
                                            <telerik:GridNumericColumn DataField="Unit" HeaderText="Unit" DataType="System.Decimal"
                                                HeaderStyle-Width="50px" NumericType="Number" ItemStyle-HorizontalAlign="Right" UniqueName="Unit" />
                                            <telerik:GridBoundColumn DataField="AlloyWeight" UniqueName="AlloyWeight" HeaderText="Weight"
                                                HeaderStyle-Width="80px" DataType="System.DateTime" DataFormatString="{0:n}" />
                                            <telerik:GridBoundColumn DataField="Rate" UniqueName="Rate" HeaderText="Rate"
                                                HeaderStyle-Width="80px" DataType="System.DateTime" DataFormatString="{0:n}" />
                                            <telerik:GridBoundColumn DataField="Amount" UniqueName="Amount" HeaderText="Amount"
                                                HeaderStyle-Width="80px" DataType="System.DateTime" DataFormatString="{0:n}" />
                                            <telerik:GridBoundColumn DataField="VerifiedBy" UniqueName="VerifiedBy" HeaderText="Verified By"
                                                HeaderStyle-Width="80px" DataType="System.DateTime" DataFormatString="{0:n}" />
                                            <telerik:GridBoundColumn DataField="VerifiedDate" UniqueName="VerifiedDate" HeaderText="Verification Date"
                                                HeaderStyle-Width="100px" DataFormatString="{0:dd-MM-yyyy}" DataType="System.DateTime" />
                                            <telerik:GridBoundColumn DataField="JobEntryReferenceID" UniqueName="JobEntryReferenceID" HeaderText="JobEntryReferenceID"
                                                HeaderStyle-Width="80px" DataType="System.DateTime" Visible="false" />
                                            <telerik:GridBoundColumn DataField="JobEntryID" UniqueName="JobEntryID" HeaderText="JobEntryID"
                                                HeaderStyle-Width="80px" DataType="System.DateTime" Visible="false" />
                                            <telerik:GridBoundColumn DataField="EntrySource" UniqueName="EntrySource" 
                                                HeaderStyle-Width="80px" DataType="System.DateTime" Visible="false" />
                                            <telerik:GridBoundColumn DataField="StepID" UniqueName="StepID"
                                                HeaderStyle-Width="80px" DataType="System.DateTime" Visible="false" />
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
        </div>
        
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
                                        
                                      This page will not be available from 1st Jan. 2022 please login into new labguru updated version on below URL :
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
                                          If you have any question please contact Labguru Team - 9702844758  <h4><span><span>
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
        <asp:SqlDataSource ID="dsJobDeliveryMode" runat="server" OnInit="dsJobDeliveryMode_Init"></asp:SqlDataSource>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>

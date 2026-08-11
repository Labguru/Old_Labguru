<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_SA_TCaseHistory.aspx.cs" Inherits="DentaSoft.Aligners.pg_SA_TCaseHistory"
    Theme="DentaSoftSkin" StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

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

            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("lnkbtnScanDocument") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_JobProgressDetail(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponentID, varImpressionNumber) {
                var oWnd = radopen("../ProductionPlanning/pg_pp_TProgressDetail.aspx?ModuleID=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponentID=" + varModuleSoftwareSubComponentID + "&ImpressionNumber=" + varImpressionNumber, "RadWindow1");
                oWnd.Center();
            }

            function Open_UpdateDueDate(varCaseNo) {
                var oWnd = radopen("../Production/pg_pp_TJobInquiry.aspx?JobEntry=" + varCaseNo, "RadWindow1");
                oWnd.Center();
            }

            function PrintContact() {
                var previewWnd = window.open('about:blank', '', '', false);
                var sh = '<%= ClientScript.GetWebResourceUrl(grdContactInformation.GetType(),String.Format("Telerik.Web.UI.Skins.{0}.Grid.{0}.css",grdContactInformation.Skin)) %>';
                var styleStr = "<html><head><link href = '" + sh + "' rel='stylesheet' type='text/css'></link></head>";
                var htmlcontent = styleStr + "<body>" + $find('<%= grdContactInformation.ClientID %>').get_element().outerHTML + "</body></html>";
                previewWnd.document.open();
                previewWnd.document.write(htmlcontent);
                previewWnd.document.close();
                previewWnd.print();
                previewWnd.close();
            }

            function PrintAddress() {
                var previewWnd = window.open('about:blank', '', '', false);
                var sh = '<%= ClientScript.GetWebResourceUrl(grdAddressInformation.GetType(),String.Format("Telerik.Web.UI.Skins.{0}.Grid.{0}.css",grdAddressInformation.Skin)) %>';
                var styleStr = "<html><head><link href = '" + sh + "' rel='stylesheet' type='text/css'></link></head>";
                var htmlcontent = styleStr + "<body>" + $find('<%= grdAddressInformation.ClientID %>').get_element().outerHTML + "</body></html>";
                previewWnd.document.open();
                previewWnd.document.write(htmlcontent);
                previewWnd.document.close();
                previewWnd.print();
                previewWnd.close();
            }

            function DisplayPrintButtons() {
                $('#btnPrintAddress').css('display', 'block');
                $('#btnPrintContact').css('display', 'block');
            }

            function HidePrintButtons() {
                $('#btnPrintAddress').css('display', 'none');
                $('#btnPrintContact').css('display', 'none');
            }
        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmAccount" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="gridRequestStart"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPatientEntryCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCaseAction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReferenceCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnScanDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUpperBalanceUnits" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLowerBalanceUnits" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbVirtualStep" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="imgPatientEntry">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCaseAction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rblistGender" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUpperBalanceUnits" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLowerBalanceUnits" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbVirtualStep" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUpperBalanceUnits" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLowerBalanceUnits" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbCaseAction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReferenceCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnScanDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUpperBalanceUnits" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLowerBalanceUnits" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbVirtualStep" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnScanDocument">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lnkbtnScanDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="img1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="tltpDataOffice" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbVirtualStep">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtUpperBalanceUnits" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLowerBalanceUnits" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="CASE HISTORY" CssClass="Screen_HeaderInformation"
                        SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Pages_Screen_Help.gif" />
                </td>
            </tr>
        </table>


        <table class="PanelTable_1" border="0" cellpadding="1" cellspacing="1">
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
                    <asp:Label ID="lblPatientEntry" runat="server" Text="Patient ID" SkinID="RequiredField"></asp:Label>
                </td>
                <td>
                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtPatientEntryCode" runat="server"
                        TabIndex="1" AutoPostBack="true" OnTextChanged="txtPatientEntryCode_TextChanged">
                    </telerik:RadTextBox>
                    <asp:ImageButton ID="imgPatientEntry" TabIndex="-1" runat="server" ImageUrl="../Image/Component_Search.png"
                        OnClick="imgPatientEntry_Click" />
                    <asp:HiddenField ID="hdfPatientEntryID" runat="server" />
                    <asp:HiddenField ID="hdfPatientReferenceID" runat="server" />
                </td>
                <td colspan="2">
                    <telerik:RadTextBox ID="txtPatient" runat="server" TabIndex="-1" SkinID="Pages_Text_ReadOnly" Enabled="false">
                    </telerik:RadTextBox>
                    <asp:HiddenField ID="hdfCustomerID" runat="server" />
                    <asp:HiddenField ID="hdfReferenceCustomerID" runat="server" />
                    <asp:HiddenField ID="hdfIsGroupCustomer" runat="server" />
                    <asp:HiddenField ID="hdfPreferenceFeedBackID" runat="server" />
                    <asp:HiddenField ID="hdfDoctorID" runat="server" />
                    <asp:HiddenField ID="hdfBranchID" runat="server" />
                    <asp:HiddenField ID="hdfShadeGuide" runat="server" />
                </td>
                <td>
                    <asp:LinkButton ID="lnkbtnScanDocument" Enabled="false" AutoPostBack="true" runat="server" Text="Patient Documents" OnClick="lnkbtnScanDocument_Click"
                        CssClass="Operation_Button"></asp:LinkButton>
                </td>
                <td id="Contact" runat="server">
                    <asp:ImageButton ID="img1" runat="server" ImageUrl="../Image/Contact.jpg"
                        TabIndex="-1" OnClick="img1_Click" Width="20" Height="20" />
                </td>       
                
                <td id="Contact1" runat="server" >
                    <asp:Label ID="lblCaseType" runat="server" Text="Case Action" SkinID="RequiredField"></asp:Label>
                </td>
                <td id="Contact3" runat="server" colspan="2">
                    <telerik:RadComboBox ID="cmbCaseAction" SkinID="Pages_Combo" TabIndex="9" runat="server">
                    </telerik:RadComboBox>
                <%--</td>

                <td id="Contact2" runat="server" >--%>
                    <asp:LinkButton ID="lnkbtnUpdate" runat="server" ForeColor="Blue" Text='...' ToolTip="Click to update Case Action"
                        OnClick="lnkbtnUpdate_Click" AutoPostBack="true"
                        OnClientClick="return confirm('Are you Sure you want to Update Case Action ?');"></asp:LinkButton>
                </td>
            </tr>
            <tr>
                
                
                <td>
                    <asp:Label ID="lblVirtualStep" runat="server" Text="Virtual Setup" SkinID="RequiredField"></asp:Label>
                </td>
                <td>
                    <telerik:RadComboBox ID="cmbVirtualStep" SkinID="Pages_Combo" Width="50px" AutoPostBack="true" TabIndex="20"
                        runat="server" 
                        OnSelectedIndexChanged="cmbVirtualStep_SelectedIndexChanged">
                    </telerik:RadComboBox>
                </td>
            </tr>
        </table>

        <br />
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
                <td colspan="8">
                    <telerik:RadGrid ID="grdGLDetail" runat="server" AutoGenerateColumns="false"
                        AlternatingItemStyle-BackColor="WhiteSmoke" GridLines="Both" SkinID="Pages_Grid_Without_Height_NoAddRow_WithShortCut"
                        AllowMultiRowEdit="false" Height="300px"
                        OnNeedDataSource="grdGLDetail_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                        TabIndex="2" ItemStyle-BorderStyle="Solid"
                        HeaderStyle-BorderStyle="Solid" MasterTableView-GridLines="Both"
                        ShowFooter="false" ClientSettings-Scrolling-SaveScrollPosition="false" AllowMultiRowSelection="false">
                        <ExportSettings ExportOnlyData="true">
                            <Excel Format="Html" FileExtension=".xls" />
                            <Pdf PageTitle="Report" Title="Report" />
                        </ExportSettings>
                        <MasterTableView CommandItemDisplay="None" Width="100%">
                            <CommandItemTemplate>
                                <asp:Button ID="gridBtnExcel" CommandName="ExportToExcel" CssClass="Button" runat="server"
                                    Text="Export to Excel" />
                            </CommandItemTemplate>
                            <Columns>

                                <telerik:GridBoundColumn DataField="PlanType" UniqueName="PlanType"
                                    HeaderText="Plan Type" HeaderStyle-Width="95px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                <telerik:GridBoundColumn DataField="JobType" UniqueName="JobType"
                                    HeaderText="Job Type" HeaderStyle-Width="95px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                <telerik:GridTemplateColumn UniqueName="Transactionnumber" HeaderText="Imp No." HeaderStyle-Width="75px"
                                    SortExpression="Transactionnumber">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkbtnImpNo" runat="server" Text='<%# Eval("Transactionnumber")%>'
                                            OnClick="lnkbtnCode_Click" ForeColor="Blue" ToolTip="Click To Change Due Date"></asp:LinkButton>
                                        <asp:HiddenField ID="JobEntryID" runat="server" Value='<%# Eval("JobEntryID")%>' />
                                        <asp:HiddenField ID="ReferenceID" runat="server" Value='<%# Eval("ReferenceID")%>' />
                                        <asp:HiddenField ID="JobEntryNumber" runat="server" Value='<%# Eval("Transactionnumber")%>' />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <%--<telerik:GridBoundColumn DataField="Transactionnumber" UniqueName="Transactionnumber"
                        HeaderText="Imp No." HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />--%>

                                <telerik:GridBoundColumn DataField="Patient" UniqueName="Patient"
                                    HeaderText="Patient" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                <telerik:GridBoundColumn DataField="City" UniqueName="City"
                                    HeaderText="City" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                <telerik:GridBoundColumn DataField="Stage" UniqueName="Stage" HeaderText="Stage"
                                    DataType="System.String" HeaderStyle-Width="80px" />

                                <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode"
                                    HeaderText="Product Code" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                <telerik:GridBoundColumn DataField="Product" UniqueName="Product" Visible="false"
                                    HeaderText="Product" HeaderStyle-Width="230px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                <telerik:GridBoundColumn DataField="JobDesignCode" UniqueName="JobDesignCode" Visible="false"
                                    HeaderText="JobDesign Code" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                <telerik:GridBoundColumn DataField="JobDesign" UniqueName="JobDesign"
                                    HeaderText="Job Design" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />


                                <telerik:GridBoundColumn DataField="VirtualSetup" UniqueName="VirtualSetup"
                                    HeaderText="Virtual Setup" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                                <telerik:GridTemplateColumn HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="120px" DataType="System.String" HeaderText="Range">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%; vertical-align: top;">
                                            <tr>
                                                <td style="text-align: center; width: 100%" colspan="4">
                                                    <asp:Label ID="lblRangeHeaderID" runat="server" Style="color: white;" Text="Range"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblUpperRange" runat="server" Style="color: white;" Text="Upper"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblLowerRange" runat="server" Style="color: white;" Text="Lower"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: left;">
                                                    <asp:Label ID="lblUpperRangeVal" runat="server" Text=' <%# Eval("UpperRange") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: left;">
                                                    <asp:Label ID="lblLowerRangeVal" runat="server" Text='<%# Eval("LowerRange") %>'></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>


                                <telerik:GridTemplateColumn HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px" DataType="System.String" HeaderText="Aligner">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%; vertical-align: top;">
                                            <tr>
                                                <td style="text-align: center; width: 100%" colspan="4">
                                                    <asp:Label ID="lblHeaderID" runat="server" Style="color: white;" Text="Aligners"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblUpperAligner" runat="server" Style="color: white;" Text="Upper"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblLowerAligner" runat="server" Style="color: white;" Text="Lower"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: left;">
                                                    <asp:Label ID="lblUpperAlignerVal" runat="server" Text=' <%# Eval("UpperAligner") %>'></asp:Label>
                                                </td>
                                                <td style="text-align: left;">
                                                    <asp:Label ID="lblLowerAlignerVal" runat="server" Text='<%# Eval("LowerAligner") %>'></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>


                                <%--<telerik:GridBoundColumn DataField="UpperAligner" UniqueName="UpperAligner" 
                        HeaderText="Upper Aligner" HeaderStyle-Width="85px" ItemStyle-HorizontalAlign="Left"
                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                    <telerik:GridBoundColumn DataField="LowerAligner" UniqueName="LowerAligner"
                        HeaderText="Lower Aligner" HeaderStyle-Width="85px" ItemStyle-HorizontalAlign="Left"
                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />--%>

                                <telerik:GridTemplateColumn HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px" DataType="System.String" HeaderText="IPR">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%; vertical-align: top;">
                                            <tr>
                                                <td style="text-align: center; width: 100%" colspan="4">
                                                    <asp:Label ID="lblIPRHeaderID" runat="server" Style="color: white;" Text="IPR"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblIPRUpperAligner" runat="server" Style="color: white;" Text="Upper"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblIPRLowerAligner" runat="server" Style="color: white;" Text="Lower"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: left;">
                                                    <asp:CheckBox ID="chkUpperAlignerVal" Enabled="false" runat="server" Checked=' <%# Eval("UpperIPR") %>'></asp:CheckBox>
                                                </td>
                                                <td style="text-align: left;">
                                                    <asp:CheckBox ID="chkLowerAlignerVal" Enabled="false" runat="server" Checked='<%# Eval("LowerIPR") %>'></asp:CheckBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>


                                <telerik:GridTemplateColumn HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px" DataType="System.String" HeaderText="Attachment">
                                    <HeaderTemplate>
                                        <table border="1" style="width: 100%; vertical-align: top;">
                                            <tr>
                                                <td style="text-align: center; width: 100%" colspan="4">
                                                    <asp:Label ID="lblATTHeaderID" runat="server" Style="color: white;" Text="Attachment"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblATTUpperAligner" runat="server" Style="color: white;" Text="Upper"></asp:Label>
                                                </td>
                                                <td style="text-align: center;">
                                                    <asp:Label ID="lblATTLowerAligner" runat="server" Style="color: white;" Text="Lower"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <table border="1" style="width: 100%;">
                                            <tr>
                                                <td style="text-align: left;">
                                                    <asp:CheckBox ID="chkATTUpperAlignerVal" Enabled="false" runat="server" Checked=' <%# Eval("UpperATCH") %>'></asp:CheckBox>
                                                </td>
                                                <td style="text-align: left;">
                                                    <asp:CheckBox ID="chkATTLowerAlignerVal" Enabled="false" runat="server" Checked='<%# Eval("LowerATCH") %>'></asp:CheckBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>


                                <%--                    <telerik:GridCheckBoxColumn DataField="UpperATCH" UniqueName="UpperATCH" ItemStyle-HorizontalAlign="Center"
                                HeaderText="Upper ATT" DataType="System.Boolean" HeaderStyle-Width="68px" />

                                <telerik:GridCheckBoxColumn DataField="LowerATCH" UniqueName="LowerATCH" ItemStyle-HorizontalAlign="Center"
                                HeaderText="Lower ATT" DataType="System.Boolean" HeaderStyle-Width="68px" />--%>

                                <%--                    <telerik:GridCheckBoxColumn DataField="UpperIPR" UniqueName="UpperIPR" ItemStyle-HorizontalAlign="Center"
                                HeaderText="Upper IPR" DataType="System.Boolean" HeaderStyle-Width="68px" />

                                <telerik:GridCheckBoxColumn DataField="LowerIPR" UniqueName="LowerIPR" ItemStyle-HorizontalAlign="Center"
                                HeaderText="Lower IPR" DataType="System.Boolean" HeaderStyle-Width="68px" />--%>

                                <telerik:GridTemplateColumn UniqueName="ProgressDetail" HeaderText="Progress Detail"
                                    HeaderStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkbtnProgress" runat="server" Text='<%# Eval("ProgressDetail")%>'
                                            OnClick="lnkbtnProgress_Click" ForeColor="Blue" ToolTip="Click To View Progress Details"></asp:LinkButton>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn DataField="Comment" UniqueName="Comment"
                                    HeaderText="Comment" DataType="System.String" HeaderStyle-Width="120px" />
                                <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby"
                                    HeaderText="Created by" DataType="System.String" HeaderStyle-Width="100px" />
                                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"
                                    HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                    DataType="System.DateTime" HeaderStyle-Width="150px" ReadOnly="true" />
                                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy"
                                    HeaderText="Modify By" DataType="System.String" HeaderStyle-Width="100px" />
                                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true"
                                    HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                    DataType="System.DateTime" HeaderStyle-Width="150px" />

                                <telerik:GridBoundColumn DataField="Transactiondate" UniqueName="Transactiondate"
                                    HeaderText="Imp Date" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-VerticalAlign="Middle" DataType="System.DateTime" DataFormatString="{0:dd-MM-yyyy}" />
                            </Columns>
                        </MasterTableView>
                        <ClientSettings EnableRowHoverStyle="true">
                            <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                            <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
                        </ClientSettings>
                    </telerik:RadGrid>

                </td>
            </tr>
            <tr>

                <td colspan="2">
                    <asp:Label ID="Label4" runat="server" Text="Upper Aligner Balance Units :" Style="font-weight: bold;"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="txtUpperBalanceUnits" runat="server" ReadOnly="true" Style="font-weight: bold;"
                        AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                    </asp:Label>
                </td>
                <td>&nbsp;
                </td>
                <td colspan="2">
                    <asp:Label ID="Label5" runat="server" Text="Lower Aligner Balance Units :" Style="font-weight: bold;"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="txtLowerBalanceUnits" runat="server" ReadOnly="true"
                        Style="font-weight: bold;"
                        AutoCompleteType="Disabled" TabIndex="-1" EnabledStyle-HorizontalAlign="Right">
                    </asp:Label>
                </td>
            </tr>
        </table>

        <telerik:RadComboBox ID="cmbContact" runat="server" SkinID="Pages_Combo_Mid" EnableLoadOnDemand="false"
            HighlightTemplatedItems="true" DropDownWidth="700px" TabIndex="12" Visible="false">
            <HeaderTemplate>
                <table>
                    <tr>
                        <td style="width: 60px; text-align: center;">
                            <asp:Label ID="lblInfoAvailableCap" runat="server" Text="Info exist"></asp:Label>
                        </td>
                        <td style="width: 100px; text-align: left;">
                            <asp:Label ID="lblInfoCodeCap" runat="server" Text="Code"></asp:Label>
                        </td>
                        <td style="width: 250px; text-align: left;">
                            <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                        </td>
                    </tr>
                </table>
            </HeaderTemplate>
            <ItemTemplate>
                <table>
                    <tr>
                        <td style="width: 60px; text-align: center;">
                            <asp:CheckBox ID="ckInfoAvailable" Enabled="false" runat="server" Checked='<%# Eval("InformationAvailable")%>' />
                        </td>
                        <td style="width: 100px; text-align: left;">
                            <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                        </td>
                        <td style="width: 250px; text-align: left;">
                            <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                            <asp:HiddenField ID="hdfIsDeactivate" runat="server" Value='<%# Eval("IsDeactivate") %>'></asp:HiddenField>
                        </td>
                    </tr>
                </table>
            </ItemTemplate>
        </telerik:RadComboBox>

        <telerik:RadComboBox ID="cmbAddress" runat="server" SkinID="Pages_Combo_Mid" EnableLoadOnDemand="false"
            HighlightTemplatedItems="true" DropDownWidth="700px" TabIndex="12" Visible="false">
            <HeaderTemplate>
                <table>
                    <tr>
                        <td style="width: 60px; text-align: center;">
                            <asp:Label ID="lblInfoAvailableCap1" runat="server" Text="Info exist"></asp:Label>
                        </td>
                        <td style="width: 100px; text-align: left;">
                            <asp:Label ID="lblInfoCodeCap1" runat="server" Text="Code"></asp:Label>
                        </td>
                        <td style="width: 250px; text-align: left;">
                            <asp:Label ID="lblDescriptionCap1" runat="server" Text="Description"></asp:Label>
                        </td>
                    </tr>
                </table>
            </HeaderTemplate>
            <ItemTemplate>
                <table>
                    <tr>
                        <td style="width: 60px; text-align: center;">
                            <asp:CheckBox ID="ckInfoAvailable1" Enabled="false" runat="server" Checked='<%# Eval("InformationAvailable")%>' />
                        </td>
                        <td style="width: 100px; text-align: left;">tltpDataOffice
                            <asp:Label ID="lblCode1" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                        </td>
                        <td style="width: 250px; text-align: left;">
                            <asp:Label ID="lblDescription1" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                            <asp:HiddenField ID="hdfIsDeactivate1" runat="server" Value='<%# Eval("IsDeactivate") %>'></asp:HiddenField>
                        </td>
                    </tr>
                </table>
            </ItemTemplate>
        </telerik:RadComboBox>
        <telerik:RadToolTip ID="tltpDataOffice" Position="TopRight" Animation="Resize" runat="server"
            IsClientID="true" ManualClose="true" Skin="Web20" Width="370px" Height="370px"
            ShowEvent="FromCode" TargetControlID="img1" ContentScrolling="Auto">

            <asp:Label ID="lblDoctorOffice" runat="server" Text='' Font-Bold="true"></asp:Label>

            <telerik:RadGrid ID="grdAddressInformation" runat="server" AutoGenerateColumns="false"
                TabIndex="-1" AllowMultiRowEdit="true">
                <MasterTableView ShowHeader="true">
                    <Columns>
                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Charvalue" UniqueName="Charvalue" HeaderText="Description"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
            <input type="button" id="btnPrintAddress" value="Print Address" onclick="PrintAddress();" class="btn_TurGreen" style="display: none;" />

            <telerik:RadGrid ID="grdContactInformation" runat="server" AutoGenerateColumns="false"
                TabIndex="-1" AllowMultiRowEdit="true">
                <MasterTableView ShowHeader="true">
                    <Columns>
                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                            DataType="System.String" HeaderStyle-Width="60px" HeaderStyle-Font-Italic="true" />
                        <telerik:GridBoundColumn DataField="Charvalue" UniqueName="Charvalue" HeaderText="Description"
                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="100px" HeaderStyle-Font-Italic="true" />
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
            <input type="button" id="btnPrintContact" value="Print Contact" onclick="PrintContact();" class="btn_TurGreen" style="display: none;" />
        </telerik:RadToolTip>

        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">&nbsp;
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <%--<asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                                ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                                TabIndex="6" />--%>
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="8" />
                    </asp:Panel>
                </td>
            </tr>
        </table>


        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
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


        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />

        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" DestroyOnClose="true"
            Modal="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
    </form>
</body>
</html>

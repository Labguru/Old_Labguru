<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_CaseEntry_Dashboard_Local.aspx.cs"
    Inherits="DentaSoft.Dashboard.pg_CaseEntry_Dashboard_Local" Theme="DentaSoftSkin"
    StylesheetTheme="PagesSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%--<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">--%>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <%-- <meta http-equiv="refresh" content="300" />--%>
    <title></title>

    <script src="../Scripts/KeyDownEvent.js" type="text/javascript"></script>

    <script src="../Scripts/GridFunctions.js" type="text/javascript"></script>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <telerik:RadScriptBlock ID="RadScriptBlock1" runat="server">
        <script type="text/javascript">
            function centerLoadingPanel() {

                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_JobEntry_RXImageWindow(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponent) {

                var oWnd = radopen("../General/pg_General_TUploadScannedImage.aspx?RowIndex=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + " &ModuleSoftwareSubComponent=" + varModuleSoftwareSubComponent, "RadWindow1");
                oWnd.Center();
            }

            function Open_JobEntry_RX(varModuleID, varModuleReferenceID, varModuleSoftwareSubComponent, varImpNo) {

                var oWnd = radopen("../General/pg_General_TUploadScannedImage.aspx?RowIndex=" + varModuleID + "&ModuleReferenceID=" + varModuleReferenceID + "&ModuleSoftwareSubComponent=" + varModuleSoftwareSubComponent + "&ImpNo=" + varImpNo, "RadWindow1");
                oWnd.Center();
            }
            function Open_JobCardPrint(varJobEntryID, varReferenceID, varJobEntryNo) {
                var oWnd = radopen("../Reports/pg_pp_PrintJobEntry.aspx?EntryNo=" + varJobEntryNo + "&JobEntryID=" + varJobEntryID + "&ReferenceID=" + varReferenceID, "RadWindow1");
                // oWnd.setSize(1500, 1500); 
                oWnd.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close);
                oWnd.set_visibleTitlebar(true);
                oWnd.set_visibleStatusbar(false);
            }

            function Open_JobEntry_DetailWindow(varImpression, CaseEntryNo, OrganizationUnitCode) {

                var oWnd = radopen("../Production/pg_pp_TJobEntry.aspx?ImpressionNo=" + varImpression + "&CaseEntryNo=" + CaseEntryNo + "&OrganizationUnitCode=" + OrganizationUnitCode, "RadWindow1");
                oWnd.Center();
            }

            function gridRequestStart(grid, eventArgs) {
                if ((eventArgs.EventTarget.indexOf("lnkbtnDownloadFiles") != -1)
                ) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }

            function Open_CaseEntry_Dashboard_UploadDocuments(varTransactionNumber, varStatusID) {
                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_CaseEntry_Dashboard_Local_UploadDocuments.aspx?TransactionNumber=" + varTransactionNumber + "&StatusID=" + varStatusID, "rdWinLinkPage");
                oWnd.Center();
                ClientShow(oWnd);
            }

            function enableAutoplay() {
                var aid = document.getElementById("myAudio");
                aid.autoplay = true;
                aid.load();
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
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobEntryRegister" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOfficeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerOfficeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDoctorCode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCustomerOfficeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOfficeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCustomerOffice" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerOfficeID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetails">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJobCaseformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdJobCaseformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdJobCaseformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobCartInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblRecordCount" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbProductHours">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbProduct" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdJobCaseformation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnsetRT">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbRT" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <audio id="myAudio">
            <source src="../Audios/Aud_1.wav" type="audio/mpeg">
        </audio>

        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="LOCAL CENTER" SkinID="ScreenInformation"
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
                                <asp:Label ID="lblOU" runat="server" Text="Org. Unit"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbOrganizationUnit" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="150PX">
                                </telerik:RadComboBox>
                            </td>

                            <td>
                                <asp:Label ID="Label2" runat="server" Text="Restoration Type"></asp:Label>
                            </td>
                            <td>


                                <telerik:RadComboBox ID="cmbRT" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    ZIndex="50001"
                                    Width="130px" TabIndex="14">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Button ID="btnsetRT" runat="server" Text="Fix It" class="btn_TurGreen"
                                    CommandName="Refresh" OnClick="btnsetRT_Click" />
                            </td>

                            <td>
                                <asp:Label ID="lblProduteDesign" runat="server" Text="Service Type"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox ID="cmbProduteDesign" runat="server" SkinID="Pages_Combo_WithoutWidth"
                                    Width="120px" TabIndex="9">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCustomer" runat="server" Text="Customer"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged" TabIndex="1">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomer" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnCustomer_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfCustomerID" runat="server" />
                                <%--<embed ID="aud"runat="server" width="180" height="90" loop="false" autostart="false"/>--%>
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerDescription" runat="server" SkinID="Pages_Text_ReadOnly"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>

                            <td>
                                <asp:Label ID="lblCustomerOffice" runat="server" Text="Cust. office"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCustomerOfficeCode" runat="server" SkinID="Pages_Text_Mid"
                                    AutoCompleteType="Disabled" AutoPostBack="true" OnTextChanged="txtCustomerOfficeCode_TextChanged"
                                    TabIndex="3">
                                </telerik:RadTextBox>
                                <asp:ImageButton ID="imgbtnCustomerOffice" runat="server" ImageUrl="~/Image/Component_Search.png"
                                    OnClick="imgbtnCustomerOffice_Click" TabIndex="-1" />
                                <asp:HiddenField ID="hdfCustomerOfficeID" runat="server" />
                            </td>
                            <td colspan="2">
                                <telerik:RadTextBox ID="txtCustomerOffice" runat="server" SkinID="Pages_Text_ReadOnly_WidthoutWidth" Width="250px"
                                    AutoCompleteType="Disabled" TabIndex="-1">
                                </telerik:RadTextBox>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblCaseNo" runat="server" Text="Case No."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtCaseNo" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    Style="width: 65%;" TabIndex="4">
                                </telerik:RadTextBox>

                            </td>


                            <td>
                                <asp:Label ID="lblDoctor" runat="server" Text="Doctor"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtDoctorCode" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    AutoPostBack="false" TabIndex="4">
                                </telerik:RadTextBox>
                            </td>

                            <td>
                                <asp:Label ID="Label4" runat="server" Text="Patient"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtPatient" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    Style="width: 65%;" TabIndex="4">
                                </telerik:RadTextBox>

                            </td>
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="Alt. No."></asp:Label>
                            </td>
                            <td>
                                <telerik:RadTextBox ID="txtAltNo" runat="server" SkinID="Pages_Text_Mid" AutoCompleteType="Disabled"
                                    TabIndex="4">
                                </telerik:RadTextBox>

                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lblDateRange" runat="server" Text="From Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpStartingDate" runat="server" TabIndex="6">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblEnddate" runat="server" Text="To Date"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadDatePicker SkinID="Pages_DTP" ID="dtpEndingDate" runat="server" TabIndex="7">
                                </telerik:RadDatePicker>
                            </td>
                            <td>
                                <asp:Label ID="lblVerifyStatus" runat="server" Text="Status"></asp:Label>
                            </td>
                            <td>
                                <telerik:RadComboBox SkinID="Pages_Combo_WithoutWidth" ID="cmbStatus" runat="server" TabIndex="8" Width="102px"
                                    DropDownWidth="200px">
                                </telerik:RadComboBox>
                                &nbsp;&nbsp;&nbsp;&nbsp;
                                <asp:Button ID="btnAddToCookies" runat="server" Text="Fix It" CssClass="btn_TurGreen" TabIndex="9" OnClick="btnAddToCookies_Click" Visible="false" />
                            </td>
                            <%--</tr>
                        <tr>--%>
                            <td align="right">
                                <asp:Button ID="btnGetDetails" runat="server" Text="Get Detail" CssClass="btn_TurGreen"
                                    ValidationGroup="GetValidation" OnClick="btnGetDetails_Click" TabIndex="8" />
                            </td>
                            <td>
                                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn_TurGreen"
                                    OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="9" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="Case Entry Detail" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlJobCartInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <asp:Label ID="lblRecordCount" Visible="false" runat="server" Style="color: red; text-decoration: underline;" Font-Bold="true" Text="No of Record(s):"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdJobCaseformation" runat="server" SkinID="Pages_Grid_Without_Height_Max_Width_NoAddRow"
                                    OnPreRender="grdJobCaseformation_PreRender" AllowMultiRowEdit="true" Height="430px"
                                    OnNeedDataSource="grdJobCaseformation_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
                                    OnPageIndexChanged="grdJobCaseformation_PageIndexChanged"
                                    OnItemDataBound="grdJobCaseformation_ItemDataBound" TabIndex="22">
                                    <MasterTableView EditMode="InPlace">
                                        <Columns>
                                            <telerik:GridBoundColumn DataField="ServiceType" UniqueName="ServiceType" HeaderText="Service Type"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="110px" DataType="System.String" ReadOnly="true" />

                                            <telerik:GridBoundColumn DataField="RestorationType" UniqueName="RestorationType" HeaderText="Rx Type"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="80px" DataType="System.String" ReadOnly="true" />

                                            <telerik:GridBoundColumn DataField="TransactionNumber" UniqueName="TransactionNumber" HeaderText="Case No."
                                                HeaderStyle-Font-Bold="true" HeaderStyle-Width="80px" DataType="System.String" ReadOnly="true" />

                                            <telerik:GridBoundColumn DataField="TransactionDate" UniqueName="TransactionDate" HeaderText="Case Date Time"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="140px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="LoginType" UniqueName="LoginType" HeaderText="Login Type"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="90px"
                                                DataType="System.String" ReadOnly="true" />

                                            <telerik:GridNumericColumn DataField="OrganizationUnitID" UniqueName="OrganizationUnitID" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="OrganizationUnitCode" UniqueName="OrganizationUnitCode" HeaderText="Organization Unit Code"
                                                HeaderStyle-Font-Bold="true" ReadOnly="true" HeaderStyle-Width="80px" DataType="System.String" Visible="false" />
                                            <telerik:GridBoundColumn DataField="OrganizationUnit" UniqueName="OrganizationUnit" HeaderText="Organization Unit"
                                                HeaderStyle-Font-Bold="true" ReadOnly="true" HeaderStyle-Width="150px" DataType="System.String" />

                                            <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created by"
                                                HeaderStyle-Font-Bold="true" ReadOnly="true" HeaderStyle-Width="80px" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Status" UniqueName="Status" HeaderText="Status"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="175px"
                                                DataType="System.String" ReadOnly="true" />

                                            <telerik:GridTemplateColumn UniqueName="DownLoadedFiles" HeaderStyle-Width="45px" HeaderText="Files"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnDownloadFiles" runat="server" Text='<%# Eval("DownLoadedFiles") %>'
                                                        ForeColor="Blue" ToolTip="Click to Download Files" OnClick="lnkbtnDownloadFiles_Click"></asp:LinkButton>
                                                    <%--<asp:Label ID="shwDownloadFiles" runat="server" Text='<%# Eval("DownLoadedFiles") %>'></asp:Label>--%>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn UniqueName="RxFileDownload" HeaderStyle-Width="80px" HeaderText="View Rx"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnJobCartDetail2" runat="server" Text="..." OnClick="lnkbtnJobCartDetail_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>


                                            <telerik:GridTemplateColumn UniqueName="JobEntryNo" HeaderStyle-Width="70px" HeaderText="Job Entry"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkbtnJobEntryNo" runat="server" Text='<%# Eval("JobEntryNo") %>'
                                                        ForeColor="Blue" OnClick="lnkbtnJobEntryNo_Click"></asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>


                                            <telerik:GridBoundColumn DataField="Ageing" UniqueName="Ageing"
                                                HeaderText="Ageing" ReadOnly="true" HeaderStyle-Width="130px" ItemStyle-HorizontalAlign="Left"
                                                ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Bold="true">
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn DataField="Customer" UniqueName="Customer" HeaderText="Customer"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="180px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Patient" UniqueName="Patient" HeaderText="Patient"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="150px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Gender" UniqueName="Gender" HeaderText="Gender"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="50px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Doctor" UniqueName="Doctor" HeaderText="Doctor"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="150px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="AlternateNumber" UniqueName="AlternateNumber" HeaderText="Alt. No."
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="DueDate" UniqueName="DueDate" HeaderText="Due Date"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="85px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Stage" UniqueName="Stage" HeaderText="Stage"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="120px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Product" UniqueName="Product" HeaderText="Product"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="150px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Type" UniqueName="Type" HeaderText="Type"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="50px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="ToothNo" UniqueName="ToothNo" HeaderText="Tooth No."
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="100px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Units" UniqueName="Units" HeaderText="Units"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="50px"
                                                DataType="System.Int32" ReadOnly="true" />


                                            <telerik:GridBoundColumn DataField="TechName" UniqueName="TechName" HeaderText="Download By"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="120px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="DownloadTime" UniqueName="DownloadTime" HeaderText="Download Date Time"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="150px"
                                                DataType="System.DateTime" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="Instructions" UniqueName="Instructions" HeaderText="Instructions"
                                                HeaderStyle-Font-Bold="true" HeaderStyle-VerticalAlign="Top" HeaderStyle-Width="250px"
                                                DataType="System.String" ReadOnly="true" />
                                            <telerik:GridNumericColumn DataField="StatusID" UniqueName="StatusID" Visible="false"
                                                NumericType="Number" />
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
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <%--<asp:SqlDataSource ID="dsInHouseMiling" runat="server" OnInit="dsInHouseMiling_Init"></asp:SqlDataSource>--%>
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
    <%--<audio id="myAudio" >
        <source type="audio/wav">
    </audio>--%>
</body>
</html>

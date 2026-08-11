<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_SA_TCaseStageDetail.aspx.cs" Inherits="DentaSoft.Aligners.pg_SA_TCaseStageDetail"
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
                if ((eventArgs.EventTarget.indexOf("gridBtnExcel") != -1) || (eventArgs.EventTarget.indexOf("gridBtnWord") != -1) || (eventArgs.EventTarget.indexOf("gridBtnPdf") != -1) || (eventArgs.EventTarget.indexOf("gridBtnCsv") != -1)) {
                    eventArgs.EnableAjax = false;
                }
                centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
            }
            function Confirmation(BTN) {
                debugger;
                return confirm("Are you sure you want to Proceed ?")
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
                <telerik:AjaxSetting AjaxControlID="txtJobEntryNo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobEntryNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtJobEntryNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReferenceCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobEntryNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReferenceCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPatientEntryCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReferenceCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgPatientEntry">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntryCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatientEntry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientEntryID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPatientReferenceID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPatient" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCustomerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDoctorID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBranchID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rblistGender" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdGLDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="CASE STAGE DETAIL" CssClass="Screen_HeaderInformation"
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

            <tr runat="server">
                <%--<td>
                    <asp:Label ID="lblJobEntryNo" runat="server" Text="Imp No." SkinID="RequiredField"></asp:Label>
                </td>
                <td>
                    <telerik:RadTextBox SkinID="Pages_Text_Mid" ID="txtJobEntryNo" TabIndex="1"
                        OnTextChanged="txtJobEntryNo_TextChanged" AutoPostBack="true" AutoCompleteType="Disabled"
                        runat="server">
                    </telerik:RadTextBox>
                </td>--%>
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
            </tr>
        </table>


        <br />
        <telerik:RadGrid ID="grdGLDetail" runat="server" AutoGenerateColumns="false"
            AlternatingItemStyle-BackColor="WhiteSmoke" GridLines="Both" SkinID="Pages_Grid_Without_Height_NoAddRow_WithShortCut"
            OnPreRender="grdGLDetail_PreRender" AllowMultiRowEdit="true" Height="400px"
            OnNeedDataSource="grdGLDetail_NeedDataSource" AllowPaging="false" AllowCustomPaging="false"
            TabIndex="1" ItemStyle-BorderStyle="Solid"
            OnItemDataBound="grdGLDetail_ItemDataBound" HeaderStyle-BorderStyle="Solid" MasterTableView-GridLines="Both"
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
                    <telerik:GridNumericColumn DataField="CaseStageDetailID" UniqueName="CaseStageDetailID" Visible="false"
                        NumericType="Number" DataType="System.Int32" />
                    <telerik:GridNumericColumn DataField="JobEntryID" UniqueName="JobEntryID" Visible="false"
                        NumericType="Number" DataType="System.Int32" />
                    <telerik:GridNumericColumn DataField="JobEntryReferenceID" UniqueName="JobEntryReferenceID" Visible="false"
                        NumericType="Number" DataType="System.Int32" />
                    <telerik:GridNumericColumn DataField="JobEntryDetailID" UniqueName="JobEntryDetailID" Visible="false"
                        NumericType="Number" DataType="System.Int32" />


                    <telerik:GridBoundColumn DataField="ImpNo" UniqueName="ImpNo"
                        HeaderText="Imp No." HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />


                    <telerik:GridNumericColumn DataField="ProductID" UniqueName="ProductID" Visible="false"
                        NumericType="Number" DataType="System.Int32" />

                    <telerik:GridBoundColumn DataField="ProductCode" UniqueName="ProductCode"
                        HeaderText="Product Code" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Left"
                        ItemStyle-VerticalAlign="Middle" DataType="System.String" Visible="false" />

                    <telerik:GridBoundColumn DataField="Product" UniqueName="Product"
                        HeaderText="Product" HeaderStyle-Width="200px" ItemStyle-HorizontalAlign="Left"
                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                    <telerik:GridNumericColumn DataField="JobDesignID" UniqueName="JobDesignID" Visible="false"
                        NumericType="Number" DataType="System.Int32" />
                    <telerik:GridBoundColumn DataField="JobDesignCode" UniqueName="JobDesignCode" Visible="false"
                        HeaderText="Job Design Code" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                    <telerik:GridBoundColumn DataField="JobDesign" UniqueName="JobDesign"
                        HeaderText="Job Design" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                    <telerik:GridNumericColumn DataField="StageID" UniqueName="StageID" Visible="false"
                        NumericType="Number" DataType="System.Int32" />

                    <telerik:GridBoundColumn DataField="Stage" UniqueName="Stage"
                        HeaderText="Stage" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                    <telerik:GridNumericColumn DataField="StatusID" UniqueName="StatusID" Visible="false"
                        NumericType="Number" DataType="System.Int32" />

                    <telerik:GridBoundColumn DataField="Status" UniqueName="Status"
                        HeaderText="Status" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                    <telerik:GridDropDownColumn DataField="CasePossibleOrNoteID" UniqueName="CasePossibleOrNoteID"
                        HeaderText="Case Review" DataType="System.String" HeaderStyle-Width="120px"
                        DataSourceID="dsCaseStatusID" ListTextField="Description" ListValueField="CasePossibleOrNoteID">
                    </telerik:GridDropDownColumn>

                    <telerik:GridBoundColumn DataField="UpperRange" UniqueName="UpperRange"
                        HeaderText="Upper Range" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                    <telerik:GridBoundColumn DataField="LowerRange" UniqueName="LowerRange"
                        HeaderText="Lower Range" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Left"
                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />

                    <telerik:GridNumericColumn NumericType="Number" DataField="UpperAligner" UniqueName="UpperAligner"
                        HeaderText="Upper Aligner" DataType="System.Int32" HeaderStyle-Width="100px" />

                    <telerik:GridNumericColumn NumericType="Number" DataField="LowerAligner" UniqueName="LowerAligner"
                        HeaderText="Lower Aligner" DataType="System.Int32" HeaderStyle-Width="100px" />

                    <telerik:GridCheckBoxColumn DataField="UpperATCH" UniqueName="UpperATCH" ItemStyle-HorizontalAlign="Center"
                        HeaderText="Upper ATT" DataType="System.Boolean" HeaderStyle-Width="100px" />

                    <telerik:GridCheckBoxColumn DataField="LowerATCH" UniqueName="LowerATCH"
                        HeaderText="Lower ATT" DataType="System.Boolean" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="100px" />

                    <telerik:GridCheckBoxColumn DataField="UpperIPR" UniqueName="UpperIPR" ItemStyle-HorizontalAlign="Center"
                        HeaderText="Upper IPR" DataType="System.Boolean" HeaderStyle-Width="100px" />

                    <telerik:GridCheckBoxColumn DataField="LowerIPR" UniqueName="LowerIPR" ItemStyle-HorizontalAlign="Center"
                        HeaderText="Lower IPR" DataType="System.Boolean" HeaderStyle-Width="100px" />

                    <telerik:GridBoundColumn DataField="Comment" UniqueName="Comment" HeaderText="Comment/Suggestion"
                        DataType="System.String" HeaderStyle-Width="250px" />

                    <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby"
                        HeaderText="Created by" DataType="System.String" HeaderStyle-Width="100px" />

                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"
                        HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                        DataType="System.DateTime" HeaderStyle-Width="150px"
                        ReadOnly="true" />

                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy"
                        HeaderText="Modify By" DataType="System.String" HeaderStyle-Width="100px" />

                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true"
                        HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                        DataType="System.DateTime" HeaderStyle-Width="150px" />



                    <telerik:GridDropDownColumn DataField="CaseActionID" UniqueName="CaseActionID"
                        HeaderText="Case Action" DataType="System.String" HeaderStyle-Width="120px" Visible="false"
                        DataSourceID="dsCaseActionID" ListTextField="Description" ListValueField="CaseActionID">
                    </telerik:GridDropDownColumn>
                    <telerik:GridTemplateColumn HeaderStyle-Width="80px" HeaderText="Update Case Action" DataField="Update" Visible="false"
                        UniqueName="Update" DataType="System.string" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkbtnUpdate" runat="server" ForeColor="Blue" Text='...' ToolTip="Click to update Case Action"
                                OnClick="lnkbtnUpdate_Click"
                                OnClientClick="return confirm('Are you Sure you want to Update Case Action ?');"></asp:LinkButton>
                            <asp:HiddenField ID="JobEntryID" runat="server" Value='<%# Eval("JobEntryID")%>' />
                            <asp:HiddenField ID="JobEntryReferenceID" runat="server" Value='<%# Eval("JobEntryReferenceID")%>' />
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                </Columns>
            </MasterTableView>
            <ClientSettings EnableRowHoverStyle="true">
                <Scrolling AllowScroll="true" UseStaticHeaders="true" />
                <Selecting AllowRowSelect="true" UseClientSelectColumnOnly="true" />
            </ClientSettings>
        </telerik:RadGrid>

        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">&nbsp;
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="6" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="8" />
                    </asp:Panel>
                </td>
            </tr>
        </table>        
        <div class="Control_Holder_Head">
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
        </div>

        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <asp:SqlDataSource ID="dsCaseStatusID" runat="server" OnInit="dsCaseStatusID_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsCaseActionID" runat="server" OnInit="dsCaseActionID_Init"></asp:SqlDataSource>

        <%--       <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>--%>

        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" DestroyOnClose="true"
            Modal="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
    </form>
</body>
</html>

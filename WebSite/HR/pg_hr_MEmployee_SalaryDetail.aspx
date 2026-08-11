<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_MEmployee_SalaryDetail.aspx.cs"
    Inherits="DentaSoft.HR.pg_hr_MEmployee_SalaryDetail" Theme="MetaCubeSkin" StylesheetTheme="HRSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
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

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmHREmployeeMapping" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" OnAjaxRequest="ajxmngr_AjaxRequest"
            EnablePageHeadUpdate="false" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_SalaryDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_SalaryDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_SalaryDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployee">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnEmployee" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_SalaryDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDepartmentCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_SalaryDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDepartment">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_SalaryDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdEmployeeInformation_SalaryDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_SalaryDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_SalaryDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="PnltextChange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_SalaryDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="PnltextChange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_SalaryDetail" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_SalaryDetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="PnltextChange" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="EMPLOYEE SALARY DETAIL"
                        CssClass="Screen_HeaderInformation" SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/HR_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder">
            <asp:Panel ID="PnltextChange" runat="server">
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
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtDepartmentCode" TabIndex="5" OnTextChanged="txtDepartmentCode_TextChanged"
                                AutoPostBack="true" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnDepartment" runat="server" OnClick="imgbtnDepartment_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfDepartmentID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDepartment" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEmployee" runat="server" Text="Employee" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeeCode" TabIndex="1" OnTextChanged="txtEmployeeCodeHeader_TextChanged"
                                AutoPostBack="true" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnEmployee" runat="server" OnClick="imgbtnEmployee_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtEmployee" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr style="display: none">
                        <td colspan="7">&nbsp;
                        </td>
                        <td style="padding-right: 3.5%;">
                            <asp:Button ID="btnGetDetail" runat="server" Text="Get detail" CssClass="Button"
                                TabIndex="9" ValidationGroup="GetDetailValidation" OnClick="btnGetDetail_Click" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Employee Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel" TabIndex="-1"></asp:Label>
                </a>
            </h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlEmployeeInformation" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grdEmployeeInformation_SalaryDetail" runat="server" SkinID="HR_Grid_Without_Height"
                                    Height="270px" OnPreRender="grdEmployeeInformation_SalaryDetail_PreRender" OnNeedDataSource="grdEmployeeInformation_SalaryDetail_NeedDataSource"
                                    OnItemCreated="grdEmployeeInformation_SalaryDetail_ItemCreated" OnItemDataBound="grdEmployeeInformation_SalaryDetail_ItemDataBound"
                                    ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdEmployeeInformation_SalaryDetail_ItemCommand">
                                    <MasterTableView TableLayout="Fixed" Width="100%" EditMode="InPlace" CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                            <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                onkeydown="AddNewRow(grdEmployeeInformation_SalaryDetail)" TabIndex="10">
                                            </asp:LinkButton>
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Label ID="lblFixedColumnText" Text="" runat="server" SkinID="No_Skin"></asp:Label>
                                            <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="No_Skin"></asp:Label>
                                        </CommandItemTemplate>
                                        <Columns>
                                            <telerik:GridEditCommandColumn HeaderText="Update" HeaderStyle-Width="50px" UniqueName="Edit"
                                                ButtonType="ImageButton" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle"
                                                CancelImageUrl="../Image/Cancel.gif" EditImageUrl="../Image/False.jpg" UpdateImageUrl="../Image/Update.gif"
                                                InsertImageUrl="../Image/AddRecord.gif">
                                            </telerik:GridEditCommandColumn>
                                            <telerik:GridButtonColumn CommandName="Delete" HeaderText="Delete" ButtonType="ImageButton"
                                                HeaderStyle-Width="50px" ImageUrl="../Image/False.jpg" UniqueName="Delete" ItemStyle-HorizontalAlign="Center"
                                                ItemStyle-VerticalAlign="Middle">
                                            </telerik:GridButtonColumn>
                                            <telerik:GridNumericColumn DataField="EmployeeSalaryDetailID" UniqueName="EmployeeSalaryDetailID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                                NumericType="Number" DataType="System.Int32" />
                                            <telerik:GridNumericColumn DataField="Salary" runat="server" UniqueName="Salary#"
                                                HeaderStyle-Font-Bold="true" HeaderText="Salary" HeaderStyle-Width="150px"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.Decimal" DataFormatString="{0:#####0.00}" />

                                            <telerik:GridDateTimeColumn DataField="EffectiveFrom" UniqueName="EffectiveFrom#"
                                                HeaderText="Effective From" HeaderStyle-Width="120px" DataType="System.DateTime"
                                                DataFormatString="{0:dd-MM-yyyy}" HeaderStyle-Font-Bold="true" />
                                            <telerik:GridDateTimeColumn DataField="EffectiveTo" UniqueName="EffectiveTo" HeaderText="Effective To"
                                                HeaderStyle-Width="120px" DataType="System.DateTime" DataFormatString="{0:dd-MM-yyyy}" HeaderStyle-Font-Bold="false" />

                                            <telerik:GridDropDownColumn DataField="FromMonth" UniqueName="FromMonth" Visible="false"
                                                HeaderText="From Month" HeaderStyle-Width="100px" DataType="System.Byte" ListTextField="Name"
                                                ListValueField="Month" DataSourceID="dsFromMonthID" HeaderStyle-Font-Bold="true">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridDropDownColumn DataField="FromYear" UniqueName="FromYear" Visible="false"
                                                HeaderText="From Year" HeaderStyle-Width="100px" DataType="System.Int32" ListTextField="Description"
                                                ListValueField="YearID" DataSourceID="dsFromYearID" HeaderStyle-Font-Bold="true">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridDropDownColumn DataField="ToMonth" UniqueName="ToMonth" Visible="false"
                                                HeaderText="To Month" HeaderStyle-Width="100px" DataType="System.Byte" ListTextField="Name"
                                                ListValueField="Month" DataSourceID="dsToMonthID" HeaderStyle-Font-Bold="true">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridDropDownColumn DataField="ToYear" UniqueName="ToYear" Visible="false"
                                                HeaderText="To Year" HeaderStyle-Width="100px" DataType="System.Int32" ListTextField="Description"
                                                ListValueField="YearID" DataSourceID="dsToYearID" HeaderStyle-Font-Bold="true">
                                            </telerik:GridDropDownColumn>
                                            <telerik:GridBoundColumn DataField="Remark" runat="server" UniqueName="Remark"
                                                HeaderStyle-Font-Bold="false" HeaderText="Remark" HeaderStyle-Width="250px"
                                                ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                            <telerik:GridBoundColumn DataField="Createdby" UniqueName="Createdby" HeaderText="Created By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="180px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"
                                                ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="Modificationby" UniqueName="Modificationby" HeaderText="Modify By"
                                                ReadOnly="true" DataType="System.String" HeaderStyle-Width="180px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                                ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" DataType="System.DateTime" HeaderStyle-Width="150px"
                                                HeaderStyle-Font-Italic="true" />
                                            <telerik:GridDateTimeColumn DataField="NewEffectiveFrom" UniqueName="NewEffectiveFrom"
                                                HeaderStyle-Font-Bold="true" HeaderText="New Effective From" HeaderStyle-Width="120px"
                                                DataType="System.DateTime" DataFormatString="{0:dd-MM-yyyy}" Visible="false" />
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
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
                        CssClass="SectionHeaderLabel"></asp:Label>
                </a>
            </h3>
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
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfColIndex" runat="server" Value="1" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />

        <asp:SqlDataSource ID="dsFromMonthID" runat="server" OnInit="dsFromMonthID_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsFromYearID" runat="server" OnInit="dsFromYearID_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsToMonthID" runat="server" OnInit="dsToMonthID_Init"></asp:SqlDataSource>
        <asp:SqlDataSource ID="dsToYearID" runat="server" OnInit="dsToYearID_Init"></asp:SqlDataSource>

        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    </form>
</body>
</html>

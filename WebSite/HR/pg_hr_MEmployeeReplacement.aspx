<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_MEmployeeReplacement.aspx.cs"
    Inherits="DentaSoft.HR.pg_hr_MEmployeeReplacement" Theme="MetaCubeSkin" StylesheetTheme="HRSkin" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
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

        </script>

    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmEmployeeReplacement" runat="server" defaultbutton="btnrdwinClose">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
        <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="centerLoadingPanel"
        OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnResponseEnd="OnResponseEnd"
        EnablePageHeadUpdate="False" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
        <ClientEvents OnRequestStart="centerLoadingPanel" OnResponseEnd="OnResponseEnd">
        </ClientEvents>
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtWarehouseCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouseCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouse" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfWarehouseID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--<telerik:AjaxSetting AjaxControlID="imgbtnWarehouse">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouseCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtWarehouse" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfWarehouseID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <%-- <telerik:AjaxSetting AjaxControlID="imgbtnDepartment">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDepartment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="txtDepartmentCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDepartment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--<telerik:AjaxSetting AjaxControlID="imgbtnGrade">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtGradeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtGrade" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfGradeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="txtGradeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtGradeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtGrade" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfGradeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%-- <telerik:AjaxSetting AjaxControlID="imgbtnJob">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtJobCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfJobID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="txtJobCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtJobCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfJobID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--<telerik:AjaxSetting AjaxControlID="imgbtnPosition">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPositionCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPosition" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPositionID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="txtPositionCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtPositionCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtPosition" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfPositionID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <%--<telerik:AjaxSetting AjaxControlID="imgbtnEmployee">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
            <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtEmployee" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdReplacementEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlEmployeeReplacement" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnGetDetailEmployee">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdReplacementEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdReplacementEmployeeInformation">
                <UpdatedControls>
                    <%--<telerik:AjaxUpdatedControl ControlID="pnlEmployeeInformation" UpdatePanelRenderMode="Inline" />--%>
                    <telerik:AjaxUpdatedControl ControlID="grdReplacementEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdReplacementEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdReplacementEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdReplacementEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdReplacementEmployeeInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="EMPLOYEE REPLACEMENT" CssClass="Screen_HeaderInformation"
                    SkinID="ScreenInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/HR_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder">
        <asp:Panel ID="pnlEmployeeReplacement" runat="server">
            <table class="PanelTable_1">
                <tr>
                    <td class="TD1">
                    </td>
                    <td class="TD3">
                    </td>
                    <td class="TD4">
                    </td>
                    <td class="TD6">
                    </td>
                    <td class="TD5">
                    </td>
                </tr>
                <tr>
                    <td>
                    </td>
                    <td>
                        <asp:Label ID="lblEmployee" runat="server" Text="Employee"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeeCode" TabIndex="1" AutoPostBack="true"
                            AutoCompleteType="Disabled" runat="server" OnTextChanged="txtEmployeeCode_TextChanged">
                        </telerik:RadTextBox>
                        <asp:ImageButton TabIndex="-1" ID="imgbtnEmployee" runat="server" ImageUrl="../Image/Component_Search.png"
                            OnClick="imgbtnEmployeeCode_Click" />
                        <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                    </td>
                    <td colspan="2">
                        <telerik:RadTextBox ID="txtEmployee" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                        </telerik:RadTextBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <div class="Control_Holder_Head" runat="server">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader4" runat="server" Text="Search Criteria" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlSearchCriteria" runat="server">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblOrganizationUnit" runat="server" Text="Org. unit"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtOrganizationUnitCode" TabIndex="2"
                                OnTextChanged="txtOrganizationUnitCode_TextChanged" AutoPostBack="true" AutoCompleteType="Disabled"
                                runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnOrganizationUnitCode" runat="server" OnClick="imgbtnOrganizationUnitCode_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblWarehouse" runat="server" Text="Warehouse"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtWarehouseCode" TabIndex="3" OnTextChanged="txtWarehouseCode_TextChanged"
                                AutoPostBack="true" AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnWarehouse" runat="server" OnClick="imgbtnWarehouse_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfWarehouseID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtWarehouse" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblDepartment" runat="server" Text="Department"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtDepartmentCode" TabIndex="4" OnTextChanged="txtDepartmentCode_TextChanged"
                                AutoPostBack="true" AutoCompleteType="Disabled" runat="server">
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
                            <asp:Label ID="lblGrade" runat="server" Text="Grade"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtGradeCode" TabIndex="5" OnTextChanged="txtGradeCode_TextChanged"
                                AutoPostBack="true" AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnGrade" runat="server" OnClick="imgbtnGrade_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfGradeID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtGrade" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblJob" runat="server" Text="Job"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtJobCode" TabIndex="6" OnTextChanged="txtJobCode_TextChanged"
                                AutoPostBack="true" AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnJob" runat="server" OnClick="imgbtnJob_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfJobID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtJob" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblPosition" runat="server" Text="Position"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtPositionCode" TabIndex="7" OnTextChanged="txtPositionCode_TextChanged"
                                AutoPostBack="true" AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnPosition" runat="server" OnClick="imgbtnPosition_Click"
                                ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfPositionID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPosition" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailEmployee" runat="server" Text="Get Detail" CommandName="GetDetail"
                                OnClick="btnGetDetailEmployee_Click" CssClass="Button" TabIndex="8" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <br />
    <telerik:RadGrid ID="grdReplacementEmployeeInformation" runat="server" SkinID="HR_Grid_Without_Height_NoAddRow_WithoutPaging"
        TabIndex="9" OnPreRender="grdReplacementEmployeeInformation_PreRender" AllowMultiRowEdit="true"
        Height="200px" AllowPaging="true" PageSize="10" ClientSettings-Scrolling-EnableVirtualScrollPaging="true"
        OnItemDataBound="grdReplacementEmployeeInformation_ItemDataBound" OnPageIndexChanged="grdReplacementEmployeeInformation_PageIndexChanged"
        OnNeedDataSource="grdReplacementEmployeeInformation_NeedDataSource">
        <MasterTableView EditMode="InPlace" Width="100%" TableLayout="Fixed">
            <Columns>
                <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                    ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdReplacementEmployeeInformation_ToggleRowSelection"
                            AutoPostBack="True" Checked='<%# Eval("select")%>' />
                    </ItemTemplate>
                    <HeaderTemplate>
                        <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdReplacementEmployeeInformation_ToggleSelectedState"
                            AutoPostBack="True" />
                    </HeaderTemplate>
                </telerik:GridTemplateColumn>
                <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                    NumericType="Number" />
                <telerik:GridNumericColumn DataField="ReplacementEmployeeID" UniqueName="ReplacementEmployeeID"
                    Visible="false" NumericType="Number" />
                <telerik:GridBoundColumn DataField="ReplacementEmployeeCode" UniqueName="ReplacementEmployeeCode"
                    HeaderText="Employee Code" DataType="System.String" HeaderStyle-Width="150px"
                    ReadOnly="true" HeaderStyle-Font-Italic="true" />
                <telerik:GridBoundColumn DataField="ReplacementEmployee" UniqueName="ReplacementEmployee"
                    HeaderText="Employee" DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true"
                    HeaderStyle-Font-Italic="true" />
                <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="ReplacementEmployee1"
                    HeaderText="Employee (Org. Lang.)" DataType="System.String" ReadOnly="true" UniqueName="ReplacementEmployee1"
                    HeaderStyle-Font-Italic="true" />
                <telerik:GridCheckBoxColumn DataType="System.Boolean" DataField="IsOccupied" UniqueName="IsOccupied"
                    ReadOnly="true" HeaderText="Occupied" HeaderStyle-Width="150px" HeaderStyle-VerticalAlign="Middle"
                    ItemStyle-HorizontalAlign="Center">
                </telerik:GridCheckBoxColumn>
                <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                    ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                    DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true"  ReadOnly="true" />
                <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                    Visible="false" ReadOnly="true" DataType="System.String" HeaderStyle-Width="150px"
                    HeaderStyle-Font-Italic="true" />
                <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate" ReadOnly="true" 
                    Visible="false"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.DateTime" HeaderStyle-Width="150px"
                    HeaderStyle-Font-Italic="true" />
            </Columns>
        </MasterTableView>
        <ClientSettings>
            <Scrolling SaveScrollPosition="true" />
        </ClientSettings>
    </telerik:RadGrid>
    <%-- </asp:Panel>--%>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        SkinID="HR_Operation_Button" ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                        CommandName="Save" TabIndex="10" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="10" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" SkinID="HR_Operation_Button" OnClick="btnDelete_Click" CommandName="Delete"
                        TabIndex="11" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" SkinID="HR_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click"
                        TabIndex="12" />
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
            <table class="PanelTable_1">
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
    <asp:Panel ID="pnlRQFV" runat="server">
        <asp:RequiredFieldValidator ID="rqfvEmployeeCode" runat="server" Enabled="false"
            ControlToValidate="txtEmployeeCode" Display="None" ErrorMessage="*" SetFocusOnError="True"
            ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
    </asp:Panel>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    </form>
</body>
</html>

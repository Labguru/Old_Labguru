<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_rpt_hr_HR.aspx.cs" Inherits="DentaSoft.Reports.pg_rpt_hr_HR"
    Theme="MetaCubeSkin" StylesheetTheme="HRSkin" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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
    <form id="frmhrHR" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="centerLoadingPanel"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnResponseEnd="OnResponseEnd"
            EnablePageHeadUpdate="False" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <ClientEvents OnRequestStart="centerLoadingPanel" OnResponseEnd="OnResponseEnd"></ClientEvents>
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="rdtrvwReport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReportType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeSalary" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlnationalityQualification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeduction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeAttendance_PaySlip" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeLeaveStatement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentExpiry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLanguage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlFromMonth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCompanyChartOfAccountSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPayScale" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentstatus" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlIncludeSaleRelatedInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPayScaleWithSelectionType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobLevel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobClassification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBond" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNoticePeriod" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountGroupInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlExEmployeeInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeProfile" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSecurityDeposit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalaryHead" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPrintAsPerSystemConfig" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTimeTable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroBalanceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlIncludePayslipdetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlIndividualPages" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMonth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayOnlyAsymmetrical" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAsPerSalaryStructure" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbMonth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbReport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtrvwReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbMonth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbReportType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReportType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeSalary" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlnationalityQualification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeduction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeAttendance_PaySlip" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeLeaveStatement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentExpiry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLanguage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlFromMonth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbMonth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCompanyChartOfAccountSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPayScale" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentstatus" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlIncludeSaleRelatedInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPayScaleWithSelectionType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobLevel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobClassification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBond" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNoticePeriod" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountGroupInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlExEmployeeInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeProfile" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSecurityDeposit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalaryHead" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPrintAsPerSystemConfig" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTimeTable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroBalanceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlIncludePayslipdetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlIndividualPages" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMonth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayOnlyAsymmetrical" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAsPerSalaryStructure" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbMonth" UpdatePanelRenderMode="Inline" />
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
                        <telerik:AjaxUpdatedControl ControlID="cmbMonth" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtTimeTableCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtTimeTableCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTimeTable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfTimeTableID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfParentTimeTableID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnTimeTable">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtTimeTableCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtTimeTable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfTimeTableID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfParentTimeTableID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPayScaleCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPayScaleCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayScale" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPayScaleID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnPayScale">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPayScaleCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayScale" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPayScaleID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPayScaleCodeWithSelectionType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPayScaleCodeWithSelectionType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayScaleWithSelectionType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPayScaleIDWithSeletionType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnPayScaleWithSelectionType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPayScaleCodeWithSelectionType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayScaleWithSelectionType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPayScaleIDWithSeletionType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnWarehouse">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtWarehouseCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtWarehouse" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfWarehouseID" UpdatePanelRenderMode="Inline" />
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
                <telerik:AjaxSetting AjaxControlID="imgbtnJobPosition">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtJobCodePosition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobPosition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfJobIDPosition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtJobCodePosition">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtJobCodePosition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobPosition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfJobIDPosition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDepartment">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDepartmentCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDepartmentPosition">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCodePosition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentPosition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentIDPosition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDepartmentCodePosition">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentCodePosition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtDepartmentPosition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfDepartmentIDPosition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnSalaryHead">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSalaryHeadCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSalaryHead" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSalaryHeadID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSalaryHeadCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtSalaryHeadCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtSalaryHead" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSalaryHeadID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnESSalaryHead">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtESSalaryHeadCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtESSalaryHead" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfESSalaryHeadID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtESSalaryHeadCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtESSalaryHeadCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtESSalaryHead" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfESSalaryHeadID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnQualification">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtQualificationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtQualification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfQualificationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtQualificationCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtQualificationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtQualification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfQualificationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnGrade">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtGradeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrade" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGradeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtGradeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtGradeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrade" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfGradeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnJob">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtJobCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJob" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfJobID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtJobCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtJobCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJob" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfJobID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCalendarPeriodCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCalendarPeriodCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCalendarPeriod" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCalendarPeriodID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCalendarPeriodCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCalendarPeriodCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCalendarPeriod" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCalendarPeriodID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnPosition">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPositionCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPosition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPositionID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPositionCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPositionCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPosition" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPositionID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtJobClassificationCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtJobClassificationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobClassificationDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfJobClassificationUserDefineTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnJobClassificationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnJobClassificationCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtJobClassificationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobClassificationDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfJobClassificationUserDefineTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnJobClassificationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtJobLevelCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtJobLevelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobLevelDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfJobLevelUserDefineTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnJobLevelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnJobLevelCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtJobLevelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJobLevelDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfJobLevelUserDefineTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnJobLevelCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployeeCode_EmployeeEarning">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode_EmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee_EmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID_EmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode_EmployeeEarning">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode_EmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee_EmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID_EmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployeeCode_EmployeeDeduction">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode_EmployeeDeduction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee_EmployeeDeduction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID_EmployeeDeduction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode_EmployeeDeduction">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode_EmployeeDeduction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee_EmployeeDeduction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID_EmployeeDeduction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployeeEarningAccountCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeEarningAccountCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeEarningAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeEarningAccountCodeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeEarningAccountCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeEarningAccountCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeEarningAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeEarningAccountCodeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployeeDeductionAccountCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeDeductionAccountCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeDeductionAccount" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="hdfEmployeeDeductionAccountDefinationID" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeDeductionAccountCodeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeDeductionAccountCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeDeductionAccountCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeDeductionAccount" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="hdfEmployeeDeductionAccountDefinationID" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeDeductionAccountCodeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployeeCode_EmployeeAttendance_PaySlip">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode_EmployeeAttendance_PaySlip"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee_EmployeeAttendance_PaySlip" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID_EmployeeAttendance_PaySlip"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode_EmployeeAttendance_PaySlip">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode_EmployeeAttendance_PaySlip"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee_EmployeeAttendance_PaySlip" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID_EmployeeAttendance_PaySlip"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployeeCode_EmployeeLeaveStatement">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode_EmployeeLeaveStatement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee_EmployeeLeaveStatement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID_EmployeeLeaveStatement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJoiningDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRenewalDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode_EmployeeLeaveStatement">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode_EmployeeLeaveStatement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee_EmployeeLeaveStatement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID_EmployeeLeaveStatement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtJoiningDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRenewalDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeEmployee_EmployeeEarning">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblEmployee_EmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode_EmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee_EmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID_EmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_EmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetailEmployee_EmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeEmployee_EmployeeDeduction">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblEmployee_EmployeeDeduction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode_EmployeeDeduction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee_EmployeeDeduction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID_EmployeeDeduction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_EmployeeDeduction"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetailEmployee_EmployeeDeduction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblEmployee_EmployeeAttendance_PaySlip" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode_EmployeeAttendance_PaySlip"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployee_EmployeeAttendance_PaySlip" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeID_EmployeeAttendance_PaySlip"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_EmployeeAttendance_PaySlip"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetailEmployee_EmployeeAttendance_PaySlip"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbSelectionTypePayScale">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblPayScaleWithSelectionType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayScaleCodeWithSelectionType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPayScaleWithSelectionType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfPayScaleIDWithSeletionType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdPayScale" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetailPayScale" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeEmployeeEarningAccount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblEmployeeEarningAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeEarningAccountCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeEarningAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeEarningID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeEarningAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetailEmployeeEarningAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeEmployeeDeductionAccount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblEmployeeDeductionAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeDeductionAccountCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeDeductionAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEmployeeDeductionID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeDeductionAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetailEmployeeDeductionAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbSelectionTypeDocumentExpiry">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblIdentification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIdentificationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIdentification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfIdentificationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdIdentificationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetailIdentification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbLanguage">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkExEmployeeInfo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="chkExEmployeeInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtMonth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnIdentificationCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtIdentificationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIdentification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfIdentificationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtIdentificationCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtIdentificationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIdentification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfIdentificationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnPrint">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReportType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeSalary" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlnationalityQualification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeduction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeAttendance_PaySlip" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeLeaveStatement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentExpiry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLanguage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlFromMonth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCompanyChartOfAccountSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPayScale" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentstatus" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlIncludeSaleRelatedInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountGroupInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPayScaleWithSelectionType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobLevel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobClassification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBond" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNoticePeriod" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlExEmployeeInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeProfile" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSecurityDeposit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalaryHead" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPrintAsPerSystemConfig" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTimeTable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroBalanceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlIncludePayslipdetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlIndividualPages" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMonth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayOnlyAsymmetrical" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAsPerSalaryStructure" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReportType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeSalary" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlnationalityQualification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeDeduction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeAttendance_PaySlip" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeLeaveStatement" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentExpiry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLanguage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlFromMonth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAsOnDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCurrency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlCompanyChartOfAccountSelection" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPayScale" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentstatus" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlIncludeSaleRelatedInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPayScaleWithSelectionType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlIncludeZeroBalanceInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlIncludePayslipdetail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlIndividualPages" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMonth" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayOnlyAsymmetrical" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobLevel" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobClassification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlBond" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlPrintAsPerSystemConfig" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNoticePeriod" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAccountGroupInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlExEmployeeInfo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeProfile" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSecurityDeposit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlJobDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSalaryHead" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlTimeTable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDisplayAsPerSalaryStructure" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetailEmployee_EmployeeEarning">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_EmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetailEmployee_EmployeeEarning" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetailPayScale">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdPayScale" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetailPayScale" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetailEmployee_EmployeeDeduction">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_EmployeeDeduction"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetailEmployee_EmployeeDeduction" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetailEmployee_EmployeeAttendance_PaySlip">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeInformation_EmployeeAttendance_PaySlip"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetailEmployee_EmployeeAttendance_PaySlip"
                            UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetailEmployeeEarningAccount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeEarningAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetailEmployeeEarningAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetailEmployeeDeductionAccount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdEmployeeDeductionAccountInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetailEmployeeDeductionAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnGetDetailIdentification">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdIdentificationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnGetDetailIdentification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkPrintAsPerSystemConfig">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlDocumentExpiry" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlLanguage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkLedgerGroup">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDuration" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmployeeAttendance_PaySlip" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlSearchCriteria" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtGeneralLedgerAccountCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfGeneralLedgerAccountID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGeneralLedgerAccountCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGeneralLedgerAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnGeneralLedgerAccount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfGeneralLedgerAccountID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGeneralLedgerAccountCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGeneralLedgerAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkDisplayOnlyAsymmetrical">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbAsymmetricAttendanceType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbTimeInTimeOut" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="optLeaveType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="optTimeInTimeOut" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="optLeaveType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="optLeaveType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="optTimeInTimeOut" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbAsymmetricAttendanceType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbTimeInTimeOut" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="optTimeInTimeOut">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="optLeaveType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="optTimeInTimeOut" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbAsymmetricAttendanceType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbTimeInTimeOut" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCompanyCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompany" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfChartOfAccountID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChartOfAccountCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChartOfAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtChartOfAccountCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfChartOfAccountID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChartOfAccountCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChartOfAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtCostCenterCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenterCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenter" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCostCenterID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCompany">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfCompanyID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompanyCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCompany" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfChartOfAccountID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChartOfAccountCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChartOfAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnChartOfAccount">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfChartOfAccountID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChartOfAccountCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtChartOfAccount" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCostCenter">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenterCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenter" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCostCenterID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="REPORT" CssClass="Screen_HeaderInformation"
                        SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/HR_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder">
            <asp:Panel ID="pnlReport" runat="server">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblReport" runat="server" Text="Report" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbReport" runat="server" SkinID="HR_Combo_Max" TabIndex="1"
                                AutoPostBack="true">
                                <Items>
                                    <telerik:RadComboBoxItem runat="server" Selected="True" Text="" Value="0" />
                                </Items>
                                <ItemTemplate>
                                    <div style="height: 550px">
                                        <telerik:RadTreeView ID="rdtrvwReport" runat="server" DataFieldID="SoftwareSubComponentID"
                                            DataFieldParentID="ParentReportGroupID" DataTextField="Description" DataValueField="SoftwareSubComponentID"
                                            OnNodeClick="cmbReport_Click">
                                            <DataBindings>
                                                <telerik:RadTreeNodeBinding TextField="Description" Expanded="true" Checked="true"
                                                    Checkable="true" />
                                            </DataBindings>
                                        </telerik:RadTreeView>
                                    </div>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlReportType" runat="server">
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
                        <td></td>
                        <td></td>
                        <td>
                            <asp:Label ID="lblReportType" runat="server" Text="Report type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbReportType" runat="server" SkinID="HR_Combo_Max" TabIndex="3"
                                OnSelectedIndexChanged="cmbReportType_SelectedIndexChanged" AutoPostBack="true">
                            </telerik:RadComboBox>
                        </td>
                        <td></td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlCompanyChartOfAccountSelection" runat="server" Visible="false">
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
                        <td></td>
                        <td></td>
                        <td>
                            <asp:Label ID="lblNatureOfBusiness" runat="server" Text="Nature of business"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbNatureOfBusiness" runat="server" SkinID="HR_Combo_Max"
                                TabIndex="5">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td>
                            <asp:Label ID="lblChartOfAccount" runat="server" Text="Chart of account"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtChartOfAccountCode" TabIndex="6"
                                OnTextChanged="txtChartOfAccountCode_TextChanged" AutoPostBack="true" AutoCompleteType="Disabled"
                                runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnChartOfAccount" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnChartOfAccount_Click" />
                            <asp:HiddenField ID="hdfChartOfAccountID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtChartOfAccount" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td>
                            <asp:Label ID="lblCompany" runat="server" Text="Company"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtCompanyCode" TabIndex="7" AutoPostBack="true"
                                OnTextChanged="txtCompanyCode_TextChanged" AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCompany" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCompany_click" />
                            <asp:HiddenField ID="hdfCompanyID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCompany" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td>
                            <asp:Label ID="lblCostCenter" runat="server" Text="Cost center"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtCostCenterCode" TabIndex="9" AutoPostBack="true"
                                OnTextChanged="txtCostCenterCode_TextChanged" AutoCompleteType="Disabled" runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCostCenter" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCostCenterCode_Click" />
                            <asp:HiddenField ID="hdfCostCenterID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCostCenter" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlCurrency" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                        <td>&nbsp;
                        </td>
                        <td>&nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblcurrency" runat="server" Text="Currency"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbCurrency" runat="server" SkinID="HR_Combo_Max" HighlightTemplatedItems="true"
                                DropDownWidth="440px" TabIndex="4" AutoPostBack="true">
                                <HeaderTemplate>
                                    <table>
                                        <tr>
                                            <td style="width: 100px; text-align: left;">
                                                <asp:Label ID="lblISOCodeCap" runat="server" Text="Code"></asp:Label>
                                            </td>
                                            <td style="width: 150px; text-align: left;">
                                                <asp:Label ID="lblDescriptionCap" runat="server" Text="Description"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <table>
                                        <tr>
                                            <td style="width: 100px; text-align: left;">
                                                <asp:Label ID="lblISOCode" runat="server" Text='<%# Eval("ISOCode")%>'></asp:Label>
                                            </td>
                                            <td style="width: 150px; text-align: left;">
                                                <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>'></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlDocumentstatus" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                        <td>&nbsp;
                        </td>
                        <td>&nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblDocumentstatus" runat="server" Text="Document status"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbDocumentstatus" runat="server" SkinID="HR_Combo_Max"
                                TabIndex="4">
                            </telerik:RadComboBox>
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlPayScale" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblPayScale" runat="server" Text="Pay scale"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtPayScaleCode" TabIndex="9" AutoPostBack="true"
                                AutoCompleteType="Disabled" runat="server" OnTextChanged="txtPayScaleCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnPayScale" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnPayScale_Click" />
                            <asp:HiddenField ID="hdfPayScaleID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPayScale" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td>
                            <asp:Label ID="lblSalaryHead" runat="server" Text="Salary head"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSalaryHeadCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                OnTextChanged="txtSalaryHead_TextChanged" TabIndex="12" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSalaryHead" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSalaryHead_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalaryHead" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfSalaryHeadID" runat="server" />
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td>
                            <asp:Label ID="lblTimeTable" runat="server" Text="Time table" Visible="false"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtTimeTableCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                OnTextChanged="txtTimeTableCode_TextChanged" TabIndex="13" AutoCompleteType="Disabled" Visible="false">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnTimeTable" runat="server" ImageUrl="../Image/Component_Search.png" Visible="false"
                                OnClick="imgbtnTimeTable_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtTimeTable" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1"
                                AutoCompleteType="Disabled" Visible="false">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfTimeTableID" runat="server" />
                            <asp:HiddenField ID="hdfParentTimeTableID" runat="server" />
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlJobDepartment" runat="server" Visible="false">
                <table class="PanelTable ">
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
                            <asp:Label ID="lblDepartmentPosition" runat="server" Text="Department"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDepartmentCodePosition" runat="server" SkinID="HR_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtDepartmentCodePosition_TextChanged" AutoCompleteType="Disabled"
                                TabIndex="10">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnDepartmentPosition" runat="server" TabIndex="-1" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnDepartmentPosition_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDepartmentPosition" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfDepartmentIDPosition" runat="server" />
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td>
                            <asp:Label ID="lblJobPosition" runat="server" Text="Job"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtJobCodePosition" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                OnTextChanged="txtJobCodePosition_TextChanged" AutoCompleteType="Disabled" TabIndex="11">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnJobPosition" runat="server" TabIndex="-1" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnJobPosition_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtJobPosition" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfJobIDPosition" runat="server" />
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlJobLevel" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblJobLevelCode" runat="server" Text="Job level"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtJobLevelCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                OnTextChanged="txtJobLevelCode_TextChanged" AutoCompleteType="Disabled" TabIndex="10">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnJobLevelCode" runat="server" TabIndex="-1" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnJobLevelCode_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtJobLevelDescription" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfJobLevelUserDefineTypeID" runat="server" />
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td>
                            <asp:Label ID="lblJobClassificationCode" runat="server" Text="Job classification"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtJobClassificationCode" runat="server" SkinID="HR_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtJobClassificationCode_TextChanged" TabIndex="11"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnJobClassificationCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnJobClassificationCode_Click" TabIndex="-1" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtJobClassificationDescription" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfJobClassificationUserDefineTypeID" runat="server" />
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                </table>
            </asp:Panel>
            <%-- <asp:Panel ID="pnlJobClassification" runat="server" Visible="false">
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
            </table>
        </asp:Panel>--%>
            <asp:Panel ID="pnlBond" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblBond" runat="server" Text="Bond" SkinID="No_Skin"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtBondDuration" runat="server" SkinID="HR_Text_For_Short"
                                TabIndex="12" AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadTextBox>
                        </td>
                        <td colspan="2">
                            <telerik:RadComboBox ID="cmbBondDuration" SkinID="HR_Combo_Max" runat="server" TabIndex="13">
                            </telerik:RadComboBox>
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td>
                            <asp:Label ID="lblNoticePeriod" runat="server" Text="Notice period" SkinID="No_Skin"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtNoticeDuration" runat="server" SkinID="HR_Text_For_Short"
                                TabIndex="14" AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadTextBox>
                        </td>
                        <td colspan="2">
                            <telerik:RadComboBox SkinID="HR_Combo_Max" ID="cmbNoticeDuration" runat="server"
                                TabIndex="15">
                            </telerik:RadComboBox>
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td>
                            <asp:Label ID="lblSecurityDepositFrom" runat="server" Text="Security deposit from"
                                SkinID="No_Skin"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSDFrom" runat="server" SkinID="HR_Text_Mid" TabIndex="16"
                                AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblSecurityDepositTo" runat="server" Text="Security deposit to" SkinID="No_Skin"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSDTo" runat="server" SkinID="HR_Text_Mid" TabIndex="17"
                                EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>
                        <td></td>
                        <td></td>
                    </tr>
                </table>
            </asp:Panel>
            <%--<asp:Panel ID="pnlNoticePeriod" runat="server" Visible="false">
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
                
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlSecurityDeposit" runat="server" Visible="false">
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
            </table>
        </asp:Panel>--%>
            <%--<asp:Panel ID="pnlSalaryHead" runat="server" Visible="false">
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
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlTimeTable" runat="server" Visible="false">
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
            </table>
        </asp:Panel>--%>
            <asp:Panel ID="pnlPayScaleWithSelectionType" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblPayScaleSelectionType" runat="server" Text="Selection type"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypePayScale" runat="server" AutoPostBack="true"
                                SkinID="HR_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypePayScale_SelectedIndexChanged"
                                TabIndex="6">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblPayScaleWithSelectionType" runat="server" Text="Pay scale"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtPayScaleCodeWithSelectionType" TabIndex="9"
                                AutoPostBack="true" AutoCompleteType="Disabled" runat="server" OnTextChanged="txtPayScaleCodeWithSelectionType_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnPayScaleWithSelectionType" runat="server"
                                ImageUrl="../Image/Component_Search.png" OnClick="imgbtnPayScaleWithSelectionType_Click" />
                            <asp:HiddenField ID="hdfPayScaleIDWithSeletionType" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtPayScaleWithSelectionType" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8">
                            <telerik:RadGrid ID="grdPayScale" runat="server" SkinID="HR_Grid_Without_Height_NoAddRow_WithShortCut"
                                OnPreRender="grdPayScale_PreRender" AllowMultiRowEdit="true" Height="200px" TabIndex="9">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdPayScale_ToggleRowSelection"
                                                    AutoPostBack="True" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdPayScale_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="ParentPayScaleID" UniqueName="ParentPayScaleID"
                                            Visible="false" NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Pay Scale Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Pay Scale"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Employee (Org. Lang.)"
                                            DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                    <Scrolling SaveScrollPosition="true" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailPayScale" runat="server" Text="Get Detail" CommandName="GetDetail"
                                CssClass="Button" OnClick="btnGetDetailPayScale_Click" TabIndex="10" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlAccountGroupInfo" runat="server" Visible="true">
                <table class="PanelTable_1">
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
                        <td colspan="2"></td>
                        <td>
                            <asp:CheckBox ID="chkLedgerGroup" runat="server" AutoPostBack="true" OnCheckedChanged="chkLedgerGroup_CheckedChanged"
                                Text="Ledger group" />
                        </td>
                        <td colspan="2">
                            <asp:CheckBox ID="chkIncludeGroupCompanyInfo" runat="server" Text="Include all group company information" />
                        </td>
                        <td>
                            <asp:CheckBox ID="chkViewConsolidated" runat="server" Text="View consolidated" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2"></td>
                        <td>
                            <asp:Label ID="lblGeneralLedgerAccount" runat="server" Text="Account"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtGeneralLedgerAccountCode" TabIndex="28"
                                OnTextChanged="txtGeneralLedgerAccountCode_TextChanged" AutoPostBack="true" AutoCompleteType="Disabled"
                                runat="server">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnGeneralLedgerAccount" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnGeneralLedgerAccount_Click" />
                            <asp:HiddenField ID="hdfGeneralLedgerAccountID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtGeneralLedgerAccount" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlSearchCriteria" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                    <tr style="display: none;">
                        <td>
                            <asp:Label ID="lblOrganizationUnit" runat="server" Text="Org. unit"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtOrganizationUnitCode" TabIndex="13"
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
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtWarehouseCode" TabIndex="14" OnTextChanged="txtWarehouseCode_TextChanged"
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
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtDepartmentCode" TabIndex="15" OnTextChanged="txtDepartmentCode_TextChanged"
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
                    </tr>
                    <tr style="display: none;">
                        <td>
                            <asp:Label ID="lblJob" runat="server" Text="Job"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtJobCode" TabIndex="17" OnTextChanged="txtJobCode_TextChanged"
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
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtPositionCode" TabIndex="18" OnTextChanged="txtPositionCode_TextChanged"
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
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlnationalityQualification" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                    <tr style="display: none;">
                        <td>
                            <asp:Label ID="lblQualification" runat="server" Text="Qualification"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtQualificationCode" runat="server" SkinID="HR_Text_Mid"
                                AutoPostBack="true" TabIndex="12" AutoCompleteType="Disabled" OnTextChanged="txtQualification_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnQualification" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnQualification_Click" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtQualification" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfQualificationID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblGrade" runat="server" Text="Grade"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtGradeCode" TabIndex="16" OnTextChanged="txtGradeCode_TextChanged"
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
                            <asp:Label ID="lblnationality" runat="server" Text="Nationality"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbnationality" runat="server" TabIndex="6">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlEmployeeLeaveStatement" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblEmployee_EmployeeLeaveStatement" runat="server" Text="Employee"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeeCode_EmployeeLeaveStatement"
                                TabIndex="19" AutoPostBack="true" AutoCompleteType="Disabled" runat="server"
                                OnTextChanged="txtEmployeeCode_EmployeeLeaveStatement_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnEmployeeCode_EmployeeLeaveStatement" runat="server"
                                ImageUrl="../Image/Component_Search.png" OnClick="imgbtnEmployeeCode_EmployeeLeaveStatement_Click" />
                            <asp:HiddenField ID="hdfEmployeeID_EmployeeLeaveStatement" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtEmployee_EmployeeLeaveStatement" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblJoiningDate" runat="server" Text="Joining date"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtJoiningDate" runat="server" SkinID="HR_TextBox_For_Date" ReadOnly="true"
                                TabIndex="-1" />
                        </td>
                        <td>
                            <asp:Label ID="lblRenewalDate" runat="server" Text="Renewal date"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtRenewalDate" runat="server" SkinID="HR_TextBox_For_Date" ReadOnly="true"
                                TabIndex="-1" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:CheckBox ID="chkEmployeeWalkOut" runat="server" Text="Employee walk out" />
                        </td>
                        <td>
                            <asp:Label ID="lblLeaveDate" runat="server" Text="Leave date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <%--<td class="calendar">
                        <asp:TextBox ID="txtLeaveDate" runat="server" ValidationGroup="SavingValidation"
                            AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="HR_TextBox_For_Date"
                            TabIndex="22" />
                        <asp:Calendar ID="calLeaveDate" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                            OnSelectionChanged="calLeaveDate_SelectionChanged"></asp:Calendar>
                        <asp:PopupControlExtender ID="pceLeaveDate" runat="server" TargetControlID="txtLeaveDate"
                            PopupControlID="calLeaveDate" BehaviorID="LeaveDate" />
                    </td>--%>
                        <td>
                            <telerik:RadDatePicker ID="dtpLeaveDate" runat="server" SkinID="HR_DTP" TabIndex="16">
                            </telerik:RadDatePicker>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlPrintAsPerSystemConfig" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                        <td></td>
                        <td colspan="2">
                            <asp:CheckBox ID="chkPrintAsPerSystemConfig" runat="server" Text="Generate report as per system configuration setting"
                                TabIndex="3" AutoPostBack="true" OnCheckedChanged="chkPrintAsPerSystemConfig_CheckChanged" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlDocumentExpiry" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblSelectionTypeDocumentExpiry" runat="server" Text="Selection type"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeDocumentExpiry" runat="server" AutoPostBack="true"
                                SkinID="HR_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypeDocumentExpiry_SelectedIndexChanged"
                                TabIndex="23">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblIdentification" runat="server" Text="Identification"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtIdentificationCode" TabIndex="24"
                                AutoPostBack="true" AutoCompleteType="Disabled" runat="server" OnTextChanged="txtIdentificationCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnIdentificationCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnIdentificationCode_Click" />
                            <asp:HiddenField ID="hdfIdentificationID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtIdentification" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8">
                            <telerik:RadGrid ID="grdIdentificationInformation" runat="server" SkinID="HR_Grid_Without_Height_NoAddRow_WithShortCut"
                                OnPreRender="grdIdentificationInformation_PreRender" AllowMultiRowEdit="true"
                                Height="200px" TabIndex="25">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdIdentificationInformation_ToggleRowSelection"
                                                    AutoPostBack="True" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdIdentificationInformation_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="UserDefineTypeID" UniqueName="UserDefineTypeID"
                                            Visible="false" NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Identification Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Identification"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Identification (Org. Lang.)"
                                            DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                    <Scrolling SaveScrollPosition="true" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailIdentification" runat="server" Text="Get Detail" CommandName="GetDetail"
                                CssClass="Button" OnClick="btnGetDetailIdentification_Click" TabIndex="26" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlLanguage" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                        <td>&nbsp;
                        </td>
                        <td>&nbsp;
                        </td>
                        <td align="left">
                            <asp:Label ID="lblLanguage" runat="server" Text="Language"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbLanguage" runat="server" SkinID="HR_Combo_Max" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbLanguage_SelectedIndexChanged" TabIndex="27">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlAsOnDate" runat="server" Visible="false">
                <table class="PanelTable_1">
                    <tr>
                        <td class="TD1"></td>
                        <td class="TD2"></td>
                        <td class="TD3"></td>
                        <td class="TD3"></td>
                        <td class="TD5"></td>
                        <td class="TD6"></td>
                    </tr>
                    <tr>
                        <td></td>
                        <td></td>
                        <td align="center">
                            <asp:Label ID="lblAsOnDate" runat="server" Text="As on date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <%--<td class="calendar">
                        <asp:TextBox ID="txtAsOnDate" runat="server" ValidationGroup="SavingValidation" AutoPostBack="true"
                            OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="HR_TextBox_For_Date"
                            TabIndex="28" />
                        <asp:Calendar ID="calAsOnDate" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                            OnSelectionChanged="calAsOnDate_SelectionChanged"></asp:Calendar>
                        <asp:PopupControlExtender ID="pceAsOnDate" runat="server" TargetControlID="txtAsOnDate"
                            PopupControlID="calAsOnDate" BehaviorID="AsOnDate" />
                    </td>--%>
                        <td>
                            <telerik:RadDatePicker ID="dtpAsOnDate" runat="server" SkinID="HR_DTP" TabIndex="16">
                            </telerik:RadDatePicker>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlDuration" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                        <td>&nbsp;
                        </td>
                        <td>&nbsp;
                        </td>
                        <td>
                            <asp:RadioButton ID="optDuration" runat="server" GroupName="CallFromTo" Text="Duration"
                                AutoPostBack="true" OnCheckedChanged="optDurationOption_CheckedChanged" TextAlign="Right"
                                TabIndex="29" />
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox SkinID="HR_Combo_Max" ID="cmbDuration" runat="server" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbDuration_SelectedIndexChanged" TabIndex="30">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>&nbsp;
                        </td>
                        <td>&nbsp;
                        </td>
                        <td>
                            <asp:RadioButton ID="optCustomRange" runat="server" AutoPostBack="true" GroupName="CallFromTo"
                                OnCheckedChanged="optDurationOption_CheckedChanged" Text="Custom range" TextAlign="Right"
                                TabIndex="31" />
                        </td>
                        <%--<td class="calendar">
                        <asp:TextBox ID="txtStartingDate" runat="server" ValidationGroup="SavingValidation"
                            AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="HR_TextBox_For_Date"
                            TabIndex="32" />
                        <asp:Calendar ID="calStartingDate" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                            OnSelectionChanged="calStartingDate_SelectionChanged"></asp:Calendar>
                        <asp:PopupControlExtender ID="pceStartingDate" runat="server" TargetControlID="txtStartingDate"
                            PopupControlID="calStartingDate" BehaviorID="StartingDate" />
                    </td>--%>
                        <td>
                            <telerik:RadDatePicker ID="dtpStartingDate" runat="server" SkinID="HR_DTP" TabIndex="16">
                            </telerik:RadDatePicker>
                        </td>
                        <td align="center">
                            <asp:Label ID="lblAnd" runat="server" Text="And"></asp:Label>
                        </td>
                        <%--<td class="calendar">
                        <asp:TextBox ID="txtEndingDate" runat="server" ValidationGroup="SavingValidation"
                            AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="HR_TextBox_For_Date"
                            TabIndex="33" />
                        <asp:Calendar ID="calEndingDate" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                            OnSelectionChanged="calEndingDate_SelectionChanged"></asp:Calendar>
                        <asp:PopupControlExtender ID="pceEndingDate" runat="server" TargetControlID="txtEndingDate"
                            PopupControlID="calEndingDate" BehaviorID="EndingDate" />
                    </td>--%>
                        <td>
                            <telerik:RadDatePicker ID="dtpEndingDate" runat="server" SkinID="HR_DTP" TabIndex="16">
                            </telerik:RadDatePicker>
                        </td>
                        <td></td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlEmployeeEarning" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblSelectionTypeEmployee_EmployeeEarning" runat="server" Text="Selection type"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeEmployee_EmployeeEarning" runat="server"
                                AutoPostBack="true" SkinID="HR_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypeEmployee_EmployeeEarning_SelectedIndexChanged"
                                TabIndex="34">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblSelectionTypeEmployeeEarningAccount" runat="server" Text="Selection type"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeEmployeeEarningAccount" runat="server" AutoPostBack="true"
                                SkinID="HR_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypeEmployeeEarningAccount_SelectedIndexChanged"
                                TabIndex="35">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblEmployee_EmployeeEarning" runat="server" Text="Employee"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeeCode_EmployeeEarning" TabIndex="36"
                                AutoPostBack="true" AutoCompleteType="Disabled" runat="server" OnTextChanged="txtEmployeeCode_EmployeeEarning_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnEmployeeCode_EmployeeEarning" runat="server"
                                ImageUrl="../Image/Component_Search.png" OnClick="imgbtnEmployeeCode_EmployeeEarning_Click" />
                            <asp:HiddenField ID="hdfEmployeeID_EmployeeEarning" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtEmployee_EmployeeEarning" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEmployeeEarningAccount" runat="server" Text="Employee earning a/c"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeeEarningAccountCode" TabIndex="37"
                                AutoPostBack="true" AutoCompleteType="Disabled" runat="server" OnTextChanged="txtEmployeeEarningAccountCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnEmployeeEarningAccountCode" runat="server"
                                ImageUrl="../Image/Component_Search.png" OnClick="imgbtnEmployeeEarningAccountCode_Click" />
                            <asp:HiddenField ID="hdfEmployeeEarningAccountCodeID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtEmployeeEarningAccount" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <telerik:RadGrid ID="grdEmployeeInformation_EmployeeEarning" runat="server" SkinID="HR_Grid_Without_Height_NoAddRow_WithShortCut"
                                OnPreRender="grdEmployeeInformation_EmployeeEarning_PreRender" AllowMultiRowEdit="true"
                                Height="200px" TabIndex="38">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdEmployeeInformation_EmployeeEarning_ToggleRowSelection"
                                                    AutoPostBack="True" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdEmployeeInformation_EmployeeEarning_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                            NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Employee Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Employee"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Employee (Org. Lang.)"
                                            DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                    <Scrolling SaveScrollPosition="true" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                        <td colspan="4">
                            <telerik:RadGrid ID="grdEmployeeEarningAccountInformation" runat="server" SkinID="HR_Grid_Without_Height_NoAddRow_WithShortCut"
                                OnPreRender="grdEmployeeEarningAccountInformation_PreRender" AllowMultiRowEdit="true"
                                Height="200px" TabIndex="39">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdEmployeeEarningAccountInformation_ToggleRowSelection"
                                                    AutoPostBack="True" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdEmployeeEarningAccountInformation_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="EmployeeEarningAccountDefinationID" UniqueName="EmployeeEarningAccountDefinationID"
                                            Visible="false" NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Employee Earning A/C Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Employee Earning A/C"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Employee Earning A/C (Org. Lang.)"
                                            DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                    <Scrolling SaveScrollPosition="true" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailEmployee_EmployeeEarning" runat="server" Text="Get Detail"
                                CommandName="GetDetail" CssClass="Button" OnClick="btnGetDetailEmployee_EmployeeEarning_Click"
                                TabIndex="40" />
                        </td>
                        <td colspan="4" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailEmployeeEarningAccount" runat="server" Text="Get Detail"
                                CssClass="Button" OnClick="btnGetDetailEmployeeEarningAccount_Click" CommandName="GetDetail"
                                TabIndex="41" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlEmployeeDeduction" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblSelectionTypeEmployee_EmployeeDeduction" runat="server" Text="Selection type"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeEmployee_EmployeeDeduction" runat="server"
                                AutoPostBack="true" SkinID="HR_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypeEmployee_EmployeeDeduction_SelectedIndexChanged"
                                TabIndex="42">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblSelectionTypeEmployeeDeductionAccount" runat="server" Text="Selection type"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeEmployeeDeductionAccount" runat="server"
                                AutoPostBack="true" SkinID="HR_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypeEmployeeDeductionAccount_SelectedIndexChanged"
                                TabIndex="43">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblEmployee_EmployeeDeduction" runat="server" Text="Employee"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeeCode_EmployeeDeduction" TabIndex="44"
                                AutoPostBack="true" AutoCompleteType="Disabled" runat="server" OnTextChanged="txtEmployeeCode_EmployeeDeduction_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnEmployeeCode_EmployeeDeduction" runat="server"
                                ImageUrl="../Image/Component_Search.png" OnClick="imgbtnEmployeeCode_EmployeeDeduction_Click" />
                            <asp:HiddenField ID="hdfEmployeeID_EmployeeDeduction" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtEmployee_EmployeeDeduction" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEmployeeDeductionAccount" runat="server" Text="Employee deduction a/c."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeeDeductionAccountCode" TabIndex="45"
                                AutoPostBack="true" AutoCompleteType="Disabled" runat="server" OnTextChanged="txtEmployeeDeductionAccountCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnEmployeeDeductionAccountCode" runat="server"
                                ImageUrl="../Image/Component_Search.png" OnClick="imgbtnEmployeeDeductionAccountCode_Click" />
                            <asp:HiddenField ID="hdfEmployeeDeductionAccountCodeID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtEmployeeDeductionAccount" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <telerik:RadGrid ID="grdEmployeeInformation_EmployeeDeduction" runat="server" SkinID="HR_Grid_Without_Height_NoAddRow_WithShortCut"
                                OnPreRender="grdEmployeeInformation_EmployeeDeduction_PreRender" AllowMultiRowEdit="true"
                                Height="200px" TabIndex="46">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdEmployeeInformation_EmployeeDeduction_ToggleRowSelection"
                                                    AutoPostBack="True" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdEmployeeInformation_EmployeeDeduction_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                            NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Employee Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Employee"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Employee (Org. Lang.)"
                                            DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                    <Scrolling SaveScrollPosition="true" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                        <td colspan="4">
                            <telerik:RadGrid ID="grdEmployeeDeductionAccountInformation" runat="server" SkinID="HR_Grid_Without_Height_NoAddRow_WithShortCut"
                                OnPreRender="grdEmployeeDeductionAccountInformation_PreRender" AllowMultiRowEdit="true"
                                Height="200px" TabIndex="47">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdEmployeeDeductionAccountInformation_ToggleRowSelection"
                                                    AutoPostBack="True" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdEmployeeDeductionAccountInformation_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="EmployeeDeductionAccountDefinationID" UniqueName="EmployeeDeductionAccountDefinationID"
                                            DataType="System.Int32" Visible="false" NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Employee Deduction A/C Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Employee Deduction A/C"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Employee Deduction A/C (Org. Lang.)"
                                            DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                    <Scrolling SaveScrollPosition="true" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailEmployee_EmployeeDeduction" runat="server" Text="Get Detail"
                                CommandName="GetDetail" CssClass="Button" OnClick="btnGetDetailEmployee_EmployeeDeduction_Click"
                                TabIndex="48" />
                        </td>
                        <td colspan="4" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailEmployeeDeductionAccount" runat="server" Text="Get Detail"
                                CssClass="Button" OnClick="btnGetDetailEmployeeDeductionAccount_Click" CommandName="GetDetail"
                                TabIndex="49" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlEmployeeAttendance_PaySlip" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblSelectionTypeEmployee_EmployeeAttendance_PaySlip" runat="server"
                                Text="Selection type"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadComboBox ID="cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip" runat="server"
                                AutoPostBack="true" SkinID="HR_Combo_Max" OnSelectedIndexChanged="cmbSelectionTypeEmployee_EmployeeAttendance_PaySlip_SelectedIndexChanged"
                                TabIndex="50">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblEmployee_EmployeeAttendance_PaySlip" runat="server" Text="Employee"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeeCode_EmployeeAttendance_PaySlip"
                                TabIndex="51" AutoPostBack="true" AutoCompleteType="Disabled" runat="server"
                                OnTextChanged="txtEmployeeCode_EmployeeAttendance_PaySlip_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnEmployeeCode_EmployeeAttendance_PaySlip"
                                runat="server" ImageUrl="../Image/Component_Search.png" OnClick="imgbtnEmployeeCode_EmployeeAttendance_PaySlip_Click" />
                            <asp:HiddenField ID="hdfEmployeeID_EmployeeAttendance_PaySlip" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtEmployee_EmployeeAttendance_PaySlip" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8">
                            <telerik:RadGrid ID="grdEmployeeInformation_EmployeeAttendance_PaySlip" runat="server"
                                SkinID="HR_Grid_Without_Height_NoAddRow_WithShortCut" OnPreRender="grdEmployeeInformation_EmployeeAttendance_PaySlip_PreRender"
                                AllowMultiRowEdit="true" Height="200px" TabIndex="52">
                                <MasterTableView EditMode="InPlace">
                                    <Columns>
                                        <telerik:GridTemplateColumn UniqueName="Select" HeaderStyle-Width="50px" HeaderStyle-VerticalAlign="Middle"
                                            ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelectAll" runat="server" OnCheckedChanged="grdEmployeeInformation_EmployeeAttendance_PaySlip_ToggleRowSelection"
                                                    AutoPostBack="True" />
                                            </ItemTemplate>
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="headerChkbox" runat="server" OnCheckedChanged="grdEmployeeInformation_EmployeeAttendance_PaySlip_ToggleSelectedState"
                                                    AutoPostBack="True" />
                                            </HeaderTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" Visible="false"
                                            NumericType="Number" ReadOnly="true" />
                                        <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Employee Code"
                                            DataType="System.String" HeaderStyle-Width="150px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="Description" UniqueName="Description" HeaderText="Employee"
                                            DataType="System.String" HeaderStyle-Width="250px" ReadOnly="true" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn HeaderStyle-Width="250px" DataField="Description1" HeaderText="Employee (Org. Lang.)"
                                            DataType="System.String" ReadOnly="true" UniqueName="Description1" HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                                <ClientSettings>
                                    <Scrolling SaveScrollPosition="true" />
                                </ClientSettings>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="8" align="right" style="padding-right: 3%">
                            <asp:Button ID="btnGetDetailEmployee_EmployeeAttendance_PaySlip" runat="server" Text="Get Detail"
                                CommandName="GetDetail" CssClass="Button" OnClick="btnGetDetailEmployee_EmployeeAttendance_PaySlip_Click"
                                TabIndex="53" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlFromMonth" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                    <tr style="display: none;">
                        <td>
                            <asp:Label ID="lblForPeriod" runat="server" Text="For period" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtCalendarPeriodCode" TabIndex="54"
                                AutoPostBack="true" AutoCompleteType="Disabled" runat="server" OnTextChanged="txtCalendarPeriodCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton TabIndex="-1" ID="imgbtnCalendarPeriodCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnCalendarPeriodCode_Click" />
                            <asp:HiddenField ID="hdfCalendarPeriodID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCalendarPeriod" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>

                </table>
            </asp:Panel>
            <asp:Panel ID="pnlDisplayAsPerSalaryStructure" runat="server" Visible="false">
                <asp:CheckBox ID="chkDisplayAsPerSalaryStructure" runat="server" Text="Display salary as per salary structure"
                    TabIndex="55" />
            </asp:Panel>
            <asp:Panel ID="pnlIncludeZeroBalanceInformation" runat="server" Visible="false">
                <asp:CheckBox ID="chkIncludeZeroBalanceInformation" runat="server" Text="Include zero balance information"
                    TabIndex="56" />
            </asp:Panel>
            <asp:Panel ID="pnlIncludeSaleRelatedInfo" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:CheckBox ID="chkIncludeSaleRelatedInfo" runat="server" Text="Include sale related information"
                                TabIndex="56" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            <asp:Label ID="lblSaleRelatedInfo" runat="server" Text="**System will allow date range beyond financial year." />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlIncludePayslipdetail" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:CheckBox ID="chkIncludePayslip" runat="server" Text="Include pay slip detail"
                                TabIndex="56" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlEmployeeSalary" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblEmployeeSalary" runat="server" Text="Display only those employee having salary from" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtFromSalary" runat="server" SkinID="HR_Text_Mid" TabIndex="58"
                                EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadTextBox>
                            <asp:Label ID="lblTo" runat="server" Text="To" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtToSalary" runat="server" SkinID="HR_Text_Mid" TabIndex="59"
                                EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:Label ID="lblEmployeeSalaryHead" runat="server" Text="Display only those employee having salary head" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtESSalaryHeadCode" runat="server" SkinID="HR_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtESSalaryHeadCode_TextChanged" TabIndex="12"
                                AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnESSalaryHead" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnESSalaryHead_Click" TabIndex="-1" />
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtESSalaryHead" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfESSalaryHeadID" runat="server" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlExEmployeeInfo" runat="server" Visible="false">
                <asp:CheckBox ID="chkExEmployeeInfo" runat="server" Text="Display only Ex-employee information for last "
                    AutoPostBack="true" OnCheckedChanged="chkExEmployeeInfo_CheckedChanged" TabIndex="57" />
                <telerik:RadTextBox ID="txtMonth" runat="server" SkinID="HR_Text_For_Byte" TabIndex="58">
                </telerik:RadTextBox>
                <asp:Label ID="lblMonthText" runat="server" Text=" months">
                </asp:Label>
            </asp:Panel>
            <asp:Panel ID="pnlEmployeeProfile" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                        <td colspan="3">
                            <asp:CheckBox ID="chkQualificationAndTraningInformation" runat="server" Text="Include qualification & traning information"
                                TabIndex="57" />
                        </td>
                        <td colspan="3">
                            <asp:CheckBox ID="chkSalaryStructureIncrementInformation" runat="server" Text="Include salary structure & increment information"
                                TabIndex="58" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3">
                            <asp:CheckBox ID="chkExpenrianceDocumentInformation" runat="server" Text="Include expenriance & document information"
                                TabIndex="59" />
                        </td>
                        <td colspan="3">
                            <asp:CheckBox ID="chkEmployeeAssignmentFamilyInformation" runat="server" Text="Include employee assignment & family information"
                                TabIndex="60" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlMonth" runat="server" Visible="false">
                <table class="PanelTable_1">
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
                            <asp:Label ID="lblMonth" runat="server" Text="Month :" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="HR_Combo_Without_Width" ID="cmbMonth" runat="server" TabIndex="9" Width="150px"
                                HighlightTemplatedItems="true">
                                <ItemTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:CheckBox ID="chkSelectMonth" runat="server" AutoPostBack="false" Text='<%# Eval("Name")%>' Visible="false" />
                                            </td>
                                            <td>
                                                <asp:Label ID="Label2" runat="server" Text='<%# Eval("Name")%>'></asp:Label>
                                                <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Month")%>' Visible="false"></asp:Label>
                                                <asp:Label ID="lblYear" runat="server" Text='<%# Eval("Year")%>' Visible="false"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlIndividualPages" runat="server" Visible="false">
                <asp:CheckBox ID="chkIndividualPages" runat="server" Text="Individual pages" TabIndex="59" />
            </asp:Panel>
            <asp:Panel ID="pnlDisplayOnlyAsymmetrical" runat="server" Visible="false">
                <asp:CheckBox ID="chkDisplayOnlyAsymmetrical" runat="server" Text="Display only asymmetrical"
                    TabIndex="60" AutoPostBack="true" OnCheckedChanged="chkDisplayOnlyAsymmetrical_OnCheckedChanged" />
                <asp:RadioButton ID="optLeaveType" runat="server" GroupName="LeaveType" Text="Leave type"
                    AutoPostBack="true" TextAlign="Right" TabIndex="29" Checked="true"
                    OnCheckedChanged="optLeaveType_CheckedChanged" />
                <telerik:RadComboBox ID="cmbAsymmetricAttendanceType" runat="server" Skin="HRSkin"
                    EnableEmbeddedSkins="false" onfocus="SetFocusOnError_Combo(this)" TabIndex="60"
                    Enabled="false" Width="200px">
                </telerik:RadComboBox>
                <asp:RadioButton ID="optTimeInTimeOut" runat="server" GroupName="LeaveType" Text="Time in/Time out"
                    AutoPostBack="true" TextAlign="Right" TabIndex="29" OnCheckedChanged="optLeaveType_CheckedChanged" />
                <telerik:RadComboBox ID="cmbTimeInTimeOut" runat="server" Skin="HRSkin" EnableEmbeddedSkins="false"
                    onfocus="SetFocusOnError_Combo(this)" TabIndex="60" Width="200px" Enabled="false">
                </telerik:RadComboBox>
            </asp:Panel>
        </div>

        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            OnClick="btnPrint_Click" Width="45px" CommandName="Print" TabIndex="61" ValidationGroup="SavingValidation" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            OnClick="btnClear_Click" Width="45px" CommandName="Clear" TabIndex="62" />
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
            <asp:RequiredFieldValidator ID="rqfvReport" runat="server" ControlToValidate="cmbReport"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvReportType" runat="server" ControlToValidate="cmbReportType"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvEmployeeCode_EmployeeEarning" runat="server"
                Enabled="false" ControlToValidate="txtEmployeeCode_EmployeeEarning" Display="None"
                ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvEmployeeEarningAccountCode" runat="server" ControlToValidate="txtEmployeeEarningAccountCode"
                Enabled="false" Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvEmployeeCode_EmployeeDeduction" runat="server"
                Enabled="false" ControlToValidate="txtEmployeeCode_EmployeeDeduction" Display="None"
                ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvEmployeeDeductionAccountCode" runat="server"
                ControlToValidate="txtEmployeeDeductionAccountCode" Enabled="false" Display="None"
                ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvAccountGroup" runat="server" Enabled="false"
                ControlToValidate="txtGeneralLedgerAccountCode" Display="None" ErrorMessage="*"
                SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvEmployeeCode_EmployeeAttendance_PaySlip" runat="server"
                Enabled="false" ControlToValidate="txtEmployeeCode_EmployeeAttendance_PaySlip"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvEmployeeCode_EmployeeLeaveStatement" runat="server"
                Enabled="false" ControlToValidate="txtEmployeeCode_EmployeeLeaveStatement" Display="None"
                ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvLeaveDate" runat="server" Enabled="false" ControlToValidate="dtpLeaveDate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvIdentificationCode" runat="server" Enabled="false"
                ControlToValidate="txtIdentificationCode" Display="None" ErrorMessage="*" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvPayScale" runat="server" Enabled="false" ControlToValidate="txtPayScaleCodeWithSelectionType"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvFromMonth" runat="server" Enabled="false" ControlToValidate="txtCalendarPeriodCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvAsOnDate" runat="server" Enabled="false" ControlToValidate="dtpAsOnDate"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <%--<asp:CompareValidator ID="cvFromToDate" runat="server" ErrorMessage="" ControlToValidate="txtEndingDate"
            ControlToCompare="txtStartingDate" Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation"
            Operator="GreaterThanEqual"></asp:CompareValidator>--%>
            <asp:RequiredFieldValidator ID="rqfvChartOfAccount" runat="server" ControlToValidate="txtChartOfAccountCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvExEmployeeInfo" runat="server" Enabled="false"
                ControlToValidate="txtMonth" Display="None" ErrorMessage="*" SetFocusOnError="True"
                ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvcmbMonth" runat="server" Enabled="false" ControlToValidate="cmbMonth"
                Display="None" ErrorMessage="Please Select Month." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
        </asp:Panel>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
    </form>
</body>
</html>

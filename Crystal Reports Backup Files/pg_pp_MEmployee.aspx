<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_pp_MEmployee.aspx.cs"
    Inherits="DentaSoft.ProductionPlanning.pg_pp_MEmployee" Theme="MetaCubeSkin"
    StylesheetTheme="HRSkin" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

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


            function Open_Employee_ShiftMpping(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("HR1/pg_hr_MEmployeeShiftMapping.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description="
                    + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Open_EmployeeReplacement");
                ClientShow(oWnd);
            }

            function Open_Employee_SalaryDetail(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("HR/pg_hr_MEmployee_SalaryDetail.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description="
                    + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Open_EmployeeReplacement");
                ClientShow(oWnd);
            }
            //**\\
            function Open_MEmployee_Assets_Information(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_pp_MEmployee_Assets_Information.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description="
                    + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Open_EmployeeReplacement");
                ClientShow(oWnd);
            }
            //**\\
            function Open_Employee_Increment(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("HR1/pg_hr_MEmployeeIncrement.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description="
                    + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Open_EmployeeReplacement");
                ClientShow(oWnd);
            }

            function Open_PP_TDocuments(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID, varPageNameForUploadFiles, varPageID) {
                var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MCustomer_Documents.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID + "&PageNameForUploadFiles=" + varPageNameForUploadFiles + "&PageID=" + varPageID, "rdWinLinkPage");
                oWnd.Center();
                ClientShow(oWnd);
            }
            function Open_EmployeeAttendance(varEmployeeID, varFormDate, varToDate, varEmployeecode, varEmployee) {
                var oWnd = GetRadWindow().get_windowManager().open("ProductionPlanning/pg_pp_MEmployee_Attendance.aspx?EmployeeID=" + varEmployeeID + "&FromDate=" + varFormDate + "&ToDate=" + varToDate + "&EmployeeCode=" + varEmployeecode + "&Employee=" + varEmployee, "rdWinLinkPage1");
                ClientShow(oWnd);
            }

            function Open_Employee_ShiftMpping(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("HR1/pg_hr_MEmployeeShiftMapping.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description="
                    + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Open_EmployeeReplacement");
                ClientShow(oWnd);
            }

            //rupesh
            function Open_Common_AddAdditionalInformationUser(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("HR1/pg_hr_MEmployee_AddAdditionalInformation.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&SSCID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage");
                ClientShow(oWnd);
            }



            function functionx(evt) {
                debugger;
                if (evt.charCode > 31 && (evt.charCode < 48 || evt.charCode > 57)) {
                    //alert("Allow Only Numbers"); debugger;
                    return false;
                }
            }

            function checkdoublequotes(txt) {
                if ((document.getElementById('txtPresentAddress1_text').value.indexOf('\"') != -1) || (document.getElementById('txtPresentAddress1_text').value.indexOf('\'') != -1)) {
                    alert("Double Quotes and Single Quotes is not allowed");
                    document.getElementById("txtPresentAddress1_text").focus();
                    document.getElementById('txtPresentAddress1_text').value = '';
                }
                if ((document.getElementById('txtPresentAddress2_text').value.indexOf('\"') != -1) || (document.getElementById('txtPresentAddress2_text').value.indexOf('\'') != -1)) {
                    alert("Double Quotes and Single Quotes is not allowed");
                    document.getElementById("txtPresentAddress2_text").focus();
                    document.getElementById('txtPresentAddress2_text').value = '';
                }
                if ((document.getElementById('txtPerm_Address1_text').value.indexOf('\"') != -1) || (document.getElementById('txtPerm_Address1_text').value.indexOf('\'') != -1)) {
                    alert("Double Quotes and Single Quotes is not allowed");
                    document.getElementById("txtPerm_Address1_text").focus();
                    document.getElementById('txtPerm_Address1_text').value = '';
                }
                if ((document.getElementById('txtPerm_Address2_text').value.indexOf('\"') != -1) || (document.getElementById('txtPerm_Address2_text').value.indexOf('\'') != -1)) {
                    alert("Double Quotes and Single Quotes is not allowed");
                    document.getElementById("txtPerm_Address2_text").focus();
                    document.getElementById('txtPerm_Address2_text').value = '';
                }
            };


            //function Open_EmployeeAccountRoleDefinition() {
            //    var oWnd = radopen("../ProductionPlanning/pg_hr_TEmployee_AccountRole_Definition.aspx?EmployeeID=" + varEmployeeID + "&EmployeeAccountDefinationID=" + 0 + "&Code=" + varEmployeeCode + "&Description=" + varEmployee, "RadWindow1");
            //    oWnd.Center();
            //}
            function Open_EmployeeAccountRoleDefinition(varEmployeeID, varEmployeeCode, varEmployee, varEmployeeCategoryID) {
                var oWnd = GetRadWindow().get_windowManager().open("HR1/pg_hr_TEmployee_AccountRole_Definition.aspx?EmployeeID=" + varEmployeeID + "&EmployeeAccountDefinationID=" + 0 + "&Code=" + varEmployeeCode + "&Description=" + varEmployee + "&EmployeeCategoryID=" + varEmployeeCategoryID, "rdWinLinkPage1");
                ClientShow(oWnd);
            }

            function Open_Employee_OUMpping(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("HR1/pg_HR_MEmployeeOUMapping.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Open_EmployeeReplacement");
                ClientShow(oWnd);
            }

            //cost center
            function Open_Employee_CostCenterMpping(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("HR1/pg_HR_MEmployeeCostCenterMapping.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Open_EmployeeReplacement");
                ClientShow(oWnd);
            }


            function Open_Employee_DesignationMpping(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("HR1/pg_HR_MEmployeeDesignationmapping.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Open_EmployeeReplacement");
                ClientShow(oWnd);
            }

            function Open_Employee_Rejoin(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("HR1/pg_HR_MEmployeeRejoin.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Open_EmployeeReplacement");
                ClientShow(oWnd);
            }

            function Open_Employee_DepartmentMpping(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("HR1/pg_hr_MEmployeeDepartmentMapping.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Open_EmployeeReplacement");
                ClientShow(oWnd);
            }


            function Open_EmployeeTransfer(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
         
                    var oWnd = GetRadWindow().get_windowManager().open("HR1/pg_hr_MEmployeeTransfer.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Open_EmployeeReplacement");
                    ClientShow(oWnd);
                
                
            }

            function Open_EmployeeTransferAlert() {
                alert('Deactivate employee cannot be transfer.');
            }

            function ClickConfirmation(BTN) {
                return confirm("Before proceeding kindly check all details of the employee are proper and saved, are you sure to continue ?");
            }

            function Open_Employee_PerformanceBonus(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID, varPerformanceBonusAmout) {
                var oWnd = GetRadWindow().get_windowManager().open("HR1/pg_hr_MEmployeePerformanceBonus.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description="
                    + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID + "&PerformanceBonusAmout=" + varPerformanceBonusAmout, "rdWinLinkPage_Open_EmployeeReplacement");
                ClientShow(oWnd);
            }
            function pg_PP_MEmployee_Configuration(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_PP_MEmployee_Configuration.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Open_EmployeeReplacement");
                ClientShow(oWnd);
            }

            function pg_PP_MEmployee_Leave(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_PP_MEmployee_Leave.aspx?ModuleID=" + varModuleID + "&Code=" + varCode + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Open_EmployeeReplacement");
                ClientShow(oWnd);
            }

            function pg_PP_MEmployee_IncentiveMapping(varModuleID, varCode, varDescription, varModuleSoftwareSubcomponentID) {
                var oWnd = GetRadWindow().get_windowManager().open("LinkForms/pg_HR_MEmployee_IncentiveTemplate_Mapping.aspx?ModuleID=" + varModuleID + "&Code=" + varCode  + "&Description=" + varDescription + "&ModuleSoftwareSubcomponentID=" + varModuleSoftwareSubcomponentID, "rdWinLinkPage_Open_EmployeeReplacement");
                ClientShow(oWnd);
            }

        </script>
        <style type="text/css">
            .underline {
                font-weight: bold;
            }
        </style>
    </telerik:RadScriptBlock>
</head>
<body>
    <form id="frmMEmployeePersonalInformation" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            ClientEvents-OnRequestStart="centerLoadingPanel" ClientEvents-OnResponseEnd="OnResponseEnd"
            DefaultLoadingPanelID="RadAjaxLoadingPanel1" OnAjaxRequest="ajxmngr_AjaxRequest">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="txtCostCenterCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenterCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenter" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCostCenterID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCostCenter">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenterCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenter" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCostCenterID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <%--<telerik:AjaxSetting AjaxControlID="txtCostCenterCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenterCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenter" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCostCenterID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnCostCenter">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenterCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenter" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCostCenterID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="txtUserCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtUserCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfUserID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUserDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdDepartment">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAddressInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAddressInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdContactInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdContactInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSubCategory1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSubCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossSalary" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmblocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProcessLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPFno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUANno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalaryType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEmployeeWorkinghr" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAccountNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalaryBaseOn" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbExtraWorkApplicablefor" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail_top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnRefresh_top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSubCategory1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSubCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossSalary" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmblocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProcessLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPFno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUANno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalaryType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEmployeeWorkinghr" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAccountNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalaryBaseOn" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbExtraWorkApplicablefor" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail_top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="cmbSearchEmployees">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossSalary" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmblocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProcessLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPFno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUANno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalaryType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEmployeeWorkinghr" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAccountNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalaryBaseOn" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbExtraWorkApplicablefor" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtContactPerson" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblPerformanceBonusAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPerformanceBonusAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkPerformanceBonusApplicable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReasonForSeparation_text" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkDiwaliBonusApplicable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkLeaveEncashmentApplicable" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="chkIsLeaveApplicable" UpdatePanelRenderMode="Inline" />
                        

                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnSearch_top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtContactPerson" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblPerformanceBonusAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPerformanceBonusAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkPerformanceBonusApplicable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkDiwaliBonusApplicable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkLeaveEncashmentApplicable" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="chkIsLeaveApplicable" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossSalary" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmblocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProcessLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPFno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUANno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalaryType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEmployeeWorkinghr" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAccountNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalaryBaseOn" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbExtraWorkApplicablefor" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblPerformanceBonusAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPerformanceBonusAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkPerformanceBonusApplicable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSubCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbQualification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkDiwaliBonusApplicable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkLeaveEncashmentApplicable" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="chkIsLeaveApplicable" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnSave_top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossSalary" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmblocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProcessLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPFno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUANno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalaryType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEmployeeWorkinghr" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAccountNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalaryBaseOn" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbExtraWorkApplicablefor" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblPerformanceBonusAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPerformanceBonusAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkPerformanceBonusApplicable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSubCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbQualification" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkDiwaliBonusApplicable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkLeaveEncashmentApplicable" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="chkIsLeaveApplicable" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnsendmail">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnsendmail_top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnsendwelcome_msg">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnsendwelcome_msg_top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail_top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnDelete_top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail_top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossSalary" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmblocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProcessLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPFno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUANno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalaryType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEmployeeWorkinghr" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAccountNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalaryBaseOn" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbExtraWorkApplicablefor" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblPerformanceBonusAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPerformanceBonusAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkPerformanceBonusApplicable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkDiwaliBonusApplicable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkLeaveEncashmentApplicable" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="chkIsLeaveApplicable" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear_top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossSalary" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmblocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProcessLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPFno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUANno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalaryType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEmployeeWorkinghr" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAccountNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalaryBaseOn" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbExtraWorkApplicablefor" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnsendmail_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblPerformanceBonusAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPerformanceBonusAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkPerformanceBonusApplicable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkDiwaliBonusApplicable" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkLeaveEncashmentApplicable" UpdatePanelRenderMode="Inline" />
                         <telerik:AjaxUpdatedControl ControlID="chkIsLeaveApplicable" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext_top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="lnkbtnGo_top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="ChkOptforPF">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPFno" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="fuBtnpath">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnSave_top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="fuBtnpath1">
                    <UpdatedControls>
                        <%--  --%>
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnSave" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="btnSave_top" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="ChkOptforESIC">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtESICno" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDesignation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnDesignation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeetype">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployeetype">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtReasonForSeparation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnReasonForSeparation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkAuthorizeRedoProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="chkAuthorizeRequery" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtGrossSalary" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmblocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbProcessLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPFno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUANno" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalaryType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpEmployeeWorkinghr" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtBankName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAccountNo" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSalaryBaseOn" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbExtraWorkApplicablefor" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />

                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlDepartment" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiShowImage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument1" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rbiScanDocument" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="rdtabPersonalInfomation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="rbimgEmployeePhoto">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rbimgEmployeePhoto" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtShiftCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtShiftCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtShift" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfShiftID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnShiftCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtShiftCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtShift" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfShiftID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkAttendanceBasedonShift">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtShiftCode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtLocationCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtLocationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfLocationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnLocationCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtLocationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfLocationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRptngMangEMPCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfRptngMangEMPID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRptngMangEMPCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRptngMangEMP" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnRptngMangEMP">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfRptngMangEMPID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRptngMangEMPCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRptngMangEMP" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="txtIsHRManagerCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfIsHRManagerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIsHRManagerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIsHRManager" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnIsHRManager">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfIsHRManagerID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIsHRManagerCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtIsHRManager" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnBankCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtBankName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtBankName">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtBankName" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfBankID" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkIsLeft">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtReasonForSeparation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnReasonForSeparation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReasonForSeparationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReasonForSeparationdescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblReasonForSeparation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="dtpDateOfSeparation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblDateOfSeparation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="txtOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnOrganizationUnitCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnitCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtOrganizationUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfOrganizationUnitID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlEmergency" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbState">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCity" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbWorkState">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbWorkCity" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbDepartment">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbCurrentProcess" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbCategory">
                    <UpdatedControls>
             <%--           <telerik:AjaxUpdatedControl ControlID="cmbSubCategory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbSubCategory1" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbSubCategory">
                    <UpdatedControls>
                        <%--<telerik:AjaxUpdatedControl ControlID="cmbSubCategory1" UpdatePanelRenderMode="Inline" />--%>
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbNumberingType">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbNumberingType" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="lblEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imgbtnEmployeeCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEmployeeCode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>


                <telerik:AjaxSetting AjaxControlID="txtRecord_top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRecord">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkPerformanceBonusApplicable">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblPerformanceBonusAmt" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtPerformanceBonusAmt" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtOfficialemailid">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtOfficialemailid" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtPersonalemailid">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtPersonalemailid" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

                <telerik:AjaxSetting AjaxControlID="txtRegionalHeadCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfRegionalHeadID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRegionalHeadCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRegionalHeadDescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imglnkRegionalHeadCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfRegionalHeadID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRegionalHeadCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRegionalHeadDescription" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>

               <%-- <telerik:AjaxSetting AjaxControlID="cmbSubCategory1">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="hdfRegionalHeadID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRegionalHeadCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRegionalHeadDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="imglnkRegionalHeadCode" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>--%>

            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="EMPLOYEE" SkinID="ScreenInformation"
                        CssClass="Screen_HeaderInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                    <img alt="" src="../Image/HR_Screen_Help.gif" />
                </td>
            </tr>
        </table>

        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton_top" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious_top" runat="server" OnClick="lnkbtnPrevious_Click" TabIndex="149"
                            Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord_top" runat="server" SkinID="HR_Tiny_TextBox_For_RecordCount" OnTextChanged="txtRecord_top_TextChanged"
                            DataType="System.Int32" TabIndex="150">
                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label45" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord_top" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext_top" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next" TabIndex="151"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo_top" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" TabIndex="152"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton_top" runat="server">
                        <asp:Button ID="btnsendwelcome_msg_top" runat="server" Text="Send Welcome Message " CssClass="Operation_Button" Width="140px"
                            ValidationGroup="SavingValidation" OnClick="btnsendwelcome_msg_Click" CommandName="Delete1" Enabled="false"
                            TabIndex="96" />
                        <asp:Button ID="btnsendmail_top" runat="server" Text="Send Mail" CssClass="Operation_Button" Width="65px"
                            ValidationGroup="SavingValidation" OnClick="btnsendmail_Click" CommandName="Delete1" Enabled="false"
                            TabIndex="96" />
                        <asp:Button ID="btnSave_top" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="96" />
                        <asp:Button ID="btnSearch_top" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="97" />
                        <asp:Button ID="btnClear_top" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="98" />
                        <asp:Button ID="btnDelete_top" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" TabIndex="99" Visible="false" />
                        <asp:Button ID="btnRefresh_top" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="100" />
                        <asp:Button ID="btnLanguage_top" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="101" />
                    </asp:Panel>
                </td>
            </tr>
        </table>

        <div class="Control_Holder_Head">
            <div class="Control_Holder">
                <telerik:RadTabStrip ID="rdtabPersonalInfomation" runat="server" MultiPageID="rdmulpagePersonalInfomation"
                    SkinID="HR_RadTabStrip" SelectedIndex="0">
                    <Tabs>
                        <telerik:RadTab Text="Basic Information" PageViewID="pgvBasicInformation" TabIndex="1">
                        </telerik:RadTab>
                        <telerik:RadTab Text="HR Information" PageViewID="pgvHRInformation" TabIndex="26">
                        </telerik:RadTab>
                        <telerik:RadTab Text="Address Information" PageViewID="pgvAddressClass" TabIndex="22">
                        </telerik:RadTab>
                        <telerik:RadTab Text="Contact Information" PageViewID="pgvContactClass" TabIndex="25">
                        </telerik:RadTab>
                        <telerik:RadTab Text="About Employee" PageViewID="pgvAboutEmployee" TabIndex="25">
                        </telerik:RadTab>
                    </Tabs>
                </telerik:RadTabStrip>
                <telerik:RadMultiPage ID="rdmulpagePersonalInfomation" runat="server" SelectedIndex="0"
                    SkinID="HR_MultiPage" Height="475px">
                    <telerik:RadPageView ID="pgvBasicInformation" runat="server" SkinID="HR_RadPageView_Without_Border">
                        <div class="Control_Holder_Head">
                            <div class="Control_Holder">
                                <table class="PanelTable" border="0">
                                    <tr>
                                        <td class="TD1"></td>
                                        <td class="TD2"></td>
                                        <td class="TD3"></td>
                                        <td class="TD4"></td>
                                        <td class="TD5"></td>
                                        <td class="TD6"></td>
                                    </tr>

                                    <tr>

                                        <td>
                                            <asp:Label ID="lblSearchEmployee" runat="server" Text="Search Employee" Style="color: seagreen; font-weight: bold; font-size: 15px; font-style: italic; text-decoration-color: brown; text-orientation: mixed;"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox ID="cmbSearchEmployees" SkinID="HR_Combo_Without_Width" runat="server" Width="240px" AutoPostBack="true"
                                                DropDownWidth="350px" Height="190px" TabIndex="1" HighlightTemplatedItems="true"
                                                MarkFirstMatch="true" Filter="Contains"
                                                OnSelectedIndexChanged="cmbSearchEmployees_SelectedIndexChanged" ToolTip="Select Employee code and tab to Search">
                                                <ItemTemplate>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblSearchEmployeeDescription" Style="color: darkblue; font-size: 12PX;" runat="server" Text='<%# Eval("Description")%>' />
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblSearchEmployeeDescriptionCode" runat="server" Text='<%# Eval("Code")%>' Visible="false"></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblEmployeeName" runat="server" Text='<%# Eval("EmployeeName")%>' Visible="false"></asp:Label>
                                                            </td>

                                                        </tr>
                                                    </table>
                                                </ItemTemplate>
                                            </telerik:RadComboBox>
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkIsDeactivate" runat="server" Text="Deactivate" TabIndex="2" />
                                        </td>

                                        <td>
                                            <asp:Label ID="lblIsTransfer" runat="server" Text="" Style="font-weight: bold; color: seagreen;"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkISTransfer" runat="server" Text="Is Transfer" Visible="false" Enabled="false"
                                                TabIndex="-1"></asp:CheckBox>
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkISTransferred" runat="server" Text="Is Transferred" Enabled="false"
                                                TabIndex="-1" Visible="false"></asp:CheckBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblNumberingType" runat="server" Text="Numbering type" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox ID="cmbNumberingType" HighlightTemplatedItems="true" SkinID="HR_Combo"
                                                TabIndex="3" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbNumberingType_SelectedIndexChanged">
                                                <%--<HeaderTemplate>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                            </td>
                                                            <td>
                                                                <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                                <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%# Eval("EffectiveFrom")%>'
                                                                    Visible="false"></asp:Label>
                                                                <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("EffectiveTo")%>' Visible="false"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </ItemTemplate>--%>
                                            </telerik:RadComboBox>
                                            <%--<asp:HiddenField ID="hdfEffectiveFrom" runat="server" />
                                            <asp:HiddenField ID="hdfEffectiveTo" runat="server" />--%>
                                        </td>
                                    </tr>
                                    <tr>

                                        <%--<td>
                                            <asp:Label ID="lblIsTransfer" runat="server" Text="Is Transfered"></asp:Label>
                                        </td>--%>
                                        <td>
                                            <asp:Label ID="lblCategory" runat="server" Text="Type" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <%--<telerik:RadComboBox SkinID="HR_Combo" ID="cmbCategory" runat="server" TabIndex="4" OnSelectedIndexChanged="cmbCategory_SelectedIndexChanged" AutoPostBack="true">
                                            </telerik:RadComboBox>--%>

                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbCategory" runat="server" TabIndex="4">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblSubCategory" runat="server" Text="Category" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <%--OnSelectedIndexChanged="cmbSubCategory_SelectedIndexChanged" AutoPostBack="true"--%>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbSubCategory" runat="server" TabIndex="5" >
                                            </telerik:RadComboBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblSubCategory1ID" runat="server" Text="Sub Category" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbSubCategory1" runat="server" TabIndex="6" OnSelectedIndexChanged="cmbSubCategory1_SelectedIndexChanged" AutoPostBack="true">
                                            </telerik:RadComboBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblEmployeeCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeeCode" runat="server" AutoCompleteType="Disabled"
                                                TabIndex="6">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnEmployeeCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnEmployeeCode_click" TabIndex="-1" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblEmployeedescription" runat="server" Text="Employee" SkinID="RequiredAndUniqueField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeeName" runat="server" AutoCompleteType="Disabled"
                                                TabIndex="7" placeholder="First Name" ToolTip="First Name">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtMiddleName" runat="server" AutoCompleteType="Disabled"
                                                TabIndex="8" Width="135px" placeholder="Middle Name" ToolTip="Middle Name">
                                            </telerik:RadTextBox>
                                        </td>

                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtLastName" runat="server" AutoCompleteType="Disabled"
                                                TabIndex="9" Width="135px" placeholder="Last Name" ToolTip="Last Name">
                                            </telerik:RadTextBox>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblGender" runat="server" Text="Gender" SkinID="RequiredAndUniqueField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbGender" runat="server" TabIndex="10">
                                            </telerik:RadComboBox>
                                            <%--  <asp:RequiredFieldValidator ID="rqfvgender" runat="server" ControlToValidate="cmbGender"
                                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblDateOfBirth" runat="server" Text="Date of birth" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadDatePicker SkinID="HR_DTP" ID="dtpDateOfBirth" runat="server" TabIndex="11">
                                            </telerik:RadDatePicker>
                                            <%--  <asp:RequiredFieldValidator ID="rqfvDOB" runat="server" ControlToValidate="dtpDateOfBirth"
                                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblMaritalStatus" runat="server" Text="Marital status" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbMaritalStatus" runat="server" TabIndex="12">
                                            </telerik:RadComboBox>
                                            <%--  <asp:RequiredFieldValidator ID="rqfvMaritalStatus" runat="server" ControlToValidate="cmbMaritalStatus"
                                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblnationality" runat="server" Text="Nationality"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbnationality" runat="server" TabIndex="13">
                                            </telerik:RadComboBox>
                                            <%-- <asp:RequiredFieldValidator ID="rqfvnationality" runat="server" ControlToValidate="cmbnationality"
                                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblReligion" runat="server" Text="Religion" TabIndex="-1"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbReligion" runat="server" TabIndex="14">
                                            </telerik:RadComboBox>
                                            <%--  <asp:RequiredFieldValidator ID="rqfvReligion" runat="server" ControlToValidate="cmbReligion"
                                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblDateOfJoin" runat="server" Text="Date of join" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadDatePicker SkinID="HR_DTP" ID="dtpDateOfJoin" runat="server" TabIndex="15">
                                            </telerik:RadDatePicker>
                                            <%--  <asp:RequiredFieldValidator ID="rqfvDOJ" runat="server" ControlToValidate="dtpDateOfJoin"
                                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblRefEntryNumber" runat="server" Text="Appli. reference no."></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtRefEntryNumber" runat="server" SkinID="HR_Text_Mid"
                                                TabIndex="16">
                                            </telerik:RadTextBox>
                                        </td>
                                        <%--  <td>
                                            <asp:Label ID="lblProbationPeriod" runat="server" Text="Probation period"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtProbationPeriodUnit" runat="server" SkinID="HR_Tiny_TextBox"
                                                MinValue="0" NumberFormat-DecimalDigits="0" EnabledStyle-HorizontalAlign="Right"
                                                TabIndex="11">
                                            </telerik:RadNumericTextBox>
                                            <telerik:RadComboBox ID="cmbDurationTypeID" runat="server" SkinID="HR_Combo_Mid"
                                                TabIndex="12">
                                            </telerik:RadComboBox>
                                        </td>--%>
                                        <td>
                                            <asp:Label ID="Label3" runat="server" Text="Process location"></asp:Label>
                                        </td>

                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbProcessLocation" runat="server" TabIndex="17">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblQualifation" runat="server" Text="Qualification" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbQualification" runat="server" TabIndex="18">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td style="display: none">
                                            <telerik:RadTextBox SkinID="HR_Text_Withoutwidth" Width="70px" ID="txtLocationCode"
                                                runat="server" AutoPostBack="true" TabIndex="18" OnTextChanged="txtLocationCode_TextChanged">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnLocation" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnLocation_click" TabIndex="-1" />
                                            <asp:HiddenField ID="hdfLocationID" runat="server" />
                                            <telerik:RadTextBox SkinID="HR_Text_ReadOnly_Without_Width" Width="105px" ID="txtLocation"
                                                runat="server" AutoCompleteType="Disabled" TabIndex="-1">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="display: none">
                                            <asp:Label ID="Label33" runat="server" Text="Attendance Based on Shift"></asp:Label>
                                        </td>
                                        <td style="display: none">
                                            <asp:CheckBox ID="chkAttendanceBasedonShift" Enabled="false" runat="server" TabIndex="18" AutoPostBack="true" />
                                        </td>
                                        <%--  <td>
                                            <asp:Label ID="lblShiftCode" runat="server" Text="Shift" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtShiftCode" runat="server" AutoPostBack="true"
                                                TabIndex="14" OnTextChanged="txtShiftCode_TextChanged">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnShiftCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnShiftCode_click" TabIndex="-1" />
                                            <asp:HiddenField ID="hdfShiftID" runat="server" />
                                        </td>--%>

                                        <td>
                                            <asp:Label ID="lblshift" runat="server" Text="Shift" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbShift" runat="server" TabIndex="19">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblWorkstate" runat="server" Text="Work State" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbWorkState" runat="server" TabIndex="20"
                                                AutoPostBack="true" OnSelectedIndexChanged="cmbWorkState_SelectedIndexChanged">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblWorkCity" runat="server" Text="Work City" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbWorkCity" runat="server" TabIndex="21">
                                            </telerik:RadComboBox>
                                        </td>
                                        <%--<td colspan="2">
                                            <telerik:RadTextBox SkinID="HR_Text_ReadOnly" ID="txtShift" runat="server" AutoCompleteType="Disabled"
                                                TabIndex="-1">
                                            </telerik:RadTextBox>
                                        </td>--%>
                                    </tr>
                                    <%--<tr>
                                    <td>
                                        <asp:Label ID="lblDepartmentCode" runat="server" Text="Department" SkinID="RequiredField"></asp:Label>
                                    </td>
                                    <td>
                                        <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtDepartmentCode" runat="server"
                                            AutoPostBack="true" TabIndex="12" OnTextChanged="txtDepartmentCode_TextChanged">
                                        </telerik:RadTextBox>
                                        <asp:ImageButton ID="imgbtnDepartmentCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                            OnClick="imgbtnDepartmentCode_click" TabIndex="-1" />
                                        <asp:HiddenField ID="hdfDepartmentID" runat="server" />
                                        <asp:RequiredFieldValidator ID="rqfvDepartmentCode" runat="server" ControlToValidate="txtDepartmentCode"
                                            Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                                    </td>
                                    <td colspan="2">
                                        <telerik:RadTextBox SkinID="HR_Text_ReadOnly" ID="txtDepartment" runat="server"
                                            AutoCompleteType="Disabled" TabIndex="-1">
                                        </telerik:RadTextBox>
                                    </td>
                                    <td colspan="2">
                                    </td>
                                </tr>--%>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblDepartment" runat="server" Text="Department" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbDepartment" runat="server" TabIndex="22"
                                                AutoPostBack="true" OnSelectedIndexChanged="cmbDepartment_SelectedIndexChanged">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblCurrentProcess" runat="server" Text="Current Process" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbCurrentProcess" runat="server" TabIndex="23">
                                            </telerik:RadComboBox>
                                        </td>




                                        <%-- <td>
                                            <asp:Label ID="lblConfirmationDate" runat="server" Text="Confirmation date"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadDatePicker SkinID="HR_DTP" ID="dtpConfirmationDate" runat="server"
                                                TabIndex="17">
                                            </telerik:RadDatePicker>
                                        </td>--%>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblOrganizationUnitCode" runat="server" Text="Org. unit" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtOrganizationUnitCode" runat="server"
                                                TabIndex="24" AutoPostBack="true" OnTextChanged="txtOrganizationUnitCode_TextChanged"
                                                AutoCompleteType="Disabled">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnOrganizationUnitCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnOrganizationUnitCode_Click" TabIndex="-1" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtOrganizationUnit" runat="server" SkinID="HR_Text_ReadOnly"
                                                AutoCompleteType="Disabled" TabIndex="-1">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfOrganizationUnitID" runat="server" />
                                            <asp:HiddenField ID="hdfOUCalendarStartingDate" runat="server" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkAuthorizeRedoProcess" runat="server" Text="Authorize Redo Process"
                                                AutoPostBack="true" Font-Italic="true" TabIndex="25"></asp:CheckBox>
                                        </td>
                                        <td colspan="2">
                                            <asp:CheckBox ID="chkAuthorizeRequery" runat="server" Text="Authorize Re-query"
                                                AutoPostBack="true" Font-Italic="true" TabIndex="26"></asp:CheckBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblDesignation" runat="server" Text="Designation" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtDesignation" runat="server" OnTextChanged="txtDesignation_TextChanged"
                                                AutoPostBack="true" AutoCompleteType="Disabled" TabIndex="27">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnDesignation" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnDesignation_click" TabIndex="-1" />
                                            <asp:HiddenField ID="hdfDesignationID" runat="server" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox SkinID="HR_Text_ReadOnly" ID="txtDesignationdescription" runat="server"
                                                AutoCompleteType="Disabled" TabIndex="-1">
                                            </telerik:RadTextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblActualConfirmationDate" runat="server" Text="Actual confirm. dt."></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadDatePicker SkinID="HR_DTP" ID="dtpActualConfirmationDate" runat="server"
                                                TabIndex="28">
                                            </telerik:RadDatePicker>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblOfficialemailid" runat="server" Text="Official email-id"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtOfficialemailid" runat="server"
                                                TabIndex="29" AutoPostBack="true" OnTextChanged="txtOfficialemailid_TextChanged">
                                            </telerik:RadTextBox>
                                            <asp:RegularExpressionValidator ID="revOfficialemailid" runat="server" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                                ControlToValidate="txtOfficialemailid" Display="None" SetFocusOnError="True"
                                                ValidationGroup="SavingValidation" ErrorMessage="*"></asp:RegularExpressionValidator>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblPersonalemailid" runat="server" Text="Personal email-id"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtPersonalemailid" runat="server"
                                                AutoCompleteType="Disabled" TabIndex="30" AutoPostBack="true" OnTextChanged="txtPersonalemailid_TextChanged">
                                            </telerik:RadTextBox>
                                            <asp:RegularExpressionValidator ID="revPersonalemailid" runat="server" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                                                ControlToValidate="txtPersonalemailid" Display="None" SetFocusOnError="True"
                                                ValidationGroup="SavingValidation" ErrorMessage="*"></asp:RegularExpressionValidator>
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkHandlesDeliveryResponsibility" runat="server" Text="Handles delivery responsibility"
                                                AutoPostBack="true" Font-Italic="true" TabIndex="31"></asp:CheckBox>
                                            <asp:CheckBox ID="chkPurchasingGroupMember" runat="server" Text="Purchasing group member"
                                                AutoPostBack="true" OnCheckedChanged="chkPurchasingGroupMember_CheckedChanged"
                                                Visible="false" />
                                        </td>
                                        <td colspan="2">
                                            <asp:CheckBox ID="chkISPhysicallydisable" runat="server" Text="IS Physically Disable"
                                                AutoPostBack="true" Font-Italic="true" TabIndex="32"></asp:CheckBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkAllowSystemLoginAsUser" runat="server" Text="Allow system login"
                                                AutoPostBack="true" OnCheckedChanged="chkAllowSystemLoginAsUser_CheckedChanged"
                                                TabIndex="33" Visible="true" />
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtUserCode" runat="server" AutoPostBack="true"
                                                OnTextChanged="txtUserCode_TextChanged" TabIndex="34">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="HiddenField3" runat="server" />
                                            <%--   <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../Image/Component_Search.png"
                                                            OnClick="imgbtnUser_click" TabIndex="-1" />--%>

                                            <asp:ImageButton ID="imgbtnUser" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnUser_click" TabIndex="-1" />
                                            <asp:HiddenField ID="hdfUserID" runat="server" />
                                            <%--<asp:RequiredFieldValidator ID="rqfvUser" runat="server" ControlToValidate="txtUserCode"
                                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox SkinID="HR_Text_ReadOnly" ID="txtUserDescription" runat="server"
                                                Enabled="false" AutoCompleteType="Disabled" TabIndex="-1" Visible="true">
                                            </telerik:RadTextBox>
                                            <asp:Label ID="lblUsercode" runat="server" Text="User" Visible="false"></asp:Label>
                                            <telerik:RadTextBox SkinID="HR_Text_ReadOnly" ID="txtUserDescription1" runat="server"
                                                Enabled="false" AutoCompleteType="Disabled" TabIndex="-1" Visible="false">
                                            </telerik:RadTextBox>
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkHasRejoin" runat="server" Text="Has Rejoin" TabIndex="35" Visible="true" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkIsTargetBased" runat="server" Text="Is Target Based " TabIndex="36" Visible="true" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkISReportMang" runat="server" Text="Is Reporting Manager"
                                                AutoPostBack="true" TabIndex="37" Visible="true" />
                                        </td>
                                        <td></td>
                                        <td>
                                            <asp:Label ID="lblRptngMangEMP" runat="server" Text="Reporting Manager" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtRptngMangEMPCode" runat="server"
                                                OnTextChanged="txtRptngMangEMPCode_TextChanged" AutoPostBack="true" TabIndex="38"
                                                AutoCompleteType="Disabled">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnRptngMangEMP" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnRptngMangEMP_Click" TabIndex="-1" />
                                            <asp:HiddenField ID="hdfRptngMangEMPID" runat="server" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtRptngMangEMP" runat="server" SkinID="HR_Text_ReadOnly"
                                                TabIndex="-1">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkIsHRManager" runat="server" Text="Is HR Manager"
                                                AutoPostBack="true" TabIndex="39" Visible="true" />
                                        </td>
                                        <td></td>
                                        <td>
                                            <asp:Label ID="Label36" runat="server" Text="HR Manager" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtIsHRManagerCode" runat="server"
                                                OnTextChanged="txtIsHRManagerCode_TextChanged" AutoPostBack="true" TabIndex="40"
                                                AutoCompleteType="Disabled">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnIsHRManager" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnIsHRManager_Click" TabIndex="-1" />
                                            <asp:HiddenField ID="hdfIsHRManagerID" runat="server" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtIsHRManager" runat="server" SkinID="HR_Text_ReadOnly"
                                                TabIndex="-1">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkIsLeft" runat="server" Text="Has Left" TabIndex="41" Visible="true" OnCheckedChanged="chkIsLeft_CheckedChanged" AutoPostBack="true" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblDateOfSeparation" runat="server" Text="Date" Style="display: none;"></asp:Label>
                                            <telerik:RadDatePicker ID="dtpDateOfSeparation" runat="server" Width="150px" SkinID="HR_DTP" TabIndex="42" ToolTip="Select Employee Left Date" placeholder="First Name">
                                            </telerik:RadDatePicker>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblReasonForSeparation" runat="server" Text="Left Reason"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtReasonForSeparation" runat="server" Width="80%" Font-Names="Tahoma" Font-Size="11px" ForeColor="Black" Skin="HRSkin" EnableEmbeddedSkins="false"
                                                OnTextChanged="txtReasonForSeparation_TextChanged" AutoPostBack="true" AutoCompleteType="Disabled"
                                                TabIndex="43">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnReasonForSeparation" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnReasonForSeparation_click" TabIndex="-1" />
                                            <asp:HiddenField ID="hdfReasonForSeparationID" runat="server" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox SkinID="HR_Text_ReadOnly" ID="txtReasonForSeparationdescription"
                                                runat="server" AutoCompleteType="Disabled" TabIndex="-1">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr style="display: none;">
                                        <td colspan="2">
                                            <asp:CheckBox ID="chkRaiseEmployeeDocumentExpiryAlert" runat="server" Text="Raise employee document expiry alert"
                                                AutoPostBack="true" OnCheckedChanged="chkRaiseEmployeeDocumentExpiryAlert_CheckedChanged" />
                                        </td>
                                        <td colspan="2">
                                            <asp:CheckBox ID="chkEmployeeIsManager" runat="server" Text="Employee is manager" />
                                        </td>
                                        <td colspan="2">
                                            <asp:CheckBox ID="chkSalaryDoesNotDependOnAttendance" runat="server" Text="Salary does not depend on attendance"
                                                AutoPostBack="true" />
                                        </td>
                                        <td colspan="2">
                                            <asp:CheckBox ID="chkEmployeeIsPartner" runat="server" Text="Employee is partner"
                                                AutoPostBack="true" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblEmployeetype" runat="server" Text="Employee Nature"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeetype" runat="server" OnTextChanged="txtEmployeetype_TextChanged"
                                                AutoPostBack="true">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnEmployeetype" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnEmployeetype_click" TabIndex="-1" />
                                            <asp:HiddenField ID="hdfEmployeetypeID" runat="server" />
                                        </td>

                                        <td colspan="2">
                                            <telerik:RadTextBox SkinID="HR_Text_ReadOnly" ID="txtEmployeetypedescription"
                                                runat="server" AutoCompleteType="Disabled" TabIndex="-1">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>

                                </table>
                            </div>
                        </div>
                    </telerik:RadPageView>
                    <telerik:RadPageView ID="pgvAddressClass" runat="server" SkinID="HR_RadPageView_Without_Border">
                        <table>
                            <tr>
                                <td>
                                    <asp:Panel ID="pnladdress" runat="server" Width="800px">
                                        <table class="PanelTable" border="0">
                                            <tr>
                                                <td class="TD1"></td>
                                                <td class="TD2"></td>
                                                <td class="TD4"></td>
                                                <td class="TD3"></td>
                                                <td class="TD5"></td>
                                                <td class="TD6"></td>

                                            </tr>
                                            <tr style="display: none;">
                                                <td style="display: none;">
                                                    <asp:Label ID="lblAddressclass" runat="server" Text="Address template"></asp:Label>
                                                </td>
                                                <td colspan="2" style="display: none;">
                                                    <telerik:RadComboBox ID="cmbAddress" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbAddress_SelectedIndexChanged"
                                                        TabIndex="44" SkinID="HR_Combo_Mid" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                                        DropDownWidth="700px">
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
                                                                        <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'></asp:HiddenField>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </ItemTemplate>
                                                    </telerik:RadComboBox>
                                                </td>
                                                <td style="display: none;">
                                                    <asp:Label ID="lblAddressclassDescription" runat="server" Text="Description"></asp:Label>
                                                </td>
                                                <td colspan="2" style="display: none;">
                                                    <telerik:RadTextBox ID="txtAddressClassDescription" runat="server" SkinID="HR_Text_ReadOnly"
                                                        TabIndex="-1">
                                                    </telerik:RadTextBox>
                                                    <asp:ImageButton ID="imgbtnAddressClassCancel" runat="server" ImageUrl="../Image/Cancel.gif"
                                                        OnClick="imgbtnAddressClassCancel_OnClick" TabIndex="45" />
                                                    <asp:ImageButton ID="imgbtnAddressClassConfirm" runat="server" ImageUrl="~/Image/AddRecord.gif"
                                                        OnClick="imgbtnAddressClassConfirm_OnClick" TabIndex="46" />
                                                </td>
                                            </tr>

                                            <tr>
                                                <td colspan="2">
                                                    <asp:Label ID="Label34" runat="server" Text="Present Address"
                                                        Style="font-weight: bold; text-decoration: underline; padding-left: 14em"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblAddress1" runat="server" Text="Address1"></asp:Label>
                                                </td>

                                                <td colspan="2">
                                                    <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtPresentAddress1" runat="server" AutoCompleteType="Disabled"
                                                        TabIndex="47" onchange="checkdoublequotes(this);">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblAddress2" runat="server" Text="Address2"></asp:Label>
                                                </td>

                                                <td colspan="2">
                                                    <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtPresentAddress2" runat="server" AutoCompleteType="Disabled"
                                                        TabIndex="48" onchange="checkdoublequotes(this);">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblState" runat="server" Text="State" SkinID="RequiredField"></asp:Label>
                                                </td>
                                                <td colspan="2">
                                                    <telerik:RadComboBox SkinID="HR_Combo" ID="cmbState" runat="server" TabIndex="49"
                                                        AutoPostBack="true" OnSelectedIndexChanged="cmbState_SelectedIndexChanged">
                                                    </telerik:RadComboBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblCity" runat="server" Text="City" SkinID="RequiredField"></asp:Label>
                                                </td>
                                                <td colspan="2">
                                                    <telerik:RadComboBox SkinID="HR_Combo" ID="cmbCity" runat="server" TabIndex="50">
                                                    </telerik:RadComboBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblPinCode" runat="server" Text="Pin Code"></asp:Label>
                                                </td>

                                                <td>

                                                    <telerik:RadNumericTextBox TabIndex="51" ID="txtPinCode" runat="server" SkinID="HR_Text_Mid"
                                                        NumberFormat-GroupSeparator="" NumberFormat-DecimalDigits="0" MaxLength="6"
                                                        EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled">
                                                    </telerik:RadNumericTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3" style="font-weight: bold; color: blueviolet;">
                                                    <asp:CheckBox ID="chkSmeAsCurrAdd" runat="server" Style="color: blueviolet;" Text="Permanent Address same as Present Address" TabIndex="52" />
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
                                </td>
                                <td>
                                    <asp:Panel ID="pnladdress2" runat="server" Width="850px">
                                        <table class="PanelTable" border="0">
                                            <tr>
                                                <td class="TD1"></td>
                                                <td class="TD2"></td>
                                                <td class="TD4"></td>
                                                <td class="TD3"></td>
                                                <td class="TD5"></td>
                                                <td class="TD6"></td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                    <asp:Label ID="Label35" runat="server" Text="Permanent Address"
                                                        Style="font-weight: bold; text-decoration: underline; padding-left: 14em"></asp:Label>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblPerm_Address1" runat="server" Text="Address1"></asp:Label>
                                                </td>

                                                <td colspan="2">
                                                    <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtPerm_Address1" runat="server" AutoCompleteType="Disabled"
                                                        TabIndex="53" onchange="checkdoublequotes(this);">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblPerm_Address2" runat="server" Text="Address2"></asp:Label>
                                                </td>

                                                <td colspan="2">
                                                    <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtPerm_Address2" runat="server" AutoCompleteType="Disabled"
                                                        TabIndex="54" onchange="checkdoublequotes(this);">
                                                    </telerik:RadTextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblPerm_State" runat="server" Text="State"></asp:Label>
                                                </td>
                                                <td colspan="2">
                                                    <telerik:RadComboBox SkinID="HR_Combo" ID="cmb_PermState" runat="server" TabIndex="55" OnSelectedIndexChanged="cmbStatePerm_SelectedIndexChanged" AutoPostBack="true">
                                                    </telerik:RadComboBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblPerm_City" runat="server" Text="City"></asp:Label>
                                                </td>
                                                <td colspan="2">
                                                    <telerik:RadComboBox SkinID="HR_Combo" ID="cmbPerm_City" runat="server" TabIndex="56">
                                                    </telerik:RadComboBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label40" runat="server" Text="Pin Code"></asp:Label>
                                                </td>

                                                <td>


                                                    <telerik:RadNumericTextBox TabIndex="57" ID="txtPerm_PinCode" runat="server" SkinID="HR_Text_Mid"
                                                        NumberFormat-GroupSeparator="" NumberFormat-DecimalDigits="0" MaxLength="6"
                                                        EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled">
                                                    </telerik:RadNumericTextBox>
                                                </td>
                                            </tr>

                                        </table>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>



                        <telerik:RadGrid ID="grdAddressInformation" runat="server" OnNeedDataSource="grdAddressInformation_NeedDataSource"
                            OnPreRender="grdAddressInformation_PreRender" OnItemDataBound="grdAddressInformation_ItemDataBound"
                            AllowMultiRowEdit="true" SkinID="HR_Grid_Without_Height_Max_Width_NoAddRow" Style="display: none;"
                            Height="200px" TabIndex="58">
                            <MasterTableView>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Attribute" UniqueName="Attribute" HeaderText="Attribute"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Attribute1" UniqueName="Attribute1" HeaderText="Attribute(Org. Lang.)"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true"
                                        Visible="false" />
                                    <telerik:GridTemplateColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                        HeaderStyle-Width="250px" DataType="System.String">
                                        <EditItemTemplate>
                                            <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="PagesSkin"
                                                EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                            </telerik:RadTextBox>
                                            <telerik:RadNumericTextBox ID="txtNumberValue" NumberFormat-DecimalDigits="0" Visible="false"
                                                runat="server" DataType="System.Int32" NumberFormat-KeepTrailingZerosOnFocus="True"
                                                Skin="PagesSkin" EnableEmbeddedSkins="false" NumberFormat-KeepNotRoundedValue="True"
                                                Width="100%" SelectionOnFocus="SelectAll" IncrementSettings-InterceptArrowKeys="false"
                                                IncrementSettings-InterceptMouseWheel="false">
                                            </telerik:RadNumericTextBox>
                                            <telerik:RadDatePicker Visible="false" ID="dtpDateTimeValue" runat="server" Skin="PagesSkin"
                                                EnableEmbeddedSkins="false" Width="100%">
                                            </telerik:RadDatePicker>
                                            <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="PagesSkin"
                                                EnableEmbeddedSkins="false" Width="100%">
                                            </telerik:RadComboBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="Language" Visible="false" HeaderStyle-Width="100px"
                                        HeaderText="Language" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                        <EditItemTemplate>
                                            <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif" />
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                        DataType="System.String" HeaderStyle-Width="250px" Visible="false">
                                        <EditItemTemplate>
                                            <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="PagesSkin"
                                                EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                            </telerik:RadTextBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="AttributeID" HeaderText="AttributeID" UniqueName="AttributeID"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="ValidRange" HeaderText="ValidRange" UniqueName="ValidRange"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="AttributeFormatTypeID" HeaderText="AttributeFormatTypeID"
                                        UniqueName="AttributeFormatTypeID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="InfoTypeID" HeaderText="InfoTypeID" UniqueName="InfoTypeID"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Compulsory" HeaderText="Compulsory" HeaderStyle-Width="75px"
                                        UniqueName="Compulsory" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                        HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="AttributeValidRangeID" HeaderText="AttributeValidRangeID"
                                        UniqueName="AttributeValidRangeID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="ClassDetailInformationID" HeaderText="ClassDetailInformationID"
                                        UniqueName="ClassDetailInformationID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="ClassManagementID" HeaderText="ClassManagementID"
                                        UniqueName="ClassManagementID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="ClassAttributeID" HeaderText="ClassAttributeID"
                                        UniqueName="ClassAttributeID" Visible="false" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </telerik:RadPageView>
                    <telerik:RadPageView ID="pgvContactClass" runat="server" SkinID="HR_RadPageView_Without_Border">
                        <table class="PanelTable">
                            <tr>
                                <td class="TD1"></td>
                                <td class="TD2"></td>
                                <td class="TD4"></td>
                                <td class="TD3"></td>
                                <td class="TD5"></td>
                                <td class="TD6"></td>
                            </tr>
                            <tr>
                                <td colspan="5">
                                    <asp:Label ID="lblContacttemplate" runat="server" Text="Contact Information"
                                        Style="font-weight: bold; text-decoration: underline; padding-left: 34em"></asp:Label>
                                </td>
                            </tr>
                            <tr>

                                <td>
                                    <asp:Label ID="lblMobileNo1" runat="server" Text="Personal Mobile No."></asp:Label>
                                </td>
                                <td>

                                    <telerik:RadNumericTextBox TabIndex="59" ID="txtMobileNo1" runat="server" SkinID="HR_Text_Mid"
                                        NumberFormat-GroupSeparator="" NumberFormat-DecimalDigits="0" MaxLength="10"
                                        EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled">
                                    </telerik:RadNumericTextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblMobileNo2" runat="server" Text="Official Mobile No."></asp:Label>
                                </td>
                                <td>

                                    <telerik:RadNumericTextBox TabIndex="60" ID="txtMobileNo2" runat="server" SkinID="HR_Text_Mid"
                                        NumberFormat-GroupSeparator="" NumberFormat-DecimalDigits="0" MaxLength="10"
                                        EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled">
                                    </telerik:RadNumericTextBox>

                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblLandlineNumber" runat="server" Text="Landline Number"></asp:Label>
                                </td>
                                <td>
                                    <telerik:RadNumericTextBox TabIndex="61" ID="txtLandlineNumber" runat="server" SkinID="HR_Text_Mid"
                                        NumberFormat-GroupSeparator="" NumberFormat-DecimalDigits="0" MaxLength="10"
                                        EnabledStyle-HorizontalAlign="Right" AutoCompleteType="Disabled">
                                    </telerik:RadNumericTextBox>

                                </td>
                            </tr>

                            <tr style="display: none;">
                                <td>
                                    <asp:Label ID="lblContactClassCode" runat="server" Text="Contact template"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadComboBox ID="cmbContact" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbContact_SelectedIndexChanged"
                                        SkinID="HR_Combo_Mid" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                        DropDownWidth="700px" TabIndex="62">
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
                                </td>
                                <td>
                                    <asp:Label ID="lblContactClassDescription" runat="server" Text="Description"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtContactClassDescription" runat="server" SkinID="HR_Text_ReadOnly"
                                        TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnContactClassCancel" runat="server" ImageUrl="../Image/Cancel.gif"
                                        OnClick="imgbtnContactClassCancel_OnClick " TabIndex="-1" />
                                    <asp:ImageButton ID="imgbtnContactClassConfirm" runat="server" ImageUrl="../Image/AddRecord.gif"
                                        OnClick="imgbtnContactClassConfirm_OnClick" TabIndex="-1" />
                                </td>
                            </tr>
                        </table>
                        <telerik:RadGrid ID="grdContactInformation" runat="server" OnNeedDataSource="grdContactInformation_NeedDataSource"
                            OnPreRender="grdContactInformation_PreRender" OnItemDataBound="grdContactInformation_ItemDataBound"
                            AllowMultiRowEdit="true" SkinID="HR_Grid_Without_Height_Max_Width_NoAddRow"
                            Height="200px" TabIndex="63" Style="display: none;">
                            <MasterTableView>
                                <Columns>
                                    <telerik:GridBoundColumn DataField="Code" UniqueName="Code" HeaderText="Code" ReadOnly="true"
                                        DataType="System.String" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Attribute" UniqueName="Attribute" HeaderText="Attribute"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="Attribute1" UniqueName="Attribute1" HeaderText="Attribute(Org. Lang.)"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true"
                                        Visible="false" />
                                    <telerik:GridTemplateColumn DataField="Description" UniqueName="Description" HeaderText="Description"
                                        HeaderStyle-Width="250px" DataType="System.String">
                                        <EditItemTemplate>
                                            <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="PagesSkin"
                                                EnableEmbeddedSkins="false">
                                            </telerik:RadTextBox>
                                            <telerik:RadNumericTextBox ID="txtNumberValue" NumberFormat-DecimalDigits="0" Visible="false"
                                                runat="server" DataType="System.Int32" NumberFormat-KeepTrailingZerosOnFocus="True"
                                                Skin="PagesSkin" EnableEmbeddedSkins="false" NumberFormat-KeepNotRoundedValue="True"
                                                SelectionOnFocus="SelectAll" IncrementSettings-InterceptArrowKeys="false" IncrementSettings-InterceptMouseWheel="false">
                                            </telerik:RadNumericTextBox>
                                            <telerik:RadDatePicker Visible="false" ID="dtpDateTimeValue" runat="server" Skin="PagesSkin"
                                                EnableEmbeddedSkins="false">
                                            </telerik:RadDatePicker>
                                            <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="PagesSkin"
                                                EnableEmbeddedSkins="false">
                                            </telerik:RadComboBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="Language" Visible="false" HeaderStyle-Width="100px"
                                        HeaderText="Language" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                        <EditItemTemplate>
                                            <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif" />
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                        DataType="System.String" HeaderStyle-Width="250px" Visible="false">
                                        <EditItemTemplate>
                                            <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="PagesSkin"
                                                EnableEmbeddedSkins="false">
                                            </telerik:RadTextBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn DataField="AttributeID" HeaderText="AttributeID" UniqueName="AttributeID"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="ValidRange" HeaderText="ValidRange" UniqueName="ValidRange"
                                        Visible="false" />
                                    <telerik:GridBoundColumn DataField="AttributeFormatTypeID" HeaderText="AttributeFormatTypeID"
                                        UniqueName="AttributeFormatTypeID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="InfoTypeID" HeaderText="InfoTypeID" UniqueName="InfoTypeID"
                                        Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="Compulsory" HeaderText="Compulsory" HeaderStyle-Width="75px"
                                        UniqueName="Compulsory" ReadOnly="true" ItemStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center"
                                        HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="AttributeValidRangeID" HeaderText="AttributeValidRangeID"
                                        UniqueName="AttributeValidRangeID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="ClassDetailInformationID" HeaderText="ClassDetailInformationID"
                                        UniqueName="ClassDetailInformationID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="ClassManagementID" HeaderText="ClassManagementID"
                                        UniqueName="ClassManagementID" Visible="false" />
                                    <telerik:GridBoundColumn DataField="ClassAttributeID" HeaderText="ClassAttributeID"
                                        UniqueName="ClassAttributeID" Visible="false" />
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </telerik:RadPageView>


                    <telerik:RadPageView ID="pgvHRInformation" runat="server" SkinID="HR_RadPageView_Without_Border">
                        <div class="Control_Holder_Head">
                            <div class="Control_Holder">
                                <table>
                                    <tr>
                                        <td class="TD1"></td>
                                        <td class="TD2"></td>
                                        <td class="TD3"></td>
                                        <td class="TD4"></td>
                                        <td class="TD5"></td>
                                        <td class="TD6"></td>
                                    </tr>
                                    <tr style="display: none;">
                                        <td colspan="2">
                                            <asp:CheckBox ID="chkTicketMoneyApllicable" runat="server" Text="Ticket money applicable"
                                                AutoPostBack="true" OnCheckedChanged="chkTicketMoneyApllicable_CheckedChanged"
                                                TabIndex="64" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblAirticket" runat="server" Text="Air ticket"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtAirticketCode" runat="server" SkinID="HR_Text_Mid" AutoCompleteType="Disabled"
                                                TabIndex="65" AutoPostBack="true" Width="125px" OnTextChanged="txtAirticketCode_TextChanged"
                                                Enabled="false">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnAirticket" runat="server" ImageUrl="../Image/Component_Search.png"
                                                TabIndex="-1" OnClick="imgbtnAirticket_click" Enabled="false" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox SkinID="HR_Text_ReadOnly" ID="txtAirticket" runat="server" AutoCompleteType="Disabled"
                                                TabIndex="-1">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfAirticket" runat="server" />
                                        </td>
                                    </tr>


                                    <tr>
                                        <td>
                                            <asp:Label ID="lblProbationPeriod" runat="server" Text="Probation period"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadNumericTextBox ID="txtProbationPeriodUnit" runat="server" SkinID="HR_Tiny_TextBox"
                                                MinValue="0" NumberFormat-DecimalDigits="0" EnabledStyle-HorizontalAlign="Right"
                                                TabIndex="66">
                                            </telerik:RadNumericTextBox>
                                            <telerik:RadComboBox ID="cmbDurationTypeID" runat="server" SkinID="HR_Combo_Mid"
                                                TabIndex="67">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblConfirmationDate" runat="server" Text="Confirmation date"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadDatePicker SkinID="HR_DTP" ID="dtpConfirmationDate" runat="server"
                                                TabIndex="68">
                                            </telerik:RadDatePicker>
                                        </td>
                                    </tr>
                                    <tr style="display: none">
                                        <%--<td colspan="2">     
                                                        <asp:CheckBox ID="chkSalaryDoesNotDependOnAttendance" runat="server" Text="Include in attendance"
                                                            AutoPostBack="true" TabIndex="22" />  //rupesh
                                                    </td>--%>
                                        <td>
                                            <asp:Label ID="lblBonustype" runat="server" Text="Bonus type"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbbonustype" runat="server" TabIndex="69">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblbonus" runat="server" Text="Bonus" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <%--  <telerik:RadTextBox ID="txtbonus" runat="server" SkinID="HR_Text_Mid_CommissionPercantage_2"
                                                MaxValue="100" MinValue="0" EnabledStyle-HorizontalAlign="Right" TabIndex="38">
                                            </telerik:RadTextBox>--%>
                                            <telerik:RadNumericTextBox ID="txtbonus" runat="server" SkinID="HR_Pages_Text_Mid_Width"
                                                MinValue="0" EnabledStyle-HorizontalAlign="Right" TabIndex="70">
                                            </telerik:RadNumericTextBox>
                                            <asp:Label ID="lblPercentage" runat="server" Text="%" Visible="false"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblAgreement" runat="server" Text="Agreement for"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtAgreementfor" runat="server" SkinID="HR_Text_Remark_SingleLine"
                                                Width="55%" EnabledStyle-HorizontalAlign="Right" TabIndex="71">
                                            </telerik:RadTextBox>
                                            &nbsp; &nbsp; 
                                        
                                            <asp:Label ID="lblmonth" runat="server" Text="Months"></asp:Label></td>

                                    </tr>
                                    <tr style="display: none;">
                                        <td>
                                            <asp:Label ID="lblAssetLocationCode" runat="server" Text="Asset location"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtAssetLocationCode" runat="server"
                                                AutoPostBack="true" OnTextChanged="txtAssetLocationCode_TextChanged" TabIndex="72"
                                                AutoCompleteType="Disabled">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnAssetLocation" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnAssetLocation_Click" TabIndex="-1" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtAssetLocation" runat="server" SkinID="HR_Text_ReadOnly"
                                                TabIndex="-1" AutoCompleteType="Disabled">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfAssetLocationID" runat="server" />
                                        </td>

                                        <%--<td colspan="2">
                                                        <telerik:RadTextBox ID="txtCostCenter" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1"
                                                            AutoCompleteType="Disabled">
                                                        </telerik:RadTextBox>
                                                        <asp:HiddenField ID="hdfCostCenterID" runat="server" />
                                                    </td>--%>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblCostCenterCode" runat="server" Text="Cost center" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtCostCenterCode" runat="server" AutoPostBack="true"
                                                OnTextChanged="txtCostCenterCode_TextChanged" TabIndex="73" AutoCompleteType="Disabled">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnCostCenter" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnCostCenter_Click" TabIndex="-1" />
                                        </td>
                                        <td colspan="2" valign="bottom">
                                            <telerik:RadTextBox ID="txtCostCenter" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1"
                                                AutoCompleteType="Disabled">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfCostCenterID" runat="server" />

                                        </td>
                                        <td>
                                            <asp:Label ID="Label29" runat="server" Text="Employee type" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbEmployeetype" runat="server" TabIndex="74"
                                                DropDownWidth="250%">
                                            </telerik:RadComboBox>
                                        </td>

                                        <%--<td>
                                                        <asp:Label ID="Label29" runat="server" Text="User"></asp:Label>
                                                    </td>
                                                     <td>
                                                        <telerik:RadTextBox SkinID="HR_Text_Mid" ID="RadTextBox2" runat="server" AutoPostBack="true"
                                                            OnTextChanged="txtUserCode_TextChanged" TabIndex="24">
                                                        </telerik:RadTextBox>
                                                        <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="../Image/Component_Search.png"
                                                            OnClick="imgbtnUser_click" TabIndex="-1" />
                                                        <asp:HiddenField ID="hdfUserID" runat="server" />
                                                        
                                                    </td>--%>
                                    </tr>
                                    <tr style="display: none;">



                                        <td>
                                            <asp:Label ID="lblEOSCalTemplate" runat="server" Text="EOS cal. template"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEOSCalTemplateCode" runat="server"
                                                AutoPostBack="true" OnTextChanged="txtEOSCalTemplateCode_TextChanged" TabIndex="75"
                                                AutoCompleteType="Disabled">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnEOSCalTemplate" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnEOSCalTemplate_Click" TabIndex="-1" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblbloodGroup" runat="server" Text="Blood Group"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbBloodGroup" runat="server" TabIndex="76">
                                            </telerik:RadComboBox>
                                        </td>
                                    </tr>
                                    <%--  <tr>
                                           <td>
                                                     <asp:Label ID="Label29" runat="server" Text="Employee type" SkinID="RequiredField"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <telerik:RadComboBox SkinID="HR_Combo" ID="cmbEmployeetype" runat="server" TabIndex="7"
                                                            DropDownWidth="250%">
                                                        </telerik:RadComboBox>
                                                    </td>
                                                
                                    </tr>--%>
                                    <tr style="display: none;">
                                        <td>
                                            <asp:Label ID="lblVacationStartDate" runat="server" Text="Vacation start date"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtVacationStartDate" runat="server"
                                                TabIndex="-1" AutoCompleteType="Disabled" ReadOnly="true">
                                            </telerik:RadTextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblVacationReentryDate" runat="server" Text="Vacation reentry date"></asp:Label>
                                        </td>
                                        <%-- <td class="calendar">
                                            <asp:TextBox ID="txtVacationReentryDate" runat="server" ValidationGroup="SavingValidation"
                                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="HR_Text_Mid"
                                                TabIndex="35" />
                                            <asp:Calendar ID="calVacationReentryDate" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                                                OnSelectionChanged="calVacationReentryDate_SelectionChanged"></asp:Calendar>
                                            <asp:PopupControlExtender ID="pceVacationReentryDate" runat="server" TargetControlID="txtVacationReentryDate"
                                                PopupControlID="calVacationReentryDate" BehaviorID="VacationReentryDate" />
                                        </td>--%>
                                        <td>
                                            <telerik:RadDatePicker ID="dtpVacationReentryDate" runat="server" SkinID="HR_DTP" TabIndex="74">
                                            </telerik:RadDatePicker>
                                        </td>

                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblPANno" runat="server" Text="PAN No."></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtPANno" runat="server"
                                                TabIndex="77" MaxLength="46">
                                            </telerik:RadTextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblUANno" runat="server" Text="UAN No."></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtUANno" runat="server"
                                                TabIndex="78">
                                            </telerik:RadTextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblLocation" runat="server" Text="Work Location" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmblocation" runat="server" TabIndex="79">
                                            </telerik:RadComboBox>
                                        </td>

                                        <%-- <table class="PanelTable" border="0">
                                        </table>--%>


                                        <%-- <tr>
                                            <td></td>
                                        </tr>--%>
                                        <%--<tr>
                                                    <td colspan="2">
                                                      
                                                          <asp:CheckBox ID="CheckBox1" runat="server" Text="Employee is partner"
                                                            AutoPostBack="true" TabIndex="28" />
                                                    </td>
                                                </tr>--%>
                                        <%--<tr>
                                                    <td>
                                                    </td>
                                                </tr>--%>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblGrossSalary" runat="server" Text="Gross Salary" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtGrossSalary" runat="server" MinValue="1" onkeypress="return functionx(event)"
                                                TabIndex="80" MaxLength="8">
                                            </telerik:RadTextBox>

                                            <%--   <telerik:RadNumericTextBox ID="txtGrossSalary" runat="server" SkinID="HR_Pages_Text_Mid_Width"
                                                MinValue="1" TabIndex="-1" MaxLength="8">
                                            </telerik:RadNumericTextBox>--%>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblSalaryType" runat="server" Text="Salary Payment Mode" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbSalaryType" runat="server" TabIndex="81">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblEmployeeWorkinghr" runat="server" Text="Employee Working Hours" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTimePicker ID="dtpEmployeeWorkinghr" runat="server" SkinID="HR_DTP" TabIndex="82"
                                                DateInput-MinDate="1/1/1900 12:00:00 AM">
                                                <DateInput DateFormat="HH:mm:ss" runat="server"></DateInput>
                                            </telerik:RadTimePicker>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblBankName" runat="server" Text="Bank Name"></asp:Label>
                                        </td>
                                        <%--<td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtBankName" runat="server"
                                                TabIndex="49" AutoCompleteType="Disabled">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnBankCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnBankCode_Click" TabIndex="-1" Visible="false" />
                                            <asp:HiddenField ID="hdfBankID" runat="server" />
                                        </td>--%>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbBank" runat="server" TabIndex="83">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblAccountNo" runat="server" Text="Account No."></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtAccountNo" runat="server"
                                                TabIndex="84">
                                            </telerik:RadTextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblSalaryBaseOn" runat="server" Text="Salary Base On." SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbSalaryBaseOn" runat="server" TabIndex="85">
                                            </telerik:RadComboBox>

                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="ChkOptforPF" runat="server" Text="Opt for PF" TabIndex="86" OnCheckedChanged="chkOptforPF_CheckedChanged" AutoPostBack="true" />
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtPFno" runat="server" ReadOnly="true" ToolTip="Provide PF no."
                                                TabIndex="-1">
                                            </telerik:RadTextBox>
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="ChkOptforESIC" runat="server" Text="Opt for ESIC" OnCheckedChanged="ChkOptforESIC_CheckedChanged" AutoPostBack="true" />
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtESICno" runat="server" ReadOnly="true" ToolTip=" Provide ESIC No."
                                                TabIndex="89" MaxLength="20">
                                            </telerik:RadTextBox>
                                        </td>

                                        <td>
                                            <asp:CheckBox ID="chkconsiderforsalary" runat="server" Text="Consider For Salary" Checked="true" TabIndex="90" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="ChkTDSApplicable" runat="server" Text="TDS Applicable" TabIndex="91" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblPFno" runat="server" Text="PF No." Visible="false"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblESTCno" runat="server" Text="ESIC No." Visible="false"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblBankAccActDate" runat="server" Text="Bank Account Activation Date."></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadDatePicker ID="dtpBankAccActDate" runat="server" SkinID="HR_DTP" TabIndex="92"
                                                DateInput-MinDate="1/1/1900 12:00:00 AM">
                                            </telerik:RadDatePicker>
                                        </td>

                                        <td>
                                            <asp:Label ID="lblIFSCcode" runat="server" Text="IFSC Code"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtIFSCcode" runat="server"
                                                TabIndex="93" MaxLength="55">
                                            </telerik:RadTextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="LabelExtraWorkApplicablefor" runat="server" Text="Extra work Applicable for" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox ID="cmbExtraWorkApplicablefor" runat="server" SkinID="HR_Combo" TabIndex="94">
                                                <Items>
                                                    <telerik:RadComboBoxItem Text="" Value="0"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="Not Applicable" Value="1"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="OT" Value="2"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="Comp off" Value="3"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="C/F OT" Value="4"></telerik:RadComboBoxItem>
                                                </Items>
                                            </telerik:RadComboBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblAdharcardno" runat="server" Text="Employee have *" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>

                                            <asp:RadioButtonList ID="rblistAadhar" runat="server" RepeatDirection="Horizontal" TabIndex="95">
                                                <asp:ListItem Value="0" Text="<span class='underline'>Enrolment ID</span>"></asp:ListItem>
                                                <asp:ListItem Value="1" Text="<span class='underline'>Aadhar Card</span>"></asp:ListItem>
                                            </asp:RadioButtonList>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtAdharcardno" runat="server"
                                                TabIndex="96" MaxLength="21">
                                            </telerik:RadTextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lalName_AadhaarCard" runat="server" Text="Name As Per Aadhaar Card " SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtAadhaarCardName" runat="server"
                                                TabIndex="97">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblAdvanceACGroup" runat="server" Text="Advance A/C Group" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox ID="cmbAdvanceACGroup" runat="server" SkinID="HR_Combo"
                                                TabIndex="98">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblLoanAdvanceGroup" runat="server" Text="Loan A/C Group" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox ID="cmbLoanACGroup" runat="server" SkinID="HR_Combo"
                                                TabIndex="99">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkDiwaliBonusApplicable" runat="server" Text="Diwali Bonus Applicable"
                                                TabIndex="100" Visible="true" />
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkLeaveEncashmentApplicable" runat="server" Text="Leave Encashment Applicable"
                                                TabIndex="100" Visible="true" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:CheckBox ID="chkPerformanceBonusApplicable" runat="server" Text="Performance Bonus Applicable"
                                                TabIndex="100" Visible="true" OnCheckedChanged="chkPerformanceBonusApplicable_CheckedChanged" />
                                        </td>
                                        <td>
                                            <asp:Label ID="lblPerformanceBonusAmt" runat="server" Text="Performance Bonus Rate ( Per Month )" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtPerformanceBonusAmt" runat="server" TabIndex="101" onkeypress="return functionx(event)"
                                                AutoCompleteType="Disabled" MaxLength="5" Enabled="false">
                                            </telerik:RadTextBox>
                                        </td>



                                        <td>
                                            <asp:Label ID="lblEmployee" runat="server" Text="Regional Head"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox ID="txtRegionalHeadCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                                OnTextChanged="txtRegionalHeadCode_TextChanged" TabIndex="1" AutoCompleteType="Disabled" Enabled="false">
                                            </telerik:RadTextBox>
                                            &nbsp;
                            <asp:ImageButton TabIndex="-1" ID="imglnkRegionalHeadCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imglnkRegionalHeadCode_Click" Enabled="false" />
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtRegionalHeadDescription" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfRegionalHeadID" runat="server" />
                                        </td>

                                    </tr>
                                    <tr>
                                         <td>
                                            <asp:CheckBox ID="chkIsLeaveApplicable" runat="server" Text="Is Leave Applicable"
                                                TabIndex="100" Visible="true" />
                                        </td>
                                    </tr>
                                    <tr style="display: none;">
                                        <td>
                                            <asp:Label ID="lblHolidayMaster" runat="server" Text="Holiday Master"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbHolidayMaster" runat="server" TabIndex="102">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox ID="txtEOSCalTemplate" runat="server" SkinID="HR_Text_ReadOnly"
                                                TabIndex="-1" AutoCompleteType="Disabled" Visible="false">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfEOSCalTemplateID" runat="server" />
                                        </td>

                                    </tr>

                                    <tr style="display: none">
                                        <td>
                                            <asp:Label ID="lblGeneralLedgerAccount" runat="server" Text="General Ledger Account"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtGeneralLedgerAccountCode" runat="server" AutoPostBack="true"
                                                OnTextChanged="txtGeneralLedgerAccountCode_TextChanged" TabIndex="103" AutoCompleteType="Disabled">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnGeneralLedgerAccount" runat="server" ImageUrl="../Image/Component_Search.png"
                                                OnClick="imgbtnGeneralLedgerAccount_Click" TabIndex="-1" />
                                        </td>
                                        <td colspan="2" valign="bottom">
                                            <telerik:RadTextBox ID="txtGeneralLedgerAccount" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1"
                                                AutoCompleteType="Disabled">
                                            </telerik:RadTextBox>
                                            <asp:HiddenField ID="hdfGeneralLedgerAccountID" runat="server" />
                                        </td>

                                    </tr>
                                </table>

                            </div>
                        </div>
                    </telerik:RadPageView>


                    <telerik:RadPageView ID="pgvAboutEmployee" runat="server" SkinID="HR_RadPageView_Without_Border">
                        <div class="Control_Holder_Head">
                            <div class="Control_Holder">
                                <table>
                                    <tr>
                                        <td colspan="5">
                                            <asp:Label ID="Label43" runat="server" Text="About Employee"
                                                Style="font-weight: bold; text-decoration: underline; padding-left: 34em"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr></tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label37" runat="server" Text="Total Experience :" Style="margin-right: 23px;" SkinID="RequiredField"></asp:Label>
                                        </td>

                                        <td>
                                            <asp:Label ID="Label38" runat="server" Text="Year" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbYear" runat="server" TabIndex="104">
                                            </telerik:RadComboBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="Label39" runat="server" Text="Months" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbMonths" runat="server" TabIndex="105">
                                                <Items>
                                                    <telerik:RadComboBoxItem Text="" Value="-1"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="0" Value="0"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="1" Value="1"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="2" Value="2"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="3" Value="3"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="4" Value="4"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="5" Value="5"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="6" Value="6"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="7" Value="7"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="8" Value="8"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="9" Value="9"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="10" Value="10"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="11" Value="11"></telerik:RadComboBoxItem>
                                                    <telerik:RadComboBoxItem Text="12" Value="12"></telerik:RadComboBoxItem>
                                                </Items>
                                            </telerik:RadComboBox>
                                        </td>
                                    </tr>
                                </table>
                                <table>
                                    <tr>
                                        <td class="TD111"></td>
                                        <td class="TD222"></td>
                                        <td class="TD333"></td>
                                        <td class="TD444"></td>
                                        <td class="TD555"></td>
                                        <td class="TD666"></td>
                                    </tr>
                                    <tr></tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label41" runat="server" Text="Activity and Interest :" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox SkinID="HR_Text_WithoutWidth" Width="800px" ID="txtActivityInterest" runat="server"
                                                TabIndex="106" TextMode="MultiLine">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>

                                    <tr></tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="Label42" runat="server" Text="Brief :" SkinID="RequiredField"></asp:Label>
                                        </td>
                                        <td colspan="2">
                                            <telerik:RadTextBox SkinID="HR_Text_WithoutWidth" Width="800px" ID="txtBrief" runat="server"
                                                TabIndex="107" TextMode="MultiLine">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td colspan="5">
                                            <asp:Label ID="Label44" runat="server" Text="Note: Kindly provide proper detail for the employee because same will be sent to management via email." Style="font: bold; color: red; font-size: 15px;"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                    </telerik:RadPageView>
                </telerik:RadMultiPage>
            </div>
        </div>
        <br />

        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblEmergencyContact" runat="server" Text="Emergency Contact Information"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlEmergency" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td>
                                <table class="PanelTable" border="0">
                                    <tr>
                                        <td class="TD1"></td>
                                        <td class="TD2"></td>
                                        <td class="TD3"></td>
                                        <td class="TD4"></td>
                                        <td class="TD5"></td>
                                        <td class="TD6"></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblContactPerson" runat="server" Text="Contact person"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtContactPerson" runat="server" AutoCompleteType="Disabled"
                                                TabIndex="108" AutoPostBack="true">
                                            </telerik:RadTextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblContactNo" runat="server" Text="Contact no." SkinID="RequiredAndUniqueField"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid_AllowOnlyPositive" ID="txtContactNo" runat="server" AutoCompleteType="Disabled"
                                                TabIndex="109" MaxLength="10">
                                            </telerik:RadTextBox>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblRelation" runat="server" Text="Relation"></asp:Label>
                                        </td>
                                        <td>
                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtRelation" runat="server" AutoPostBack="true"
                                                OnTextChanged="txtRelation_TextChanged" AutoCompleteType="Disabled" TabIndex="110">
                                            </telerik:RadTextBox>
                                            <asp:ImageButton ID="imgbtnRelation" runat="server" ImageUrl="../Image/Component_Search.png"
                                                TabIndex="-1" OnClick="imgbtnRelation_click" />
                                            <asp:HiddenField ID="hdfRelationID" runat="server" />
                                        </td>
                                        <%--<td colspan="2">
                                                        <telerik:RadTextBox SkinID="HR_Text_ReadOnly" ID="txtRelationdescription" runat="server"
                                                            AutoCompleteType="Disabled" TabIndex="-1">
                                                        </telerik:RadTextBox>
                                                    </td>--%>
                                    </tr>
                                </table>
                            </td>
                            <td class="TD2">
                                <table class="PanelTable" border="0">
                                    <tr>
                                        <td class="TD1"></td>
                                        <td class="TD2"></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <telerik:RadTextBox SkinID="HR_Text_ReadOnly" ID="txtRelationdescription" runat="server"
                                                AutoCompleteType="Disabled" TabIndex="-1">
                                            </telerik:RadTextBox>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head" style="display: none;">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label4" runat="server" Text="Vacation Information" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlVacationInformation" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD2"></td>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                        </tr>
                        <tr>
                            <td colspan="6">
                                <asp:Label ID="Label5" runat="server" Text="Vacation allow for"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtVacationAllowForDays1" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="111" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label9" runat="server" Text="days"></asp:Label>
                                <%--</td>
                        <td align="right">--%>
                                <asp:Label ID="Label6" runat="server" Text="for employee work for"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtVacationAllowAfterDays1" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="112" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label8" runat="server" Text="days upto"></asp:Label>
                                <%--</td>
                        <td align="right">--%>
                                <asp:Label ID="Label7" runat="server" Text="total service of"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtTotalServiceDays1" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="113" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label10" runat="server" Text="days"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="6">
                                <asp:Label ID="Label11" runat="server" Text="Vacation allow for"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtVacationAllowForDays2" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="114" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label12" runat="server" Text="days"></asp:Label>
                                <%--</td>
                        <td align="right">--%>
                                <asp:Label ID="Label13" runat="server" Text="for employee work for"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtVacationAllowAfterDays2" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="115" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label14" runat="server" Text="days upto"></asp:Label>
                                <%--</td>
                        <td align="right">--%>
                                <asp:Label ID="Label15" runat="server" Text="total service of"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtTotalServiceDays2" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="116" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label16" runat="server" Text="days"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="6">
                                <asp:Label ID="Label17" runat="server" Text="Vacation allow for"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtVacationAllowForDays3" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="117" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label18" runat="server" Text="days"></asp:Label>
                                <%--</td>
                        <td align="right">--%>
                                <asp:Label ID="Label19" runat="server" Text="for employee work for"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtVacationAllowAfterDays3" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="118" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label20" runat="server" Text="days upto"></asp:Label>
                                <%--</td>
                        <td align="right">--%>
                                <asp:Label ID="Label21" runat="server" Text="total service of"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtTotalServiceDays3" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="119" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label22" runat="server" Text="days"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="6">
                                <asp:Label ID="Label23" runat="server" Text="Vacation allow for"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtVacationAllowForDays4" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="120" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label24" runat="server" Text="days"></asp:Label>
                                <%--</td>
                        <td align="right">--%>
                                <asp:Label ID="Label25" runat="server" Text="for employee work for"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtVacationAllowAfterDays4" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="121" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label26" runat="server" Text="days upto"></asp:Label>
                                <%--</td>
                        <td align="right">--%>
                                <asp:Label ID="Label27" runat="server" Text="total service of"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtTotalServiceDays4" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    Width="30px" DataType="System.Int" TabIndex="122" EnabledStyle-HorizontalAlign="Right">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label28" runat="server" Text="days"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>

        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <asp:Label ID="Label30" runat="server" Text="Upload Employee Images"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlUploadFile" runat="server" Style="display: table-row;">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                            <td class="TD1"></td>
                        </tr>
                        <tr>
                            <td class="TD1" colspan="2" style="text-align: center; font-weight: bold">
                                <asp:Label ID="Label31" runat="server" Text="Employee Image"></asp:Label>
                            </td>
                            <td rowspan="3" style="text-align: center;">

                                <telerik:RadBinaryImage ID="rbiScanDocument" runat="server" AutoAdjustImageControlSize="false"
                                    ImageAlign="AbsMiddle" ResizeMode="None" Height="80px" Width="100px" EnableViewState="true" />

                            </td>
                            <td class="TD6" colspan="2" style="text-align: center; font-weight: bold">
                                <asp:Label ID="Label32" runat="server" Text="Employee Image (Parent)"></asp:Label>
                            </td>
                            <td rowspan="3" style="text-align: center;">
                                <telerik:RadBinaryImage ID="rbiScanDocument1" runat="server" AutoAdjustImageControlSize="false"
                                    ImageAlign="AbsMiddle" ResizeMode="None" Height="80px" Width="100px" EnableViewState="true" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="6">&nbsp;</td>
                        </tr>
                        <tr>
                            <td>
                                <asp:FileUpload ID="fuBtnpath" runat="server" Text="Browse" SkinID="Admin_FileUpload"
                                    accept=".png,jpg,jpeg" />
                            </td>
                            <td align="left">
                                <asp:Button ID="fuBtnUpload" runat="server" Text="Attach" Height="25px" OnClick="fuBtnpath_DataBinding"
                                    ValidationGroup="SavingValidation1" CssClass="btn_LightBlue" />
                            </td>

                            <td>
                                <asp:FileUpload ID="fuBtnpath1" runat="server" Text="Browse" SkinID="Admin_FileUpload"
                                    accept=".png,jpg,jpeg" />
                            </td>
                            <td>
                                <asp:Button ID="fuBtnUpload1" runat="server" Text="Attach" Height="25px" OnClick="fuBtnpath1_DataBinding"
                                    ValidationGroup="SavingValidation1" CssClass="btn_LightBlue" />
                            </td>

                        </tr>

                    </table>
                </asp:Panel>
            </div>
        </div>



        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <asp:Label ID="Label1" runat="server" Text="Department, Employee Group Mapping Information and Employee Image"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlDepartment" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                            <td class="TD1"></td>
                            <td class="TD3"></td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <telerik:RadGrid ID="grdDepartment" runat="server" SkinID="HR_Grid_Without_Height_Max_Width_NoAddRow"
                                    AllowMultiRowEdit="true" Height="130px" OnNeedDataSource="grdDepartment_NeedDataSource"
                                    OnPreRender="grdDepartment_PreRender" OnItemDataBound="grdDepartment_ItemDataBound"
                                    TabIndex="123">
                                    <MasterTableView>
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="50px"
                                                HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="True" OnCheckedChanged="grdDepartment_ToggleRowSelection" />
                                                </ItemTemplate>
                                                <HeaderTemplate>
                                                    <asp:CheckBox ID="headerChkbox" runat="server" AutoPostBack="True" OnCheckedChanged="grdDepartment_ToggleSelectedState" />
                                                </HeaderTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID#" Visible="false"
                                                ReadOnly="true" NumericType="Number" />
                                            <telerik:GridNumericColumn DataField="DepartmentID" UniqueName="DepartmentID#" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="DepartmentCode" UniqueName="DepartmentCode@"
                                                HeaderText="Department Code" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="DepartmentDescription" UniqueName="DepartmentDescription"
                                                HeaderText="Process Department" HeaderStyle-Width="450px" ItemStyle-HorizontalAlign="Left"
                                                ReadOnly="true" ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                                DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true"
                                                DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                            <td colspan="2">
                                <telerik:RadGrid ID="grdEmployeeGroup" runat="server" SkinID="HR_Grid_Without_Height_Max_Width_NoAddRow"
                                    AllowMultiRowEdit="true" Height="130px" OnNeedDataSource="grdEmployeeGroup_NeedDataSource"
                                    OnPreRender="grdEmployeeGroup_PreRender" OnItemDataBound="grdEmployeeGroup_ItemDataBound"
                                    TabIndex="124">
                                    <MasterTableView>
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="CheckBoxTemplateColumn" HeaderStyle-Width="50px"
                                                HeaderStyle-VerticalAlign="Middle" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chkSelectAll" runat="server" AutoPostBack="True" OnCheckedChanged="grdEmployeeGroup_ToggleRowSelection" />
                                                </ItemTemplate>
                                                <HeaderTemplate>
                                                    <asp:CheckBox ID="headerChkbox" runat="server" AutoPostBack="True" OnCheckedChanged="grdEmployeeGroup_ToggleSelectedState" />
                                                </HeaderTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID#" Visible="false"
                                                ReadOnly="true" NumericType="Number" />
                                            <telerik:GridNumericColumn DataField="GroupID" UniqueName="GroupID#" Visible="false"
                                                NumericType="Number" />
                                            <telerik:GridBoundColumn DataField="GroupCode" UniqueName="GroupCode@"
                                                HeaderText="Group Code" ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle"
                                                DataType="System.String" HeaderStyle-Font-Italic="true" ReadOnly="true" />
                                            <telerik:GridBoundColumn DataField="GroupDescription" UniqueName="GroupDescription"
                                                HeaderText="Group" HeaderStyle-Width="450px" ItemStyle-HorizontalAlign="Left"
                                                ReadOnly="true" ItemStyle-VerticalAlign="Middle" DataType="System.String" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreatedBy" HeaderText="Created By" ReadOnly="true"
                                                DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                            <telerik:GridBoundColumn DataField="CreationDate" HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" ReadOnly="true"
                                                DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                            <td>
                                <asp:Button ID="btnUpload" runat="server" Text="Upload Image" Height="23px" class="btn_Blue" Visible="false" />
                            </td>
                            <td class="TD2">
                                <telerik:RadBinaryImage ID="rbimgEmployeePhoto" runat="server" Width="100%" Height="150px"
                                    AutoAdjustImageControlSize="false" Visible="false" />
                            </td>

                        </tr>


                    </table>
                </asp:Panel>
            </div>
        </div>

        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader2" runat="server" Text="Employee Additional Information"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlAdditionalInformation" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD7"></td>
                            <td class="TD7"></td>
                            <td class="TD7"></td>
                            <td class="TD7"></td>
                            <td class="TD7"></td>
                            <td class="TD7"></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkEmployeeShiftMapping" runat="server" Text="Shift Mapping"
                                    CssClass="Operation_Button" TabIndex="125" Visible="true"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkEmployeeOrganizationUnit" runat="server" Text="Organization Unit Mapping"
                                    CssClass="Operation_Button" TabIndex="126" Visible="true"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkDepartmentMapping" runat="server" Text="Department Mapping"
                                    CssClass="Operation_Button" TabIndex="127" Visible="true"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnEmployeeDesignationMapping" runat="server" Text="Designation Mapping"
                                    CssClass="Operation_Button" TabIndex="128" Visible="true"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkEmployee_SalaryDetail" runat="server" Text="Employee Salary Detail"
                                    CssClass="Operation_Button" TabIndex="129" Visible="true"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkEmployee_Increment" runat="server" Text="Increment"
                                    CssClass="Operation_Button" TabIndex="130" Visible="true"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnEmployeeAccountRoleDefinition" runat="server" Enabled="false" TabIndex="131"
                                    Text="Account Rule Definition" CssClass="Operation_Button" OnClick="lnkbtnEmployeeAccountRoleDefinition_Click"></asp:LinkButton>
                            </td>

                        </tr>
                        <tr>
                            <td>
                                <asp:LinkButton ID="lnkFamilyspecialdetail" runat="server" Text="Family special"
                                    CssClass="Operation_Button" TabIndex="132"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkQualificationexperiencedetail" runat="server" Text="Qualification experience"
                                    CssClass="Operation_Button" TabIndex="133"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkIdentificationknownlanguagedetail" runat="server" Text="Identification known language"
                                    CssClass="Operation_Button" TabIndex="134"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkemployeereplacementdetail" runat="server" Text="Replacement"
                                    CssClass="Operation_Button" TabIndex="135" Visible="true"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkEmployeeRejoin" runat="server" Text="Rejoining Detail"
                                    CssClass="Operation_Button" TabIndex="136" Visible="true"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnPerformanceBonus" runat="server" Text="Performance Bonus Details"
                                    CssClass="Operation_Button" TabIndex="137" Visible="true"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnEmpTransfer" runat="server" Text="Employee Transfer" CssClass="Operation_Button" OnClientClick="if ( ! ClickConfirmation(lnkbtnEmpTransfer)) return false;"
                                    TabIndex="138" />
                            </td>


                        </tr>
                        <tr>

                            <td>
                                <asp:LinkButton ID="lnkbtnUploadDocuments" runat="server" Text="Upload Documents" CssClass="Operation_Button"
                                    TabIndex="139" />
                            </td>

                            <td>
                                <asp:LinkButton ID="lnkbtnAddAdditionalInformation" runat="server" Text=" Add Additional Remark" CssClass="Operation_Button"
                                    TabIndex="140" />
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkEmployeeCostCenter" runat="server" Text="Cost Center Mapping" CssClass="Operation_Button"
                                    TabIndex="141" />
                            </td>
                            <td style="display: none;">
                                <asp:LinkButton ID="lnkbtnAssignPurchGrpMember" runat="server" Text=" Assign Purchasing Group Member"
                                    Visible="false" CssClass="Operation_Button" TabIndex="142"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnEmployeeConfiguration" runat="server" Text="Employee Configuration"
                                    CssClass="Operation_Button" TabIndex="142" Visible="true"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkbtnEmployeeIncentiveMapping" runat="server" Text="Employee Incentive Mapping"
                                    CssClass="Operation_Button" TabIndex="143" Visible="true"></asp:LinkButton>
                            </td>

                             <td>
                                <asp:LinkButton ID="lnkbtnEmployeeLeaves" runat="server" Text="Add Employee Leave"
                                    CssClass="Operation_Button" TabIndex="144" Visible="true" OnClick="lnkbtnEmployeeLeaves_Click"></asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>

        <div class="Control_Holder_Head" style="display: none;">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeader3" runat="server" Text="Report" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label>
                </a>
            </h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlReport" runat="server">
                    <table class="PanelTable">
                        <tr>
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD4"></td>
                            <td class="TD3"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:LinkButton ID="lnkEmployeeInformationReport" runat="server" Text="Employee Information"
                                    CssClass="Operation_Button" OnClick="lnkEmployeeInformationReport_Clicked">
                                </asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkAssetInformation" runat="server" Text="Asset Information"
                                    CssClass="Operation_Button">
                                </asp:LinkButton>
                            </td>
                            <td colspan="2">
                                <asp:LinkButton ID="lnkSalaryStructure" runat="server" Text="Salary Structure" CssClass="Operation_Button"
                                    OnClick="lnkSalaryStructure_Clicked">
                                </asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkEmployeeIncrement" runat="server" Text="Increment"
                                    CssClass="Operation_Button" OnClick="lnkEmployeeIncrement_Clicked">
                                </asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:LinkButton ID="lnkEmployeeAttendance" runat="server" Text="Attendance"
                                    CssClass="Operation_Button" OnClick="lnkEmployeeAttendance_Clicked">
                                </asp:LinkButton>
                            </td>
                            <td colspan="2">
                                <asp:LinkButton ID="lnkEmployeeAssignment" runat="server" Text="Assignment"
                                    CssClass="Operation_Button" OnClick="lnkEmployeeAssignment_Clicked" Visible="false">
                                </asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>


        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 170px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="143"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="HR_Tiny_TextBox_For_RecordCount"
                            OnTextChanged="txtRecord_TextChanged"
                            DataType="System.Int32" TabIndex="144">
                        </telerik:RadNumericTextBox>
                        <asp:Label ID="Label2" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next" TabIndex="145"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" TabIndex="146"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnsendwelcome_msg" runat="server" Text="Send Welcome Message " CssClass="Operation_Button" Width="140px"
                            ValidationGroup="SavingValidation" OnClick="btnsendwelcome_msg_Click" CommandName="Delete1" Enabled="false"
                            TabIndex="147" />
                        <asp:Button ID="btnsendmail" runat="server" Text="Send Mail" CssClass="Operation_Button" Width="65px"
                            ValidationGroup="SavingValidation" OnClick="btnsendmail_Click" CommandName="Delete1" Enabled="false"
                            TabIndex="147" />
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="148" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="149" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="150" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" TabIndex="99" Visible="false" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="151" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="152" />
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
                        <td style="color: Red;">
                            <asp:Label ID="lblMessage" runat="server" ForeColor="Red" SkinID="lblMessage"></asp:Label>
                            <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation"
                                SkinID="MetaCube_vSummary" />
                            <asp:ValidationSummary ID="vSummaryGet" runat="server" ValidationGroup="GetValidation"
                                SkinID="MetaCube_vSummary" />
                            <telerik:RadWindow ID="RadWindow1" runat="server" ShowContentDuringLoad="true" Behaviors="Close, Move, Resize"
                                Title="Validation Errors" Height="300px" Width="300px" Font-Names="Lucida Fax"
                                Font-Size="Small" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
            runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
            Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
            <table class="PanelTable" border="0">
                <tr>
                    <td class="TD1" align="right">
                        <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                    </td>
                    <td class="TD2">
                        <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                    </td>
                    <td class="TD3" align="right">
                        <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                    </td>
                    <td class="TD4">
                        <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                    </td>
                    <td align="right">
                        <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="right">
                        <asp:Label ID="lblLastactivitySet" runat="server" Text="Last Activity:" Style="color: red; font-family: Tahoma; font-size: 11px; font-weight: bold;"></asp:Label>
                    </td>
                    <td colspan="3">
                        <asp:Label ID="lblLastactivity" runat="server" Style="color: red; font-family: Tahoma; font-size: 11px; font-weight: bold;"></asp:Label>
                    </td>
                </tr>
            </table>





        </telerik:RadToolTip>
        <%--<telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Employee Details screen is where you have to enter the complete details of employee. Usually, Employee details can be categorised in to two types. Statutory and Management Information System. Under statutory details, details like, Employee Name, DOB, DOJ etc.,
                    Other details like, Parent's name, Address, contact details etc., comes under Management information system. Using which, a different types of HR Reports can be generated.Statutory details are the mandatory details to be filled in while submitting the returns etc., "></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>--%>

        <asp:HiddenField ID="hdfModuleID" runat="server" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" OnClientClose="Close_Search_Component_Window"
            OnClientShow="ClientShow" InitialBehaviors="Maximize" Behaviors="None" Modal="true"
            DestroyOnClose="true" VisibleStatusbar="false" Skin="Vista">
        </telerik:RadWindowManager>
        <asp:Panel ID="pnlRQFV" runat="server">
            <%--<asp:RequiredFieldValidator ID="rqfvEmployeeCode" runat="server" ControlToValidate="txtEmployeeCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>

            <asp:RequiredFieldValidator ID="rqfvEmployeeName" runat="server" ControlToValidate="txtEmployeeName"
                Display="None" ErrorMessage="Please Provide Employee First Name" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvMiddleName" runat="server" ControlToValidate="txtMiddleName"
                Display="None" ErrorMessage="Please Provide Employee Middle Name" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDesignation" runat="server" ControlToValidate="txtDesignation"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCostCenter" runat="server" ControlToValidate="txtCostCenterCode"
                Display="None" ErrorMessage="Please Provide Cost Center." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvUser" runat="server" ControlToValidate="txtUserCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"
                Visible="false"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvWorklocation" runat="server" ControlToValidate="cmblocation"
                Display="None" ErrorMessage="Please Select Work Loction." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvExtraWorkApplicablefor" runat="server" ControlToValidate="cmbExtraWorkApplicablefor"
                Display="None" ErrorMessage="Please Select Extra work Applicable for." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvGrossSalary" runat="server" ControlToValidate="txtGrossSalary"
                Display="None" ErrorMessage="Please Provide Gross Salary." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSalaryType" runat="server" ControlToValidate="cmbSalaryType"
                Display="None" ErrorMessage="Please Select Salary Payment Mode." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvEmployeeWorkinghr" runat="server" ControlToValidate="dtpEmployeeWorkinghr"
                Display="None" ErrorMessage="Please Provide Employee Working Hours." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvSalaryBaseOn" runat="server" ControlToValidate="cmbSalaryBaseOn"
                Display="None" ErrorMessage="Please Select Salary Base On." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvRefEntryNumber" runat="server" ControlToValidate="txtRefEntryNumber" Visible="false"
                Display="None" ErrorMessage="Please Provide Application reference no." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvGender" runat="server" ControlToValidate="cmbGender"
                Display="None" ErrorMessage="Please Select Gender." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvShiftCode" runat="server" ControlToValidate="cmbShift"
                Display="None" ErrorMessage="Please Provide Shift ." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvContactNo" runat="server" ControlToValidate="txtContactNo"
                Display="None" ErrorMessage="Please Provide Contact No." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqftDepartment" runat="server" ControlToValidate="cmbDepartment"
                Display="None" ErrorMessage="Please Select Department." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqftCurrentProcess" runat="server" ControlToValidate="cmbCurrentProcess"
                Display="None" ErrorMessage="Please Select Current Process." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfCategory" runat="server" ControlToValidate="cmbCategory"
                Display="None" ErrorMessage="Please Select Type." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfSubCategory" runat="server" ControlToValidate="cmbSubCategory"
                Display="None" ErrorMessage="Please Select Category." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfSubCategory1" runat="server" ControlToValidate="cmbSubCategory1"
                Display="None" ErrorMessage="Please Select Sub Category." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfQulification" runat="server" ControlToValidate="cmbQualification"
                Display="None" ErrorMessage="Please Select Qualificition." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqftState" runat="server" ControlToValidate="cmbState"
                Display="None" ErrorMessage="Please Select State." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqftworkState" runat="server" ControlToValidate="cmbWorkState"
                Display="None" ErrorMessage="Please Select Work State." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqftEmployeetype" runat="server" ControlToValidate="cmbEmployeetype"
                Display="None" ErrorMessage="Please Select Employee Type." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvCity" runat="server" ControlToValidate="cmbCity"
                Display="None" ErrorMessage="Please Select City." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvWorkCity" runat="server" ControlToValidate="cmbWorkCity"
                Display="None" ErrorMessage="Please Select Work City." SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqftGeneralLedgerAccount" Visible="false" runat="server" ControlToValidate="txtGeneralLedgerAccountCode"
                Display="None" ErrorMessage="Please Provide General Ledger Account" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvOrganizationUnit" runat="server" ControlToValidate="txtOrganizationUnitCode"
                Display="None" ErrorMessage="Please Provide Organization Unit" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDateOfBirth" runat="server" ControlToValidate="dtpDateOfBirth"
                Display="None" ErrorMessage="Please Select Date Of Birth" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDateOfJoin" runat="server" ControlToValidate="dtpDateOfJoin"
                Display="None" ErrorMessage="Please Select Date Of Join" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvMaritalStatus" runat="server" ControlToValidate="cmbMaritalStatus"
                Display="None" ErrorMessage="Please Select Marital Status" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvrblistAadhar" runat="server" ControlToValidate="rblistAadhar"
                Display="None" ErrorMessage="Please Select Aadhar Card Info." SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvrAdharcardno" runat="server" ControlToValidate="txtAdharcardno"
                Display="None" ErrorMessage="Please Provide Aadhar Card No Or Enrolment ID No" SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvtxtAadhaarCardName" runat="server" ControlToValidate="txtAadhaarCardName"
                Display="None" ErrorMessage="Please Provide Name As Per Aadhaar Card." SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>

            <%-- <asp:RequiredFieldValidator ID="rqfvrActivityInterest" runat="server" ControlToValidate="txtActivityInterest"
                Display="None" ErrorMessage="Please Provide Activity and Interest." SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvrBrief" runat="server" ControlToValidate="txtBrief"
                Display="None" ErrorMessage="Please Provide Brief." SetFocusOnError="true" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
        </asp:Panel>

    </form>
</body>
</html>

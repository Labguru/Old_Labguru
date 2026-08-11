<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_TEmployeeAssignment.aspx.cs"
    Inherits="DentaSoft.HR.pg_hr_TEmployeeAssignment" Theme="MetaCubeSkin" StylesheetTheme="HRSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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
        <telerik:RadScriptBlock ID="RadScriptBlock2" runat="server">

            <script type="text/javascript">

                function centerLoadingPanel() {

                    centerElementOnScreen($get("<%= RadAjaxLoadingPanel1.ClientID %>"));
                }

            </script>

        </telerik:RadScriptBlock>
    </telerik:RadScriptBlock>
</head>
<body id="body1" runat="server">
    <form id="frmTEmployeeAssignment" runat="server" defaultbutton="btnrdwinClose">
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
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnEmployeeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbAssignmentNo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlHeader" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtGradeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnGradeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSupervisorCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnSupervisorCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPositionCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPositionCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDepartmentCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnDepartmentCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtGradeCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtJobCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnJobCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCompanyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCompanyCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtGeneralLedgerAccountCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnGeneralLedgerAccount">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtOUCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnOU">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtWarehouseCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnWarehouse">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtReasonForChange">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnEmployeereason">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="chkIsMemberOfSalesTeam">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="chkIsMemberOfSalesTeam" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlSalesComm_HierarchyConfirgationInformation"
                        UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdJobResponsibility">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtCostCenterCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnCostCenter">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpageEmployeeAsignment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbNumberingSystem">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbNumberingSystem" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtNumberingTypeDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="lblTransactionNo" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="EMPLOYEE ASSIGNMENT" SkinID="ScreenInformation"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help" TabIndex="-1"></asp:HyperLink>
                <img alt="" src="../Image/HR_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <%--<h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Sales Quotation" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3> --%>
        <div class="Control_Holder">
            <asp:Panel ID="pnlHeader" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD2">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblEmployee" runat="server" Text="Employee" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtEmployeeCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                OnTextChanged="txtEmployee_TextChanged" TabIndex="1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            &nbsp;
                            <asp:ImageButton TabIndex="-1" ID="imgbtnEmployeeCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnEmployeeCode_click" />
                            <%--<asp:RequiredFieldValidator ID="rqfvEmployeeCode" runat="server" ControlToValidate="txtEmployeeCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtEmployeeDescription" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                            <asp:HiddenField ID="hdfEmployeeCostCenterID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="HR_Combo" TabIndex="2">
                            </telerik:RadComboBox>
                            <%--<asp:RequiredFieldValidator ID="rqfcmbStatus" runat="server" ControlToValidate="cmbStatus"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblAssignmentNo" runat="server" Text="Assignment no."></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbAssignmentNo" AutoPostBack="true" runat="server" SkinID="HR_Combo"
                                OnSelectedIndexChanged="cmbAssignmentNo_SelectedIndexChanged" TabIndex="3">
                            </telerik:RadComboBox>
                            <%--<asp:RequiredFieldValidator ID="rqfvAssignmentNo" runat="server" ControlToValidate="cmbAssignmentNo"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                        </td>
                        <td>
                            <asp:Label ID="lblEmployeetype" runat="server" Text="Employee type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbEmployeetype" runat="server" Enabled="false">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblEffectiveFromCap" runat="server" Text="Assignment date" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td class="calendar">
                           <%-- <asp:TextBox ID="txtEffectiveFrom" runat="server" SkinID="HR_TextBox_For_Date" AutoPostBack="true"
                                OnTextChanged="ValidateSelectedDate_TextChanged" TabIndex="4" />
                            <asp:Calendar ID="calEffectiveFrom" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                                OnSelectionChanged="calEffectiveFrom_SelectionChanged"></asp:Calendar>
                            <asp:PopupControlExtender ID="pceEffectiveFrom" runat="server" TargetControlID="txtEffectiveFrom"
                                PopupControlID="calEffectiveFrom" BehaviorID="EffectiveFrom">
                            </asp:PopupControlExtender>--%>
                                 <telerik:RadDatePicker SkinID="HR_DTP" ID="dtpNewEffectiveFrom" runat="server" TabIndex="4">
                                            </telerik:RadDatePicker>
                        </td>
                        <td>
                            <asp:Label ID="lblDateOfJoinigCap" runat="server" Text="Date of joining"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtDateofJoining" runat="server" SkinID="HR_TextBox_For_Date" ReadOnly="true"
                                TabIndex="-1" />
                        </td>
                        <td>
                        </td>
                        <td>
                            <asp:CheckBox ID="chkIsMemberOfSalesTeam" runat="server" Text="Member of sales promotion team"
                                AutoPostBack="true" OnCheckedChanged="chkIsMemberOfSalesTeam_CheckedChanged"
                                TabIndex="5" />
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <asp:Panel ID="pnlRadTabStrip" runat="server">
        <table class="PanelTable">
            <tr>
                <td>
                    <telerik:RadTabStrip ID="rdtabEmployeeAsignment" runat="server" MultiPageID="rdmulpageEmployeeAsignment"
                        SkinID="HR_RadTabStrip" SelectedIndex="0">
                        <Tabs>
                            <telerik:RadTab Text="Organization Attributes" PageViewID="pgvOrganizationAttributes"
                                Selected="true" TabIndex="6">
                            </telerik:RadTab>
                            <telerik:RadTab Text="Position Information" PageViewID="pgvPositionInfo" TabIndex="13">
                            </telerik:RadTab>
                            <telerik:RadTab Text="Reporting Relationship" PageViewID="pgvReportingRelationship"
                                TabIndex="18">
                            </telerik:RadTab>
                            <telerik:RadTab Text="Statutory Information" PageViewID="pgvStatutoryInfo" TabIndex="17">
                            </telerik:RadTab>
                        </Tabs>
                    </telerik:RadTabStrip>
                    <telerik:RadMultiPage ID="rdmulpageEmployeeAsignment" runat="server" SelectedIndex="0"
                        SkinID="HR_MultiPage" Height="170px">
                        <telerik:RadPageView ID="pgvOrganizationAttributes" runat="server" SkinID="HR_RadPageView_Without_Border">
                            <div class="Control_Holder">
                                <asp:Panel ID="pnlorganizationAttributes" runat="server">
                                    <table class="PanelTable" border="0">
                                        <tr>
                                            <td class="TD1">
                                            </td>
                                            <td class="TD2">
                                            </td>
                                            <td class="TD3">
                                            </td>
                                            <td class="TD4">
                                            </td>
                                            <td class="TD5">
                                            </td>
                                            <td class="TD6">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblCompany" runat="server" Text="Company" SkinID="RequiredField"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtCompanyCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                                    OnTextChanged="txtCompanyCode_TextChanged" TabIndex="7">
                                                </telerik:RadTextBox>
                                                &nbsp;
                                                <asp:ImageButton TabIndex="-1" ID="imgbtnCompanyCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnCompanyCode_click" />
                                                <%--<asp:RequiredFieldValidator ID="rqfvCompanyCode" runat="server" ControlToValidate="txtCompanyCode"
                                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtCompanyDescription" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfCompanyID" runat="server" />
                                                <asp:HiddenField ID="hdfColIndex" runat="server" />
                                            </td>
                                            <td>
                                                <asp:Label ID="lblRegulatoryRegin" runat="server" Text="Regulatory region"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadComboBox ID="cmbRegulatoryRegin" runat="server" SkinID="HR_Combo" TabIndex="8">
                                                </telerik:RadComboBox>
                                                <%--<asp:RequiredFieldValidator ID="rqfvRegulatoryRegin" runat="server" ControlToValidate="cmbRegulatoryRegin"
                                                    Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblOUCode" runat="server" Text="Organization unit"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtOUCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                                    OnTextChanged="txtOUCode_TextChanged" TabIndex="9">
                                                </telerik:RadTextBox>
                                                &nbsp;
                                                <asp:ImageButton TabIndex="-1" ID="imgbtnOU" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnOU_click" />
                                                <%-- <asp:RequiredFieldValidator ID="rqfvOU" runat="server" 
                                                            ControlToValidate="txtOUCode" Display="None" ErrorMessage="*" 
                                                            SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtOUDescription" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfOUID" runat="server" />
                                            </td>
                                        </tr>
                                        <tr style="visibility:hidden">
                                            <td>
                                                <asp:Label ID="lblWarehouseCode" runat="server" Text="Warehouse"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtWarehouseCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                                    OnTextChanged="txtWarehouseCode_TextChanged" TabIndex="10">
                                                </telerik:RadTextBox>
                                                &nbsp;
                                                <asp:ImageButton TabIndex="-1" ID="imgbtnWarehouse" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnWarehouse_click" />
                                                <%--<asp:RequiredFieldValidator ID="rqfvWarehouse" runat="server" 
                                                            ControlToValidate="txtWarehouseCode" Display="None" ErrorMessage="*" 
                                                            SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtWarehouseDescription" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfWarehouseID" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblCostCenterCode" runat="server" Text="New cost center"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtCostCenterCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                                    OnTextChanged="txtCostCenterCode_TextChanged" TabIndex="11">
                                                </telerik:RadTextBox>
                                                &nbsp;
                                                <asp:ImageButton TabIndex="-1" ID="imgbtnCostCenter" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnCostCenter_Click" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtCostCenter" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfCostCenterID" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblNumberingSystem" runat="server" Text="Cost center hierarchy no. system"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadComboBox ID="cmbNumberingSystem" runat="server" SkinID="HR_Combo" TabIndex="12"
                                                    HighlightTemplatedItems="true" AutoPostBack="true" OnSelectedIndexChanged="cmbNumberingSystem_SelectedIndexChanged">
                                                    <ItemTemplate>
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblCode" runat="server" Text='<%# Eval("Code")%>'></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblDescription" runat="server" Text='<%# Eval("Description")%>' Visible="false"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblEffectiveFrom" runat="server" Text='<%# Eval("EffectiveFrom")%>'
                                                                        Visible="false"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblEffectiveTo" runat="server" Text='<%# Eval("EffectiveTo")%>' Visible="false"></asp:Label>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </telerik:RadComboBox>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtNumberingTypeDescription" runat="server" SkinID="HR_Text_ReadOnly"
                                                    AutoCompleteType="Disabled" TabIndex="-1">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblGeneralLedgerAccount" runat="server" Text="Expense account" SkinID="RequiredField"
                                                    Visible="false"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtGeneralLedgerAccountCode" TabIndex="9"
                                                    OnTextChanged="txtGeneralLedgerAccountCode_TextChanged" AutoPostBack="true" AutoCompleteType="Disabled"
                                                    runat="server" Visible="false">
                                                </telerik:RadTextBox>
                                                &nbsp;
                                                <asp:ImageButton TabIndex="-1" ID="imgbtnGeneralLedgerAccount" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnGeneralLedgerAccount_Click" Visible="false" />
                                                <asp:HiddenField ID="hdfGeneralLedgerAccountID" runat="server" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtGeneralLedgerAccount" runat="server" SkinID="HR_Text_ReadOnly"
                                                    TabIndex="-1" Visible="false">
                                                </telerik:RadTextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </div>
                        </telerik:RadPageView>
                        <telerik:RadPageView ID="pgvPositionInfo" runat="server" SkinID="HR_RadPageView_Without_Border">
                            <div class="Control_Holder">
                                <asp:Panel ID="pnlPositionInfo" runat="server">
                                    <table class="PanelTable" border="0">
                                        <tr>
                                            <td class="TD1">
                                            </td>
                                            <td class="TD2">
                                            </td>
                                            <td class="TD3">
                                            </td>
                                            <td class="TD4">
                                            </td>
                                            <td class="TD5">
                                            </td>
                                            <td class="TD6">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblDepartment" runat="server" Text="Department" SkinID="RequiredField"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtDepartmentCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                                    OnTextChanged="txtDepartmentCode_TextChanged" TabIndex="14">
                                                </telerik:RadTextBox>
                                                &nbsp;
                                                <asp:ImageButton TabIndex="-1" ID="imgbtnDepartmentCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnDepartmentCode_click" />
                                                <%--<asp:RequiredFieldValidator ID="rqfvDepartmentCode" runat="server" ControlToValidate="txtDepartmentCode"
                                                    Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtDepartmentDescription" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfDepartmentID" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblJob" runat="server" Text="Job" SkinID="RequiredField"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtJobCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                                    OnTextChanged="txtJobCode_TextChanged" TabIndex="15">
                                                </telerik:RadTextBox>
                                                &nbsp;
                                                <asp:ImageButton TabIndex="-1" ID="imgbtnJobCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnJobCode_click" />
                                                <%--<asp:RequiredFieldValidator ID="rqfvJobCode" runat="server" ControlToValidate="txtJobCode"
                                                    Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtJobDescription" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfJobID" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblGrade" runat="server" Text="Grade" SkinID="RequiredField"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtGradeCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                                    OnTextChanged="txtGradeCode_OnTextChanged" TabIndex="16">
                                                </telerik:RadTextBox>
                                                &nbsp;
                                                <asp:ImageButton TabIndex="-1" ID="imgbtnGradeCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnGradeCode_click" />
                                                <%--<asp:RequiredFieldValidator ID="rqfvGradeCode" runat="server" ControlToValidate="txtGradeCode"
                                                    Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtGradeDescription" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfGradeID" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblPosition" runat="server" Text="Position" SkinID="RequiredField"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtPositionCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                                    OnTextChanged="txtPositionCode_OnTextChanged" TabIndex="17">
                                                </telerik:RadTextBox>
                                                &nbsp;
                                                <asp:ImageButton TabIndex="-1" ID="imgbtnPositionCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnPositionCode_click" />
                                                <%--<asp:RequiredFieldValidator ID="rqfvPositionCode" runat="server" ControlToValidate="txtPositionCode"
                                                    Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtPositionDescription" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfPositionID" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </div>
                        </telerik:RadPageView>
                        <telerik:RadPageView ID="pgvReportingRelationship" runat="server" SkinID="HR_RadPageView_Without_Border">
                            <div class="Control_Holder">
                                <asp:Panel ID="pnlReportingRelation" runat="server">
                                    <table class="PanelTable" border="0">
                                        <tr>
                                            <td class="TD1">
                                            </td>
                                            <td class="TD2">
                                            </td>
                                            <td class="TD3">
                                            </td>
                                            <td class="TD4">
                                            </td>
                                            <td class="TD5">
                                            </td>
                                            <td class="TD6">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblSupervisor" runat="server" Text="Supervisor"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtSupervisorCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                                    OnTextChanged="txtSupervisorCode_OnTextChanged" TabIndex="19">
                                                </telerik:RadTextBox>
                                                &nbsp;
                                                <asp:ImageButton TabIndex="-1" ID="imgbtnSupervisorCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnSupervisorCode_click" />
                                                <%--<asp:RequiredFieldValidator ID="rqfvSupervisorCode" runat="server" ControlToValidate="txtSupervisorCode"
                                                    Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtSupervisorDescription" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfSupervisorID" runat="server" />
                                            </td>
                                            <td>
                                                <asp:Label ID="lblrrAssignmentNo" runat="server" Text="Assignment no."></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtSupervisorAssignmentNo" runat="server" SkinID="HR_Text_ReadOnly"
                                                    AutoPostBack="true">
                                                </telerik:RadTextBox>
                                                &nbsp;
                                                <asp:HiddenField ID="hdfsupervisorAssignmentID" runat="server" />
                                                <asp:HiddenField ID="hdfSupervisorAssignmentReferenceID" runat="server" />
                                                <%--<asp:RequiredFieldValidator ID="rqfvSupervisorAssignmentNo" runat="server" ControlToValidate="txtSupervisorAssignmentNo"
                                                    Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblDepartment1" runat="server" Text="Department"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtDepartment1Code" runat="server" SkinID="HR_Text_ReadOnly_Mid"
                                                    AutoPostBack="true">
                                                </telerik:RadTextBox>
                                                <%--<asp:RequiredFieldValidator ID="rqfvDepartment1Code" runat="server" 
                                                            ControlToValidate="txtDepartment1Code" Display="None" ErrorMessage="*" 
                                                            SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtDepartment1Description" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfDepartment1ID" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblJob1" runat="server" Text="Job"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtJob1Code" runat="server" SkinID="HR_Text_ReadOnly_Mid"
                                                    AutoPostBack="true">
                                                </telerik:RadTextBox>
                                                <%--<asp:RequiredFieldValidator ID="rqfvJob1Code" runat="server" 
                                                            ControlToValidate="txtJob1Code" Display="None" ErrorMessage="*" 
                                                            SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtJob1Description" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfJob1ID" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblPosition1" runat="server" Text="Position"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtPosition1Code" runat="server" SkinID="HR_Text_ReadOnly_Mid"
                                                    AutoPostBack="true">
                                                </telerik:RadTextBox>
                                                <%-- <asp:RequiredFieldValidator ID="rqfvPosition1Code" runat="server" 
                                                            ControlToValidate="txtPosition1Code" Display="None" ErrorMessage="*" 
                                                            SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtPosition1Description" runat="server" TabIndex="-1" SkinID="HR_Text_ReadOnly">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfPosition1ID" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </div>
                        </telerik:RadPageView>
                        <telerik:RadPageView ID="pgvStatutoryInfo" runat="server" SkinID="HR_RadPageView_Without_Border">
                            <div class="Control_Holder">
                                <asp:Panel ID="pnlStatutoryInfo" runat="server">
                                    <table class="PanelTable" border="0">
                                        <tr>
                                            <td class="TD1">
                                            </td>
                                            <td class="TD2">
                                            </td>
                                            <td class="TD3">
                                            </td>
                                            <td class="TD4">
                                            </td>
                                            <td class="TD5">
                                            </td>
                                            <td class="TD6">
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblReasonForChange" runat="server" Text="Reason for change"></asp:Label>
                                            </td>
                                            <td>
                                                <telerik:RadTextBox ID="txtReasonForChange" runat="server" SkinID="HR_Text_Mid" OnTextChanged="txtReasonForChange_TextChanged"
                                                    AutoPostBack="true" AutoCompleteType="Disabled" TabIndex="21">
                                                </telerik:RadTextBox>
                                                &nbsp;
                                                <asp:ImageButton TabIndex="-1" ID="imgbtnEmployeereason" runat="server" ImageUrl="../Image/Component_Search.png"
                                                    OnClick="imgbtnEmployeereason_click" />
                                            </td>
                                            <td colspan="2">
                                                <telerik:RadTextBox ID="txtReasonForChangeDesc" runat="server" SkinID="HR_Text_ReadOnly"
                                                    TabIndex="-1" AutoCompleteType="Disabled">
                                                </telerik:RadTextBox>
                                                <asp:HiddenField ID="hdfReasonForChangeID" runat="server" />
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </div>
                        </telerik:RadPageView>
                    </telerik:RadMultiPage>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblJobResponsibility" runat="server" Text="Job Responsibility" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label>
            </a>
        </h3>
        <div class="Control_Holder">
            <table class="PanelTable" border="0">
                <tr>
                    <td>
                        <telerik:RadGrid SkinID="HR_Grid_Without_Height" ID="grdJobResponsibility" runat="server"
                            OnPreRender="grdJobResponsibility_PreRender" OnItemDataBound="grdJobResponsibility_ItemDataBound"
                            OnItemCreated="grdJobResponsibility_ItemCreated" OnNeedDataSource="grdJobResponsibility_NeedDataSource"
                            ClientSettings-Scrolling-SaveScrollPosition="false" OnItemCommand="grdJobResponsibility_ItemCommand"
                            Height="175px">
                            <MasterTableView CommandItemDisplay="Top">
                                <CommandItemTemplate>
                                    <table id="tblCommandItem" runat="server">
                                        <tr>
                                            <td>
                                                <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                    onkeydown="AddNewRow(grdJobResponsibility)" TabIndex="22">
                                                </asp:LinkButton>
                                            </td>
                                            <td>
                                                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                <asp:Label ID="lblFixedColumnText" Text="Selected Job Responsibility : " runat="server"
                                                    Font-Bold="true" SkinID="NoSkin"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblFixedColumnValue" runat="server" SkinID="NoSkin" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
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
                                    <telerik:GridNumericColumn DataField="EmployeeResponsibilityID" UniqueName="EmployeeResponsibilityID"
                                        Visible="false" NumericType="Number" DataType="System.Int32" />
                                    <telerik:GridNumericColumn DataField="EmployeeID" UniqueName="EmployeeID" HeaderText="EmployeeID"
                                        DataType="System.Int32" HeaderStyle-Width="150px" NumericType="Number" Visible="false"
                                        ReadOnly="true" />
                                    <telerik:GridNumericColumn DataField="AmendmentNo" UniqueName="AmendmentNo" HeaderText="Amendment"
                                        HeaderStyle-Width="150px" DataType="System.Byte" NumericType="Number" Visible="false"
                                        ReadOnly="true" />
                                    <telerik:GridNumericColumn DataField="JobResponsibilityID" UniqueName="JobResponsibilityID#"
                                        Visible="false" NumericType="Number" />
                                    <telerik:GridBoundColumn DataField="JobResponsibilityCode" UniqueName="JobResponsibilityCode@"
                                        HeaderStyle-Font-Bold="true" HeaderText="Job Responsibility Code" HeaderStyle-Width="180px"
                                        ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                        ReadOnly="false" />
                                    <telerik:GridBoundColumn DataField="JobResponsibility" UniqueName="JobResponsibility$"
                                        HeaderText="Job Responsibility" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                        ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                    <telerik:GridDropDownColumn DataField="DurationID" HeaderText="Job Frequency" UniqueName="DurationID#"
                                        DataType="System.String" HeaderStyle-Width="150px" ListTextField="Description"
                                        ListValueField="DurationID" DataSourceID="dsDuration" HeaderStyle-Font-Bold="true" />
                                    <telerik:GridBoundColumn DataField="Duration" UniqueName="Duration" HeaderStyle-Font-Bold="true"
                                        HeaderStyle-Width="250px" DataType="System.String" Visible="false" />
                                    <telerik:GridCheckBoxColumn DataField="IsMandatory" UniqueName="IsMandatory" DataType="System.Boolean"
                                        Visible="false">
                                    </telerik:GridCheckBoxColumn>
                                    <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                         ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                        ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                    <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                          ReadOnly="true" HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                        HeaderStyle-Font-Italic="true" />
                                </Columns>
                            </MasterTableView>
                            <%-- <ClientSettings AllowKeyboardNavigation="true" >
		                            <Scrolling AllowScroll="true" SaveScrollPosition="true" EnableVirtualScrollPaging="True"/>
		                            <Selecting AllowRowSelect="true" />
		                            <KeyboardNavigationSettings FocusKey="G" InitInsertKey="H" />
		                        </ClientSettings>--%>
                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <%--<div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader2" runat="server" Text="Sales Commission And Hierarchy Confirgation Information"
                    SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlSalesComm_HierarchyConfirgationInformation" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD2">
                        </td>
                        <td class="TD1">
                        </td>
                        <td class="TD2">
                        </td>
                        <td class="TD2">
                        </td>
                        <td class="TD2">
                        </td>
                        <td class="TD2">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:LinkButton ID="lnkSalesComm_HierarchyConfirgationdetail" runat="server" Text="Sales Commission And Hierarchy Confirgation"
                                CssClass="Operation_Button" TabIndex="21"></asp:LinkButton>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>--%>
    <table class="OperationButton_Table" border="0">
        <tr>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        SkinID="HR_Operation_Button" ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                        CommandName="Save" TabIndex="23" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" SkinID="HR_Operation_Button" OnClick="btnClear_Click" CommandName="Clear"
                        TabIndex="24" />
                    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                        Width="45px" SkinID="HR_Operation_Button" OnClick="btnDelete_Click" CommandName="Delete"
                        TabIndex="25" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" SkinID="HR_Operation_Button" CommandName="Refresh" OnClick="btnRefresh_Click"
                        TabIndex="26" />
                    <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        Width="87px" SkinID="HR_Operation_Button" ValidationGroup="SavingValidation"
                        CommandName="SaveAndAuthorize" TabIndex="27" OnClick="btnSaveAndAuthorize_Click" />
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" TabIndex="28" OnClick="btnLanguage_Click"
                        Visible="false" />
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
    <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
        runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
        Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
        <table class="PanelTable">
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
                    <asp:Label ID="lblAuthorizedByCap" runat="server" Text="Authorized by : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblAuthorizedBy" runat="server"></asp:Label>
                </td>
                <td align="right">
                    <asp:Label ID="lblAuthorizationDateCap" runat="server" Text="Authorization date : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblAuthorizationDate" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:SqlDataSource ID="dsDuration" runat="server" OnInit="dsDuration_Init"></asp:SqlDataSource>
    <asp:Button runat="server" ID="btnrdwinClose" Style="display: none;" OnClick="btnrdwinClose_Click" />
    <asp:HiddenField ID="hdfSearchComponent" runat="server" />
    <asp:HiddenField ID="hdfFixedColumnText1" runat="server" Value="1" />
    <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
        Style="display: none;" />
    <asp:HiddenField ID="hdfItemCommandLabelName" runat="server" Value="1" />
    </form>
</body>
</html>

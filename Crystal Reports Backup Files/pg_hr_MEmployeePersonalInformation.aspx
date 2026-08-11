<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_MEmployeePersonalInformation.aspx.cs"
    Inherits="DentaSoft.HR.pg_hr_MEmployeePersonalInformation" Theme="MetaCubeSkin"
    StylesheetTheme="HRSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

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
    <form id="frmMEmployeePersonalInformation" runat="server" defaultbutton="btnrdwinClose">
        <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
        </telerik:RadScriptManager>
        <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" IsSticky="true">
            <asp:Image ID="Image1" runat="server" ImageUrl="../Image/Loading.gif" />
        </telerik:RadAjaxLoadingPanel>
        <telerik:RadAjaxManager ID="ajxmngr" runat="server" EnablePageHeadUpdate="false"
            OnAjaxRequest="ajxmngr_AjaxRequest" ClientEvents-OnRequestStart="centerLoadingPanel"
            ClientEvents-OnResponseEnd="OnResponseEnd" DefaultLoadingPanelID="RadAjaxLoadingPanel1">
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <%--<telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />--%>
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="rbimgEmployeePhoto">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnRemoveLogo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rbimgEmployeePhoto" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEmployeeCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtDateOfJoin">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtProbationPeriodUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDurationTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtConfirmationDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="calDateOfJoin">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtProbationPeriodUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDurationTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtConfirmationDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtProbationPeriodUnit">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtProbationPeriodUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDurationTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtConfirmationDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="cmbInvoice_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbInvoice_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbInvoice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbInvoice">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="cmbInvoice_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="cmbInvoice" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="cmbDurationTypeID">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtProbationPeriodUnit" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="cmbDurationTypeID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtConfirmationDate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="chkRaiseEmployeeDocumentExpiryAlert">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblUsercode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUserCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfUserID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUserDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtUserCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtUserCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfUserID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUserDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnUser">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnUser" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUserCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfUserID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtUserDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtAirticketCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtAirticketCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAirticket" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAirticket" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnAirticket">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnAirticket" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAirticketCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAirticket" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAirticket" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtSeprationDate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblReasonForSeparation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReasonForSeparation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReasonForSeparationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReasonForSeparationdescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="calSeprationDate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="lblReasonForSeparation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReasonForSeparation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReasonForSeparationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReasonForSeparationdescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtReasonForSeparation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtReasonForSeparation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReasonForSeparationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReasonForSeparationdescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnReasonForSeparation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnReasonForSeparation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReasonForSeparation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfReasonForSeparationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtReasonForSeparationdescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRelation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtRelation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRelationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRelationdescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnRelation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="imgbtnRelation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRelation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfRelationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtRelationdescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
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
                <telerik:AjaxSetting AjaxControlID="imgbtnCostCenter">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenterCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtCostCenter" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfCostCenterID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtEOSCalTemplateCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEOSCalTemplateCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEOSCalTemplate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEOSCalTemplateID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnEOSCalTemplate">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtEOSCalTemplateCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtEOSCalTemplate" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfEOSCalTemplateID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtAssetLocationCode">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtAssetLocationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAssetLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAssetLocationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="imgbtnAssetLocation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="txtAssetLocationCode" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAssetLocation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="hdfAssetLocationID" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="cmbAddress">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbAddress" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtAddressClassDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdAddressInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdAddressInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdAddressInformation" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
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
                <telerik:AjaxSetting AjaxControlID="cmbContact">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="cmbContact" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="txtContactClassDescription" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="grdContactInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="grdContactInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="grdContactInformation" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="btnSearch">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnNext_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkbtnGo_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnSave_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <%--<telerik:AjaxSetting AjaxControlID="btnPrint_Top">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>--%>
                <telerik:AjaxSetting AjaxControlID="btnSearch_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnClear_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnDelete_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="btnRefresh_Top">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkEmployeeInformationReport">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkAssetInformation">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkSalaryStructure">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkEmployeeIncrement">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkEmployeeAssignment">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="lnkEmployeeAttendance">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="rdtabPersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="rdmulpagePersonalInfomation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlVacationInformation" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlReport" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlOperationButton_Top" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                        <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="txtRecord_Top">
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
            </AjaxSettings>
        </telerik:RadAjaxManager>
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="EMPLOYEE PERSONAL INFORMATION"
                        SkinID="ScreenInformation" CssClass="Screen_HeaderInformation"></asp:Label>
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
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton_Top" runat="server" TabIndex="-1">
                        <asp:LinkButton ID="lnkbtnPrevious_Top" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="-1"></asp:LinkButton>
                        <telerik:RadTextBox ID="txtRecord_Top" runat="server" SkinID="HR_Tiny_TextBox_For_RecordCount"
                            AutoPostBack="true" DataType="System.Int32" TabIndex="-1" OnTextChanged="txtRecord_Top_TextChanged">
                        </telerik:RadTextBox>
                        <asp:Label ID="Label3" Height="16px" runat="server" Text="/" TabIndex="-1"></asp:Label>
                        <asp:Label ID="lblRecord_Top" Height="16px" runat="server" CssClass="RecordLable"
                            TabIndex="-1" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext_Top" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            TabIndex="-1" CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo_Top" runat="server" OnClick="lnkbtnGo_Click" Text="Go"
                            TabIndex="-1" CssClass="Operation_Button" CommandName="GoToRecord"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton_Top" runat="server">
                        <%--<telerik:RadComboBox SkinID="HR_Combo_Without_Width" EnableEmbeddedSkins="false"
                        ID="cmbInvoice_Top" TabIndex="-1" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbInvoice_Top_SelectedIndexChanged">
                    </telerik:RadComboBox>--%>
                        <%--<asp:Button ID="btnPrint_Top" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" CommandName="Print" TabIndex="-1" OnClick="btnPrint_Click" />--%>
                        <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                            Width="45px" ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="-1" />
                        <asp:Button ID="btnSearch_Top" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="-1" />
                        <asp:Button ID="btnClear_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="-1" />
                        <asp:Button ID="btnDelete_Top" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" TabIndex="-1" />
                        <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="-1" />
                        <asp:Button ID="btnLanguage_Top" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="-1" OnClick="btnLanguage_Click" />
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
                        <telerik:RadTab Text="Address Information" PageViewID="pgvAddressClass" TabIndex="38">
                        </telerik:RadTab>
                        <telerik:RadTab Text="Contact Information" PageViewID="pgvContactClass" TabIndex="41">
                        </telerik:RadTab>
                    </Tabs>
                </telerik:RadTabStrip>
                <telerik:RadMultiPage ID="rdmulpagePersonalInfomation" runat="server" SelectedIndex="0"
                    SkinID="HR_MultiPage" Height="580px">
                    <telerik:RadPageView ID="pgvBasicInformation" runat="server" SkinID="HR_RadPageView_Without_Border">
                        <div class="Control_Holder_Head">
                            <div class="Control_Holder">
                                <asp:Panel ID="pnlEmployeeInformation" runat="server">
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
                                                            <asp:Label ID="lblEmployeeCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEmployeeCode" runat="server" AutoCompleteType="Disabled"
                                                                TabIndex="2" Width="125px">
                                                            </telerik:RadTextBox>
                                                            <%--<asp:RequiredFieldValidator ID="rqfvEmployeeCode" runat="server" ControlToValidate="txtEmployeeCode"
                                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                                            <asp:ImageButton ID="imgbtnEmployeeCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                                                OnClick="imgbtnEmployeeCode_click" TabIndex="-1" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblEmployeedescription" runat="server" Text="Employee name" SkinID="RequiredAndUniqueField"></asp:Label>
                                                        </td>
                                                        <td colspan="3">
                                                            <telerik:RadTextBox SkinID="HR_Text" ID="txtEmployeeName" runat="server" AutoCompleteType="Disabled"
                                                                TabIndex="3">
                                                            </telerik:RadTextBox>
                                                            <%--<asp:RequiredFieldValidator ID="rqfvEmployeeName" runat="server" ControlToValidate="txtEmployeeName"
                                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                                            <asp:HiddenField ID="hdfEmployeeID" runat="server" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblGender" runat="server" Text="Gender" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbGender" runat="server" TabIndex="4">
                                                            </telerik:RadComboBox>
                                                            <%--<asp:RequiredFieldValidator ID="rqfvgender" runat="server" ControlToValidate="cmbGender"
                                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblDateOfBirth" runat="server" Text="Date of birth" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td class="calendar">
                                                            <asp:TextBox ID="txtDateOfBirth" runat="server" ValidationGroup="SavingValidation"
                                                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="HR_TextBox_For_Date"
                                                                TabIndex="5" />
                                                            <asp:Calendar ID="calDateOfBirth" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                                                                OnSelectionChanged="calDateOfBirth_SelectionChanged"></asp:Calendar>
                                                            <asp:PopupControlExtender ID="pceDateOfBirth" runat="server" TargetControlID="txtDateOfBirth"
                                                                PopupControlID="calDateOfBirth" BehaviorID="DateOfBirth" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblnationality" runat="server" Text="Nationality"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbnationality" runat="server" TabIndex="6">
                                                            </telerik:RadComboBox>
                                                            <%--<asp:RequiredFieldValidator ID="rqfvnationality" runat="server" ControlToValidate="cmbnationality"
                                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblEmployeetype" runat="server" Text="Employee type" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbEmployeetype" runat="server" TabIndex="7"
                                                                DropDownWidth="250%">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblReligion" runat="server" Text="Religion"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbReligion" runat="server" TabIndex="8">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblbloodGroup" runat="server" Text="Blood Group"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbBloodGroup" runat="server" TabIndex="9">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2">
                                                            <asp:CheckBox ID="chkTicketMoneyApllicable" runat="server" Text="Ticket money applicable"
                                                                AutoPostBack="true" OnCheckedChanged="chkTicketMoneyApllicable_CheckedChanged"
                                                                TabIndex="10" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblAirticket" runat="server" Text="Air ticket"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox ID="txtAirticketCode" runat="server" SkinID="HR_Text_Mid" AutoCompleteType="Disabled"
                                                                TabIndex="11" AutoPostBack="true" Width="125px" OnTextChanged="txtAirticketCode_TextChanged"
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
                                                </table>
                                            </td>
                                            <td class="TD2" align="right" valign="top">
                                                <table class="PanelTable" border="0">
                                                    <tr>
                                                        <td class="TD1"></td>
                                                        <td class="TD2"></td>
                                                    </tr>
                                                    <tr>
                                                        <td>&nbsp;
                                                        </td>
                                                        <td valign="top">
                                                            <telerik:RadBinaryImage ID="rbimgEmployeePhoto" runat="server" Width="85%" Height="95px"
                                                                AutoAdjustImageControlSize="false" ResizeMode="None" />
                                                            <%--<telerik:RadBinaryImage ID="rbimgEmployeePhoto" runat="server" Width="120px" Height="95px"
                                                            ResizeMode="Crop" />--%>
                                                            <br />
                                                            <asp:Button ID="btnUpload" runat="server" Text="Change Photo" Height="19%" CssClass="Button"
                                                                Width="80%" TabIndex="12" />
                                                            <asp:ImageButton ID="imgbtnRemoveLogo" runat="server" ImageUrl="../Image/Cancel.gif"
                                                                OnClick="imgbtnRemoveLogo_OnClick" TabIndex="-1" ToolTip="Remove Photo" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                                <asp:Panel ID="Panel1" runat="server">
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
                                                            <asp:Label ID="lblRefEntryNumber" runat="server" Text="Appli. reference no."></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox ID="txtRefEntryNumber" runat="server" SkinID="HR_Text_Mid" TabIndex="13">
                                                            </telerik:RadTextBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblMaritalStatus" runat="server" Text="Marital status"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbMaritalStatus" runat="server" TabIndex="14">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblDateOfJoin" runat="server" Text="Date of join" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td class="calendar">
                                                            <asp:TextBox ID="txtDateOfJoin" runat="server" ValidationGroup="SavingValidation"
                                                                AutoPostBack="true" OnTextChanged="txtDateOfJoin_SelectedDateChanged" SkinID="HR_TextBox_For_Date"
                                                                TabIndex="15" />
                                                            <asp:Calendar ID="calDateOfJoin" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                                                                OnSelectionChanged="calDateOfJoin_SelectionChanged"></asp:Calendar>
                                                            <asp:PopupControlExtender ID="pceDateOfJoin" runat="server" TargetControlID="txtDateOfJoin"
                                                                PopupControlID="calDateOfJoin" BehaviorID="DateOfJoin" />
                                                        </td>
                                                        <%--<td>
                                                        <asp:Label ID="lblProbationPeriod" runat="server" Text="Probation period"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <telerik:RadNumericTextBox ID="txtProbationPeriodUnit" runat="server" SkinID="HR_Tiny_TextBox_For_Short"
                                                            MinValue="0" NumberFormat-DecimalDigits="0" EnabledStyle-HorizontalAlign="Right"
                                                            AutoPostBack="true" OnTextChanged="txtProbationPeriodUnit_TextChanged" TabIndex="14">
                                                        </telerik:RadNumericTextBox>
                                                        <telerik:RadComboBox ID="cmbDurationTypeID" runat="server" SkinID="HR_Combo_Mid"
                                                            AutoPostBack="true" OnSelectedIndexChanged="cmbDurationTypeID_SelectedIndexChanged"
                                                            TabIndex="14">
                                                        </telerik:RadComboBox>
                                                    </td>--%>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblConfirmationDate" runat="server" Text="Confirmation date"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtConfirmationDate" runat="server" SkinID="HR_TextBox_For_Date"
                                                                ReadOnly="true" TabIndex="-1" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblActualConfirmationDate" runat="server" Text="Actual confirm. dt."></asp:Label>
                                                        </td>
                                                        <td class="calendar">
                                                            <asp:TextBox ID="txtActualConfirmationDate" runat="server" ValidationGroup="SavingValidation"
                                                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="HR_TextBox_For_Date"
                                                                TabIndex="19" />
                                                            <asp:Calendar ID="calActualConfirmationDate" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                                                                OnSelectionChanged="calActualConfirmationDate_SelectionChanged"></asp:Calendar>
                                                            <asp:PopupControlExtender ID="pceActualConfirmationDate" runat="server" TargetControlID="txtActualConfirmationDate"
                                                                PopupControlID="calActualConfirmationDate" BehaviorID="ActualConfirmationDate" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblOfficialemailid" runat="server" Text="Official email-id"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtOfficialemailid" runat="server"
                                                                TabIndex="20" OnTextChanged="txtOfficialemailid_TextChanged" AutoPostBack="true">
                                                            </telerik:RadTextBox>
                                                        </td>
                                                        <%--<td>
                                                        <asp:Label ID="lblPersonalemailid" runat="server" Text="Personal email-id"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtPersonalemailid" runat="server" AutoCompleteType="Disabled"
                                                            TabIndex="18">
                                                        </telerik:RadTextBox>
                                                    </td>--%>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblRenewalDate" runat="server" Text="Renewal date"></asp:Label>
                                                        </td>
                                                        <td class="calendar">
                                                            <asp:TextBox ID="txtRenewalDate" runat="server" ValidationGroup="SavingValidation"
                                                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="HR_TextBox_For_Date"
                                                                TabIndex="22" />
                                                            <asp:Calendar ID="calRenewalDate" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                                                                OnSelectionChanged="calRenewalDate_SelectionChanged"></asp:Calendar>
                                                            <asp:PopupControlExtender ID="pceRenewalDate" runat="server" TargetControlID="txtRenewalDate"
                                                                PopupControlID="calRenewalDate" BehaviorID="RenewalDate" />
                                                        </td>
                                                        <td colspan="2">
                                                            <asp:CheckBox ID="chkRaiseEmployeeDocumentExpiryAlert" runat="server" Text="Raise employee document expiry alert"
                                                                AutoPostBack="true" OnCheckedChanged="chkRaiseEmployeeDocumentExpiryAlert_CheckedChanged"
                                                                TabIndex="23" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblUsercode" runat="server" Text="User"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtUserCode" runat="server" AutoPostBack="true"
                                                                OnTextChanged="txtUserCode_TextChanged" TabIndex="24">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnUser" runat="server" ImageUrl="../Image/Component_Search.png"
                                                                OnClick="imgbtnUser_click" TabIndex="-1" />
                                                            <asp:HiddenField ID="hdfUserID" runat="server" />
                                                            <%--<asp:RequiredFieldValidator ID="rqfvUser" runat="server" ControlToValidate="txtUserCode"
                                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>--%>
                                                        </td>
                                                        <%--<td colspan="2">
                                                        <telerik:RadTextBox SkinID="HR_Text_ReadOnly" ID="txtUserDescription" runat="server"
                                                            Enabled="false" AutoCompleteType="Disabled" TabIndex="-1">
                                                        </telerik:RadTextBox>
                                                    </td>--%>
                                                        <td colspan="2">
                                                            <asp:CheckBox ID="chkPurchasingGroupMember" runat="server" Text="Purchasing group member"
                                                                AutoPostBack="true" OnCheckedChanged="chkPurchasingGroupMember_CheckedChanged"
                                                                Enabled="false" Visible="false" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <%--<td colspan="2">
                                                        <asp:CheckBox ID="chkSalaryDoesNotDependOnAttendance" runat="server" Text="Include in attendance"
                                                            AutoPostBack="true" TabIndex="22" />
                                                    </td>--%>
                                                        <td>
                                                            <asp:Label ID="lblBonustype" runat="server" Text="Bonus type" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadComboBox SkinID="HR_Combo" ID="cmbbonustype" runat="server" TabIndex="25">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblbonus" runat="server" Text="Bonus" SkinID="RequiredField"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox ID="txtbonus" runat="server" SkinID="HR_Text_Mid_CommissionPercantage_2"
                                                                MaxValue="100" MinValue="0" EnabledStyle-HorizontalAlign="Right" TabIndex="26">
                                                            </telerik:RadTextBox>
                                                            <asp:Label ID="lblPercentage" runat="server" Text="%" Visible="false"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblAgreement" runat="server" Text="Agreement for"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox ID="txtAgreementfor" runat="server" SkinID="HR_Text_For_Byte"
                                                                Width="25%" EnabledStyle-HorizontalAlign="Right" TabIndex="27">
                                                            </telerik:RadTextBox>
                                                            &nbsp; &nbsp;
                                                        <asp:Label ID="lblmonth" runat="server" Text="Months"></asp:Label>
                                                        </td>
                                                    </tr>
                                                    <%--<tr>
                                                    <td colspan="2">
                                                        <asp:CheckBox ID="chkTicketMoneyApllicable" runat="server" Text="Ticket money apllicable"
                                                            AutoPostBack="true" OnCheckedChanged="chkTicketMoneyApllicable_CheckedChanged"
                                                            TabIndex="26" />
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblAirticket" runat="server" Text="Air ticket"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <telerik:RadTextBox ID="txtAirticketCode" runat="server" SkinID="HR_Text_Mid" AutoCompleteType="Disabled"
                                                            TabIndex="27" AutoPostBack="true" Width="125px" OnTextChanged="txtAirticketCode_TextChanged"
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
                                                </tr>--%>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblAssetLocationCode" runat="server" Text="Asset location"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtAssetLocationCode" runat="server"
                                                                AutoPostBack="true" OnTextChanged="txtAssetLocationCode_TextChanged" TabIndex="29"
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
                                                        <td>
                                                            <asp:Label ID="lblCostCenterCode" runat="server" Text="Cost center"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtCostCenterCode" runat="server" AutoPostBack="true"
                                                                OnTextChanged="txtCostCenterCode_TextChanged" TabIndex="30" AutoCompleteType="Disabled">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnCostCenter" runat="server" ImageUrl="../Image/Component_Search.png"
                                                                OnClick="imgbtnCostCenter_Click" TabIndex="-1" />
                                                        </td>
                                                        <%--<td colspan="2">
                                                        <telerik:RadTextBox ID="txtCostCenter" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1"
                                                            AutoCompleteType="Disabled">
                                                        </telerik:RadTextBox>
                                                        <asp:HiddenField ID="hdfCostCenterID" runat="server" />
                                                    </td>--%>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2">
                                                            <asp:CheckBox ID="chkSalaryDoesNotDependOnAttendance" runat="server" Text="Salary does not depend on attendance"
                                                                AutoPostBack="true" TabIndex="31" />
                                                        </td>
                                                        <td colspan="2">
                                                            <asp:CheckBox ID="chkEmployeeIsManager" runat="server" Text="Employee is manager"
                                                                TabIndex="32" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblEOSCalTemplate" runat="server" Text="EOS cal. template"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtEOSCalTemplateCode" runat="server"
                                                                AutoPostBack="true" OnTextChanged="txtEOSCalTemplateCode_TextChanged" TabIndex="33"
                                                                AutoCompleteType="Disabled">
                                                            </telerik:RadTextBox>
                                                            <asp:ImageButton ID="imgbtnEOSCalTemplate" runat="server" ImageUrl="../Image/Component_Search.png"
                                                                OnClick="imgbtnEOSCalTemplate_Click" TabIndex="-1" />
                                                        </td>
                                                    </tr>
                                                    <tr>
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
                                                        <td class="calendar">
                                                            <asp:TextBox ID="txtVacationReentryDate" runat="server" ValidationGroup="SavingValidation"
                                                                AutoPostBack="true" OnTextChanged="ValidateSelectedDate_TextChanged" SkinID="HR_TextBox_For_Date"
                                                                TabIndex="35" />
                                                            <asp:Calendar ID="calVacationReentryDate" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                                                                OnSelectionChanged="calVacationReentryDate_SelectionChanged"></asp:Calendar>
                                                            <asp:PopupControlExtender ID="pceVacationReentryDate" runat="server" TargetControlID="txtVacationReentryDate"
                                                                PopupControlID="calVacationReentryDate" BehaviorID="VacationReentryDate" />
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                            <td class="TD2" valign="top">
                                                <table class="PanelTable" border="0">
                                                    <tr>
                                                        <td class="TD3"></td>
                                                        <td class="TD4"></td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblProbationPeriod" runat="server" Text="Probation period"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox ID="txtProbationPeriodUnit" runat="server" SkinID="HR_Tiny_TextBox"
                                                                MinValue="0" EnabledStyle-HorizontalAlign="Right" AutoPostBack="true" OnTextChanged="txtProbationPeriodUnit_TextChanged"
                                                                TabIndex="16">
                                                            </telerik:RadTextBox>
                                                            <telerik:RadComboBox ID="cmbDurationTypeID" runat="server" SkinID="HR_Combo_Mid"
                                                                AutoPostBack="true" OnSelectedIndexChanged="cmbDurationTypeID_SelectedIndexChanged"
                                                                TabIndex="17">
                                                            </telerik:RadComboBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                            <asp:Label ID="lblPersonalemailid" runat="server" Text="Personal email-id"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtPersonalemailid" runat="server" AutoCompleteType="Disabled"
                                                                TabIndex="21" AutoPostBack="true" OnTextChanged="txtPersonalemailid_TextChanged">
                                                            </telerik:RadTextBox>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td></td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2">
                                                            <telerik:RadTextBox SkinID="HR_Text_ReadOnly" ID="txtUserDescription" runat="server"
                                                                AutoCompleteType="Disabled" TabIndex="-1">
                                                            </telerik:RadTextBox>
                                                        </td>
                                                    </tr>
                                                    <%--<tr>
                                                    <td>
                                                    </td>
                                                </tr>--%>
                                                    <tr>
                                                        <td colspan="2">
                                                            <asp:CheckBox ID="chkEmployeeIsPartner" runat="server" Text="Employee is partner"
                                                                AutoPostBack="true" TabIndex="28" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td></td>
                                                    </tr>
                                                    <%--<tr>
                                                    <td>
                                                        &nbsp;
                                                    </td>
                                                </tr>--%>
                                                    <tr>
                                                        <td colspan="2" valign="bottom">
                                                            <telerik:RadTextBox ID="txtCostCenter" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1"
                                                                AutoCompleteType="Disabled">
                                                            </telerik:RadTextBox>
                                                            <asp:HiddenField ID="hdfCostCenterID" runat="server" />
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td colspan="2" valign="bottom">
                                                            <telerik:RadTextBox ID="txtEOSCalTemplate" runat="server" SkinID="HR_Text_ReadOnly"
                                                                TabIndex="-1" AutoCompleteType="Disabled">
                                                            </telerik:RadTextBox>
                                                            <asp:HiddenField ID="hdfEOSCalTemplateID" runat="server" />
                                                        </td>
                                                    </tr>
                                                </table>
                                                <%-- <table>
                                                <tr>
                                                    <td class="TD3">
                                                    </td>
                                                    <td class="TD4">
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" >
                                                        <telerik:RadTextBox ID="txtCostCenter" runat="server" SkinID="HR_Text_ReadOnly" TabIndex="-1"
                                                            AutoCompleteType="Disabled">
                                                        </telerik:RadTextBox>
                                                        <asp:HiddenField ID="hdfCostCenterID" runat="server" />
                                                    </td>
                                                </tr>
                                            </table>--%>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </div>
                        </div>
                        <div class="Control_Holder_Head">
                            <h3 class="trigger">
                                <a>
                                    <asp:Label ID="lblSeparationInformation" runat="server" Text="Employee Separation Information"
                                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label></a></h3>
                            <div class="Control_Holder">
                                <asp:Panel ID="pnlSeparation" runat="server">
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
                                                            <asp:Label ID="lblSeparationDate" Text="Date of separation" runat="server"></asp:Label>
                                                        </td>
                                                        <td class="calendar">
                                                            <asp:TextBox ID="txtSeprationDate" runat="server" ValidationGroup="SavingValidation"
                                                                AutoPostBack="true" OnTextChanged="txtSeprationDate_SelectedDateChanged" SkinID="HR_TextBox_For_Date"
                                                                TabIndex="36" />
                                                            <asp:Calendar ID="calSeprationDate" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                                                                OnSelectionChanged="calSeprationDate_SelectionChanged"></asp:Calendar>
                                                            <asp:PopupControlExtender ID="pceSeprationDate" runat="server" TargetControlID="txtSeprationDate"
                                                                PopupControlID="calSeprationDate" BehaviorID="SeprationDate" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblReasonForSeparation" runat="server" Text="Separation reason"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtReasonForSeparation" runat="server"
                                                                OnTextChanged="txtReasonForSeparation_TextChanged" AutoPostBack="true" AutoCompleteType="Disabled"
                                                                TabIndex="37">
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
                                                </table>
                                            </td>
                                            <td class="TD2"></td>
                                        </tr>
                                    </table>
                                </asp:Panel>
                            </div>
                        </div>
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
                                                                TabIndex="38" AutoPostBack="true">
                                                            </telerik:RadTextBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblContactNo" runat="server" Text="Contact no."></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtContactNo" runat="server" AutoCompleteType="Disabled"
                                                                TabIndex="39">
                                                            </telerik:RadTextBox>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblRelation" runat="server" Text="Relation"></asp:Label>
                                                        </td>
                                                        <td>
                                                            <telerik:RadTextBox SkinID="HR_Text_Mid" ID="txtRelation" runat="server" AutoPostBack="true"
                                                                OnTextChanged="txtRelation_TextChanged" AutoCompleteType="Disabled" TabIndex="40">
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
                    </telerik:RadPageView>
                    <telerik:RadPageView ID="pgvAddressClass" runat="server" SkinID="HR_RadPageView_Without_Border">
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
                                <td>
                                    <asp:Label ID="lblAddressclass" runat="server" Text="Address template"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadComboBox ID="cmbAddress" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbAddress_SelectedIndexChanged"
                                        TabIndex="39" SkinID="HR_Combo_Mid" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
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
                                                        <asp:HiddenField ID="hdfDeactivate" runat="server" Value='<%# Eval("Deactivate") %>'></asp:HiddenField>
                                                        <asp:HiddenField ID="hdfInfosubtypeID" runat="server" Value='<%# Eval("InfosubtypeID") %>'></asp:HiddenField>
                                                    </td>
                                                    <td style="width: 60px; text-align: center;">
                                                        <asp:CheckBox ID="ckValidationFailed" Enabled="false" runat="server" Checked='<%# Eval("ValidationFailed")%>'
                                                            Visible="false" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </telerik:RadComboBox>
                                </td>
                                <td>
                                    <asp:Label ID="lblAddressclassDescription" runat="server" Text="Description"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadTextBox ID="txtAddressClassDescription" runat="server" SkinID="HR_Text_ReadOnly"
                                        TabIndex="-1">
                                    </telerik:RadTextBox>
                                    <asp:ImageButton ID="imgbtnAddressClassCancel" runat="server" ImageUrl="../Image/Cancel.gif"
                                        OnClick="imgbtnAddressClassCancel_OnClick" TabIndex="-1" />
                                    <asp:ImageButton ID="imgbtnAddressClassConfirm" runat="server" ImageUrl="~/Image/AddRecord.gif"
                                        OnClick="imgbtnAddressClassConfirm_OnClick" TabIndex="-1" />
                                </td>
                            </tr>
                        </table>
                        <telerik:RadGrid ID="grdAddressInformation" runat="server" OnNeedDataSource="grdAddressInformation_NeedDataSource"
                            OnPreRender="grdAddressInformation_PreRender" OnItemDataBound="grdAddressInformation_ItemDataBound"
                            AllowMultiRowEdit="true" SkinID="HR_Grid_Without_Height_Max_Width_NoAddRow" Height="334px"
                            TabIndex="40">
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
                                            <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="HRSkin"
                                                EnableEmbeddedSkins="false" Width="100%" SelectionOnFocus="SelectAll">
                                            </telerik:RadTextBox>
                                            <telerik:RadTextBox ID="txtNumberValue" Visible="false" runat="server" DataType="System.Int32"
                                                Skin="HRSkin" SkinID="Text_Mid_AllowOnlyPositive_ForAddress" EnableEmbeddedSkins="false"
                                                Width="100%">
                                            </telerik:RadTextBox>
                                            <asp:PopupControlExtender ID="pceAddressDateTimeValue" runat="server" PopupControlID="pnlAddressDateTimeValue"
                                                TargetControlID="txtDateTimeValue" BehaviorID="AddressDateTimeValue">
                                            </asp:PopupControlExtender>
                                            <asp:TextBox ID="txtDateTimeValue" Visible="false" runat="server" SkinID="HR_TextBox_For_Date"
                                                Text='<%# Eval("DateValue")%>' OnTextChanged="txtAddressDateTimeValue_TextChanged"
                                                AutoPostBack="true">
                                            </asp:TextBox>
                                            <asp:Panel ID="pnlAddressDateTimeValue" runat="server" Style="display: none">
                                                <table>
                                                    <tr>
                                                        <td class="calendar">
                                                            <asp:Calendar ID="calAddressDateTimeValue" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                                                                OnSelectionChanged="calAddressDateTimeValue_SelectionChanged" OnVisibleMonthChanged="calAddressDateTimeValue_VisibleMonthChanged"></asp:Calendar>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                            <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="HRSkin"
                                                EnableEmbeddedSkins="false" Width="100%">
                                            </telerik:RadComboBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="Language" Visible="false" HeaderStyle-Width="100px"
                                        HeaderText="Language" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                        <EditItemTemplate>
                                            <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif"
                                                TabIndex="-1" />
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                        DataType="System.String" HeaderStyle-Width="250px" Visible="false">
                                        <EditItemTemplate>
                                            <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="HRSkin"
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
                                <td>
                                    <asp:Label ID="lblContactClassCode" runat="server" Text="Contact template"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <telerik:RadComboBox ID="cmbContact" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbContact_SelectedIndexChanged"
                                        SkinID="HR_Combo_Mid" EnableLoadOnDemand="false" HighlightTemplatedItems="true"
                                        DropDownWidth="700px" TabIndex="42">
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
                                                        <asp:HiddenField ID="hdfDeactivate" runat="server" Value='<%# Eval("Deactivate") %>'></asp:HiddenField>
                                                    </td>
                                                    <td style="width: 60px; text-align: center;">
                                                        <asp:CheckBox ID="ckValidationFailed" Enabled="false" runat="server" Checked='<%# Eval("ValidationFailed")%>'
                                                            Visible="false" />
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
                            AllowMultiRowEdit="true" SkinID="HR_Grid_Without_Height_Max_Width_NoAddRow" Height="334px"
                            TabIndex="43">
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
                                            <telerik:RadTextBox ID="txtCharValue" runat="server" Visible="false" Skin="HRSkin"
                                                EnableEmbeddedSkins="false">
                                            </telerik:RadTextBox>
                                            <telerik:RadTextBox ID="txtNumberValue" Visible="false" runat="server" DataType="System.Int32"
                                                Skin="HRSkin" SkinID="Text_Mid_AllowOnlyPositive_ForAddress" EnableEmbeddedSkins="false"
                                                Width="100%">
                                            </telerik:RadTextBox>
                                            <asp:PopupControlExtender ID="pceContactDateTimeValue" runat="server" PopupControlID="pnlContactDateTimeValue"
                                                TargetControlID="txtDateTimeValue" BehaviorID="ContactDateTimeValue">
                                            </asp:PopupControlExtender>
                                            <asp:TextBox ID="txtDateTimeValue" Visible="false" runat="server" SkinID="HR_TextBox_For_Date"
                                                Text='<%# Eval("DateValue")%>' OnTextChanged="txtContactDateTimeValue_TextChanged"
                                                AutoPostBack="true">
                                            </asp:TextBox>
                                            <asp:Panel ID="pnlContactDateTimeValue" runat="server" Style="display: none">
                                                <table>
                                                    <tr>
                                                        <td class="calendar">
                                                            <asp:Calendar ID="calContactDateTimeValue" runat="server" TabIndex="-1" SkinID="HR_Calendar"
                                                                OnSelectionChanged="calContactDateTimeValue_SelectionChanged" OnVisibleMonthChanged="calContactDateTimeValue_VisibleMonthChanged"></asp:Calendar>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                            <telerik:RadComboBox ID="cmbValidRanges" Visible="false" runat="server" Skin="HRSkin"
                                                EnableEmbeddedSkins="false">
                                            </telerik:RadComboBox>
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="Language" Visible="false" HeaderStyle-Width="100px"
                                        HeaderText="Language" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                        <EditItemTemplate>
                                            <asp:ImageButton ID="imgbtnLanguage" runat="server" ImageUrl="../Image/Language.gif"
                                                TabIndex="-1" />
                                        </EditItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn DataField="Description1" UniqueName="Description1" HeaderText="Description(Org. Lang.)"
                                        DataType="System.String" HeaderStyle-Width="250px" Visible="false">
                                        <EditItemTemplate>
                                            <telerik:RadTextBox ID="txtCharValue1" runat="server" Visible="false" Skin="HRSkin"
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
                </telerik:RadMultiPage>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="Label1" runat="server" Text="Vacation Information" SkinID="SectionHeaderLabel"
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
                            <td colspan="7">
                                <asp:Label ID="Label4" runat="server" Text="Vacation allow for"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtVacationAllowForDays1" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="44" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label9" runat="server" Text="days"></asp:Label>
                                <%--</td>
                        <td align="right">--%>
                                <asp:Label ID="Label5" runat="server" Text="for employee work for"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtVacationAllowAfterDays1" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="45" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label8" runat="server" Text="days upto"></asp:Label>
                                <%--</td>
                        <td align="right">--%>
                                <asp:Label ID="Label6" runat="server" Text="total service of"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtTotalServiceDays1" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="46" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label7" runat="server" Text="days"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="7">
                                <asp:Label ID="Label10" runat="server" Text="Vacation allow for"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtVacationAllowForDays2" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="47" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label11" runat="server" Text="days"></asp:Label>
                                <%--</td>
                        <td align="right">--%>
                                <asp:Label ID="Label12" runat="server" Text="for employee work for"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtVacationAllowAfterDays2" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="48" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label13" runat="server" Text="days upto"></asp:Label>
                                <%--</td>
                        <td align="right">--%>
                                <asp:Label ID="Label14" runat="server" Text="total service of"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtTotalServiceDays2" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="49" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label15" runat="server" Text="days"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="7">
                                <asp:Label ID="Label16" runat="server" Text="Vacation allow for"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtVacationAllowForDays3" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="50" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label17" runat="server" Text="days"></asp:Label>
                                <%--</td>
                        <td align="right">--%>
                                <asp:Label ID="Label18" runat="server" Text="for employee work for"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtVacationAllowAfterDays3" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="51" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label19" runat="server" Text="days upto"></asp:Label>
                                <%--</td>
                        <td align="right">--%>
                                <asp:Label ID="Label20" runat="server" Text="total service of"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtTotalServiceDays3" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="52" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label21" runat="server" Text="days"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="7">
                                <asp:Label ID="Label22" runat="server" Text="Vacation allow for"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtVacationAllowForDays4" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="53" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label23" runat="server" Text="days"></asp:Label>
                                <%--</td>
                        <td align="right">--%>
                                <asp:Label ID="Label24" runat="server" Text="for employee work for"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtVacationAllowAfterDays4" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    DataType="System.Int" TabIndex="54" EnabledStyle-HorizontalAlign="Right" Width="30px">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label25" runat="server" Text="days upto"></asp:Label>
                                <%--</td>
                        <td align="right">--%>
                                <asp:Label ID="Label26" runat="server" Text="total service of"></asp:Label>
                                <%--</td>
                        <td>--%>
                                <telerik:RadTextBox ID="txtTotalServiceDays4" runat="server" SkinID="HR_Tiny_TextBox_Mid_Without_Width"
                                    Width="30px" DataType="System.Int" TabIndex="55" EnabledStyle-HorizontalAlign="Right">
                                </telerik:RadTextBox>
                                <asp:Label ID="Label27" runat="server" Text="days"></asp:Label>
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
                            <td class="TD1"></td>
                            <td class="TD2"></td>
                            <td class="TD4"></td>
                            <td class="TD3"></td>
                            <td class="TD5"></td>
                            <td class="TD6"></td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:LinkButton ID="lnkQualificationexperiencedetail" runat="server" Text="Qualification, work experience & training details"
                                    CssClass="Operation_Button" TabIndex="56"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="lnkIdentificationknownlanguagedetail" runat="server" Text="Identification & known languages"
                                    CssClass="Operation_Button" TabIndex="57"></asp:LinkButton>
                            </td>
                            <td colspan="2">
                                <asp:LinkButton ID="lnkFamilyspecialdetail" runat="server" Text="Family detail & special dates"
                                    CssClass="Operation_Button" TabIndex="58"></asp:LinkButton>
                            </td>
                            <td colspan="2">
                                <asp:LinkButton ID="lnkbtnUploadDocument" runat="server" Text="Document Management"
                                    TabIndex="59" CssClass="Operation_Button"></asp:LinkButton>
                            </td>
                            <td colspan="2" runat="server" visible="false">
                                <asp:LinkButton ID="lnkbtnAssignPurchGrpMember" runat="server" Text=" Assign purchasing group member"
                                    CssClass="Operation_Button" Enabled="false" Visible="false"></asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:LinkButton ID="lnkbtnEmployeeReplacement" runat="server" Text="Employee replacement"
                                    CssClass="Operation_Button" TabIndex="60"></asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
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
                                    CssClass="Operation_Button" OnClick="lnkAssetInformation_Clicked">
                                </asp:LinkButton>
                            </td>
                            <td colspan="2">
                                <asp:LinkButton ID="lnkSalaryStructure" runat="server" Text="Salary Structure" CssClass="Operation_Button"
                                    OnClick="lnkSalaryStructure_Clicked">
                                </asp:LinkButton>
                            </td>
                            <td colspan="2">
                                <asp:LinkButton ID="lnkEmployeeIncrement" runat="server" Text="Employee Increment"
                                    CssClass="Operation_Button" OnClick="lnkEmployeeIncrement_Clicked">
                                </asp:LinkButton>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:LinkButton ID="lnkEmployeeAssignment" runat="server" Text="Employee Assignment"
                                    CssClass="Operation_Button" OnClick="lnkEmployeeAssignment_Clicked">
                                </asp:LinkButton>
                            </td>
                            <td colspan="2">
                                <asp:LinkButton ID="lnkEmployeeAttendance" runat="server" Text="Employee Attendance"
                                    CssClass="Operation_Button" OnClick="lnkEmployeeAttendance_Clicked">
                                </asp:LinkButton>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                            Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="66"></asp:LinkButton>
                        <telerik:RadTextBox ID="txtRecord" OnTextChanged="txtRecord_TextChanged" runat="server"
                            SkinID="HR_Tiny_TextBox_For_RecordCount" DataType="System.Int32" TabIndex="67">
                        </telerik:RadTextBox>
                        <asp:Label ID="Label2" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            CssClass="Operation_Button" CommandName="Next" TabIndex="68"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            CommandName="GoToRecord" TabIndex="69"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <%--<telerik:RadComboBox SkinID="HR_Combo_Without_Width" EnableEmbeddedSkins="false"
                        ID="cmbInvoice" TabIndex="43" runat="server" AutoPostBack="true" OnSelectedIndexChanged="cmbInvoice_SelectedIndexChanged">
                    </telerik:RadComboBox>--%>
                        <%--<asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                        Width="45px" OnClick="btnPrint_Click" CommandName="Print" TabIndex="43" />--%>
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                            TabIndex="60" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" TabIndex="61" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" TabIndex="62" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" TabIndex="63" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" TabIndex="64" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            Width="60px" CommandName="Language" TabIndex="65" OnClick="btnLanguage_Click" />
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
            </table>
        </telerik:RadToolTip>
        <asp:HiddenField ID="hdfModuleID" runat="server" />
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RegularExpressionValidator ID="revOfficialemailid" runat="server" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                ControlToValidate="txtOfficialemailid" Display="None" SetFocusOnError="True"
                ValidationGroup="SavingValidation" ErrorMessage="*"></asp:RegularExpressionValidator>
            <asp:RegularExpressionValidator ID="revPersonalemailid" runat="server" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"
                ControlToValidate="txtPersonalemailid" Display="None" SetFocusOnError="True"
                ValidationGroup="SavingValidation" ErrorMessage="*"></asp:RegularExpressionValidator>
        </asp:Panel>
    </form>
</body>
</html>

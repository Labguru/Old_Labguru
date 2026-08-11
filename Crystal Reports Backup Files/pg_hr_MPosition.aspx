<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_MPosition.aspx.cs"
    Inherits="DentaSoft.HR.pg_hr_MPosition" Theme="MetaCubeSkin" StylesheetTheme="HRSkin" %>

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
    <form id="frmMPosition" runat="server" defaultbutton="btnrdwinClose">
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
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline"
                        LoadingPanelID="RadAjaxLoadingPanel1" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearchComponent">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPositionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTermsAndCondition" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtPositionCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPositionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTermsAndCondition" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnPositionCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPositionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTermsAndCondition" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPositionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTermsAndCondition" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPositionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTermsAndCondition" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnPrint">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPositionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTermsAndCondition" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndActivate">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPositionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTermsAndCondition" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnDelete">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPositionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTermsAndCondition" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPositionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTermsAndCondition" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPositionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTermsAndCondition" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbVersion">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPositionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTermsAndCondition" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPositionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTermsAndCondition" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtDepartmentCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtDepartmentCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtDepartmentDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfDepartmentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnDepartment" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="imgbtnJob">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtJobCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtJobDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfParentJobID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtJobCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="txtJobCode" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="txtJobDescription" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfParentJobID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="imgbtnJob" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlPositionInformation" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlTermsAndCondition" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="grdJobResponsibility">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="grdJobResponsibility" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSearchComponent" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlRQFV" UpdatePanelRenderMode="Inline" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="POSITION" SkinID="ScreenInformation"
                    CssClass="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/HR_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <%--<table class="OperationButton_Table" border="0">
        <tr>
            <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                <asp:Panel ID="pnlNavigationButton_Top" runat="server">
                    <asp:LinkButton ID="lnkbtnPrevious_Top" runat="server" OnClick="lnkbtnPrevious_Click"
                        Text="<" CssClass="Operation_Button" CommandName="Previous" TabIndex="-1"></asp:LinkButton>
                    <telerik:RadNumericTextBox ID="txtRecord_Top" runat="server" SkinID="HR_Tiny_TextBox_For_RecordCount"
                        OnTextChanged="txtRecord_Top_TextChanged" DataType="System.Int32" TabIndex="-1">
                    </telerik:RadNumericTextBox>
                    <asp:Label ID="Label2" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord_Top" Height="16px" runat="server" CssClass="RecordLable"
                        Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext_Top" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next" TabIndex="-1"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo_Top" runat="server" OnClick="lnkbtnGo_Click" Text="Go"
                        CssClass="Operation_Button" CommandName="GoToRecord" TabIndex="-1"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton_Top" runat="server">
                    <asp:Button ID="btnSaveAndActivate_Top" runat="server" Text="Save & Activate" CssClass="Operation_Button"
                        Width="87px" CommandName="SaveAndActivate" ValidationGroup="SavingValidation"
                        OnClick="btnSaveAndActivate_Click" TabIndex="-1" />
                    <asp:Button ID="btnSave_Top" runat="server" Text="Save" CssClass="Operation_Button"
                        Width="45px" ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save"
                        TabIndex="-1" />
                    <asp:Button ID="btnSearch_Top" runat="server" Text="Search" CssClass="Operation_Button"
                        TabIndex="-1" Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                    <asp:Button ID="btnClear_Top" runat="server" Text="Clear" CssClass="Operation_Button"
                        TabIndex="-1" Width="45px" OnClick="btnClear_Click" CommandName="Clear" />
                    <asp:Button ID="btnDelete_Top" runat="server" Text="Delete" CssClass="Operation_Button"
                        TabIndex="-1" Width="45px" OnClick="btnDelete_Click" CommandName="Delete" />
                    <asp:Button ID="btnRefresh_Top" runat="server" Text="Refresh" CssClass="Operation_Button"
                        TabIndex="-1" Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                    <asp:Button ID="btnLanguage_Top" runat="server" Text="Language" CssClass="Operation_Button"
                        TabIndex="-1" Width="60px" CommandName="Language" />
                    </asp:Panel>
            </td>
        </tr>
    </table>--%>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel ID="pnlPositionInformation" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
                        </td>
                        <td class="TD5">
                        </td>
                        <td class="TD6">
                        </td>
                        <td class="TD1">
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtPositionCode" runat="server" SkinID="HR_Text_Mid" AutoCompleteType="Disabled"
                                TabIndex="1">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnPositionCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnPositionCode_Click" />
                            <asp:HiddenField ID="hdfPositionID" runat="server" />
                            <asp:HiddenField ID="hdfParentPositionID" runat="server" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="HR_Text" AutoCompleteType="Disabled"
                                TabIndex="2">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="HR_Combo" TabIndex="3">
                            </telerik:RadComboBox>
                        </td>
                        <td>
                            <asp:Label ID="lblVersion" runat="server" Text="Amendment no." SkinID="NoSkin"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbVersion" runat="server" SkinID="HR_Combo" TabIndex="5"
                                AutoPostBack="true" OnSelectedIndexChanged="cmbAmendmentNo_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblDepartment" runat="server" Text="Department" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtDepartmentCode" runat="server" SkinID="HR_Text_Mid" OnTextChanged="txtDepartmentCode_TextChanged"
                                AutoPostBack="true" AutoCompleteType="Disabled" TabIndex="6">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnDepartment" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnDepartment_Click" />
                            <asp:HiddenField ID="hdfDepartmentID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtDepartmentDescription" runat="server" SkinID="HR_Text_ReadOnly"
                                TabIndex="-1" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Label ID="lblJob" runat="server" Text="Job" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtJobCode" runat="server" SkinID="HR_Text_Mid" TabIndex="7"
                                AutoPostBack="true" OnTextChanged="txtJobCode_TextChanged" AutoCompleteType="Disabled">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnJob" runat="server" ImageUrl="../Image/Component_Search.png"
                                TabIndex="-1" OnClick="imgbtnJob_Click" />
                            <asp:HiddenField ID="hdfParentJobID" runat="server" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtJobDescription" runat="server" SkinID="HR_Text_ReadOnly"
                                AutoCompleteType="Disabled" TabIndex="-1">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="SectionHeaderLabel1" runat="server" Text="Terms & Conditions" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label>
                </a>
            </h3>
            <div class="Control_Holder">
                <asp:Panel ID="pnlTermsAndCondition" runat="server">
                    <table class="PanelTable" border="0">
                        <tr>
                            <td class="TD1">
                            </td>
                            <td class="TD3">
                            </td>
                            <td class="TD4">
                            </td>
                            <td class="TD3">
                            </td>
                            <td class="TD6">
                            </td>
                            <td class="TD1">
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblBond" runat="server" Text="Bond" SkinID="No_Skin"></asp:Label>
                            </td>
                            <td>
                                <%--<telerik:RadNumericTextBox ID="txtBondDuration" runat="server" SkinID="HR_Tiny_TextBox_For_Short"
                                    TabIndex="8" AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right"
                                    NumberFormat-DecimalDigits="0" NumberFormat-GroupSeparator="">
                                </telerik:RadNumericTextBox>--%>
                                <telerik:RadTextBox ID="txtBondDuration" runat="server" SkinID="HR_Tiny_TextBox_Positive"
                                    TabIndex="8" AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right">
                                </telerik:RadTextBox>
                                <telerik:RadComboBox ID="cmbBondDuration" SkinID="HR_Combo_Mid" runat="server" TabIndex="9">
                                </telerik:RadComboBox>
                            </td>
                            <td>
                                <asp:Label ID="lblNoticePeriod" runat="server" Text="Notice period" SkinID="No_Skin"></asp:Label>
                            </td>
                            <td>
                                <%--<telerik:RadNumericTextBox ID="txtNoticeDuration" runat="server" SkinID="HR_Tiny_TextBox_For_Short"
                                    TabIndex="10" AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right"
                                    NumberFormat-DecimalDigits="0" NumberFormat-GroupSeparator="">
                                </telerik:RadNumericTextBox>--%>
                                <telerik:RadTextBox ID="txtNoticeDuration" runat="server" SkinID="HR_Tiny_TextBox_Positive"
                                    TabIndex="10" AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right">
                                </telerik:RadTextBox>
                                <telerik:RadComboBox SkinID="HR_Combo_Mid" ID="cmbNoticeDuration" runat="server"
                                    TabIndex="11">
                                </telerik:RadComboBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td>
                                <asp:Label ID="lblSecurityDeposit" runat="server" Text="Security deposit" SkinID="No_Skin"></asp:Label>
                            </td>
                            <td>
                                <%--<telerik:RadNumericTextBox ID="txtSecurityDeposit" runat="server" SkinID="HR_Text_Mid"
                                    TabIndex="12" AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right">
                                </telerik:RadNumericTextBox>--%>
                                <telerik:RadTextBox ID="txtSecurityDeposit" runat="server" SkinID="HR_Text_Mid_AllowPositiveAndDecimal_2"
                                    TabIndex="12" AutoCompleteType="Disabled" EnabledStyle-HorizontalAlign="Right">
                                </telerik:RadTextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                            <td valign="top">
                                <asp:Label ID="lblParticular" runat="server" Text="Remarks" SkinID="No_Skin"></asp:Label>
                            </td>
                            <td colspan="3">
                                <telerik:RadTextBox ID="txtParticular" runat="server" SkinID="HR_Text_Remark" AutoCompleteType="Disabled"
                                    TabIndex="13">
                                </telerik:RadTextBox>
                            </td>
                            <td>
                                <asp:CheckBox ID="chkDeactivate" runat="server" Text="Deactivate" TextAlign="Right"
                                    TabIndex="14" />
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionChecklist" runat="server" Text=" Applicable Job Responsibility"
                        SkinID="SectionHeaderLabel" CssClass="SectionHeaderLabel"></asp:Label>
                </a>
            </h3>
            <div class="Control_Holder">
                <table class="PanelTable" border="0">
                    <tr>
                        <td>
                            <telerik:RadGrid ID="grdJobResponsibility" runat="server" SkinID="HR_Grid_Without_Height"
                                Height="200px" OnPreRender="grdJobResponsibility_PreRender" OnItemDataBound="grdJobResponsibility_ItemDataBound"
                                OnItemCreated="grdJobResponsibility_ItemCreated" OnNeedDataSource="grdJobResponsibility_NeedDataSource"
                                OnItemCommand="grdJobResponsibility_ItemCommand">
                                <MasterTableView CommandItemDisplay="Top">
                                    <%--<CommandItemTemplate>
                                        <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                        <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                            onKeyDown="AddNewRow(grdJobResponsibility)" TabIndex="15">
                                        </asp:LinkButton>
                                    </CommandItemTemplate>--%>
                                    <CommandItemTemplate>
                                        <table id="tblCommandItem" runat="server">
                                            <tr>
                                                <td>
                                                    <img style="border: 0px; vertical-align: middle;" alt="" src="../Image/AddRecord.gif" />
                                                </td>
                                                <td>
                                                    <asp:LinkButton ID="lnkbtnAddRecord" runat="server" CommandName="InitInsert" Text="Add new record"
                                                        onkeydown="AddNewRow(grdJobResponsibility)" TabIndex="15">
                                                    </asp:LinkButton>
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
                                        <telerik:GridNumericColumn DataField="PositionID" UniqueName="PositionID" Visible="false"
                                            ReadOnly="true" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="PositionDetailID" UniqueName="PositionDetailID"
                                            DataType="System.Int32" Visible="false" ReadOnly="true" NumericType="Number" />
                                        <telerik:GridNumericColumn DataField="JobResponsibilityID" UniqueName="JobResponsibilityID#"
                                            DataType="System.Int32" Visible="false" NumericType="Number" />
                                        <telerik:GridBoundColumn DataField="JobResponsibilityCode" UniqueName="JobResponsibilityCode@"
                                            HeaderStyle-Font-Bold="true" HeaderText="Job Responsibility Code" HeaderStyle-Width="150px"
                                            ItemStyle-HorizontalAlign="Left" ItemStyle-VerticalAlign="Middle" DataType="System.String"
                                            ReadOnly="false" />
                                        <telerik:GridBoundColumn DataField="JobResponsibility" UniqueName="JobResponsibility$"
                                            HeaderText="Job Responsibility" HeaderStyle-Width="250px" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-VerticalAlign="Middle" DataType="System.String" />
                                        <telerik:GridDropDownColumn DataField="DurationID" HeaderText="Job Frequency" UniqueName="DurationID#"
                                            DataType="System.String" HeaderStyle-Width="150px" ListTextField="Description"
                                            ListValueField="DurationID" DataSourceID="dsDuration" HeaderStyle-Font-Bold="true" />
                                        <telerik:GridCheckBoxColumn DataField="IsMandatory" UniqueName="IsMandatory" HeaderText="Is Mandatory"
                                            DataType="System.Boolean" HeaderStyle-Width="75px" ItemStyle-HorizontalAlign="Center"
                                            ItemStyle-VerticalAlign="Middle">
                                        </telerik:GridCheckBoxColumn>
                                        <telerik:GridBoundColumn DataField="CreatedBy" UniqueName="CreatedBy" HeaderText="Created By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="CreationDate" UniqueName="CreationDate"  HeaderText="Creation Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}" 
                                             ReadOnly="true" DataType="System.DateTime" HeaderStyle-Width="150px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModifyBy" UniqueName="ModifyBy" HeaderText="Modify By"
                                            ReadOnly="true" DataType="System.String" HeaderStyle-Width="250px" HeaderStyle-Font-Italic="true" />
                                        <telerik:GridBoundColumn DataField="ModificationDate" UniqueName="ModificationDate"
                                             ReadOnly="true"  HeaderText="Modification Date" DataFormatString="{0:dd-MM-yyyy hh:mm:ss tt}"  DataType="System.String" HeaderStyle-Width="150px"
                                            HeaderStyle-Font-Italic="true" />
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <table class="OperationButton_Table" border="0">
            <tr>
                <td align="left" style="width: 200px; table-layout: fixed" valign="middle">
                    <asp:Panel ID="pnlNavigationButton" runat="server">
                        <asp:LinkButton ID="lnkbtnPrevious" runat="server" OnClick="lnkbtnPrevious_Click"
                            TabIndex="24" Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                        <%--<telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="HR_Tiny_TextBox_For_RecordCount"
                            OnTextChanged="txtRecord_TextChanged" TabIndex="25" DataType="System.Int32">
                        </telerik:RadNumericTextBox>--%>
                        <telerik:RadTextBox ID="txtRecord" runat="server" SkinID="HR_Tiny_TextBox_For_RecordCount"
                            OnTextChanged="txtRecord_TextChanged" TabIndex="25" DataType="System.Int32" AutoPostBack="true">
                        </telerik:RadTextBox>
                        <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                        <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                        <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                            TabIndex="26" CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                        <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                            TabIndex="27" CommandName="GoToRecord"></asp:LinkButton>
                    </asp:Panel>
                </td>
                <td align="right" valign="middle">
                    <asp:Panel ID="pnlOperationButton" runat="server">
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="45px" CommandName="Save" TabIndex="16" OnClick="btnPrint_Click" />
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" CommandName="Save" TabIndex="17" OnClick="btnSave_Click" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            TabIndex="18" Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            TabIndex="19" Width="45px" CommandName="Clear" OnClick="btnClear_Click" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            TabIndex="20" Width="45px" CommandName="Delete" OnClick="btnDelete_Click" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            TabIndex="21" Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        <asp:Button ID="btnSaveAndActivate" runat="server" Text="Save & Activate" CssClass="Operation_Button"
                            Width="87px" CommandName="SaveAndActivate" ValidationGroup="SavingValidation"
                            OnClick="btnSaveAndActivate_Click" TabIndex="22" />
                        <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                            TabIndex="23" Width="60px" CommandName="Language" OnClick="btnLanguage_Click" />
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <div class="Control_Holder">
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
                        <asp:Label ID="lblActivatedByCap" runat="server" Text="Activated by : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblActivatedBy" runat="server"></asp:Label>
                    </td>
                    <td align="right">
                        <asp:Label ID="ActivationDateCap" runat="server" Text="Activation date : "></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="lblActivationDate" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </telerik:RadToolTip>
        <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
        <asp:HiddenField ID="hdfSearchComponent" runat="server" />
        <asp:SqlDataSource ID="dsDuration" runat="server" OnInit="dsDuration_Init"></asp:SqlDataSource>
        <asp:Button runat="server" ID="btnSearchComponent" OnClick="btnSearchComponent_Click"
            Style="display: none;" />
        <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
        </telerik:RadWindowManager>
        <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
        <asp:Panel ID="pnlRQFV" runat="server">
            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtPositionCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfcmbStatus" runat="server" ControlToValidate="cmbStatus"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvDepartmentCode" runat="server" ControlToValidate="txtDepartmentCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
            <asp:RequiredFieldValidator ID="rqfvJobCode" runat="server" ControlToValidate="txtJobCode"
                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation">
            </asp:RequiredFieldValidator>
        </asp:Panel>
    </form>
</body>
</html>

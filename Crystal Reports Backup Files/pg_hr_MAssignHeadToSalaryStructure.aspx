<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_hr_MAssignHeadToSalaryStructure.aspx.cs"
    Inherits="HR.pg_hr_MAssignHeadToSalaryStructure" Theme="MetaCubeSkin" StylesheetTheme="HRSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script src="../Scripts/collapsible_div.js" type="text/javascript"></script>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    
    
</head>
<body id="body1" runat="server">
    <form id="frmMAssignHeadSalaryStructure" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxLoadingPanel ID="ajxLoadingpanel" runat="server" Transparency="10">
    </telerik:RadAjaxLoadingPanel>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" DefaultLoadingPanelID="ajxLoadingpanel"
        ClientEvents-OnRequestStart="OnRequestStart" ClientEvents-OnResponseEnd="OnResponseEnd">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                    <telerik:AjaxUpdatedControl ControlID="hdfSoftwareSubComponentID" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignHeadToSalaryStructureInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnRefresh">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignHeadToSalaryStructureInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSearch">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignHeadToSalaryStructureInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignHeadToSalaryStructureInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSaveAndAuthorize">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignHeadToSalaryStructureInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnClear">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignHeadToSalaryStructureInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnPrevious">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignHeadToSalaryStructureInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnNext">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignHeadToSalaryStructureInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="lnkbtnGo">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignHeadToSalaryStructureInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbStatus">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignHeadToSalaryStructureInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="cmbVersionno">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlAssignHeadToSalaryStructureInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlAdditionalInformation" />
                    <telerik:AjaxUpdatedControl ControlID="pnlOperationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlNavigationButton" />
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                    <telerik:AjaxUpdatedControl ControlID="tltpDataHistory" />
                    <telerik:AjaxUpdatedControl ControlID="rdwinOpen" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalaryStructureCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtSalaryHeadCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="txtReferenceCalculatorCode">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
        <tr>
            <td class="Screen_Information">
                <asp:Label ID="lblScreenInformation" runat="server" Text="ASSIGN SALARY HEADS TO SALARY STRUCTURE"
                    SkinID="ScreenInformation" class="Screen_HeaderInformation"></asp:Label>
            </td>
            <td class="Screen_Help" align="center">
                <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                <img alt="" src="../Image/HR_Screen_Help.gif" />
            </td>
        </tr>
    </table>
    <div class="Control_Holder_Head">
        <div class="Control_Holder">
            <asp:Panel runat="server" ID="pnlAssignHeadToSalaryStructureInformation">
                <table class="PanelTable">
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
                            <asp:Label ID="lblSalaryStructure" runat="server" Text="Salary structure" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSalaryStructureCode" runat="server" SkinID="HR_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtSalaryStructureCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSalaryStructureCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:RequiredFieldValidator ID="rqfvSalaryStructureCode" runat="server" ControlToValidate="txtSalaryStructureCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalaryStructure" runat="server" SkinID="HR_Text_ReadOnly">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfSalaryStructureID" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblStatus" runat="server" Text="Status" SkinID="RequiredField">
                            </asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbStatus" runat="server" SkinID="HR_Combo">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvStatus" runat="server" ControlToValidate="cmbStatus"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblSalaryHead" runat="server" Text="Salary head" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtSalaryHeadCode" runat="server" SkinID="HR_Text_Mid" AutoPostBack="true"
                                OnTextChanged="txtSalaryHeadCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSalaryHeadCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:RequiredFieldValidator ID="rqfvSalaryHeadCode" runat="server" ControlToValidate="txtSalaryHeadCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtSalaryHead" runat="server" SkinID="HR_Text_ReadOnly">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfSalaryHeadID" runat="server" />
                            <asp:HiddenField ID="hdfDependent" runat="server" />
                            <asp:HiddenField ID="hdfIsOpen" runat="server" />
                        </td>
                        <td>
                            <asp:Label ID="lblVersionno" runat="server" Text="Version">
                            </asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbVersionno" runat="server" SkinID="HR_Combo" AutoPostBack="true"
                                OnSelectedIndexChanged="cmbVersionno_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPrintName" runat="server" Text="Print name"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtPrintName" runat="server" SkinID="HR_Text">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblValidFrom" runat="server" Text="Valid from" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpValidFrom" runat="server" SkinID="HR_DTP">
                            </telerik:RadDatePicker>
                            <asp:RequiredFieldValidator ID="rqfvValidFrom" runat="server" ControlToValidate="dtpValidFrom"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblValidTo" runat="server" Text="Valid to"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker ID="dtpValidTo" runat="server" SkinID="HR_DTP">
                            </telerik:RadDatePicker>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCalculatorType" runat="server" Text="Calculator type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbCalculatorType" runat="server" SkinID="HR_Combo" AutoPostBack="True"
                                OnSelectedIndexChanged="cmbCalculatorType_SelectedIndexChanged">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvCalculatorType" runat="server" ControlToValidate="cmbCalculatorType"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblCalculatorBasis" runat="server" Text="Calculator basis" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbCalculatorBasis" runat="server" SkinID="HR_Combo">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvCalculatorBasis" runat="server" ControlToValidate="cmbCalculatorBasis"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                        <td>
                            <asp:Label ID="lblRoundOff" runat="server" Text="Roundoff" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbRoundOffType" runat="server" SkinID="HR_Combo">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvRoundOffType" runat="server" ControlToValidate="cmbRoundOffType"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblReferenceCalculatorTypeCode" runat="server" Text="Reference calculator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtReferenceCalculatorCode" runat="server" SkinID="HR_Text_Mid"
                                AutoPostBack="true" OnTextChanged="txtReferenceCalculatorCode_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnReferenceCalculatorCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtReferenceCalculator" runat="server" SkinID="HR_Text_ReadOnly">
                            </telerik:RadTextBox>
                            <asp:HiddenField ID="hdfReferenceCalculatorID" runat="server" />
                        </td>
                        <td>
                            <asp:CheckBox ID="chkCarryOver" runat="server" Text="Carry over" />
                        </td>
                        <td>
                            <asp:CheckBox ID="chkMapToExitPayRoll" runat="server" Text="Map to exit payroll" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:CheckBox ID="chkTaxable" runat="server" Text="Taxable" />
                        </td>
                        <td>
                            <asp:CheckBox ID="chkTaxProjection" runat="server" Text="Tax projection" />
                        </td>
                        <td>
                            <asp:Label ID="lblNonTaxableUpto" runat="server" Text="Non taxable upto" SkinID="NotAvalilableSearchFieldIndicator"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtNonTaxableUptoUnit" runat="server" SkinID="HR_Text_Mid"
                                EnabledStyle-HorizontalAlign="Right">
                            </telerik:RadNumericTextBox>
                        </td>
                        <td>
                            <telerik:RadComboBox ID="cmbNonTaxableUptoDurationTypeID" runat="server" SkinID="HR_Combo">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td valign="top">
                            <asp:Label ID="lblComments" runat="server" Text="Comments"></asp:Label>
                        </td>
                        <td colspan="5">
                            <telerik:RadTextBox ID="txtComments" runat="server" SkinID="HR_Text_Remark">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </div>
    </div>
    <div class="Control_Holder_Head">
        <h3 class="trigger">
            <a>
                <asp:Label ID="lblSectionHeader2" runat="server" Text="Additional Information" SkinID="SectionHeaderLabel"
                    CssClass="SectionHeaderLabel"></asp:Label></a></h3>
        <div class="Control_Holder">
            <asp:Panel ID="pnlAdditionalInformation" runat="server">
                <table class="PanelTable" border="0">
                    <tr>
                        <td class="TD1">
                        </td>
                        <td class="TD3">
                        </td>
                        <td class="TD4">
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
                            <asp:LinkButton ID="lnkbtnLumpSum" runat="server" Text="LumpSum" CssClass="Operation_Button"></asp:LinkButton>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:LinkButton ID="lnkbtnSalaryStructureLumpsum" runat="server" Text="Salary Structure Lumpsum"
                                CssClass="Operation_Button"></asp:LinkButton>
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
                        Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                    <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="HR_Tiny_TextBox_For_RecordCount"
                        DataType="System.Int32">
                    </telerik:RadNumericTextBox>
                    <asp:Label ID="Label1" Height="16px" runat="server" Text="/"></asp:Label>
                    <asp:Label ID="lblRecord" Height="16px" runat="server" CssClass="RecordLable" Width="50px"></asp:Label>
                    <asp:LinkButton ID="lnkbtnNext" runat="server" OnClick="lnkbtnNext_Click" Text=">"
                        CssClass="Operation_Button" CommandName="Next"></asp:LinkButton>
                    <asp:LinkButton ID="lnkbtnGo" runat="server" OnClick="lnkbtnGo_Click" Text="Go" CssClass="Operation_Button"
                        CommandName="GoToRecord"></asp:LinkButton>
                </asp:Panel>
            </td>
            <td align="right" valign="middle">
                <asp:Panel ID="pnlOperationButton" runat="server">
                    <asp:Button ID="btnLanguage" runat="server" Text="Language" CssClass="Operation_Button"
                        Width="60px" CommandName="Language" />
                    <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                        Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                    <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                        Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                    <%--OnClientClick="ShowConfirmation()"--%>
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                        ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" />
                    <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                        Width="87px" CommandName="SaveAndAuthorize" OnClick="btnSaveAndAuthorize_Click"
                        ValidationGroup="SavingValidation" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                        Width="45px" OnClick="btnClear_Click" CommandName="Clear" />
                    <%--OnClientClick="PromptMsg()"--%></asp:Panel>
                <%--OnClientClick="return confirm('Do you want to exit?');" CausesValidation="False"--%>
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
                <td class="TD1">
                    <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                </td>
                <td class="TD2">
                    <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                </td>
                <td class="TD3">
                    <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                </td>
                <td class="TD4">
                    <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <telerik:RadToolTip ID="tltpScreenInformation" Position="BottomLeft" Animation="Slide"
        runat="server" Skin="Web20" Width="700px" Height="100px" ShowEvent="OnMouseOver"
        TargetControlID="lblScreenInformation" ContentScrolling="Auto">
        <table>
            <tr>
                <td valign="middle">
                    <asp:Label ID="lblUserInformation" runat="server" Text="Assign Salary Heads to Salary Structure"></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    <asp:HiddenField ID="hdfSoftwareSubComponentID" runat="server" />
    <telerik:RadWindowManager ID="rdwinOpen" runat="server" SkinID="MetaCube_WindowManager">
    </telerik:RadWindowManager>
    <asp:Button runat="server" ID="btnrdwinClose" OnClick="btnrdwinClose_Click" Style="display: none;" />
    </form>
</body>
</html>

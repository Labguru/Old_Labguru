<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_Acc_MSublLedgerAccount.aspx.cs"
    Inherits="DentaSoft.Account.pg_Acc_MSublLedgerAccount" Theme="MetaCubeSkin" StylesheetTheme="FinanceSkin" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>

    <script type="text/javascript" src="/scripts/collapsible_div.js"></script>

    <script src="../Scripts/Script.js" type="text/javascript"></script>

    

</head>
<body id="body1" runat="server">
    <form id="frmMSubLedgerAccount" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxManager ID="ajxmngr" runat="server" ClientEvents-OnRequestStart="OnRequestStart"
        ClientEvents-OnResponseEnd="OnResponseEnd" EnablePageHeadUpdate="false">
        <AjaxSettings>
            <telerik:AjaxSetting AjaxControlID="btnrdwinClose">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
            <telerik:AjaxSetting AjaxControlID="btnSave">
                <UpdatedControls>
                    <telerik:AjaxUpdatedControl ControlID="pnlMessage" UpdatePanelRenderMode="Inline" />
                </UpdatedControls>
            </telerik:AjaxSetting>
        </AjaxSettings>
    </telerik:RadAjaxManager>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%">
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0" border="0" style="border-width: thin">
            <tr>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" Text="SUBLEDGER ACCOUNT" SkinID="ScreenInformation"></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <img alt="" src="../Image/history2.png" id="imgDataHistory" runat="server" class="Screen_DataHistory_Image" />
                    <asp:HyperLink ID="hlnkHelp" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Finance_Screen_Help.gif" />
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <%--                <h3 class="trigger"><a><asp:Label ID="lblSectionHeader1" runat="server" Text="Subledger Account Information" SkinID= "SectionHeaderLabel" CssClass = "SectionHeaderLabel"></asp:Label></a></h3>  
--%>
            <div class="Control_Holder">
                <table class="PanelTable">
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
                        <td class="TD1">
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblLegacyCode" runat="server" Text="Legacy code"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtLegacyCode" runat="server" SkinID="Finance_Text_Mid">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblCode" runat="server" Text="Code" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCode" runat="server" SkinID="Finance_Text_Mid">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnSearchCode" runat="server" ImageUrl="../Image/Component_Search.png"
                                OnClick="imgbtnSearchCode_Click" />
                            <asp:RequiredFieldValidator ID="rqfvCode" runat="server" ControlToValidate="txtCode"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblDescription" runat="server" Text="Description" SkinID="RequiredAndUniqueField"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtDescription" runat="server" SkinID="Finance_Text_Max">
                            </telerik:RadTextBox>
                            <asp:RequiredFieldValidator ID="rqfvDescription" runat="server" ControlToValidate="txtDescription"
                                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                            </asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblChartofAccountCode" runat="server" Text="Chart of account" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtChartofAccountCode" runat="server" SkinID="Finance_Text_Mid"
                                AutoPostBack="True" OnTextChanged="txtChartofAccount_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnChartofAccountCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfChartofAccountID" runat="server" />
                            <asp:RequiredFieldValidator ID="rqfvChartOfAccount" runat="server" ControlToValidate="txtChartofAccountCode"
                                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                            </asp:RequiredFieldValidator>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtChartofAccountDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblAccountGroupCode" runat="server" Text="Account Group" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtAccountGroupCode" runat="server" SkinID="Finance_Text_Mid"
                                AutoPostBack="True" OnTextChanged="txtAccountGroup_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtnAccountGroupCode" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfAccountGroupID" runat="server" />
                            <asp:RequiredFieldValidator ID="rqfvAccountGroup" runat="server" ControlToValidate="txtAccountGroupCode"
                                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                            </asp:RequiredFieldValidator>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtAccountGroupDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblCompanyCode" runat="server" Text="Company" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadTextBox ID="txtCompanyCode" runat="server" SkinID="Finance_Text_Mid"
                                AutoPostBack="True" OnTextChanged="txtCompany_TextChanged">
                            </telerik:RadTextBox>
                            <asp:ImageButton ID="imgbtn" runat="server" ImageUrl="../Image/Component_Search.png" />
                            <asp:HiddenField ID="hdfCompanyID" runat="server" />
                            <asp:RequiredFieldValidator ID="rqfvCompanyCode" runat="server" ControlToValidate="txtCompanyCode"
                                Display="None" SetFocusOnError="True" ValidationGroup="SavingValidation">
                            </asp:RequiredFieldValidator>
                        </td>
                        <td colspan="2">
                            <telerik:RadTextBox ID="txtCompanyDescription" runat="server" SkinID="Finance_Text_ReadOnly">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblControlAccountType" runat="server" Text="Control a/c type" SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadComboBox ID="cmbControlAccountType" runat="server" SkinID="Finance_Combo">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvControlAccountType" runat="server" ControlToValidate="cmbControlAccountType"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                            <asp:Label ID="lblAutomaticPostingAccountType" runat="server" Text="Auto. posting a/c type"
                                SkinID="RequiredField"></asp:Label>
                        </td>
                        <td colspan="2">
                            <telerik:RadComboBox ID="cmbAutomaticPostingAccountType" runat="server" SkinID="Finance_Combo">
                            </telerik:RadComboBox>
                            <asp:RequiredFieldValidator ID="rqfvAutomaticPostingAccountType" runat="server" ControlToValidate="cmbAutomaticPostingAccountType"
                                Display="None" ErrorMessage="*" SetFocusOnError="True" ValidationGroup="SavingValidation"></asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td valign="top">
                            <asp:Label ID="lblRemark" runat="server" Text="Remark"></asp:Label>
                        </td>
                        <td colspan="3">
                            <telerik:RadTextBox ID="txtRemark" runat="server" SkinID="Finance_Text_Remark">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                        </td>
                        <td>
                        </td>
                        <td colspan="2">
                            <asp:Button ID="btnAddCompanywiseInformation" runat="server" Text="Add Companywise information"
                                CssClass="Button_Large" OnClick="btnAddCompanywiseInformation_Click"></asp:Button>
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
                            Text="<" CssClass="Operation_Button" CommandName="Previous"></asp:LinkButton>
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Finance_Tiny_TextBox_For_RecordCount"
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
                        <asp:ImageButton ID="imgbtnLanguageSetting" runat="server" ImageUrl="../Image/language.bmp"
                            OnClientClick="Open_Language_Setting_Window();" />
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                        <%--OnClientClick="ShowConfirmation()"--%>
                        <%--                            <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button" Width="40px" CommandName = "Print"/>
                            <asp:Button ID="btnSaveAndPrint" runat="server" Text="Save & Print" CssClass="Operation_Button" Width="85px" CommandName = "SaveAndPrint" ValidationGroup="SavingValidation"/>&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnAuthorize" runat="server" Text="Authorize" CssClass="Operation_Button" Width="70px" CommandName="Authorize"/>
                            <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button" Width="87px" CommandName="SaveAndAuthorize"/>
                            <asp:Button ID="btnReverse" runat="server" Text="Reverse" CssClass="Operation_Button" Width="55px" CommandName="Reverse"/>&nbsp;&nbsp;&nbsp;
--%>
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click" CommandName="Save" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" OnClick="btnClear_Click" CommandName="Clear" />
                        <%--                            <asp:Button ID="btnExit" runat="server" Text="Exit" CssClass="Operation_Button" Width="45px" CommandName="Exit" OnClick="btnExit_Click"/> <%--OnClientClick="PromptMsg()"--%></asp:Panel>
                    <%--OnClientClick="return confirm('Do you want to exit?');" CausesValidation="False"--%>
                </td>
            </tr>
        </table>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>
                    <asp:Label ID="lblSectionHeaderMessage" runat="server" Text="Message" SkinID="SectionHeaderLabel"
                        CssClass="SectionHeaderLabel"></asp:Label></a></h3>
            <table class="PanelTable">
                <tr>
                    <td style="color: Red;">
                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red" CssClass="lblMessage" SkinID="lblMessage"></asp:Label>
                        <asp:ValidationSummary ID="vSummary" runat="server" ValidationGroup="SavingValidation" />
                    </td>
                </tr>
            </table>
        </div>
    </telerik:RadAjaxPanel>
    <telerik:RadToolTip ID="tltpDataHistory" Position="BottomLeft" Animation="Slide"
        runat="server" IsClientID="true" ManualClose="true" Skin="Web20" Width="700px"
        Height="100px" ShowEvent="OnClick" TargetControlID="imgDataHistory" ContentScrolling="None">
        <table class="PanelTable">
            <tr>
                <td style="width: 20%">
                    <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                </td>
                <td style="width: 35%">
                    <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                </td>
                <td align="left">
                    <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                </td>
                <td>
                    <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                </td>
                <td align="left">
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
                    <asp:Label ID="lblUserInformation" runat="server" Text="Accounting at the subsidiary ledger level, such as  <br /> Customer  <br /> Vendor  <br />Asset <br />Subledgers give more details on the postings made to the reconciliation accounts in the general ledger."></asp:Label>
                </td>
            </tr>
        </table>
    </telerik:RadToolTip>
    </form>
</body>
</html>

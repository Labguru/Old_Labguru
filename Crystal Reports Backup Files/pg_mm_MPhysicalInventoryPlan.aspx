<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="pg_mm_MPhysicalInventoryPlan.aspx.cs"
    Inherits="DentaSoft.MaterialManagement.pg_mm_MPhysicalInventoryPlan" Theme="MetaCubeSkin"
    StylesheetTheme="LogisticSkin" %>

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

</head>
<body id="body1" runat="server">
    <form id="form1" runat="server">
    <telerik:RadScriptManager ID="RadScriptManager1" runat="server" AsyncPostBackTimeout="0">
    </telerik:RadScriptManager>
    <telerik:RadAjaxPanel ID="RadAjaxPanel1" runat="server" Width="100%">
        <table class="Screen_HeaderTable" cellpadding="0" cellspacing="0">
            <tr>
                <td class="Screen_Image">
                    <img src="../Image/Logistic_Screen_Image.gif" />
                </td>
                <td class="Screen_Information">
                    <asp:Label ID="lblScreenInformation" runat="server" SkinID="ScreenInformation" Text="Physical inventory is the process in which a business stops all inventory transactions to physically count its stocks (inventory).
The “Maintain PI Plan” screen allows you to create the Physical Inventory wherein an actual counting of stocks in the Inventory is made.  This is used for “Stock Verification” so as to maintain minimum level of discrepancy between current (system)and actual physical stock. It is generally used before the financial closing or financial postings. Physical Inventory is a warehouse or warehouse/zone level exercise that involves physical counting of all items in all storage locations under a particular Organization Unit. It is carried out (normally) once a year in order to post the current stock records for valuation."></asp:Label>
                </td>
                <td class="Screen_Help" align="center">
                    <asp:HyperLink ID="HyperLinkScreen_Help" runat="server" Text="Help"></asp:HyperLink>
                    <img alt="" src="../Image/Logistic_Screen_Help.gif" vspace="-20px" />
                </td>
            </tr>
        </table>
        <br />
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>Plan Information</a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td style="width: 200px" align="right">
                            <asp:Label ID="lblPIPlanNumber" runat="server" Text="PI plan number"></asp:Label>
                        </td>
                        <td style="width: 300px">
                            <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbPIPlanNumber" runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td style="width: 200px" align="right">
                            <asp:Label ID="lblPIPlanDescription" runat="server" Text="PI plan description"></asp:Label>
                        </td>
                        <td style="width: 300px">
                            <telerik:RadTextBox SkinID="Logistic_Text_Mid" ID="txtDescription" runat="server">
                            </telerik:RadTextBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblNumberingType" runat="server" Text="Numbering type"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbNumberingType" runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblPlanLevel" runat="server" Text="Plan level"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbPlanLevel" runat="server">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblValidFrom" runat="server" Text="Valid from"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="Logistic_DTP" ID="dtpValidFrom" runat="server">
                            </telerik:RadDatePicker>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblValidTo" runat="server" Text="Valid to"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadDatePicker SkinID="Logistic_DTP" ID="stpValidTo" runat="server">
                            </telerik:RadDatePicker>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblWarehouseCode" runat="server" Text="Warehouse code"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbWarehouseCode" runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblWarehouseDescriptionCap" runat="server" Text="Warehouse description"></asp:Label>
                        </td>
                        <td>
                            <asp:Label ID="lblWarehouseDescription" runat="server"  SkinID="Logistic_ReadOnly_Mid_Label"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblStorageLocation" runat="server" Text="StorageLocation"></asp:Label>
                        </td>
                        <td>
                            <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbStorageLocation" runat="server">
                            </telerik:RadComboBox>
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>Tag Generation Information</a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td style="width: 200px" align="right">
                            <asp:Label ID="lblTypeofTags" runat="server" Text="Type of tags"></asp:Label>
                        </td>
                        <td style="width: 300px">
                            <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmbTypeofTags" runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td style="width: 200px" align="right">
                        </td>
                        <td style="width: 300px">
                            <asp:Button ID="btnGenerateTags" runat="server" Text="Generate Tags" CssClass="Button"
                                Width="80px" />
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                        </td>
                        <td style="width: 300px">
                            <telerik:RadComboBox SkinID="Logistic_Combo" ID="cmb" runat="server">
                            </telerik:RadComboBox>
                        </td>
                        <td style="width: 200px" align="right">
                        </td>
                        <td style="width: 300px">
                            &nbsp;
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>To Enter Count Results</a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td>
                            <asp:LinkButton ID="lnkbtnMaintainCountResult" runat="server">Maintain Count Result</asp:LinkButton>&nbsp;
                        </td>
                        <td>
                            <asp:LinkButton ID="lnkbtnInquireStock" runat="server">Inquire Stock</asp:LinkButton>&nbsp;
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div class="Control_Holder_Head">
            <h3 class="trigger">
                <a>Data History</a></h3>
            <div class="Control_Holder">
                <table class="PanelTable">
                    <tr>
                        <td align="right" style="width: 20%">
                            <asp:Label ID="lblCreatedByCap" runat="server" Text="Created by : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblCreatedBy" runat="server"></asp:Label>
                        </td>
                        <td align="right" style="width: 35%">
                            <asp:Label ID="lblCreationDateCap" runat="server" Text="Creation date : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblCreationDate" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td align="right">
                            <asp:Label ID="lblModifyByCap" runat="server" Text="Modify by : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblModifyBy" runat="server"></asp:Label>
                        </td>
                        <td align="right">
                            <asp:Label ID="lblModificationDateCap" runat="server" Text="Modification date : "></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblModificationDate" runat="server"></asp:Label>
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
                        <telerik:RadNumericTextBox ID="txtRecord" runat="server" SkinID="Logistic_Tiny_TextBox_For_RecordCount"
                            DataType="System.Int32"><NumberFormat DecimalDigits="0" KeepNotRoundedValue="false" KeepTrailingZerosOnFocus="false"
                                    AllowRounding="true" DecimalSeparator=" " GroupSeparator=" " />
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
                        <asp:Button ID="btnRefresh" runat="server" Text="Refresh" CssClass="Operation_Button"
                            Width="55px" CommandName="Refresh" OnClick="btnRefresh_Click" />
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="Operation_Button"
                            Width="50px" CommandName="Search" OnClick="btnSearch_Click" />
                        <%--OnClientClick="ShowConfirmation()"--%>
                        <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Operation_Button"
                            Width="40px" CommandName="Print" />
                        <asp:Button ID="btnSaveAndPrint" runat="server" Text="Save & Print" CssClass="Operation_Button"
                            Width="85px" CommandName="SaveAndPrint" ValidationGroup="SavingValidation" />&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnAuthorize" runat="server" Text="Authorize" CssClass="Operation_Button"
                            Width="70px" CommandName="Authorize" />
                        <asp:Button ID="btnSaveAndAuthorize" runat="server" Text="Save & Auth." CssClass="Operation_Button"
                            Width="87px" CommandName="SaveAndAuthorize" />
                        <asp:Button ID="btnReverse" runat="server" Text="Reverse" CssClass="Operation_Button"
                            Width="55px" CommandName="Reverse" />&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Operation_Button" Width="45px"
                            ValidationGroup="SavingValidation" OnClick="btnSave_Click"
                            CommandName="Save" />
                        <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Operation_Button"
                            Width="45px" OnClick="btnDelete_Click" CommandName="Delete" />
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="Operation_Button"
                            Width="45px" onclick="btnClear_Click" CommandName="Clear" />
                        <asp:Button ID="btnExit" runat="server" Text="Exit" CssClass="Operation_Button" Width="45px"
                            CommandName="Exit" OnClick="btnExit_Click" />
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
    </form>
    <script type="text/javascript" src="/scripts/collapsible_div.js"></script>
</body>
</html>
